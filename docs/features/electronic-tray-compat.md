# 模组制造机兼容电子元件托盘

- 当前状态：**已实现**（2026-12-15）。已随 3.0.3 正式包打包（2026-12-15），未上传 Workshop。
- 目标游戏：《Probably Stolen》
- **开关：无。** 用户要求本功能不加齿轮开关，直接默认生效。

## 动机

原版已支持把 `common_electronic_tray`（电子元件托盘（普通））整包放进 3D 打印机等机器，并按单位扣次。模组制造机的材料口原先只接受散件 `common_electronic`，托盘无法放入。玩家要求在模组制造机侧兼容托盘：可放入、制造时按所需数量从托盘扣次，不必先双击拆散件。

经营有方「机器直接使用废料物品包」功能已取消；本改动只动模组制造机（`module_crafter`），且**只**兼容 `common_electronic_tray`，不扩展另外五种打包材料。

## 行为

1. 材料格始终接受 `common_electronic_tray`（与原本接受 `common_electronic` 的位置相同）。无设置项可关闭。
2. 配方需要 N 个普通电子元件时：托盘内数量（`MaterialCompactorHelper.GetCount`，1–20）与散件合计凑数；够才可开造。
3. 开造时托盘留在材料格并锁定；不整盘移入 held、不整盘销毁。
4. 完工扣料：对托盘调用 `MaterialCompactorHelper.ConsumeUnit` 共 N 次；扣到 0 时按原版销毁空包。散件仍按原逻辑销毁。
5. 取消：解锁托盘，清除待扣次数标记，托盘数量不变。
6. 双击托盘拆 1 个散件的原版操作不改。

## 非目标

- 不升版本、不打包、不 commit、不 push、不上传 Workshop。
- 不改经营有方；不加另外五种打包材料。
- 不引入 `reflection-external` / Harmony Traverse / Unity.Localization。
- 不加 Modding 齿轮开关。
