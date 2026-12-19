# 熔炉产出 EmporiumTryAdd 守卫（废金属压块双击刷屏修复）

## 现象

双击 `compacted_scrap_metal`（废金属压块）时，柜台 / 仓库 / 展示区会被 `scrap_metal` 填满，压块上的 `COMPACTED_MATERIAL_COUNT_INT` 不减少。其它压块（废料压块、电子元件托盘、螺丝盒、线轴、耗材轴）正常。

## 原因（模组制造机）

`ModuleCrafterFurnaceOutputPatch` 对 `GraphUtils.EmporiumTryAdd(GraphNodeStorage, GameItem)` 做 Postfix。当放入的物品是 `scrap_metal` 或 `metal_ingot` 时，会对 `inventory.GetParentItem()` 调用 `MachineHelper.GetModules`。

`GetModules` 内部把 body storage[1] **硬转型**为 `GameGridInventory`。柜台 / 仓库等库存的父物体不是标准机器，转型抛出 `InvalidCastException`。

后果链：

1. 原版 `EmporiumTryAdd` 已成功放入 1 个废金属。
2. Postfix 抛异常，`TakeOneOut` 在 `RemoveUnit` 之前中断 → 压块数量不变。
3. 异常冒泡使 `ItemMouseDoubleClickHandler.OnEventUpdate` 来不及 `OnEventReset`，`isDoubleClick` 保持 true。
4. 之后每一帧都再次 `DoubleClickAction` → `TakeOneOut`，直到店内库存被填满。

只有废金属压块会拆出 `scrap_metal`，因此会走进该 Postfix 分支；其它压块拆出的材料 id 不会触发 `GetModules`。

## 修复

- 仅处理 `metal_ingot` / `scrap_metal`。
- 父物体必须带 `STANDARD_MACHINE_TAG`。
- 用 `GetBodyStorage(...) as GameGridInventory` 安全取模块格，不再调用会硬转型的 `GetModules`。
- 整个 Postfix 包在 try/catch 中，保证绝不把异常抛出 `EmporiumTryAdd`。

## 验证

- 源码守卫与 try/catch 已就位。
- 需完全退出游戏后重开，双击废金属压块：只应拆出 1 个废金属且压块计数 -1。
