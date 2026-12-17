local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 7,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      IsActivity = false,
      LOC_TaskName = FLocText("CatTaskCfgClient", "1_LOC_TaskName", "电器街巡逻"),
      LOC_TaskDesc = FLocText("CatTaskCfgClient", "1_LOC_TaskDesc", "灯光闪烁的文泽区电器街人来人往。去转一圈看看有没有什么奇怪的动静吧喵~"),
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      TaskLevel = 0,
      LOC_TaskLevelName = FLocText("CatTaskCfgClient", "1_LOC_TaskLevelName", "普通"),
      CatMinCnt = 1,
      TaskDuration = 1800,
      Exp = 600,
      TaskPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_Mini_BG_street_01.T_Mini_BG_street_01"),
      RewardItem = {
        {Id = 1001, Count = 6},
        {Id = 10801, Count = 3},
        {Id = 7012, Count = 1},
        {Id = 1, Count = 2000},
        {Id = 15, Count = 18}
      },
      RewardCurrency = {
        {Id = 15, Count = 2}
      },
      TaskCDDuration = 39600
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      IsActivity = false,
      LOC_TaskName = FLocText("CatTaskCfgClient", "2_LOC_TaskName", "文泽区小吃街香味打卡"),
      LOC_TaskDesc = FLocText("CatTaskCfgClient", "2_LOC_TaskDesc", "文泽区的小吃街每天香味四溢，去记录一下今天的热闹情况，也算是一次轻松的任务喵~"),
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      TaskLevel = 1,
      LOC_TaskLevelName = FLocText("CatTaskCfgClient", "2_LOC_TaskLevelName", "中级"),
      CatMinCnt = 1,
      TaskDuration = 1800,
      Exp = 1050,
      TaskPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_Mini_BG_Yirending.T_Mini_BG_Yirending"),
      RewardItem = {
        {Id = 1001, Count = 7},
        {Id = 10801, Count = 3},
        {Id = 7012, Count = 1},
        {Id = 1, Count = 2500},
        {Id = 15, Count = 22}
      },
      RewardCurrency = {
        {Id = 15, Count = 24}
      },
      TaskCDDuration = 39600
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      IsActivity = false,
      LOC_TaskName = FLocText("CatTaskCfgClient", "3_LOC_TaskName", "特米纳尔大学课间观察"),
      LOC_TaskDesc = FLocText("CatTaskCfgClient", "3_LOC_TaskDesc", "特米纳尔大学面积很大，每天都得认真巡逻才行。今天也去巡视一下校园的日常吧喵~"),
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      TaskLevel = 1,
      LOC_TaskLevelName = FLocText("CatTaskCfgClient", "3_LOC_TaskLevelName", "中级"),
      CatMinCnt = 3,
      TaskDuration = 3600,
      Exp = 2100,
      TaskPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_Mini_BG_School_1.T_Mini_BG_School_1"),
      RewardItem = {
        {Id = 1001, Count = 16},
        {Id = 10801, Count = 7},
        {Id = 7012, Count = 1},
        {Id = 1, Count = 5500},
        {Id = 15, Count = 48}
      },
      RewardCurrency = {
        {Id = 15, Count = 36}
      },
      TaskCDDuration = 79200
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      IsActivity = false,
      LOC_TaskName = FLocText("CatTaskCfgClient", "4_LOC_TaskName", "水族馆的鱼群记录"),
      LOC_TaskDesc = FLocText("CatTaskCfgClient", "4_LOC_TaskDesc", "海川区的水族馆总是游客很多，鱼群在大水缸里慢慢游动。今天也去看看，一切是不是和平常一样喵~"),
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      TaskLevel = 2,
      LOC_TaskLevelName = FLocText("CatTaskCfgClient", "4_LOC_TaskLevelName", "高级"),
      CatMinCnt = 3,
      TaskDuration = 1800,
      Exp = 1200,
      TaskPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_Mini_Date_Aquarium_Hallway.T_Mini_Date_Aquarium_Hallway"),
      RewardItem = {
        {Id = 1001, Count = 9},
        {Id = 10801, Count = 4},
        {Id = 7012, Count = 2},
        {Id = 1, Count = 3000},
        {Id = 15, Count = 27}
      },
      RewardCurrency = {
        {Id = 15, Count = 30}
      },
      TaskCDDuration = 39600
    },
    ["7"] = {
      Name = "7",
      ID = 7,
      IsActivity = false,
      LOC_TaskName = FLocText("CatTaskCfgClient", "7_LOC_TaskName", "海湾度假区的海风巡游"),
      LOC_TaskDesc = FLocText("CatTaskCfgClient", "7_LOC_TaskDesc", "海川区的海湾度假区风景好，游客也不少。调查要费不少时间，吹吹海风去看看喵~"),
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      TaskLevel = 2,
      LOC_TaskLevelName = FLocText("CatTaskCfgClient", "7_LOC_TaskLevelName", "高级"),
      CatMinCnt = 4,
      TaskDuration = 1800,
      Exp = 1200,
      TaskPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_Mini_BG_Beach.T_Mini_BG_Beach"),
      RewardItem = {
        {Id = 1001, Count = 9},
        {Id = 10801, Count = 4},
        {Id = 7012, Count = 2},
        {Id = 1, Count = 3000},
        {Id = 15, Count = 27}
      },
      RewardCurrency = {
        {Id = 15, Count = 40}
      },
      TaskCDDuration = 39600
    },
    ["8"] = {
      Name = "8",
      ID = 8,
      IsActivity = false,
      LOC_TaskName = FLocText("CatTaskCfgClient", "8_LOC_TaskName", "翼托邦漫步"),
      LOC_TaskDesc = FLocText("CatTaskCfgClient", "8_LOC_TaskDesc", "复古街区翼托邦地形复杂又热闹，偶尔会出现一些小混乱。走一圈熟悉路线，同时留意今天的情况喵~"),
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      TaskLevel = 2,
      LOC_TaskLevelName = FLocText("CatTaskCfgClient", "8_LOC_TaskLevelName", "高级"),
      CatMinCnt = 3,
      TaskDuration = 3600,
      Exp = 2400,
      TaskPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_Mini_Date_OldStreet_Square.T_Mini_Date_OldStreet_Square"),
      RewardItem = {
        {Id = 1001, Count = 9},
        {Id = 10801, Count = 4},
        {Id = 7012, Count = 2},
        {Id = 1, Count = 3000},
        {Id = 15, Count = 27}
      },
      RewardCurrency = {
        {Id = 15, Count = 50}
      },
      TaskCDDuration = 79200
    },
    ["10"] = {
      Name = "10",
      ID = 10,
      IsActivity = false,
      LOC_TaskName = FLocText("CatTaskCfgClient", "10_LOC_TaskName", "潜入流星街"),
      LOC_TaskDesc = FLocText("CatTaskCfgClient", "10_LOC_TaskDesc", "流星街如今被集装箱填满，人多眼杂，似乎藏着不太对劲的秘密。悄悄转一圈，看看今天能发现什么吧喵~"),
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      TaskLevel = 2,
      LOC_TaskLevelName = FLocText("CatTaskCfgClient", "10_LOC_TaskLevelName", "高级"),
      CatMinCnt = 4,
      TaskDuration = 3600,
      Exp = 2400,
      TaskPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/juchang/T_BG_meteortheater_night_03.T_BG_meteortheater_night_03"),
      RewardItem = {
        {Id = 1002, Count = 4},
        {Id = 10801, Count = 9},
        {Id = 7012, Count = 4},
        {Id = 1, Count = 6500},
        {Id = 15, Count = 60}
      },
      RewardCurrency = {
        {Id = 15, Count = 60}
      },
      TaskCDDuration = 79200
    }
  }
}
