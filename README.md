# Custom Storage Capacity（自定义存储容器容量）

![Cover](preview.png)

- **GitHub 源码仓库**：https://github.com/zheng-fc/ONI-CustomStorageCapacity

> **Powered by AI / AI 开发制作声明**：本 Mod 的代码实现、功能说明及封面图片均由 AI（人工智能）辅助设计并生成，经由人类作者审核、编译与游戏内验证。如遇任何问题或有改进建议，欢迎留言反馈。

《缺氧》（Oxygen Not Included）存储容器容量自定义模组：支持分别设置**固体**、**液体**、**气体**三类存储容器的容量倍率（**`1 ~ 20` 倍**，默认均为 **`5` 倍**），并为原本缺少容量控制的**储液库 / 储气库**提供游戏内单台最大容量限制滑块，支持与**小型储液库（`MiniLiquidReservoir`）**自动联动及官方标准中英文双语本地化。

## 核心功能

### 1. 固体 / 液体 / 气体三类倍率独立配置（1 ~ 20 倍，默认 5 倍）
进入游戏主界面 **「模组」→ 本 Mod 右侧「选项」**，可独立调整倍率并按子类精细勾选作用范围：
- **固体存储容量倍率**（`1 ~ 20` 倍，默认 `5` 倍）：涵盖存储箱、智能存储箱、存储砖、自动落物器、木材存储箱（DLC），并可自由开关**食物存储容器**（口粮箱、冰箱、壁挂/迷你冰箱）、**轨道运输容器**（运输装载器、运输存放器）及**火箭固体货舱**。
- **液体存储容量倍率**（`1 ~ 20` 倍，默认 `5` 倍）：涵盖储液库、联动**小型储液库（`MiniLiquidReservoir`）**，并可自由开关**液体装瓶器**及**火箭液缸货舱**。
- **气体存储容量倍率**（`1 ~ 20` 倍，默认 `5` 倍）：涵盖储气库，并可自由开关**气体装罐器**及**火箭气罐货舱**。
- **热更新与存档同步**：调整配置后实时作用于场上已有建筑与新建建筑，兼容旧存档。

### 2. 液体 / 气体储库游戏内最大容量限制滑块（`ReservoirCapacityControl`）
- 为原版**储液库**、联动**小型储液库（`MiniLiquidReservoir`）**、原版**储气库**新增原生 **「最大容量」滑块与数字输入框**（`IUserControlledCapacity`），支持**复制设置**。
- 调低单台容量上限后，管道输入在达到设定容量时自动停止进液/进气，且**液位/气压计动画**与**智能自动化百分比信号（0%~100%）**均按设定的单台容量上限动态计算。
- 滑块保持拉满时自动跟随模组选项中的倍率扩容，无需逐台重调。

### 3. 联动兼容 `MiniLiquidReservoir`（小型储液库 1×2）
- 自动识别并按液体倍率缩放 `MiniLiquidReservoir`（基础 `1,250 kg` → 默认 5 倍为 `6,250 kg`），不受模组加载先后顺序影响。

### 4. 官方标准中英文双语支持（EN / ZH）
- 内置完整英文默认文本与 `translations/zh.po` 简体中文翻译，自动跟随游戏语言切换。

## 兼容性说明
- 兼容《缺氧》本体及所有 DLC（`supportedContent: ALL`），含《眼冒金星》火箭货舱与 DLC 新增储物建筑。
- 已通过 `ILRepack` 静态打包 `PLib`，无需前置 Mod，可随时安全加入或移出存档。

## 安装与编译
- **玩家安装**：将发行包解压至 `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\local\CustomStorageCapacity\`，重启游戏并在模组列表中启用即可。
- **开发者编译**：
  ```powershell
  dotnet build CustomStorageCapacity.csproj -c Release
  ```
  编译产物会自动合并 `PLib` 为单文件 `CustomStorageCapacity.dll`，并连同 `mod.yaml`、`mod_info.yaml`、`translations\zh.po`（及 `preview.png`）部署至：
  `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\dev\CustomStorageCapacity\`

---

## English Summary

> **Powered by AI / Code by AI**: This mod's code, documentation, and cover artwork were developed and generated with AI assistance, and reviewed/verified by the author. Feedback and bug reports are always welcome.

**Custom Storage Capacity** lets you customize **Solid**, **Liquid**, and **Gas** storage container capacity multipliers independently (`1x–20x`, default `5x`), and adds a native in-game **Max Capacity** slider to Liquid and Gas Reservoirs.

- **Independent Multipliers (1x–20x, default 5x)**: Configure Solid, Liquid, and Gas multipliers separately in the Mod Options menu, with per-category toggles for **Food Storage** (Ration Box, Refrigerator, Mini Fridge), **Conveyor Storage** (Conveyor Loader & Receptacle), **Bottlers & Canister Fillers**, and **Rocket Cargo Bays** (base game & Spaced Out!).
- **In-Game Reservoir Capacity Slider**: Adds a native Max Capacity slider (`IUserControlledCapacity`) with Copy Settings to Liquid Reservoirs, Gas Reservoirs, and Mini Liquid Reservoirs. Pipe intake, fill-level meter animation, and Smart Reservoir automation percentages dynamically respect the configured per-building cap.
- **MiniLiquidReservoir Integration**: Automatically detects and scales `MiniLiquidReservoir` (1,250 kg base → 6,250 kg at default 5x) regardless of mod load order.
- **Bilingual Localization (EN / ZH)**: Official ONI `.po` localization support with English defaults and Simplified Chinese (`translations/zh.po`).
- **Standalone & Save-Safe**: `PLib` is merged via `ILRepack`; zero external dependencies and safe to add or remove anytime.
