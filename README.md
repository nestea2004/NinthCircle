# NinthCircle

Level 9 (IX) spells, Fellowship spells that add to normal buffs, and the trainers who teach them, for [ACEmulator](https://github.com/ACEmulator/ACE), built on the CustomSpells sample from [aquafir/ACE.BaseMod](https://github.com/aquafir/ACE.BaseMod).

## Building

The project targets `net10.0`, which matches current ACE. If your server is older and built on .NET 8, change `TargetFramework` back to `net8.0`. Otherwise you'll get `CS1705 ... System.Runtime, Version=10.0.0.0`.

Set your server and Mods paths when you build (defaults are `C:\ACE\Server` and `C:\ACE\Mods`):

```
dotnet build -c Release -p:ACEPath=/path/to/ACE/Server -p:ModsPath=/path/to/ACE/Mods
```

The mod lands in `<ModsPath>/CustomSpells`. Start the server, and the trainers stand in Adventurer's Haven. `/ninthtrainer here` moves the Archmage to where you stand. No SQL import is needed.

## Spell Customization

`CustomSpells` contains a list of `SpellCustomization` that either create new spells or update existing spells.

Default values come from the required `SpellId` `Template`, and the spell that is created/updated is the `Id`, defaulting to updating the template.  



Setting those to the same will update the template spell.  You can also use a number ID in place of a `SpellId`:

```json
      "Template": "strengthSelf1",
      "Id": 9999,
```



The below renames "Strength Self I", lowers it to 5 before updating the `Template` with those changed values when assigning to the same `Id`.  It then creates a new spell (testable with `/castspell 9999`) with a different name, buffed amount, and changes its `Category` so it doesn't overlap with other buffs .

```json
  "CustomSpells": [
    {
      "Template": "strengthSelf1",
      "Id": "strengthSelf1",
      "Name": "Lesser Strength I",
      "StatModVal": 5
    },
    {
      "Template": "strengthSelf1",
      "Id": 9999,
      "Name": "Boosted Strength I",
      "Category": 987,
      "StatModVal": 111
    }
  ],
```



### Spreadsheet

If `AutoloadSpreadsheet` is true, a valid Excel spreadsheet set with `Spreadsheet` will be applied when starting.  This may be done manually with the `/loadspells` command.



You can copy/edit/download a [template](https://docs.google.com/spreadsheets/d/1Ya_oDlCZ-AJwV4qcXsZ3m15NqgSGOgtLlPAPuIn8bj0/edit?usp=sharing) (basic data validation included) with `File→Download→Microsoft Excel (.xlsx)` and place that file in your mod directory.

* Columns can be hidden
  * They may also be removed or re-ordered, but it may be more difficult to copy a spell from a spell dump directly if you do.
* `/spelldump` will create `Dump.xlsx` for all existing `SpellId` for reference, 
  * Or you can [use this](https://docs.google.com/spreadsheets/d/1fdRatNizjyBEsSwFQKKYqfouksQVrc96Vs56O_l8I0U/edit?usp=sharing)
* All cells except the `Template` are optional



### Values

Values that may be set (in a rough grouping by category):

* **Text**

  * `string` Name
  * `string` SpellWords

* **Meta**

  * `MagicSchool` School -  The magic school this spell belongs to
  * `SpellCategory` Category -  Used for spell stacking, ie. Strength Self I and Strength Self VI will be the same category
  * `SpellFlags` Bitfield -  bit flags for the spell
  * `SpellType` MetaSpellType - A subtype for the spell

* **Casting Requirements**

  * `uint` BaseMana -  The base mana cost required for casting the spell
  * `float` BaseRangeConstant - The base maximum distance for casting the spell
  * `float` BaseRangeMod -  An additive multiplier to BaseRangeConstant based on caster's skill level
  * `uint` Power -  The difficulty of casting the spell
  * `ItemType` NonComponentTargetType - The allowed target types for this spell.  *Probably not be used in client.*
  * `List<uint>` Formula - *Values correspond to the SpellComponentsTable*

* **Enchantments**

  * `EnchantmentTypeFlags` StatModType -  The stat modifier type, combined flags controlling a variety of things
  * `uint` StatModKey -  The stat modifier key, used for lookup in the enchantment registry, with a value from a few possible enums
    * `Skill`
    * `PropertyAttribute`
    * `PropertyAttribute2nd`
    * `PropertyInt`
    * `PropertyFloat`

  * `float` StatModVal -  The amount to modify a stat
  * `double` Duration -  The amount of time the spell lasts for EnchantmentSpell / FellowshipEnchantmentSpells
  * `double` DotDuration -  The DoT (damage over time) duration for the spell

* **Projectiles**

  * `DamageType` EType -  The damage type for this spell
  * `DamageType` DamageType -  DamageType used by LifeMagic spells that specifies Health, Mana, or Stamina for the Boost type spells
  * `int` BaseIntensity -  The base amount of damage for this spell
  * `int` Variance -  The maximum additional damage for this spell
  * `float` SpreadAngle - The total angle for multi-projectile spells (90 degrees for 3-5 projectiles, or 360 degrees for ring spells)
  * `bool` NonTracking - If this is on then projectile spells won't lead a target
  * `int` NumProjectiles - The total # of projectiles launched for this spell
  * `Vector3` CreateOffset - The offset to apply to the spawn position
  * `Vector3` Padding - The minimum amount of padding to ensure for the spell to spawn
  * `Vector3` Peturbation - The maximum variation for spawn position

* **Appearance**

  * `PlayScript` CasterEffect -  Effect that plays on the caster for this spell (ie. for buffs, protects, etc.)
  * `PlayScript` TargetEffect -  Effect that plays on the target for this spell (ie. for debuffs, vulns, etc.)
  * `uint` Wcid -  ***This must be a `SpellProjectile` or it will cause a crash!!*** The weenie class ID associated for this spell, ie. the projectile weenie class id

* **Drains / Transfers / Boosts**

  * `float` DrainPercentage - The amount of source vital to drain for a life spell
  * `float` DamageRatio - The percentage of DrainPercentage to damage a target for life projectiles
  * `int` Boost - The minimum amount of vital boost from a life spell
  * `int` BoostVariance - `Boost` + `BoostVariance` = the maximum amount of vital boost from a life spell

  * `PropertyAttribute2nd` Source - The source vital for a life spell
  * `PropertyAttribute2nd` Destination - The destination vital for a life spell
  * `float` Proportion - The propotion of source vital to transfer to destination vital
  * `float` LossPercent - The percent of source vital loss for a life magic transfer spell
  * `int` TransferCap - The maximum amount of vital transferred by a life magic spell

  * `TransferFlags` TransferFlags - Indicates the source and destination for life magic transfer spells

* **Portals**

  * `double` PortalLifetime - The duration for PortalSummon_SpellType
  * `int` Link - For SpellType.PortalSummon spells, Link is set to either 1 for LinkedPortalOneDID or 2 for LinkedPortalTwoDID
  * `Position` Position - A destination location for a spell

* **Dispel**

  * `int` MinPower - The minimum spell power to dispel (unused?)
  * `int` MaxPower - The maximum spell power to dispel
  * `MagicSchool` DispelSchool - The magic school to dispel, or undefined for all schools
  * `DispelType` Align - The type of spells to dispel (0 = all spells, 1 = positive, 2 = negative)
  * `int` Number - The maximum # of spells to dispel
  * `float` NumberVariance - `Number` * `NumberVariance` = the minimum # of spells to dispel

* *Many unused properties ignored*

  


## Set Customization

`Sets` contains a dictionary mapping `EquipmentSet` to a list of `SetTier`, which in turn are a list of the required equipment (`NumEquipped`) to apply the set `Spells` (a list of `SpellId`).



`/listset` is added as a command to list the set tiers/spells of the last appraised item.



The below updates the `Adepts` `EquipmentSet` to have two tiers (@ 3/4 equipped) with the shown spells.  It also creates a fake set that can be used with the key "999".

```json
  "Sets": {
    "adepts": [
      {
        "NumEquipped": 3,
        "Spells": [
          "harmSelf3",
          "acidProtectionSelf3"
        ]
      },
      {
        "NumEquipped": 4,
        "Spells": [
          "harmSelf5",
          "acidProtectionSelf5"
        ]
      }
    ],
    "999": [
      {
        "NumEquipped": 1,
        "Spells": [
          "fireProtectionSelf6"
        ]
      },
      {
        "NumEquipped": 2,
        "Spells": [
          "fireProtectionSelf7"
        ]
      }
    ]
  }
```



## Commands

* `/listset` lists the set spells (if any) of the last appraised object
* `/spelldump` is a console-only command that exports a spreadsheet with all available `SpellCustomization` as rows to `Dump.xlsx`
* `/loadspells` manually loads and applies the custom spell spreadsheet


## Level 9 spells (Ninth Circle)

`NinthCircle.cs` adds 161 level 9 ("IX") spells: self buffs, vital transfers and war spells (9001–9077), the "Other" versions of every self spell (9078–9125), and [Fellowship spells](#fellowship-spells) (9126–9161). Each one is built at startup from its family's **VII** and **VIII** (Incantation) spells, read from your own dat and world database:

```
IX = VIII + (VIII - VII)
```

That rule sets base mana and duration, with durations at least `MinDuration` (3 hours). Effect values are a major step up instead:

* **Most spells** (auras, banes, vitals, war damage): the VIII effect times `EffectScale` (default 1.75). Multipliers such as regeneration scale their bonus, so +60% becomes +105%. Set `EffectScale` to `null` to go back to the VII → VIII step.
* **Attributes and skill masteries** (9001–9022): +80
* **Armor Self** (9023) and **Impenetrability** (9043): +500 armor
* **Fire, Cold, Acid, Lightning, Blade, Piercing and Bludgeon Protection** (9024–9030): 85% less damage taken (`StatModVal` 0.15)
* **Other versions** (9078–9125) get the same values as their self versions.
* **Vital transfers** (9072–9077 and their Other versions, Health/Mana/Stamina to each other): drain the same share as VIII, give back `EffectScale` times as much (an Incantation's 200% becomes 350%), and have a cap `EffectScale` times higher

The fixed values are `StatModVal` entries in the spell list, so you can change them in `Settings.json`.

A few fixes keep the numbers sane:

* **Power** is set to `MinPower` (default 440; retail is 300 for VII and 400 for VIII) instead of being extrapolated. ACE works out a spell's level from its Power, so the mod also raises `SpellFormula.MaxSpellLevel` to 9 and registers `MinPower` as the level 9 threshold. Keep it above 400. Both are restored when the mod stops.
* **War spells** keep their max roll in `StatModVal` (142 + 62 = 204 for an Incantation bolt), so that value is recalculated from the new damage instead of extrapolated on its own. Variance never goes below 0.
* **Protection multipliers** (0.35 → 0.32 → 0.29) never drop below 0.05.
* **Category, school, components and icon** are copied from VIII. A IX buff replaces the VIII one, the same way VIII replaces VII.
* **Projectile visuals:** ACE gives spells above level 8 a particle intensity of 0, so a Harmony postfix sets it to full for level 9 bolts, streaks and arcs.

### Settings

`Settings.json` → `NinthCircle`:

| Setting | Default | Notes |
|---|---|---|
| `Enabled` | `true` | |
| `MinPower` | `440` | Power (casting difficulty) of every IX spell, and the level 9 threshold. Must be above 400 |
| `MinDuration` | `10800` | Shortest duration in seconds for IX spells that have one (3 hours) |
| `EffectScale` | `1.75` | VIII effect × this for spells without a fixed value. `null` uses the VII → VIII step |
| `NameSuffix` | `" IX"` | "Incantation of Strength Self" becomes "Strength Self IX" |
| `Spells` | 161 entries (spells added in a later version are appended to an older saved list automatically) | `Previous` (VII), `Template` (VIII), `Id` |

Any entry can override the extrapolation with `Name`, `StatModVal`, `BaseIntensity`, `Variance`, `Boost`, `BoostVariance`, `Power`, `BaseMana` or `Duration`:

```json
{ "Previous": "StrengthSelf7", "Template": "StrengthSelf8", "Id": 9001, "Name": "Might of the Ninth Circle", "StatModVal": 55 }
```

Spell ids must stay below 65536. If you change them, regenerate or edit the trainer SQL so its `TeachSpell` ids match.

### Trainer NPC

The mod builds the trainer, weenie **900900** "Archmage of the Ninth Circle", in memory at startup, along with her `NinthCircleTrained` quest (one solve per character). **No world database access is needed.**

She stands in Adventurer's Haven (dungeon 01AC), in the hall behind the first door, beside the Fellowship trainer and the class trainer of the [Classes mod](https://github.com/nestea2004/ACE/tree/master/Source/Mods/Classes), whose portals in the starter towns lead there. A `Settings.json` from before she moved, one without `"InHaven": true` under `Trainer`, has its spot replaced by this one each time the mod starts, until a command saves the file. The server's log tells the spot she left.

To place her somewhere else, stand where she should be and run:

```
/ninthtrainer here
```

That saves the spot to `Settings.json` under `NinthCircle.Trainer.Location`, and the mod reloads and spawns her there. From then on the mod spawns her at every server start. `/ninthtrainer remove` takes her away, and `/ninthtrainer` on its own shows the current spot.

How it avoids the database:

* **Weenie and quest** go straight into ACE's world cache instead of `ace_world`. They're put back if someone runs `/clearcache`.
* **The spawn** comes from `Settings.json` instead of a `landblock_instance` row. Her landblock is kept loaded so she isn't removed when no one is around, and that setting is restored when the mod stops.
* **She's never saved** to the character database, so restarts don't create duplicates.

Using her:

1. **Already trained:** she says there's nothing left to teach.
2. **Fewer than 2 Trade Notes (250,000) (wcid 20630):** she tells you to come back with them.
3. **Otherwise:** a Yes/No dialog asks whether to pay.
4. **On Yes:** she checks the notes again (in case they were dropped while the dialog was open), takes 2, teaches every spell in `NinthCircle.Spells` that isn't a Fellowship spell and stamps the quest.

`NinthCircle.Trainer` settings: `Enabled`, `WeenieClassId`, `Name`, `Cost`, `CurrencyWcid`, `CurrencyName`, `Quest`, `Location`, `InHaven`. Because the in-memory trainer reads the spell list from settings, she always teaches whatever spells are configured.

**If you do have database access**, `SQL/900900 Archmage of the Ninth Circle.sql` is still included. When a weenie or quest with the same id or name already exists in the database, the mod uses that one and doesn't build its own. You can then spawn her with `/createinst 900900` as usual. Without the SQL import, `/createinst` can't find 900900 because it reads the database directly; use `/ninthtrainer here` instead. Note that the SQL version's spell list is fixed at the first 71 ids, so it doesn't teach the vital transfers or the Other spells (9072–9125). Use `/learnninth` for those.

### Commands

* `/ninthspells` (Developer) lists every generated spell with its level, power, mana, duration and effect values
* `/learnninth [id | all]` (Developer) adds level 9 spells to your spellbook. ACE's `/addspell` ignores ids that aren't in its `SpellId` list, so it does nothing for 9001+
* `/ninthtrainer here | remove` (Developer) places or removes the trainer spawn, saved to `Settings.json`
* `/castspell 9001` (ACE built-in) tests a spell without learning it

### Client caveat

The retail client draws the spellbook from its own `client_portal.dat`, which has no spell ids 9001–9161. The server side works fully: learning, casting with `/castspell`, stacking and damage. But a stock client may show these spells as blank or unknown, or not list them at all, until its spell table has matching entries. They appear, and can be cast from the spellbar, with the [client patch](#client-patch-retail-client) below, or in [Virindi](https://github.com/nestea2004/Virindi) on the Tethana server, which adds them without a patch.

### Spell list

| Id | Name | VII | VIII | IX |
|---|---|---|---|---|
| 9001 | Strength Self IX | ? | 45 | +80 |
| 9002 | Endurance Self IX | ? | 45 | +80 |
| 9003 | Coordination Self IX | ? | 45 | +80 |
| 9004 | Quickness Self IX | ? | 45 | +80 |
| 9005 | Focus Self IX | ? | 45 | +80 |
| 9006 | Willpower Self IX | ? | 45 | +80 |
| 9007 | War Magic Mastery Self IX | ? | 45 | +80 |
| 9008 | Life Magic Mastery Self IX | ? | 45 | +80 |
| 9009 | Creature Enchantment Mastery Self IX | ? | 45 | +80 |
| 9010 | Item Enchantment Mastery Self IX | ? | 45 | +80 |
| 9011 | Void Magic Mastery Self IX | 40 | 45 | +80 |
| 9012 | Invulnerability Self IX | ? | 45 | +80 |
| 9013 | Impregnability Self IX | ? | 45 | +80 |
| 9014 | Magic Resistance Self IX | ? | 45 | +80 |
| 9015 | Heavy Weapon Mastery Self IX | 40 | 45 | +80 |
| 9016 | Light Weapon Mastery Self IX | 40 | 45 | +80 |
| 9017 | Finesse Weapon Mastery Self IX | 40 | 45 | +80 |
| 9018 | Missile Weapon Mastery Self IX | 40 | 45 | +80 |
| 9019 | Two Handed Combat Mastery Self IX | 40 | 45 | +80 |
| 9020 | Healing Mastery Self IX | ? | 45 | +80 |
| 9021 | Mana Conversion Mastery Self IX | ? | 45 | +80 |
| 9022 | Arcane Enlightenment Self IX | ? | 45 | +80 |
| 9023 | Armor Self IX | ? | 250 | +500 |
| 9024 | Fire Protection Self IX | ? | 0.32 | 0.15 |
| 9025 | Cold Protection Self IX | ? | 0.32 | 0.15 |
| 9026 | Acid Protection Self IX | ? | 0.32 | 0.15 |
| 9027 | Lightning Protection Self IX | ? | 0.32 | 0.15 |
| 9028 | Blade Protection Self IX | ? | 0.32 | 0.15 |
| 9029 | Piercing Protection Self IX | ? | 0.32 | 0.15 |
| 9030 | Bludgeoning Protection Self IX | ? | 0.32 | 0.15 |
| 9031 | Heal Self IX | ? | 90–180 | 158–316 |
| 9032 | Revitalize Self IX | ? | 125–250 | 219–438 |
| 9033 | Mana Boost Self IX | ? | 51–100 | 89–175 |
| 9034 | Regeneration Self IX | ? | 2.45 | see `/ninthspells` |
| 9035 | Rejuvenation Self IX | ? | 2.45 | see `/ninthspells` |
| 9036 | Mana Renewal Self IX | ? | 2.45 | see `/ninthspells` |
| 9037 | Aura of Blood Drinker Self IX | 22 | 24 | 42 |
| 9038 | Aura of Defender Self IX | 0.17 | 0.2 | 0.35 |
| 9039 | Aura of Heart Seeker Self IX | 0.17 | 0.2 | 0.35 |
| 9040 | Aura of Swift Killer Self IX | -70 | -80 | -140 |
| 9041 | Aura of Spirit Drinker Self IX | 0.07 | 0.08 | 0.14 |
| 9042 | Aura of Hermetic Link Self IX | 1.7 | 1.8 | see `/ninthspells` |
| 9043 | Impenetrability IX | ? | 240 | +500 |
| 9044 | Blade Bane IX | ? | 2 | see `/ninthspells` |
| 9045 | Piercing Bane IX | ? | 2 | see `/ninthspells` |
| 9046 | Bludgeon Bane IX | ? | 2 | see `/ninthspells` |
| 9047 | Flame Bane IX | ? | 2 | see `/ninthspells` |
| 9048 | Frost Bane IX | ? | 2 | see `/ninthspells` |
| 9049 | Acid Bane IX | ? | 2 | see `/ninthspells` |
| 9050 | Lightning Bane IX | ? | 2 | see `/ninthspells` |
| 9051 | Flame Bolt IX | 115–189 | 142–204 | 248–356 |
| 9052 | Frost Bolt IX | 115–189 | 142–204 | 248–356 |
| 9053 | Acid Stream IX | 115–189 | 142–204 | 248–356 |
| 9054 | Lightning Bolt IX | 115–189 | 142–204 | 248–356 |
| 9055 | Force Bolt IX | 115–189 | 142–204 | 248–356 |
| 9056 | Whirling Blade IX | 115–189 | 142–204 | 248–356 |
| 9057 | Shock Wave IX | 115–189 | 142–204 | 248–356 |
| 9058 | Flame Streak IX | 42–84 | 47–94 | 82–164 |
| 9059 | Frost Streak IX | 42–84 | 47–94 | 82–164 |
| 9060 | Acid Streak IX | 42–84 | 47–94 | 82–164 |
| 9061 | Lightning Streak IX | 42–84 | 47–94 | 82–164 |
| 9062 | Force Streak IX | 42–84 | 47–94 | 82–164 |
| 9063 | Whirling Blade Streak IX | 42–84 | 47–94 | 82–164 |
| 9064 | Shock Wave Streak IX | 42–84 | 47–94 | 82–164 |
| 9065 | Flame Arc IX | 115–189 | 142–204 | 248–356 |
| 9066 | Frost Arc IX | 115–189 | 142–204 | 248–356 |
| 9067 | Acid Arc IX | 115–189 | 142–204 | 248–356 |
| 9068 | Lightning Arc IX | 115–189 | 142–204 | 248–356 |
| 9069 | Force Arc IX | 115–189 | 142–204 | 248–356 |
| 9070 | Blade Arc IX | 115–189 | 142–204 | 248–356 |
| 9071 | Shock Arc IX | 115–189 | 142–204 | 248–356 |

IX values are with the default settings. 9072–9077 are the vital transfers and 9078–9125 the Other versions, both described above.

VII/VIII values shown are from ACE-World-16PY-Patches. "?" means the value lives in the base world database release rather than the patch set; the mod reads it from your database at startup.

## Fellowship spells

These reach every member of the caster's fellowship (or only the caster, outside one), at any distance. Each member adds 10 to the mana cost.

* **Levels 4 to 8** are the game's own 24 families: 6 attributes, 7 protections, 3 regenerations and 8 magic and defense skills. Every client has them, so they work without the client patch.
* **9126–9149** are level 9 versions of those 24.
* **9150–9161** are new, made from self spells: Heal, Revitalize, Mana Boost, Armor, the five weapon masteries, Void Magic Mastery, Summoning Mastery, and Cleansing, which removes every negative enchantment up to power 450.

**Their buffs add to normal buffs** instead of replacing them. Of the buffs that share a category only the strongest counts, so `FellowshipBonus.cs` gives Fellowship buffs categories of their own (1000 + the normal one). Two casters or two levels don't add to each other: the highest level counts. The client takes the category from the server's message, so this works on every client.

| Level | Attributes and skills | Less damage taken | Armor | Faster recovery |
|---|---|---|---|---|
| 4 | +10 | 5% | | 10% |
| 5 | +15 | 7% | | 15% |
| 6 | +20 | 10% | | 20% |
| 7 | +25 | 12% | | 25% |
| 8 | +30 | 15% | | 30% |
| 9 | +40 | 20% | +200 | 40% |

Protection works on what gets past the normal protection: 85% and 20% make 88%. The numbers are in `FellowshipBonus` in `Settings.json`, where `"Enabled": false` makes Fellowship buffs replace normal ones again. They win over the `StatModVal` of the Fellowship entries in `NinthCircle.Spells`. Heals and the cleanse aren't affected. Buffs cast before a change are brought up to date at the next login or cast.

The game's own texts for levels 4 to 8 still show the old numbers; the trainer tells the right ones. The level 9 texts are in `ClientPatcher/Program.cs`.

ACE's world database marks the level 8 Fellowship spells for skills as attribute spells, so they don't raise the skill. The mod corrects that in memory.

Casting a level 9 one needs the patched client. In a `Spells` entry, `"Fellowship": true` makes a Fellowship spell of any self spell; add it to `ClientPatcher/Program.cs` as well.

### Fellowship trainer

The Professor of Fellowship Magic (weenie **900901**, in memory only) stands in Adventurer's Haven, in the hall behind the first door. Using her lists the levels and asks about them one at a time, from the lowest one the character still needs and can pay for, going up. **No** moves on to the next level.

| Level | Spells | Price in pyreals |
|---|---|---|
| 4 | 24 | 10,000 |
| 5 | 24 | 25,000 |
| 6 | 24 | 50,000 |
| 7 | 24 | 100,000 |
| 8 | 24 | 250,000 |
| 9 | 36 | 500,000 |

Someone who already knows part of a level pays only for the part that is missing. With the Bank mod, banked pyreals count.

`FellowshipTrainer` in `Settings.json` holds `Enabled`, `WeenieClassId`, `Name`, `Levels` (prices), `Places` and `InHaven`. Without `"InHaven": true`, `Places` is replaced by the Haven, as for the Archmage. `/fellowtrainer here <name>` puts one where you stand, or moves the one of that name, and `/fellowtrainer remove <name>` takes one away (Developer).

## Client patch (retail client)

The retail client only shows spells that are in its own `client_portal.dat`. Spells 9001-9161 aren't there, so without this patch they don't appear in the spellbook, on favorites bars or in the buff list, even though the server applies them.

`ClientPatcher` adds them. Each IX spell copies its VIII spell (icon, school, category, components, effects) and gets the same name, mana and duration the server mod calculates. Its Power stays at the VIII value on the client, because the client works out the spellbook level from Power and has no IX filter. The server still uses the real IX Power. Numbers in the description are moved forward the same way.

Close the client first, then:

```
cd ClientPatcher
dotnet run -p:ACEPath=/path/to/ACE/Server -- "/path/to/Asheron's Call" --dry-run
dotnet run -p:ACEPath=/path/to/ACE/Server -- "/path/to/Asheron's Call"
```

The first run saves the original as `client_portal.dat.before-ninthcircle`. Running it again updates the existing entries. Every player needs the patched dat. If you change the spell list or `NameSuffix` in the mod's settings, change them in `ClientPatcher/Program.cs` too.
