# Steam microtransactions


## Unreleased

New transactions use `authorized`. Existing documents may contain
`auhorized`. The public `state` field keeps the original stored value.
Use `SteamTransactionEntity.IsAuthorizedState(order.state)` in memory.
For database filters, compare `state` with both `AuthorizedState` and
`LegacyAuthorizedState` using an OR. No data migration is required.

Projects that already generated this template can copy the updated constants
and helper into their existing entity without replacing custom product code.


## 0.9.2

Added ID of the authenticated player's entity.

What has changed:

- The `SteamTransactionEntity` now contains the field `public string
  authenticatedPlayerId;`
- The field is assigned in
  `SteamPurchasingServerFacet.InitiateTransaction` right after
  transaction validation and it is assigned to the current `Auth.Id()`
  value.


## 0.9.0

This is the first version of this template.


### Changes

- Everything


### Upgrade guide

- Just install the template
