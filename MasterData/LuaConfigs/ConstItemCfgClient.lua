local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 13,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_Name = FLocText("ConstItemCfgClient", "1_LOC_Name", "详情"),
      LOC_Desc = FLocText("ConstItemCfgClient", "1_LOC_Desc", "【活动说明】\n·巡游活动持续期间可以消耗活动货币兑换奖励。\n·具有大奖的轮次全部奖励抽取完后，会切换为无限奖励无大奖的轮次。\n·领航员可以通过游玩巡游活动获取活动货币。"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = ""
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_Name = FLocText("ConstItemCfgClient", "2_LOC_Name", "提示"),
      LOC_Desc = FLocText("ConstItemCfgClient", "2_LOC_Desc", "仍有珍贵道具奖励，是否仍要前往下一轮（不可返回）"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = ""
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_Name = FLocText("ConstItemCfgClient", "3_LOC_Name", "提示"),
      LOC_Desc = FLocText("ConstItemCfgClient", "3_LOC_Desc", "玩法尚未解锁"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = ""
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_Name = FLocText("ConstItemCfgClient", "4_LOC_Name", "提示"),
      LOC_Desc = FLocText("ConstItemCfgClient", "4_LOC_Desc", "里程券不足"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = ""
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      LOC_Name = FLocText("ConstItemCfgClient", "5_LOC_Name", "提示"),
      LOC_Desc = FLocText("ConstItemCfgClient", "5_LOC_Desc", "剧情关卡尚未解锁"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = ""
    },
    ["6"] = {
      Name = "6",
      ID = 6,
      LOC_Name = FLocText("ConstItemCfgClient", "6_LOC_Name", ""),
      LOC_Desc = FLocText("ConstItemCfgClient", "6_LOC_Desc", "本轮核心奖励"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = ""
    },
    ["7"] = {
      Name = "7",
      ID = 7,
      LOC_Name = FLocText("ConstItemCfgClient", "7_LOC_Name", ""),
      LOC_Desc = FLocText("ConstItemCfgClient", "7_LOC_Desc", "全部奖励"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = ""
    },
    ["8"] = {
      Name = "8",
      ID = 8,
      LOC_Name = FLocText("ConstItemCfgClient", "8_LOC_Name", ""),
      LOC_Desc = FLocText("ConstItemCfgClient", "8_LOC_Desc", "获得重置目标奖励后，可以重置奖励列表进入下一轮。固定轮次后，需要获取所有奖励才可重置。"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = ""
    },
    ["9"] = {
      Name = "9",
      ID = 9,
      LOC_Name = FLocText("ConstItemCfgClient", "9_LOC_Name", ""),
      LOC_Desc = FLocText("ConstItemCfgClient", "9_LOC_Desc", "本轮奖励已抽空"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = ""
    },
    ["10"] = {
      Name = "10",
      ID = 10,
      LOC_Name = FLocText("ConstItemCfgClient", "10_LOC_Name", ""),
      LOC_Desc = FLocText("ConstItemCfgClient", "10_LOC_Desc", "仍未获取核心大奖"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = ""
    },
    ["997"] = {
      Name = "997",
      ID = 997,
      LOC_Name = FLocText("ConstItemCfgClient", "997_LOC_Name", "详情"),
      LOC_Desc = FLocText("ConstItemCfgClient", "997_LOC_Desc", "·奖励\n首次通过癔兽连战关卡后，会获得每日的奖励产出，不同难度的奖励产出是累加的。每日奖励会不断积累，领航员可以随时领取已累计的奖励。\n\n·挑战\n首次通关后，领航员每日可以挑战每个关卡^C_3^次，来获得更高的得分。每组关卡会取领航员的历史最高分，计算入当期巡游排行榜。\n\n·关卡\n在癔兽连战关卡中，会生效领航员的思维，获得强大的助力。同时，首领癔兽也会获得对应的强化，领航员可以点击癔兽详情进行查看。"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = "ContinuousBoss"
    },
    ["998"] = {
      Name = "998",
      ID = 998,
      LOC_Name = FLocText("ConstItemCfgClient", "998_LOC_Name", "详情"),
      LOC_Desc = FLocText("ConstItemCfgClient", "998_LOC_Desc", "思维\n通过消耗获得的思维点可以为RIDER激活新的战斗能力，激活的战斗能力可以在巡游场域中生效（试用角色关卡除外）。思维具有多个保存方案，还可以随时重置，领航员可以多多尝试不同搭配！\n\n·普通节点\n普通节点可以进行激活和升级，激活后能力强化仅对队长生效，升级后则可以扩散到所有队友。\n\n·特殊节点\n特殊节点当领航员获取指定星级的活动RIDER或机车时，会自动进行解锁升级并获得相应的能力。"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = ""
    },
    ["999"] = {
      Name = "999",
      ID = 999,
      LOC_Name = FLocText("ConstItemCfgClient", "999_LOC_Name", "详情"),
      LOC_Desc = FLocText("ConstItemCfgClient", "999_LOC_Desc", "巡游排行榜\n巡游排行榜得分是领航员参与巡游活动的整体评价，由多个模块的得分相加而来\n\n·养成\n由当期活动RIDER的养成计算，拥有当期RIDER和每1花阶对应^C_1000^分。A品质当期活动机车每一改造等级对应^C_100^分，S品质当期活动机车每一改造等级对应^C_1000^分。拥有多个活动机车时，分数取品质和改造等级最高的机车。\n\n·任务\n每完成一个巡游任务可以获得^C_100^。\n\n·邂逅\n邂逅得分为当期活动RIDER约会最高分和都市漫步最高分相加。约会最高分计算取限定约会、约会快闪、约会中的最高分。都市漫步玩法得分计入排行榜的上限为^C_4000^分。\n\n·癔兽连战\n分数构成为每组癔兽连战关卡的最高得分相加后的^C_100^%。每组关卡不同难度取最高分。"),
      Icon = FGameAssetID(""),
      TutorialSequenceName = ""
    }
  }
}
