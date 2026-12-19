# Technical: furnace EmporiumTryAdd postfix guard

## Files

- `src/ModuleCrafterSpecialEffectAdapters.cs` — `ModuleCrafterFurnaceOutputPatch`

## Evidence

Player.log stack (Questing Goose Studio/Probably Stolen):

```
InvalidCastException: Specified cast is not valid.
  at MachineHelper.GetModules_Patch4(GameItem)
  at ModuleCrafterFurnaceOutputPatch.Postfix(...)
  at GraphUtils.EmporiumTryAdd_Patch3(...)
  at MaterialCompactorHelper.TakeOneOut(...)
  at MaterialCompactorHelper+<>c.<CreateCompacted>b__88_3(...)
  at GameItem.ActivateSlotItem_Patch5(...)
  at ItemMouseDoubleClickHandler.ClickAction(...)
  at ItemMouseDoubleClickHandler.DoubleClickAction_Patch4(...)
  at ItemMouseDoubleClickHandler.OnEventUpdate()
```

Repeated thousands of times until `Destroyed unplaced items: 'scrap_metal' x1 (EmporiumTryAdd: every store inventory is full)`.

## Vanilla references

- `MaterialCompactorHelper.TakeOneOut` / `CreateCompacted` onActivate
- `MachineHelper.GetModules` hard cast
- `ItemMouseDoubleClickHandler.OnEventUpdate` resets only after `DoubleClickAction` returns

## Non-goals

- Does not change furnace bonus amounts.
- Does not patch vanilla TakeOneOut or double-click handler.
- No version bump / Workshop upload in this fix pass.
