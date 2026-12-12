# Extended dataset contracts

This branch adds two optional, backward-compatible dataset contracts.

## Secondary Missions

`DataSetDefinition.SecondaryMissions` contains mission-card entries shared by the dataset rather than tied to one faction roster. Each entry has:

- `Name`: display title.
- `Type`: optional classification such as `Fixed` or `Tactical`.
- `Description`: complete card text and scoring instructions.
- `SourceId`, `SourceVersion`, `EffectiveDate`: optional provenance fields.

Example:

```json
{
  "SecondaryMissions": [
    {
      "Name": "Example Mission",
      "Type": "Tactical",
      "Description": "Full verified mission-card description and scoring instructions.",
      "SourceId": "chapter-approved-2026-27",
      "SourceVersion": "2026-27",
      "EffectiveDate": "2026-12-09"
    }
  ]
}
```

The dataset builder validates unique mission names and non-empty descriptions. This data contract does not itself implement the app UI. WarOrgan must render a separate **Secondary Missions** section in roster view and let each mission description expand/collapse. The app must also handle scrolling and saved-roster viewing.

Do not populate the production list from summaries or older mission decks. Add mission records only after the active official Chapter Approved deck and applicable errata are verified.

## Army list unit-count limits

`FactionRoster.ArmyListLimits` defines default maximum unit-selection counts. `Detachment.ArmyListLimits` overrides a matching `UnitId` while that detachment is selected. An omitted detachment override inherits the roster-level limit.

Example for Death Guard:

```json
{
  "ArmyListLimits": [
    {
      "UnitId": "POXWALKERS",
      "MaxUnits": 3,
      "Description": "Maximum of three Poxwalkers units in a Death Guard army."
    }
  ],
  "Detachments": [
    {
      "Name": "Shamblerot Vectorium",
      "ArmyListLimits": [
        {
          "UnitId": "POXWALKERS",
          "MaxUnits": 6,
          "Description": "Shamblerot Vectorium increases the Poxwalkers limit to six units."
        }
      ]
    }
  ]
}
```

The builder validates that each limit references a unit in the roster, that the maximum is positive, and that there are no duplicate limits for a unit at the same scope.

The app must enforce the effective limit when units are added or removed from an army list and revalidate an existing list when its selected detachment changes. A dataset note alone is not enforcement.

## Compatibility and app work required

Both properties are optional and default to empty lists, so existing dataset JSON remains deserializable. The shared model and builder can carry and validate the data, but the WarOrgan application must be updated to consume these new properties before they have visible or enforcing behavior. The application source is not part of this repository.
