# 电子元件托盘兼容 — 技术手册

## 根因

`ModuleCrafterMachine` 创建机器时材料口 `mayInventoryAddItemFunc` 只认 `ModuleCrafterRules.IsCraftMaterial(item.identifier)`，原先不含 `common_electronic_tray`。

规划侧 `PlanMaterials` 按精确 id 匹配 `common_electronic`；扣料侧对锁定物整件 Destroy，会吞整盘。

## 用户约束

- **不加齿轮开关，默认始终生效**（2026-12-15 用户明确要求）。
- 只兼容 `common_electronic_tray`。

## 原版托盘 API

- id：`common_electronic_tray`；`MaterialCompactorHelper.GetCount` / `ConsumeUnit`（count≤1 时 Destroy）

## 实现要点

1. `IsCraftMaterial` 始终包含 `common_electronic_tray`。
2. `ExpandedSlotItems` 对托盘按 `GetCount` 展开；`PlanFrom` 把托盘 id 映射为 `common_electronic`。
3. `StashPlannedMaterials` 托盘不入 held，用标签 `MODULE_CRAFTER_TRAY_CONSUME_INT` 记待扣次数。
4. `ConsumeLockedMaterials` 对托盘循环 `ConsumeUnit`；取消时清标签并解锁。
5. 创建与 `OnGameLoaded` 调用 `BindMaterialsFilter`。
6. 无 `ModHelper.GetConfig` / FeatureSettings。

## 测试

- 纯规则：托盘始终是 craft material；`EffectiveElectronicMaterialId` 映射。
- `python run_tests.py` / `python run_scan.py` / `python build.py`。
- 游戏内放入与扣次：**未由代理实机验证**，需完全退出后重启游戏自测。
