local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 79,
  rows = {
    ["1010101"] = {
      Name = "1010101",
      LotID = 1010101,
      BlockID = 10101,
      LotPatch = "0,0,10,6",
      NavigatePoint = "4,3",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010101_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010101_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {}
    },
    ["1010102"] = {
      Name = "1010102",
      LotID = 1010102,
      BlockID = 10101,
      LotPatch = "0,6,11,5",
      NavigatePoint = "5,8",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010102_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010102_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010101}
        }
      }
    },
    ["1010103"] = {
      Name = "1010103",
      LotID = 1010103,
      BlockID = 10101,
      LotPatch = "0,11,13,7;13,13,5,3",
      NavigatePoint = "7,14",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010103_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010103_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010102}
        },
        {
          values = {1010105}
        }
      }
    },
    ["1010104"] = {
      Name = "1010104",
      LotID = 1010104,
      BlockID = 10101,
      LotPatch = "13,16,5,2;0,18,18,6",
      NavigatePoint = "9,20",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010104_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010104_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010103}
        }
      }
    },
    ["1010105"] = {
      Name = "1010105",
      LotID = 1010105,
      BlockID = 10101,
      LotPatch = "10,0,8,6;11,6,7,5;13,11,5,2",
      NavigatePoint = "14,6",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010105_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010105_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010101}
        }
      }
    },
    ["1010201"] = {
      Name = "1010201",
      LotID = 1010201,
      BlockID = 10102,
      LotPatch = "0,11,13,7",
      NavigatePoint = "6,14",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010201_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010201_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010104}
        }
      }
    },
    ["1010202"] = {
      Name = "1010202",
      LotID = 1010202,
      BlockID = 10102,
      LotPatch = "0,18,13,6",
      NavigatePoint = "6,21",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010202_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010202_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010201}
        }
      }
    },
    ["1010203"] = {
      Name = "1010203",
      LotID = 1010203,
      BlockID = 10102,
      LotPatch = "13,11,8,13",
      NavigatePoint = "17,14",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010203_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010203_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010202}
        }
      }
    },
    ["1010204"] = {
      Name = "1010204",
      LotID = 1010204,
      BlockID = 10102,
      LotPatch = "0,0,11,11",
      NavigatePoint = "5,5",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010204_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010204_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010203}
        }
      }
    },
    ["1010205"] = {
      Name = "1010205",
      LotID = 1010205,
      BlockID = 10102,
      LotPatch = "11,0,10,11",
      NavigatePoint = "15,5",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010205_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010205_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010203}
        }
      }
    },
    ["1010301"] = {
      Name = "1010301",
      LotID = 1010301,
      BlockID = 10103,
      LotPatch = "0,12,9,9",
      NavigatePoint = "4,16",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010301_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010301_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010205}
        }
      }
    },
    ["1010302"] = {
      Name = "1010302",
      LotID = 1010302,
      BlockID = 10103,
      LotPatch = "9,12,7,9",
      NavigatePoint = "12,16",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010302_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010302_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010301}
        }
      }
    },
    ["1010303"] = {
      Name = "1010303",
      LotID = 1010303,
      BlockID = 10103,
      LotPatch = "16,0,8,21",
      NavigatePoint = "20,10",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010303_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010303_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010302}
        }
      }
    },
    ["1010304"] = {
      Name = "1010304",
      LotID = 1010304,
      BlockID = 10103,
      LotPatch = "9,0,7,12",
      NavigatePoint = "12,5",
      FogCoinItemCost = "7900101,1",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010304_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010304_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "301,1",
      PreLotIDs = {
        {
          values = {1010302}
        },
        {
          values = {1010305}
        }
      }
    },
    ["1010305"] = {
      Name = "1010305",
      LotID = 1010305,
      BlockID = 10103,
      LotPatch = "0,0,9,12",
      NavigatePoint = "4,6",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010305_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010305_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010303}
        },
        {
          values = {1010301}
        }
      }
    },
    ["1010401"] = {
      Name = "1010401",
      LotID = 1010401,
      BlockID = 10104,
      LotPatch = "6,15,16,7",
      NavigatePoint = "14,18",
      FogCoinItemCost = "",
      LotUnlockConditions = {2015},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010401_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010401_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010305}
        }
      }
    },
    ["1010402"] = {
      Name = "1010402",
      LotID = 1010402,
      BlockID = 10104,
      LotPatch = "5,7,17,8",
      NavigatePoint = "13,10",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010402_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010402_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010401}
        }
      }
    },
    ["1010403"] = {
      Name = "1010403",
      LotID = 1010403,
      BlockID = 10104,
      LotPatch = "11,0,11,7",
      NavigatePoint = "16,3",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010403_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010403_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010402}
        },
        {
          values = {1010401}
        }
      }
    },
    ["1010404"] = {
      Name = "1010404",
      LotID = 1010404,
      BlockID = 10104,
      LotPatch = "4,0,7,7",
      NavigatePoint = "7,3",
      FogCoinItemCost = "7900101,2",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010404_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010404_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "301,2",
      PreLotIDs = {
        {
          values = {1010402}
        },
        {
          values = {1010405}
        }
      }
    },
    ["1010405"] = {
      Name = "1010405",
      LotID = 1010405,
      BlockID = 10104,
      LotPatch = "0,0,4,7;0,7,5,8;0,15,6,7",
      NavigatePoint = "2,11",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010405_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010405_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010401, 1010402}
        }
      }
    },
    ["1010501"] = {
      Name = "1010501",
      LotID = 1010501,
      BlockID = 10105,
      LotPatch = "24,0,6,14",
      NavigatePoint = "27,7",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010501_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010501_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010405}
        }
      }
    },
    ["1010502"] = {
      Name = "1010502",
      LotID = 1010502,
      BlockID = 10105,
      LotPatch = "9,0,15,4",
      NavigatePoint = "16,1",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010502_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010502_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010501}
        }
      }
    },
    ["1010503"] = {
      Name = "1010503",
      LotID = 1010503,
      BlockID = 10105,
      LotPatch = "13,4,11,5",
      NavigatePoint = "18,6",
      FogCoinItemCost = "7900101,3",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010503_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010503_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "301,3",
      PreLotIDs = {
        {
          values = {1010501}
        }
      }
    },
    ["1010504"] = {
      Name = "1010504",
      LotID = 1010504,
      BlockID = 10105,
      LotPatch = "11,9,13,5",
      NavigatePoint = "17,11",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010504_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010504_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010501}
        }
      }
    },
    ["1010505"] = {
      Name = "1010505",
      LotID = 1010505,
      BlockID = 10105,
      LotPatch = "7,0,2,4;7,4,6,5;7,9,4,5",
      NavigatePoint = "9,6",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010505_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010505_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010502}
        },
        {
          values = {1010504}
        }
      }
    },
    ["1010506"] = {
      Name = "1010506",
      LotID = 1010506,
      BlockID = 10105,
      LotPatch = "0,0,7,14",
      NavigatePoint = "3,7",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1010506_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1010506_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1010505}
        }
      }
    },
    ["1020101"] = {
      Name = "1020101",
      LotID = 1020101,
      BlockID = 10201,
      LotPatch = "0,0,11,9",
      NavigatePoint = "5,4",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020101_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020101_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {}
    },
    ["1020102"] = {
      Name = "1020102",
      LotID = 1020102,
      BlockID = 10201,
      LotPatch = "11,7,3,2;0,9,14,7",
      NavigatePoint = "7,12",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020102_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020102_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020101}
        }
      }
    },
    ["1020103"] = {
      Name = "1020103",
      LotID = 1020103,
      BlockID = 10201,
      LotPatch = "11,0,10,7;14,7,7,9",
      NavigatePoint = "16,7",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020103_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020103_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020101}
        },
        {
          values = {1020102}
        }
      }
    },
    ["1020104"] = {
      Name = "1020104",
      LotID = 1020104,
      BlockID = 10201,
      LotPatch = "21,0,6,16",
      NavigatePoint = "23,8",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020104_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020104_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020103}
        }
      }
    },
    ["1020201"] = {
      Name = "1020201",
      LotID = 1020201,
      BlockID = 10202,
      LotPatch = "0,0,12,8",
      NavigatePoint = "5,4",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020201_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020201_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020104}
        }
      }
    },
    ["1020202"] = {
      Name = "1020202",
      LotID = 1020202,
      BlockID = 10202,
      LotPatch = "0,8,25,6",
      NavigatePoint = "12,11",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020202_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020202_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020201}
        }
      }
    },
    ["1020203"] = {
      Name = "1020203",
      LotID = 1020203,
      BlockID = 10202,
      LotPatch = "0,14,13,6",
      NavigatePoint = "6,16",
      FogCoinItemCost = "7900102,1",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020203_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020203_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "302,1",
      PreLotIDs = {
        {
          values = {1020202}
        }
      }
    },
    ["1020204"] = {
      Name = "1020204",
      LotID = 1020204,
      BlockID = 10202,
      LotPatch = "13,14,12,6",
      NavigatePoint = "18,16",
      FogCoinItemCost = "7900102,1",
      LotUnlockConditions = {2025},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020204_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020204_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "302,1",
      PreLotIDs = {
        {
          values = {1020202}
        }
      }
    },
    ["1020205"] = {
      Name = "1020205",
      LotID = 1020205,
      BlockID = 10202,
      LotPatch = "12,0,13,8",
      NavigatePoint = "18,4",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020205_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020205_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020202}
        },
        {
          values = {1020201}
        }
      }
    },
    ["1020301"] = {
      Name = "1020301",
      LotID = 1020301,
      BlockID = 10203,
      LotPatch = "0,7,14,5",
      NavigatePoint = "7,9",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020301_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020301_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020205}
        }
      }
    },
    ["1020302"] = {
      Name = "1020302",
      LotID = 1020302,
      BlockID = 10203,
      LotPatch = "0,0,14,7",
      NavigatePoint = "7,4",
      FogCoinItemCost = "7900102,2",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020302_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020302_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "302,2",
      PreLotIDs = {
        {
          values = {1020301}
        }
      }
    },
    ["1020303"] = {
      Name = "1020303",
      LotID = 1020303,
      BlockID = 10203,
      LotPatch = "0,12,11,10",
      NavigatePoint = "5,16",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020303_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020303_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020301}
        }
      }
    },
    ["1020304"] = {
      Name = "1020304",
      LotID = 1020304,
      BlockID = 10203,
      LotPatch = "14,0,10,12",
      NavigatePoint = "18,5",
      FogCoinItemCost = "",
      LotUnlockConditions = {2030},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020304_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020304_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020301}
        }
      }
    },
    ["1020305"] = {
      Name = "1020305",
      LotID = 1020305,
      BlockID = 10203,
      LotPatch = "11,12,13,10",
      NavigatePoint = "17,16",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020305_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020305_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020301}
        },
        {
          values = {1020304}
        }
      }
    },
    ["1020401"] = {
      Name = "1020401",
      LotID = 1020401,
      BlockID = 10204,
      LotPatch = "0,11,17,9",
      NavigatePoint = "8,15",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020401_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020401_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020304}
        }
      }
    },
    ["1020402"] = {
      Name = "1020402",
      LotID = 1020402,
      BlockID = 10204,
      LotPatch = "0,0,17,11",
      NavigatePoint = "8,5",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020402_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020402_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020304}
        }
      }
    },
    ["1020501"] = {
      Name = "1020501",
      LotID = 1020501,
      BlockID = 10205,
      LotPatch = "0,0,11,15",
      NavigatePoint = "6,7",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020501_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020501_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020401}
        }
      }
    },
    ["1020502"] = {
      Name = "1020502",
      LotID = 1020502,
      BlockID = 10205,
      LotPatch = "11,0,9,15",
      NavigatePoint = "15,7",
      FogCoinItemCost = "7900102,1",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020502_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020502_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "302,1",
      PreLotIDs = {
        {
          values = {1020501}
        }
      }
    },
    ["1020601"] = {
      Name = "1020601",
      LotID = 1020601,
      BlockID = 10206,
      LotPatch = "7,0,12,16",
      NavigatePoint = "13,8",
      FogCoinItemCost = "",
      LotUnlockConditions = {2035},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020601_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020601_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020501}
        }
      }
    },
    ["1020602"] = {
      Name = "1020602",
      LotID = 1020602,
      BlockID = 10206,
      LotPatch = "0,0,7,16",
      NavigatePoint = "3,7",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1020602_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1020602_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1020601}
        }
      }
    },
    ["1030101"] = {
      Name = "1030101",
      LotID = 1030101,
      BlockID = 10301,
      LotPatch = "0,0,6,9;0,9,16,5",
      NavigatePoint = "5,8",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030101_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030101_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {}
    },
    ["1030102"] = {
      Name = "1030102",
      LotID = 1030102,
      BlockID = 10301,
      LotPatch = "6,0,14,9",
      NavigatePoint = "12,4",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030102_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030102_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030101}
        }
      }
    },
    ["1030103"] = {
      Name = "1030103",
      LotID = 1030103,
      BlockID = 10301,
      LotPatch = "16,9,14,5",
      NavigatePoint = "23,11",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030103_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030103_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030101}
        }
      }
    },
    ["1030104"] = {
      Name = "1030104",
      LotID = 1030104,
      BlockID = 10301,
      LotPatch = "20,0,10,9",
      NavigatePoint = "24,4",
      FogCoinItemCost = "7900103,1",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030104_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030104_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "303,1",
      PreLotIDs = {
        {
          values = {1030102}
        },
        {
          values = {1030103}
        }
      }
    },
    ["1030105"] = {
      Name = "1030105",
      LotID = 1030105,
      BlockID = 10301,
      LotPatch = "30,0,10,14",
      NavigatePoint = "35,6",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030105_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030105_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030103}
        },
        {
          values = {1030104}
        }
      }
    },
    ["1030201"] = {
      Name = "1030201",
      LotID = 1030201,
      BlockID = 10302,
      LotPatch = "18,0,15,14",
      NavigatePoint = "25,6",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030201_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030201_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030105}
        }
      }
    },
    ["1030202"] = {
      Name = "1030202",
      LotID = 1030202,
      BlockID = 10302,
      LotPatch = "0,0,18,7;13,7,5,7",
      NavigatePoint = "10,4",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030202_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030202_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030201}
        }
      }
    },
    ["1030203"] = {
      Name = "1030203",
      LotID = 1030203,
      BlockID = 10302,
      LotPatch = "0,7,13,7",
      NavigatePoint = "6,10",
      FogCoinItemCost = "7900103,2",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030203_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030203_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "303,2",
      PreLotIDs = {
        {
          values = {1030201}
        }
      }
    },
    ["1030301"] = {
      Name = "1030301",
      LotID = 1030301,
      BlockID = 10303,
      LotPatch = "21,0,8,14",
      NavigatePoint = "24,6",
      FogCoinItemCost = "",
      LotUnlockConditions = {2045},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030301_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030301_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030203}
        }
      }
    },
    ["1030302"] = {
      Name = "1030302",
      LotID = 1030302,
      BlockID = 10303,
      LotPatch = "6,0,15,5;11,5,10,9",
      NavigatePoint = "14,6",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030302_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030302_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030301}
        }
      }
    },
    ["1030303"] = {
      Name = "1030303",
      LotID = 1030303,
      BlockID = 10303,
      LotPatch = "0,0,6,5;0,5,11,9",
      NavigatePoint = "4,7",
      FogCoinItemCost = "7900103,1",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030303_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030303_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "303,1",
      PreLotIDs = {
        {
          values = {1030301}
        }
      }
    },
    ["1030401"] = {
      Name = "1030401",
      LotID = 1030401,
      BlockID = 10304,
      LotPatch = "0,8,11,8",
      NavigatePoint = "6,12",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030401_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030401_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030302}
        }
      }
    },
    ["1030402"] = {
      Name = "1030402",
      LotID = 1030402,
      BlockID = 10304,
      LotPatch = "0,0,20,8",
      NavigatePoint = "9,3",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030402_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030402_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030401}
        }
      }
    },
    ["1030403"] = {
      Name = "1030403",
      LotID = 1030403,
      BlockID = 10304,
      LotPatch = "20,0,9,8;22,8,7,8",
      NavigatePoint = "24,7",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030403_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030403_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030402}
        }
      }
    },
    ["1030404"] = {
      Name = "1030404",
      LotID = 1030404,
      BlockID = 10304,
      LotPatch = "11,8,11,8",
      NavigatePoint = "16,12",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030404_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030404_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030403}
        },
        {
          values = {1030402}
        }
      }
    },
    ["1030501"] = {
      Name = "1030501",
      LotID = 1030501,
      BlockID = 10305,
      LotPatch = "0,0,16,8",
      NavigatePoint = "7,3",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030501_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030501_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030403}
        }
      }
    },
    ["1030502"] = {
      Name = "1030502",
      LotID = 1030502,
      BlockID = 10305,
      LotPatch = "0,8,16,8",
      NavigatePoint = "8,12",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030502_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030502_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030501}
        }
      }
    },
    ["1030503"] = {
      Name = "1030503",
      LotID = 1030503,
      BlockID = 10305,
      LotPatch = "16,0,9,16",
      NavigatePoint = "20,8",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030503_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030503_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030501}
        },
        {
          values = {1030502}
        }
      }
    },
    ["1030504"] = {
      Name = "1030504",
      LotID = 1030504,
      BlockID = 10305,
      LotPatch = "25,0,8,16",
      NavigatePoint = "28,8",
      FogCoinItemCost = "7900103,2",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030504_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030504_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "303,2",
      PreLotIDs = {
        {
          values = {1030503}
        }
      }
    },
    ["1030601"] = {
      Name = "1030601",
      LotID = 1030601,
      BlockID = 10306,
      LotPatch = "0,25,35,19",
      NavigatePoint = "17,34",
      FogCoinItemCost = "",
      LotUnlockConditions = {2050},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030601_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030601_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030503}
        }
      }
    },
    ["1030602"] = {
      Name = "1030602",
      LotID = 1030602,
      BlockID = 10306,
      LotPatch = "0,0,35,25",
      NavigatePoint = "17,12",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030602_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030602_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1030601}
        }
      }
    },
    ["1030701"] = {
      Name = "1030701",
      LotID = 1030701,
      BlockID = 10307,
      LotPatch = "0,0,31,26",
      NavigatePoint = "15,13",
      FogCoinItemCost = "7900103,1",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1030701_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1030701_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "303,1",
      PreLotIDs = {
        {
          values = {1030504}
        }
      }
    },
    ["1040101"] = {
      Name = "1040101",
      LotID = 1040101,
      BlockID = 10401,
      LotPatch = "0,0,18,7",
      NavigatePoint = "9,3",
      FogCoinItemCost = "",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1040101_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1040101_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {}
    },
    ["1040102"] = {
      Name = "1040102",
      LotID = 1040102,
      BlockID = 10401,
      LotPatch = "0,7,18,5",
      NavigatePoint = "8,9",
      FogCoinItemCost = "7900104,1",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1040102_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1040102_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "304,1",
      PreLotIDs = {
        {
          values = {1040101}
        }
      }
    },
    ["1040103"] = {
      Name = "1040103",
      LotID = 1040103,
      BlockID = 10401,
      LotPatch = "0,12,18,5",
      NavigatePoint = "9,14",
      FogCoinItemCost = "7900104,1",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1040103_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1040103_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "304,1",
      PreLotIDs = {
        {
          values = {1040102}
        }
      }
    },
    ["1040104"] = {
      Name = "1040104",
      LotID = 1040104,
      BlockID = 10401,
      LotPatch = "0,17,18,7",
      NavigatePoint = "9,20",
      FogCoinItemCost = "7900104,1",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1040104_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1040104_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "304,1",
      PreLotIDs = {
        {
          values = {1040103}
        }
      }
    },
    ["1040201"] = {
      Name = "1040201",
      LotID = 1040201,
      BlockID = 10402,
      LotPatch = "0,12,21,12",
      NavigatePoint = "10,17",
      FogCoinItemCost = "",
      LotUnlockConditions = {2020},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1040201_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1040201_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1040104}
        }
      }
    },
    ["1040202"] = {
      Name = "1040202",
      LotID = 1040202,
      BlockID = 10402,
      LotPatch = "0,0,21,12",
      NavigatePoint = "10,6",
      FogCoinItemCost = "7900104,1",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1040202_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1040202_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "304,1",
      PreLotIDs = {
        {
          values = {1040201}
        }
      }
    },
    ["1040301"] = {
      Name = "1040301",
      LotID = 1040301,
      BlockID = 10403,
      LotPatch = "0,10,24,11",
      NavigatePoint = "12,15",
      FogCoinItemCost = "",
      LotUnlockConditions = {2030},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1040301_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1040301_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1040202}
        }
      }
    },
    ["1040302"] = {
      Name = "1040302",
      LotID = 1040302,
      BlockID = 10403,
      LotPatch = "0,0,24,10",
      NavigatePoint = "12,4",
      FogCoinItemCost = "7900104,1",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1040302_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1040302_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "304,1",
      PreLotIDs = {
        {
          values = {1040301}
        }
      }
    },
    ["1040401"] = {
      Name = "1040401",
      LotID = 1040401,
      BlockID = 10404,
      LotPatch = "0,11,22,11",
      NavigatePoint = "11,16",
      FogCoinItemCost = "",
      LotUnlockConditions = {2040},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1040401_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1040401_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1040302}
        }
      }
    },
    ["1040402"] = {
      Name = "1040402",
      LotID = 1040402,
      BlockID = 10404,
      LotPatch = "0,0,22,11",
      NavigatePoint = "11,5",
      FogCoinItemCost = "7900104,1",
      LotUnlockConditions = {},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_21.T_Map_Icon_21"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure21.T_Map_Img_Figure21"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1040402_LOC_LotName", "场域迷瘴-深度"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1040402_LOC_LotDescription", "浓厚的迷雾覆盖了整个区域，似乎还不能进入…"),
      PreLotID = {},
      FogCurrencyCost = "304,1",
      PreLotIDs = {
        {
          values = {1040401}
        }
      }
    },
    ["1040501"] = {
      Name = "1040501",
      LotID = 1040501,
      BlockID = 10405,
      LotPatch = "0,0,30,14",
      NavigatePoint = "15,7",
      FogCoinItemCost = "",
      LotUnlockConditions = {2050},
      LotIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Map/T_Map_Icon_20.T_Map_Icon_20"),
      LotDetailIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Interface/Map/T_Map_Img_Figure20.T_Map_Img_Figure20"),
      LOC_LotName = FLocText("LotSettingCfgClient", "1040501_LOC_LotName", "场域迷瘴"),
      LOC_LotDescription = FLocText("LotSettingCfgClient", "1040501_LOC_LotDescription", "迷瘴下方似乎有什么东西…"),
      PreLotID = {},
      FogCurrencyCost = "",
      PreLotIDs = {
        {
          values = {1040402}
        }
      }
    }
  }
}
