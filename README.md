# 泰南不修我来修 / If Tynan Won't Fix It, I Will

RimWorld 1.7 原版及官方 DLC 修复合集。以下说明对应[创意工坊 1.0.8](https://steamcommunity.com/sharedfiles/filedetails/?id=3854261985)。GitHub 仓库随附的可玩文件目前为 1.0.1，仅含非自然黑暗和商队血清修复，依赖 Harmony 和《异象》。

启用《异象》时，新生成的非自然黑暗任务会让夜魔优先从黑暗处进场，已生成的任务沿用原先保存的进场方式。世界地图上的商队成员也可以按用药政策使用血清。血清修复来自 [Caravan Serum Fix](https://github.com/fuzser/Caravan-Serum-Fix)。

同时启用《异象》和《奥德赛》时，勾选逆重飞船起飞界面的殖民地动物登船选项，也会召集殖民地食尸鬼登船。开始准备起飞时，倒地、已征召或处于精神崩溃状态的食尸鬼会被跳过。

启用《文化》时，文化改革会立即刷新风格专属建筑的施工权限。加入图腾风格后，信徒可以直接建造相应蓝图，无需重新读档。

与动物有羁绊的殖民者在睡眠者身边走动时，仍会正常触发睡眠打扰判定。伴侣和动物原有的豁免仍然适用。

新生成的矿点和任务地点可以从所有符合条件的地块中抽取，修复结果容易集中在殖民地某一侧的问题。远程矿物扫描仪仍优先搜寻附近的地块。

## 1.0.8 新增修复

成年（原版）：即使提前发育完成，殖民者满 18 岁时也会获得成年体型、生命值和近战伤害。

培养舱（《生物科技》）：生母在分娩前被卖掉时，玩家培养舱里的孩子出生后不再继承奴隶身份标记。旧存档中的自由殖民者也不再误显奴隶标签。

剧本特性（《生物科技》）：生成新角色时，剧本不会随机移除基因赋予的特性，也会保留天生符合剧本要求的特性。两者冲突时保留生效的基因特性。已有角色不会重新生成特性。

## 1.0.7 新增修复

飞行动物（原版）：鸡等会飞的动物随商队抵达目的地时，如果刚开始移动就已经到达，切换任务不再报错。

游玩时间（原版）：长时间游玩的存档在高帧率下仍能正常累计游玩时间。此前多算或漏算的时间不会追溯调整。

灵能专注度（《皇权》）：拖动目标滑块后，在左下角角色信息面板上松开鼠标也能结束拖动，接下来点击地图不会卡在框选状态。

## 1.0.6 新增修复

多据点事件（《异象》）：非自然黑暗和隐形怪来袭会发生在事件原本选中的殖民地，避免小型分基地承受主基地强度的袭击。已生成的任务保留原目标。

虚空挑衅（《异象》）：地图上没有可供吞噬者登陆的河流或海岸时，仪式会排除水袭，仍可抽取其他符合条件的事件。

神秘加入者（《异象》）：生成新加入者时会排除互斥的特征，也不会误删其他加入者的候选特征。

逆重飞船（《奥德赛》）：飞船地基上铺设的草垫能正常减少动物污物。降落后，尚未执行的电器开关指令会重新出现，等待殖民者操作。

泌乳（《异象》和《生物科技》）：拥有身体掌控特征且无需进食的角色会按正常饱食时的速度恢复母乳。

受精蛋（原版）：受精蛋因温度不适变成普通蛋时，会保留原来的禁用状态。

安装时保留 `About` 和 `1.7` 目录，将整个 Mod 文件夹放入 RimWorld 的 `Mods`。请在 Harmony 和已启用的相关 DLC 之后加载。DLC 均为可选，每项修复只在其所需的 DLC 全部启用时生效。请停用独立的 Caravan Serum Fix。

## English

A fix collection for RimWorld 1.7 and its official expansions. The sections below describe [Workshop version 1.0.8](https://steamcommunity.com/sharedfiles/filedetails/?id=3854261985). The playable files in this repository are currently version 1.0.1, which includes the Unnatural Darkness and caravan serum fixes and requires Harmony and Anomaly.

With Anomaly active, newly generated Unnatural Darkness quests have Noctols look for dark places to enter. Existing quests keep their saved arrival mode. Caravan members on the world map can use serums under their drug policy. The serum patch comes from [Caravan Serum Fix](https://github.com/fuzser/Caravan-Serum-Fix).

With Anomaly and Odyssey both active, selecting “Board colony animals” during gravship launch setup also orders colony ghouls to board. Ghouls that are downed, drafted, or in a mental break when launch preparation begins are skipped.

With Ideology active, reforms immediately refresh construction permissions for style-specific buildings. After adding the Totemic style, believers can build the corresponding blueprints without reloading the save.

Colonists with an animal bond can disturb sleeping pawns by walking nearby. The existing exemptions for partners and animals still apply.

New mineral deposits and quest sites can be selected from all eligible tiles, fixing a bias that could cluster them on one side of the colony. The long-range mineral scanner still favors nearby tiles.

### New in 1.0.8

Adulthood (base game). Colonists gain adult body size, health and melee damage at 18 even if they finished growing early.

Growth vats (Biotech). Babies born in player-owned vats no longer inherit a slave designation if their genetic mother was sold before birth. Free colonists in older saves also lose the incorrect slave label on the Social tab.

Scenario traits (Biotech). When generating new pawns, scenarios no longer randomly remove traits granted by genes. Natural traits that already match a scenario rule are also protected. Active gene traits take priority in a conflict. Existing pawns keep their current traits.

### New in 1.0.7

Flying animals (base game). Chickens and other flying animals no longer cause an error when they reach a caravan destination and immediately finish a movement job at their current position.

Play time (base game). Long-running saves keep counting play time correctly at high frame rates. This does not retroactively correct earlier overcounts or missed time.

Psyfocus (Royalty). Releasing the target slider over the lower-left inspect panel ends the drag. The next click on the map no longer leaves the selection box stuck.

### New in 1.0.6

Multiple colonies (Anomaly). Unnatural Darkness and Sightstealer arrivals now affect the settlement originally targeted by the incident. A small outpost no longer receives an attack meant for a larger colony. Existing quests keep their targets.

Void provocation (Anomaly). When a map has no suitable river or coast for devourers to emerge from, the ritual excludes water assaults and can still select other eligible incidents.

Creepjoiners (Anomaly). New arrivals respect mutually exclusive traits. Generating one creepjoiner no longer removes options for later arrivals.

Gravships (Odyssey). Straw matting on gravship substructure reduces animal filth as expected. Pending switch orders reappear after landing so colonists can carry them out.

Lactation (Anomaly and Biotech). Pawns with Body Mastery who have no need for food replenish milk at the normal well-fed rate.

Fertilized eggs (base game). Eggs keep their forbidden status when temperature damage turns them into unfertilized eggs.

Place the mod folder in RimWorld's `Mods` directory with its `About` and `1.7` folders intact. Load it after Harmony and any relevant active DLC. All DLC are optional, and each fix only runs when all its required expansions are active. Disable the standalone Caravan Serum Fix.
