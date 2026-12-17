local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 8,
  rows = {
    ["101"] = {
      Name = "101",
      ID = 101,
      Order = 1,
      LOC_Name = FLocText("DungeonsCfgClient", "101_LOC_Name", "异象寻查"),
      DmgType = {2, 4},
      BGAsset = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_LevelCover_03.T_Mission_LevelCover_03"),
      LevelsID = {
        2101001,
        2101002,
        2101003,
        2101004,
        2101005,
        2101006
      },
      RewardItem = {1200003, 1200005},
      TrainType = 1
    },
    ["102"] = {
      Name = "102",
      ID = 102,
      Order = 2,
      LOC_Name = FLocText("DungeonsCfgClient", "102_LOC_Name", "深度解析"),
      DmgType = {4, 2},
      BGAsset = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_LevelCover_02.T_Mission_LevelCover_02"),
      LevelsID = {
        2102001,
        2102002,
        2102003,
        2102004,
        2102005,
        2102006
      },
      RewardItem = {1200013, 1200015},
      TrainType = 1
    },
    ["103"] = {
      Name = "103",
      ID = 103,
      Order = 3,
      LOC_Name = FLocText("DungeonsCfgClient", "103_LOC_Name", "幻境构象"),
      DmgType = {3, 2},
      BGAsset = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_LevelCover_04.T_Mission_LevelCover_04"),
      LevelsID = {
        2103001,
        2103002,
        2103003,
        2103004,
        2103005,
        2103006
      },
      RewardItem = {1200023, 1200025},
      TrainType = 1
    },
    ["104"] = {
      Name = "104",
      ID = 104,
      Order = 4,
      LOC_Name = FLocText("DungeonsCfgClient", "104_LOC_Name", "巡游勘测"),
      DmgType = {5, 4},
      BGAsset = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_LevelCover_01.T_Mission_LevelCover_01"),
      LevelsID = {
        2104001,
        2104002,
        2104003,
        2104004,
        2104005,
        2104006
      },
      RewardItem = {1200033, 1200035},
      TrainType = 1
    },
    ["201"] = {
      Name = "201",
      ID = 201,
      Order = 1,
      LOC_Name = FLocText("DungeonsCfgClient", "201_LOC_Name", "机动作战"),
      DmgType = {2, 4},
      BGAsset = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_LevelCover_02.T_Mission_LevelCover_02"),
      LevelsID = {
        2201001,
        2201002,
        2201003,
        2201004,
        2201005,
        2201006
      },
      RewardItem = {5},
      TrainType = 2
    },
    ["202"] = {
      Name = "202",
      ID = 202,
      Order = 2,
      LOC_Name = FLocText("DungeonsCfgClient", "202_LOC_Name", "渗透作战"),
      DmgType = {
        2,
        3,
        4
      },
      BGAsset = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_LevelCover_01.T_Mission_LevelCover_01"),
      LevelsID = {
        2204001,
        2204002,
        2204003
      },
      RewardItem = {12005},
      TrainType = 2
    },
    ["301"] = {
      Name = "301",
      ID = 301,
      Order = 1,
      LOC_Name = FLocText("DungeonsCfgClient", "301_LOC_Name", "核心攻坚"),
      DmgType = {3, 2},
      BGAsset = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_LevelCover_02.T_Mission_LevelCover_02"),
      LevelsID = {
        2301001,
        2301002,
        2301003
      },
      RewardItem = {1204111, 1204121},
      TrainType = 3
    },
    ["302"] = {
      Name = "302",
      ID = 302,
      Order = 2,
      LOC_Name = FLocText("DungeonsCfgClient", "302_LOC_Name", "核心肃清"),
      DmgType = {5, 4},
      BGAsset = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MissionImg/T_Mission_LevelCover_04.T_Mission_LevelCover_04"),
      LevelsID = {
        2302001,
        2302002,
        2302003
      },
      RewardItem = {1204131, 1204141},
      TrainType = 3
    }
  }
}
