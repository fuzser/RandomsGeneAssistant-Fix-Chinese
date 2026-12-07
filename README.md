# Random's Gene Assistant - 1.7 修复与汉化

- 原作者：**RandomCoughdrop**
- RimWorld 1.7 修复与简体中文汉化：**WorldLeader**
- 基于原作项目：[RandomsGeneAssistant](https://github.com/TedStumpf/RandomsGeneAssistant)
- Package ID：`worldleader.randomsgeneassistant.fixchinese`

## 本次更新

- 兼容当前版 Gene Ripper（`Defi.GeneRipper`），在其基因选择界面显示红/黄/绿/灰获取状态，同时保留对旧版 Gene Ripper 的兼容。
- 在任务、遭遇和其他非家园地图查看人物基因时，改为汇总所有已加载玩家家园中的基因库；多殖民地也会统一计算。
- 修复基因组装器检查文本可能产生空行、进而被 RimWorld 1.7 拒绝的问题。
- 修复交易页面中复合基因包只拥有部分目标基因时仍显示红色的问题；评估己方物品时会排除正在出售的基因包本身。

## 功能

Mod 会根据殖民地基因库中的获取情况，在人物基因列表、基因选择面板和交易界面中显示颜色背景：

- 红色：尚未获取该基因。
- 黄色：已获取，但与其他基因共用一个基因包。
- 绿色：已拥有只包含该基因的独立基因包。
- 灰色：该基因已被忽略。

其他功能：

- 在基因组装器上打开基因库总览，批量忽略或恢复基因。
- 批量弹出重复、外观或多基因包。
- 优化异种胚芽菜单中的基因包排序。
- 显示基因库槽位的占用情况。
- 可选允许直接出售基因库中的基因包。

## RimWorld 1.7 修复

- 适配 `GeneUIUtility.DrawGeneBasics` 首个参数从 `Gene` 变为 `GeneDef` 的接口变更，修复 Harmony 静态构造器报错。
- 适配基因组装面板传入 `doBackground: false` 的新逻辑，恢复已获取/未获取基因的颜色标记。
- 适配当前版 Gene Ripper 的包 ID、命名空间和基因绘制接口。
- 移除只能在当前玩家家园地图读取基因库的限制。
- 避免基因组装器检查文本在原内容为空时插入多余换行。
- 修正交易页面复合基因包的颜色聚合，并避免己方待售基因包给自身提供拥有状态。
- 新增面向 RimWorld 1.7 Waylith 的 `.NET 10` 独立构建。
- 处理 .NET 10 下 `MethodInvoker` 名称冲突及 LINQ 扩展方法引用问题。

## 汉化范围

已汉化 Mod 设置、基因库界面、类别菜单、显示筛选、基因包弹出操作、结果提示以及基因库槽位信息。英文文本作为其他语言的回退内容保留。

Mod 可安全加入或移除存档。
