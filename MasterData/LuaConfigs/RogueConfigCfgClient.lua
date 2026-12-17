local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 1,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      BlessCount = {
        24,
        48,
        72,
        96
      },
      BlessCurrencyType = {
        2,
        2,
        2,
        2
      },
      BlessRewardCount = {
        60,
        80,
        120,
        160
      },
      CurioCount = {
        18,
        36,
        54,
        72
      },
      CurioCurrencyType = {
        2,
        2,
        2,
        2
      },
      CurioRewardCount = {
        60,
        80,
        120,
        160
      },
      EventCount = {
        18,
        36,
        54,
        72
      },
      EventCurrencyType = {
        2,
        2,
        2,
        2
      },
      EventRewardCount = {
        60,
        80,
        120,
        160
      },
      ShopDiscount = 50,
      ShopCharCost = 400,
      ShopRecorverPercent = 20,
      ShopRecorverCost = 120,
      ShopBlessRecycleCount = 3,
      ShopRecorverCount = 3,
      ShopRecorverIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_RogueMain_ShopItem_1.T_Dynamic_RogueMain_ShopItem_1"),
      LOC_ShopRecorverName = FLocText("RogueConfigCfgClient", "1_LOC_ShopRecorverName", "休息一下"),
      LOC_ShopRecorverDesc = FLocText("RogueConfigCfgClient", "1_LOC_ShopRecorverDesc", "花费{0}异态原核进行休整，全体回复20%生命。"),
      ShopSellIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_RogueMain_ShopItem_2.T_Dynamic_RogueMain_ShopItem_2"),
      LOC_ShopSellName = FLocText("RogueConfigCfgClient", "1_LOC_ShopSellName", "回收印记"),
      LOC_ShopSellDesc = FLocText("RogueConfigCfgClient", "1_LOC_ShopSellDesc", "高价回收我看上的印记~\n...你觉得价格太低？那你就自己留着，迟早你会卖给我的..."),
      LOC_ShopBlessUpgradeDesc = FLocText("RogueConfigCfgClient", "1_LOC_ShopBlessUpgradeDesc", "花费{0}异态原核进行印记强化"),
      BlessUpCost = 200,
      BlessRefreshCost = 60,
      ProgressIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_RogueMain_CheckPoint_4.T_Dynamic_RogueMain_CheckPoint_4"),
      BlessIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_RogueMain_PointType_1.T_Dynamic_RogueMain_PointType_1"),
      CuriosIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_RogueMain_PointType_3.T_Dynamic_RogueMain_PointType_3"),
      EventIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_RogueMain_CheckPoint_1.T_Dynamic_RogueMain_CheckPoint_1"),
      CharacterIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_RogueMain_PointType_2.T_Dynamic_RogueMain_PointType_2"),
      AttrPara1 = 20,
      AttrPara2 = 10,
      AttrPara3 = 20,
      AttrPara4 = 30,
      AttrPara5 = 40,
      ItemTypeList = {
        {
          Type = 4,
          Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_6.T_Dynamci_RogueMain_CollectTag_6")
        },
        {
          Type = 3,
          Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_3.T_Dynamci_RogueMain_CollectTag_3")
        },
        {
          Type = 6,
          Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_5.T_Dynamci_RogueMain_CollectTag_5")
        },
        {
          Type = 5,
          Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_4.T_Dynamci_RogueMain_CollectTag_4")
        },
        {
          Type = 8,
          Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_1.T_Dynamci_RogueMain_CollectTag_1")
        },
        {
          Type = 2,
          Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_2.T_Dynamci_RogueMain_CollectTag_2")
        },
        {
          Type = 19,
          Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_12.T_Dynamci_RogueMain_CollectTag_12")
        }
      },
      ExpRate = 0,
      EnergyMaxLimit = 4,
      EnergyRecoverRate = 25,
      EnergyRecoverNodeCount = 1,
      CharMbtiLevels = "1|0,2|5,3|14,4|28,5|50",
      AttrAdjustPowerFactor = 0.997,
      BlessAdjustPowerFactor = 1.0,
      BlessConstPowerFactor = 0.1,
      EnergyShopMaxBuyCount = 3,
      EnergyShopRecoverCount = 1,
      EnergyShopCharCount = 4,
      EnergyShopCost = 200,
      UpgradeShopBlessCount = 3,
      UpgradeShopMaxBuyCount = 2,
      ShopResetBasePrice = 100,
      ShopResetAddPrice = 50,
      FinalBattleScoreLimit = 3500,
      LOC_BlessTypeName = {
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index0", "通用型"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index1", "暴击型"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index2", "总攻型"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index3", "弱点型"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index4", "治疗型"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index5", "护盾型"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index6", "回能型"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index7", "异常型"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index8", "占位"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index9", "占位"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index10", "占位"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index11", "占位"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index12", "占位"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index13", "占位"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index14", "占位"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index15", "占位"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index16", "占位"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index17", "占位"),
        FLocText("RogueConfigCfgClient", "1_LOC_BlessTypeName_Index18", "双重印记")
      },
      BlessTypeConfig = {
        "0,1,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_0.T_Dynamci_RogueMain_CollectTag_0",
        "2,2,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_2.T_Dynamci_RogueMain_CollectTag_2",
        "3,3,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_3.T_Dynamci_RogueMain_CollectTag_3",
        "4,4,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_6.T_Dynamci_RogueMain_CollectTag_6",
        "5,5,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_4.T_Dynamci_RogueMain_CollectTag_4",
        "6,6,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_5.T_Dynamci_RogueMain_CollectTag_5",
        "8,7,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_1.T_Dynamci_RogueMain_CollectTag_1",
        "19,8,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_12.T_Dynamci_RogueMain_CollectTag_12"
      },
      EventRewardType_Show = {
        "1,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_RogueMain_PointType_2.T_Dynamic_RogueMain_PointType_2,1000000051",
        "2,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_RogueMain_PointType_3.T_Dynamic_RogueMain_PointType_3,1000000052",
        "3,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamic_RogueMain_PointType_4.T_Dynamic_RogueMain_PointType_4,1000000053",
        "4,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_13.T_Dynamci_RogueMain_CollectTag_13,1000000054",
        "7,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_19.T_Dynamci_RogueMain_CollectTag_19,1000000072",
        "51,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_18.T_Dynamci_RogueMain_CollectTag_18,1000000055",
        "52,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_2.T_Dynamci_RogueMain_CollectTag_2,1000000056",
        "53,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_3.T_Dynamci_RogueMain_CollectTag_3,1000000057",
        "54,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_6.T_Dynamci_RogueMain_CollectTag_6,1000000058",
        "55,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_4.T_Dynamci_RogueMain_CollectTag_4,1000000059",
        "56,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_5.T_Dynamci_RogueMain_CollectTag_5,1000000060",
        "58,/Game/SMG/Art/UI/Texture/Dynamic/RogueMain/T_Dynamci_RogueMain_CollectTag_1.T_Dynamci_RogueMain_CollectTag_1,1000000061"
      }
    }
  }
}
