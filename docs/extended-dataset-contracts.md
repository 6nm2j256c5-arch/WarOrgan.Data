# Extended dataset contracts

This branch adds optional, backward-compatible dataset contracts.

## Secondary Missions

`DataSetDefinition.SecondaryMissions` contains mission-card entries shared by the dataset rather than tied to one faction roster. Each entry has:

- `Name`: display title.
- `FixedEligible`: whether the card can be selected as a Fixed mission.
- `TacticalEligible`: whether the card can be drawn/used as a Tactical mission.
- `AttackerEligible` / `DefenderEligible`: whether the card belongs to each side's deck. Both default to true for a shared card set.
- `CardImageUrl`: optional verified HTTPS URL for card artwork. Null when no stable, verified asset is available.
- `Description`: complete card text and scoring instructions.
- `WhenDrawn`: optional separate instruction shown when the card is drawn.
- `ObjectiveActions`: zero or more action procedures defined by the card.
- `Scoring`: scoring timing, conditions, VP values and caps, kept as readable text.
- `SourceId`, `SourceUrl`, `SourceVersion`, `EffectiveDate`: source provenance.

Example (illustrative only; not a real Warhammer card):

```json
{
  "SecondaryMissions": [
    {
      "Name": "Example Mission",
      "FixedEligible": false,
      "TacticalEligible": true,
      "AttackerEligible": true,
      "DefenderEligible": true,
      "CardImageUrl": null,
      "Description": "Complete verified card text and scoring instructions.",
      "WhenDrawn": null,
      "ObjectiveActions": [],
      "Scoring": "At the end of the turn ...",
      "SourceId": "chapter-approved-2026-27",
      "SourceUrl": "https://example.com/",
      "SourceVersion": "2026-27",
      "EffectiveDate": "2026-12-12"
    }
  ]
}
```

The current 2026–27 deck inventory has 18 unique Secondary Mission cards shared across Attacker and Defender, rather than 36 duplicated definitions. Four are Fixed-eligible and all 18 are Tactical-eligible. This data contract does not itself implement the app UI. WarOrgan must render a separate **Secondary Missions** section in saved-roster view, with independent expand/collapse and scrolling suitable for iPhone/iPad.

The builder validates unique mission names, non-empty descriptions, at least one supported play mode, and required source provenance. Card image URLs are optional: do not fabricate image addresses or embed unverified external assets. Do not populate production records from summaries or older mission decks. Keep full rules text, When Drawn instructions, Objective Actions and scoring conditions intact.

Working current reference: https://wahapedia.ru/wh40k11ed/the-rules/mission-deck-2026-27/#Secondary-Mission-deck. Cross-check applicable official Games Workshop deck material and FAQs/errata where available. Do not silently replace the user-designated current 2026–27 source with a prior deck.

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

The builder validates that each limit references a unit in the roster, that the maximum is positive, and that there are no duplicate limits for a unit at the same scope. The app must enforce the effective limit when units are added or removed from an army list and revalidate an existing list when its selected detachment changes. A dataset note alone is not enforcement.


## Unit display category overrides

`Unit.CategoryOverride` is an optional **presentation-only** category key. It must match a `CategoryKeywords.Keyword` entry in `DataSetDefinition`. When set, a compatible app must place the unit exactly once in that category and must not also place it in a category inferred from the unit's ordinary keywords.

This property does not add, remove, or rewrite `Unit.Keywords` or `Unit.FactionKeywords`. Rules continue to use the original keywords. `CategoryKeywords` remains the ordered list of visible categories; `CategoryOverride` selects a unit's category independently of that display order.

The feature is signalled by `DataSetFeatures.UnitCategoryOverrides`. The builder rejects an override if the feature flag is absent, if the value is blank/untrimmed, or if it does not match a declared category key.

Death Guard routing example:

```json
{
  "CategoryKeywords": [
    {"Keyword": "Epic Hero"},
    {"Keyword": "Character"},
    {"Keyword": "Battleline"},
    {"Keyword": "Infantry"},
    {"Keyword": "Swarm"},
    {"Keyword": "Beast"},
    {"Keyword": "Vehicle"},
    {"Keyword": "Dedicated Transport"},
    {"Keyword": "Fortification"},
    {"Keyword": "Allied Chaos Knights"}
  ],
  "Units": [
    {"Id": "CHAOS RHINO", "CategoryOverride": "Dedicated Transport"},
    {"Id": "KNIGHT DESPOILER", "CategoryOverride": "Allied Chaos Knights"}
  ]
}
```

The app must apply the override before keyword-derived grouping and must still preserve the source `Vehicle`, `Dedicated Transport`, `Character` and `Chaos Knights` keywords as appropriate. This avoids duplicate category placement and avoids corrupting rules-critical keywords. The converter/shared model can serialize and validate this contract; the iOS client must implement and test the actual routing. The released WarOrgan 3.1 client schema does not yet support the new member/feature, so legacy packages must omit both.

## Compatibility and app work required

All added properties are optional and have safe defaults, so existing dataset JSON remains deserializable. The shared model and builder can carry and validate these fields, but the WarOrgan application must be updated to consume them before they have visible or enforcing behavior. The application source is not part of this repository; no app-side UI implementation is claimed by this PR.

## Detachment colour metadata

`Detachment.Color` is an optional `#RRGGBB` value. The app can use it for the detachment label and for the colour accent on that detachment's Stratagems. A missing value means the app should use its default faction/theme colour. The dataset builder validates the hex format.


## Independent wargear option slots and repeated selections

A `ModelWargear.Options` list contains independent option groups. Each `WargearOption` is a separate choice slot/group and must be evaluated independently; the same item ID may legitimately occur in more than one group. Do not flatten all groups into one global set of item IDs or deduplicate choices by display name, weapon profile, or item ID.

Within one `WargearOption`, each `WargearChoice` is one alternative, and its `Items` list contains all items granted by selecting that alternative. Repeated IDs inside `Items` represent multiple copies, as documented on `WargearChoice`. Preserve the distinction between (a) repeated item IDs across independent option groups and (b) multiple copies granted by one selected choice.

The Chaos Rhino is a concrete regression case: its first group offers Combi-bolter or Combi-weapon; its second group offers Combi-bolter only; its third group offers Havoc launcher only. Selecting Combi-bolter in both first and second groups is legal. The Combi-weapon is not an option in the second group. A saved roster must retain both selected slot instances.

Until the model adds explicit persistent slot IDs, a client selection reference must be scoped to its owning unit/model composition, model-wargear set, and option-group position (and to the chosen alternative within that group). It must not be keyed solely by item ID or display text. This is an app behavior requirement; the shared data model carries the independent groups but cannot enforce client selection behavior by itself.


## Persisting slot-aware wargear choices in saved rosters

The legacy `ModelWargearRef.Wargear` list remains available for backward compatibility and flattened display/export. New or updated clients should also persist the source choice identity:

- `ModelWargearRef.WargearSetIndex`: zero-based index of the selected `ModelComposition.Wargear` starting set. Nullable so older saved lists remain valid.
- `ModelWargearRef.OptionSelections`: one `ModelWargearOptionRef` per application of an option choice.
- `ModelWargearOptionRef.OptionIndex`: zero-based index in the selected starting set's `Options` list.
- `ModelWargearOptionRef.ChoiceIndex`: zero-based index of the chosen alternative in that option group's `Options` list.
- `ModelWargearOptionRef.Items`: granted item IDs, retaining duplicates.

Indices are scoped to the owning `UnitRef` and `ModelWargearRef`, not global IDs. If an option group has `Max > 1`, persist one selection record per application. The legacy `Wargear` list should continue to be populated so older readers and existing export paths remain usable. When reading older rosters with null `WargearSetIndex` or empty/missing `OptionSelections`, retain the existing legacy behavior; do not fabricate slot identities by globally deduplicating item names.

For Chaos Rhino, the two Combi-bolter selections must serialize as separate records with different `OptionIndex` values (the first and second option groups), while the selected items in each record remain `combi-bolter`. The first group's Combi-weapon alternative is identified by its `ChoiceIndex`; it is not valid for the second group.

This additive model change makes slot identity representable in saved-roster JSON. It does not claim the iOS app has been updated to populate or consume these properties; client integration and migration tests remain required.
