using ACE.Database;
using ACE.Entity.Models;
using WorldQuest = ACE.Database.Models.World.Quest;

namespace CustomSpells;

/// <summary>
/// Where the mod spawns the trainer. Set it in game with /ninthtrainer here
/// </summary>
public class TrainerLocation
{
    public uint Cell { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
    public float RotationX { get; set; }
    public float RotationY { get; set; }
    public float RotationZ { get; set; }
    public float RotationW { get; set; } = 1;
}

public class TrainerSettings
{
    /// <summary>
    /// Builds the trainer weenie and quest in memory, so no world database import is needed.
    /// If a weenie with this id already exists in the database (ie. you loaded the SQL), that one is used instead.
    /// </summary>
    public bool Enabled { get; set; } = true;
    public uint WeenieClassId { get; set; } = 900900;
    public string Name { get; set; } = "Archmage of the Ninth Circle";

    /// <summary>
    /// Price, in CurrencyWcid items. 20630 is Trade Note (250,000), an MMD.
    /// </summary>
    public int Cost { get; set; } = 2;
    public uint CurrencyWcid { get; set; } = 20630;
    public string CurrencyName { get; set; } = "Trade Notes (250,000)";

    /// <summary>
    /// One solve per character
    /// </summary>
    public string Quest { get; set; } = "NinthCircleTrained";

    /// <summary>
    /// Spawn point. Null means the mod doesn't spawn her; you can still /create her by wcid.
    /// </summary>
    public TrainerLocation? Location { get; set; }

    /// <summary>
    /// False in a Settings.json from before she moved to Adventurer's Haven: her old spot gives way to the one there.
    /// The file itself changes only when a command saves it, which writes true
    /// </summary>
    public bool InHaven { get; set; }

    /// <summary>
    /// Moves her once, and returns the spot she leaves
    /// </summary>
    public TrainerLocation? MoveToHaven()
    {
        if (InHaven)
            return null;
        var old = Location;
        //In the hall behind the first door, looking at whoever comes in
        Location = new() { Cell = 0x01AC0117, X = 33.5f, Y = -16f, Z = 0.005f, RotationZ = 0.7071f, RotationW = 0.7071f };
        InHaven = true;
        return old;
    }
}

public partial class PatchClass
{
    static Weenie? injectedTrainer;
    static WorldQuest? injectedQuest;
    static readonly HashSet<ObjectGuid> spawnedTrainers = new();
    static Landblock? trainerLandblock;
    static bool trainerLandblockWasPermaloaded;

    static TrainerSettings? Trainer => Settings?.NinthCircle?.Trainer;

    static void SetupTrainer()
    {
        var t = Trainer;
        if (t is null || !t.Enabled)
            return;

        InjectTrainerData();
        SpawnTrainer();
    }

    static void TeardownTrainer()
    {
        DespawnTrainer();

        if (injectedTrainer is not null)
        {
            DatabaseManager.World.weenieCache.TryRemove(injectedTrainer.WeenieClassId, out _);
            DatabaseManager.World.weenieClassNameToClassIdCache.TryRemove(injectedTrainer.ClassName.ToLower(), out _);
            injectedTrainer = null;
        }
        if (injectedQuest is not null)
        {
            DatabaseManager.World.ClearCachedQuest(injectedQuest.Name);
            injectedQuest = null;
        }
    }

    #region Weenie and quest
    static void InjectTrainerData()
    {
        var t = Trainer!;

        //A weenie or quest already in the world database wins
        if (injectedTrainer is null && DatabaseManager.World.GetCachedWeenie(t.WeenieClassId) is null)
        {
            injectedTrainer = BuildTrainerWeenie(t);
            DatabaseManager.World.weenieCache[t.WeenieClassId] = injectedTrainer;
            DatabaseManager.World.weenieClassNameToClassIdCache[injectedTrainer.ClassName.ToLower()] = t.WeenieClassId;
            ModManager.Log($"Ninth Circle trainer: created weenie {t.WeenieClassId} in memory");
        }
        else if (injectedTrainer is not null)
        {
            //Cache was cleared (ie. /clearcache), put ours back
            DatabaseManager.World.weenieCache[t.WeenieClassId] = injectedTrainer;
            DatabaseManager.World.weenieClassNameToClassIdCache[injectedTrainer.ClassName.ToLower()] = t.WeenieClassId;
        }

        if (injectedQuest is null && DatabaseManager.World.GetCachedQuest(t.Quest) is null)
        {
            injectedQuest = new WorldQuest
            {
                Name = t.Quest,
                MinDelta = 0,
                MaxSolves = 1,
                Message = "Learned the level 9 spells from the Ninth Circle Archmage",
                LastModified = DateTime.UtcNow,
            };
        }
        if (injectedQuest is not null)
            DatabaseManager.World.cachedQuest[t.Quest] = injectedQuest;
    }

    static Weenie BuildTrainerWeenie(TrainerSettings t)
    {
        var w = new Weenie
        {
            WeenieClassId = t.WeenieClassId,
            ClassName = "ninthcirclearchmage",
            WeenieType = WeenieType.Creature,

            PropertiesInt = new Dictionary<PropertyInt, int>
            {
                [PropertyInt.ItemType] = (int)ItemType.Creature,
                [PropertyInt.CreatureType] = (int)CreatureType.Human,
                [PropertyInt.ItemsCapacity] = -1,
                [PropertyInt.ContainersCapacity] = -1,
                [PropertyInt.Mass] = 120,
                [PropertyInt.ItemUseable] = (int)Usable.Remote,
                [PropertyInt.Level] = 275,
                [PropertyInt.ArmorType] = 0,
                [PropertyInt.PhysicsState] = 2098200, //ReportCollisions, IgnoreCollisions, Gravity, ReportCollisionsAsEnvironment
                [PropertyInt.RadarBlipColor] = (int)RadarColor.Yellow,
                [PropertyInt.ShowableOnRadar] = (int)RadarBehavior.ShowAlways,
                [PropertyInt.PlayerKillerStatus] = (int)PlayerKillerStatus.RubberGlue,
            },
            PropertiesBool = new Dictionary<PropertyBool, bool>
            {
                [PropertyBool.Stuck] = true,
                [PropertyBool.ReportCollisions] = true,
                [PropertyBool.Ethereal] = false,
                [PropertyBool.Attackable] = false,
                [PropertyBool.ReportCollisionsAsEnvironment] = true,
                [PropertyBool.NeverFailCasting] = true,
                [PropertyBool.AiImmobile] = true,
            },
            PropertiesFloat = new Dictionary<PropertyFloat, double>
            {
                //-1 = never rot. Dynamic objects without it decay after 5 minutes
                [PropertyFloat.TimeToRot] = -1,
                [PropertyFloat.HeartbeatInterval] = 5,
                [PropertyFloat.HeartbeatTimestamp] = 0,
                [PropertyFloat.HealthRate] = 0.16,
                [PropertyFloat.StaminaRate] = 5,
                [PropertyFloat.ManaRate] = 1,
                [PropertyFloat.UseRadius] = 3,
                [PropertyFloat.ObviousRadarRange] = 10,
            },
            PropertiesString = new Dictionary<PropertyString, string>
            {
                [PropertyString.Name] = t.Name,
                [PropertyString.Sex] = "Female",
                [PropertyString.HeritageGroup] = "Aluvian",
                [PropertyString.Template] = "Archmage",
            },
            //Appearance borrowed from Magus Guthima the Wise (692)
            PropertiesDID = new Dictionary<PropertyDataId, uint>
            {
                [PropertyDataId.Setup] = 0x0200004E,
                [PropertyDataId.MotionTable] = 0x09000001,
                [PropertyDataId.SoundTable] = 0x20000002,
                [PropertyDataId.CombatTable] = 0x30000000,
                [PropertyDataId.Icon] = 0x06001036,
            },
            PropertiesAttribute = new Dictionary<PropertyAttribute, PropertiesAttribute>
            {
                [PropertyAttribute.Strength] = new() { InitLevel = 60 },
                [PropertyAttribute.Endurance] = new() { InitLevel = 100 },
                [PropertyAttribute.Quickness] = new() { InitLevel = 100 },
                [PropertyAttribute.Coordination] = new() { InitLevel = 60 },
                [PropertyAttribute.Focus] = new() { InitLevel = 300 },
                [PropertyAttribute.Self] = new() { InitLevel = 300 },
            },
            PropertiesAttribute2nd = new Dictionary<PropertyAttribute2nd, PropertiesAttribute2nd>
            {
                [PropertyAttribute2nd.MaxHealth] = new() { InitLevel = 200, CurrentLevel = 250 },
                [PropertyAttribute2nd.MaxStamina] = new() { InitLevel = 200, CurrentLevel = 300 },
                [PropertyAttribute2nd.MaxMana] = new() { InitLevel = 600, CurrentLevel = 900 },
            },
            PropertiesCreateList = new List<PropertiesCreateList>
            {
                new() { DestinationType = DestinationType.Wield, WeenieClassId = 134, Palette = 9, Shade = 1 },   //Tunic
                new() { DestinationType = DestinationType.Wield, WeenieClassId = 127, Palette = 9, Shade = 0.5f }, //Pants
                new() { DestinationType = DestinationType.Wield, WeenieClassId = 132, Palette = 9, Shade = 0.5f }, //Shoes
            },
            PropertiesEmote = BuildTrainerEmotes(t),
        };

        foreach (var emote in w.PropertiesEmote)
            emote.Object = w;

        return w;
    }

    static List<PropertiesEmote> BuildTrainerEmotes(TrainerSettings t)
    {
        //Same flow as SQL/900900 Archmage of the Ninth Circle.sql
        string price = $"{t.Cost} {t.CurrencyName}";
        const string hasNotes = "NinthCircleHasNotes", pay = "NinthCirclePay", paid = "NinthCirclePaid";

        var teach = new List<PropertiesEmoteAction> { TakeItems(t.CurrencyWcid, t.Cost) };
        teach.AddRange(Settings.NinthCircle.Spells.Where(s => !s.Fellowship).Select(s => Act(EmoteType.TeachSpell, spellId: (int)s.Id)));
        teach.Add(Act(EmoteType.StampQuest, t.Quest));
        teach.Add(Tell("It is done. Your spellbook now holds the Ninth Circle."));

        return new()
        {
            Emote(EmoteCategory.Use, null,
                Act(EmoteType.TurnToTarget),
                Act(EmoteType.InqQuest, t.Quest)),

            Emote(EmoteCategory.QuestSuccess, t.Quest,
                Tell("You have already learned all that the Ninth Circle can teach.")),

            Emote(EmoteCategory.QuestFailure, t.Quest,
                Tell("Few still remember the Ninth Circle, spells one step beyond the Incantations."),
                Tell($"I will teach you all of them for {price}."),
                OwnsItems(hasNotes, t.CurrencyWcid, t.Cost)),

            Emote(EmoteCategory.TestFailure, hasNotes,
                Tell($"Return when you carry {price}.")),

            Emote(EmoteCategory.TestSuccess, hasNotes,
                Act(EmoteType.InqYesNo, pay, testString: $"Pay {price} to learn the Ninth Circle spells?")),

            Emote(EmoteCategory.TestFailure, pay,
                Tell("As you wish. The Ninth Circle will wait.")),

            //Check again after Yes, since the player could drop the notes while the dialog is open
            Emote(EmoteCategory.TestSuccess, pay,
                OwnsItems(paid, t.CurrencyWcid, t.Cost)),

            Emote(EmoteCategory.TestFailure, paid,
                Tell($"You no longer carry {price}.")),

            Emote(EmoteCategory.TestSuccess, paid, teach.ToArray()),
        };
    }

    static PropertiesEmote Emote(EmoteCategory category, string? quest, params PropertiesEmoteAction[] actions) => new()
    {
        Category = category,
        Probability = 1,
        Quest = quest,
        PropertiesEmoteAction = actions.ToList(),
    };

    static PropertiesEmoteAction Act(EmoteType type, string? message = null, string? testString = null, int? spellId = null) => new()
    {
        Type = (uint)type,
        Delay = 0,
        Extent = 1,
        Message = message,
        TestString = testString,
        SpellId = spellId,
    };

    static PropertiesEmoteAction Tell(string message) => Act(EmoteType.Tell, message);

    static PropertiesEmoteAction OwnsItems(string testName, uint wcid, int amount)
    {
        var a = Act(EmoteType.InqOwnsItems, testName);
        a.WeenieClassId = wcid;
        a.StackSize = amount;
        return a;
    }

    static PropertiesEmoteAction TakeItems(uint wcid, int amount)
    {
        var a = Act(EmoteType.TakeItems);
        a.WeenieClassId = wcid;
        a.StackSize = amount;
        return a;
    }
    #endregion

    #region Spawning
    static void SpawnTrainer()
    {
        var t = Trainer!;
        var loc = t.Location;
        if (loc is null)
            return;

#if REALM
        ModManager.Log("Ninth Circle trainer: automatic spawning isn't supported on ACRealms, use /create instead", ModManager.LogLevel.Warn);
#else
        WorldManager.EnqueueAction(new ActionEventDelegate(() =>
        {
            try
            {
                var pos = new Position(loc.Cell, loc.X, loc.Y, loc.Z, loc.RotationX, loc.RotationY, loc.RotationZ, loc.RotationW);

                //Keep the landblock loaded, or she'd be destroyed when it unloads and never come back
                var landblock = LandblockManager.GetLandblock(pos.LandblockId, false);
                trainerLandblockWasPermaloaded = landblock.Permaload;
                landblock.Permaload = true;
                trainerLandblock = landblock;

                var wo = WorldObjectFactory.CreateNewWorldObject(t.WeenieClassId);
                if (wo is null)
                {
                    ModManager.Log($"Ninth Circle trainer: weenie {t.WeenieClassId} not found", ModManager.LogLevel.Error);
                    return;
                }

                wo.Location = pos;
                wo.TimeToRot = -1; //also covers a trainer weenie imported from the SQL file
                spawnedTrainers.Add(wo.Guid);

                if (!wo.EnterWorld())
                {
                    spawnedTrainers.Remove(wo.Guid);
                    wo.Destroy();
                    ModManager.Log($"Ninth Circle trainer: couldn't place her at {pos.ToLOCString()}", ModManager.LogLevel.Error);
                    return;
                }

                ModManager.Log($"Ninth Circle trainer spawned at {pos.ToLOCString()}");
            }
            catch (Exception ex)
            {
                ModManager.Log($"Ninth Circle trainer: spawn failed: {ex.Message}", ModManager.LogLevel.Error);
            }
        }));
#endif
    }

    static void DespawnTrainer()
    {
        var guids = spawnedTrainers.ToList();
        var landblock = trainerLandblock;
        var restorePermaload = trainerLandblockWasPermaloaded;
        spawnedTrainers.Clear();
        trainerLandblock = null;

        if (guids.Count == 0 && landblock is null)
            return;

        WorldManager.EnqueueAction(new ActionEventDelegate(() =>
        {
            foreach (var guid in guids)
                landblock?.GetObject(guid)?.Destroy();

            if (landblock is not null)
                landblock.Permaload = restorePermaload;
        }));
    }

    //She's recreated from settings every start, so never let the landblock save her to the shard database
    [HarmonyPostfix]
    [HarmonyPatch(typeof(WorldObject), nameof(WorldObject.IsDynamicThatShouldPersistToShard))]
    public static void PostIsDynamicThatShouldPersistToShard(ref WorldObject __instance, ref bool __result)
    {
        if (__result && spawnedTrainers.Contains(__instance.Guid))
            __result = false;
    }

    //Put the in-memory weenie, quest and spells back after /clearcache
    [HarmonyPostfix]
    [HarmonyPatch(typeof(WorldDatabaseWithEntityCache), nameof(WorldDatabaseWithEntityCache.ClearWeenieCache))]
    public static void PostClearWeenieCache()
    {
        if (Trainer is { Enabled: true })
            InjectTrainerData();
        InjectFellowshipTrainer();
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(WorldDatabaseWithEntityCache), nameof(WorldDatabaseWithEntityCache.ClearSpellCache))]
    public static void PostClearSpellCache()
    {
        if (Settings is not null)
            SetupSpellsAfterCacheClear();
    }
    #endregion

    #region Commands
    static readonly JsonSerializerOptions settingsJson = new()
    {
        WriteIndented = true,
        AllowTrailingCommas = true,
        Converters = { new JsonStringEnumConverter() },
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        IncludeFields = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    [CommandHandler("ninthtrainer", AccessLevel.Developer, CommandHandlerFlag.RequiresWorld, "Places or removes the Ninth Circle trainer", "here | remove")]
    public static void HandleNinthTrainer(Session session, params string[] parameters)
    {
        var player = session.Player;
        var t = Trainer;
        if (t is null)
            return;

        var arg = parameters.FirstOrDefault()?.ToLower();
        if (arg == "here")
        {
            var p = player.Location;
            t.Location = new TrainerLocation
            {
                Cell = p.Cell,
                X = p.PositionX,
                Y = p.PositionY,
                Z = p.PositionZ,
                RotationX = p.RotationX,
                RotationY = p.RotationY,
                RotationZ = p.RotationZ,
                RotationW = p.RotationW,
            };
        }
        else if (arg == "remove")
            t.Location = null;
        else
        {
            player.SendMessage($"Usage: /ninthtrainer here | remove\nCurrent spawn: {(t.Location is null ? "none" : $"0x{t.Location.Cell:X8} [{t.Location.X:0.00} {t.Location.Y:0.00} {t.Location.Z:0.00}]")}");
            return;
        }

        //Saving Settings.json makes the mod reload, which despawns and respawns her
        SaveSettings(player, arg == "here" ? "Ninth Circle trainer will spawn here." : "Ninth Circle trainer spawn removed.");
    }

    static void SaveSettings(Player player, string done)
    {
        try
        {
            var path = Path.Combine(Mod.Instance.ModPath, "Settings.json");
            File.WriteAllText(path, JsonSerializer.Serialize(Settings, settingsJson));
            player.SendMessage($"{done} Saved to {path}");
        }
        catch (Exception ex)
        {
            player.SendMessage($"Couldn't save Settings.json: {ex.Message}");
        }
    }
    #endregion
}
