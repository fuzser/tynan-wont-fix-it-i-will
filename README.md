# 泰南不修我来修 / If Tynan Won't Fix It, I Will

RimWorld 1.7 原版及官方 DLC 修复合集。以下说明对应[创意工坊 1.2.1](https://steamcommunity.com/sharedfiles/filedetails/?id=3854261985)。GitHub 仓库随附的可玩文件目前为 1.0.1，仅含非自然黑暗和商队血清修复，依赖 Harmony 和《异象》。

### 1.2.1

**开启神经过热限制后，跳跃等灵能读条结束却无效（皇权）。**<br>
修复后，过热倍率只计算一次，未超过上限即可施放。

### 1.2.0

Mod 设置可逐项开关。新游戏版本沿用上次核查结果。修改后重启游戏。Mod 更新后全部恢复自动。

### 1.0.8

**满 18 岁体型仍是 0.8（原版）。提前发育完成的角色出培养舱后，躯干生命值可能一直是 36，近战伤害只有 75%。**<br>
修复后，满 18 岁时体型升至 1，躯干生命值升至 40，近战伤害恢复到 100%。

**培养舱婴儿被标成奴隶（生物科技）。生母被卖后，孩子明明是自由殖民者，社交面板却显示“奴隶”。**<br>
修复后，玩家培养舱里的新生儿不再继承该标记，旧存档也会隐藏错误标签。

**开局时基因特性消失（生物科技）。剧本强制特性可能挤掉心灵失聪等特性，基因却仍然生效。**<br>
修复后，新角色保留基因特性和天生符合剧本要求的特性。冲突时生效的基因优先，已有角色不变。

### 1.0.7

**商队抵达时飞行动物报错（原版）。鸡等动物刚开始移动就已到达目标，切换任务时可能报错。**<br>
修复后，动物能直接开始下一项任务。

**游玩时间停止增长（原版）。高帧率下，长期存档的计时可能停住或失准。**<br>
修复后，继续正常累计，过去的误差不追溯调整。

**灵能专注度滑块松不开（皇权）。在左下角角色面板上松开鼠标后，点击地图可能卡在框选状态。**<br>
修复后，松开即结束拖动，地图可正常点选。

### 1.0.6

**非自然黑暗或隐形怪来袭选错殖民地（异象）。小分基地可能承受主基地规模的袭击。**<br>
修复后，新事件发生在计算威胁时选定的据点，已有任务不变。

**虚空挑衅成功却没有事件（异象）。没有合适河流或海岸的地图也可能抽到吞噬者水袭。**<br>
修复后，排除无法发生的水袭，其他符合条件的事件仍可触发。

**神秘加入者出现互斥特征（异象）。生成一名加入者还可能删掉后续人选的可选特征。**<br>
修复后，新人不会同时获得互斥特征，也不会影响下一人的选项。

**逆重飞船草垫不减动物污物（奥德赛）。**<br>
修复后，铺在飞船地基上的草垫也能减少动物污物。

**逆重飞船降落后开关指令消失（奥德赛）。**<br>
修复后，未执行的电器开关指令会重新出现，殖民者可继续操作。

**身体掌控导致泌乳停止（异象与生物科技）。无需进食的角色可能无法恢复母乳。**<br>
修复后，母乳按正常饱食速度恢复。

**受精蛋变成普通蛋后自动解除禁用（原版）。**<br>
修复后，温度损伤导致的转变会保留原来的禁用状态。

### 1.0.5

**有动物羁绊的殖民者走过床边不会打扰睡眠（原版）。**<br>
修复后，恢复正常睡眠打扰判定，伴侣和动物仍享有原有豁免。

**远程矿物扫描仪发现的矿点和新任务地点容易集中在殖民地一侧（原版）。**<br>
修复后，所有合格地块都有机会入选，扫描仪仍优先附近地块。

### 早期修复

**非自然黑暗中夜魔从亮处进场（异象）。**<br>
修复后，新任务优先从黑暗处进场，已有任务沿用原进场方式。

**商队在世界地图按用药政策使用血清时报错（异象）。**<br>
修复后，可正常使用血清，时机、剂量和效果不变。

**勾选“殖民地动物登船”后食尸鬼仍不上逆重飞船（异象与奥德赛）。**<br>
修复后，该选项也会召集殖民地食尸鬼，准备起飞时倒地、已征召或精神崩溃者除外。

**文化改革后无法建造新风格建筑（文化）。**<br>
修复后，信徒可立即建造对应蓝图，无需重新读档。

只需 Harmony。在 Harmony 和已启用的 DLC 之后加载。DLC 可选，每项修复仅在所需 DLC 全部启用时生效。已包含 WorldLeader 的商队血清修复，请停用独立版。异象由 Ludeon Studios 开发。 https://github.com/fuzser/Caravan-Serum-Fix

## English

A fix collection for RimWorld 1.7 and its official expansions. The sections below describe [Workshop version 1.2.1](https://steamcommunity.com/sharedfiles/filedetails/?id=3854261985). The playable files in this repository are currently version 1.0.1, which includes the Unnatural Darkness and caravan serum fixes and requires Harmony and Anomaly.

### 1.2.1

**Skip and other psycasts can fizzle after warmup with the neural heat limit on (Royalty).**<br>
Fixed — Heat gain scales once. Casts within the limit work.

### 1.2.0

Toggle fixes in Mod Settings and restart the game. New builds inherit the last reviewed state. Mod updates reset all choices to Auto.

### 1.0.8

**Body size stays at 0.8 after age 18 (base game). Early growth in a vat can leave adults with 36 torso HP and 75% melee damage.**<br>
Fixed — At 18, body size reaches 1, torso HP reaches 40 and melee damage reaches 100%.

**Growth vat babies labeled as slaves (Biotech). After their genetic mother is sold, free colonists can show “Slave” on the Social tab.**<br>
Fixed — Player-owned vats no longer pass on that designation. Old saves also hide the incorrect label.

**Gene-forced traits disappear at game start (Biotech). Scenario traits can remove Psychically deaf while the gene stays active.**<br>
Fixed — New pawns keep gene traits and natural matches for scenario traits. Active genes win conflicts. Existing pawns are unchanged.

### 1.0.7

**Flying animal errors on caravan arrival (base game). Chickens and other flyers can throw an error when a move job ends immediately at its destination.**<br>
Fixed — They can start their next job normally.

**Play time counter freezes (base game). Long saves can stop counting time or lose accuracy at high FPS.**<br>
Fixed — Counting resumes normally. Earlier errors are unchanged.

**Psyfocus slider stuck dragging (Royalty). Releasing over the lower-left inspect panel can leave map clicks stuck in box selection.**<br>
Fixed — Releasing ends the drag and map clicks work normally.

### 1.0.6

**Unnatural Darkness or Sightstealers target the wrong colony (Anomaly). A small outpost can face a main-base attack.**<br>
Fixed — New incidents hit the colony used to calculate threat. Existing quests keep their targets.

**Void provocation succeeds but nothing happens (Anomaly). Devourer water assaults can roll without a suitable river or coast.**<br>
Fixed — Impossible assaults are excluded. Other eligible events can still occur.

**Creepjoiners get mutually exclusive traits (Anomaly). Generating one can also remove options for later arrivals.**<br>
Fixed — New arrivals respect exclusions and leave later options intact.

**Straw matting fails to reduce animal filth on gravships (Odyssey).**<br>
Fixed — It also reduces filth on gravship substructure.

**Pending switch orders vanish after gravship landing (Odyssey).**<br>
Fixed — Unfinished flick orders reappear for colonists to carry out.

**Lactation stalls with Body Mastery (Anomaly and Biotech). Pawns without a food need may stop producing milk.**<br>
Fixed — Milk replenishes at the normal well-fed rate.

**Fertilized eggs become unforbidden after temperature damage (base game).**<br>
Fixed — Eggs keep their forbidden status when they become unfertilized.

### 1.0.5

**Colonists bonded to animals never disturb sleep when walking past beds (base game).**<br>
Fixed — Normal disturbed sleep checks apply. Partners and animals keep their exemptions.

**Long-range mineral scanner deposits and quest sites cluster on one side of the colony (base game).**<br>
Fixed — All eligible tiles can be picked. The scanner still favors nearby tiles.

### Earlier fixes

**Noctols enter through lit areas during Unnatural Darkness (Anomaly).**<br>
Fixed — New quests favor dark entry points. Existing quests keep their arrival mode.

**Caravan serum errors on the world map under a drug policy (Anomaly).**<br>
Fixed — Serums work with normal timing, doses and effects.

**Ghouls left behind despite “Board colony animals” on gravships (Anomaly and Odyssey).**<br>
Fixed — Colony ghouls are called too, unless downed, drafted or in a mental break when launch prep starts.

**Cannot build new style-specific buildings after ideoligion reform (Ideology).**<br>
Fixed — Believers can build the blueprints immediately without reloading.

Only Harmony is required. Load after Harmony and active DLC. DLC are optional. Each fix runs only with its required DLC. Disable WorldLeader's standalone Caravan Serum Fix, included here. Anomaly was developed by Ludeon Studios. https://github.com/fuzser/Caravan-Serum-Fix
