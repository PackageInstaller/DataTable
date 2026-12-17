local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 5,
  rows = {
    ["10010"] = {
      Name = "10010",
      ID = 10010,
      LOC_Name = FLocText("VEEngineCfgClient", "10010_LOC_Name", "元祖引擎"),
      Quality = 2,
      SubType = 1,
      Icon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/T_ItemIcon_M_372.T_ItemIcon_M_372"),
      LOC_Desc = FLocText("VEEngineCfgClient", "10010_LOC_Desc", "一代引擎，充能后装备在机车上，能为乘骑者带来能力提升。"),
      SourceIDList = {50001},
      MaxBuildTime = 5,
      SubAttrPool = {
        2001,
        2002,
        2003
      },
      SpecialEffectLibID = {1010},
      CostCurrency = {
        {Id = 1, Count = 2000}
      }
    },
    ["10020"] = {
      Name = "10020",
      ID = 10020,
      LOC_Name = FLocText("VEEngineCfgClient", "10020_LOC_Name", "先驱引擎"),
      Quality = 3,
      SubType = 1,
      Icon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/T_ItemIcon_M_185.T_ItemIcon_M_185"),
      LOC_Desc = FLocText("VEEngineCfgClient", "10020_LOC_Desc", "二代引擎，进行输出模块加强，充能后装备在机车上，为乘骑者带来更多的能力提升。"),
      SourceIDList = {50001},
      MaxBuildTime = 5,
      SubAttrPool = {
        2001,
        2002,
        2003
      },
      SpecialEffectLibID = {1011},
      CostCurrency = {
        {Id = 1, Count = 3000}
      }
    },
    ["10021"] = {
      Name = "10021",
      ID = 10021,
      LOC_Name = FLocText("VEEngineCfgClient", "10021_LOC_Name", "共鸣引擎"),
      Quality = 4,
      SubType = 1,
      Icon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/T_ItemIcon_M_375.T_ItemIcon_M_375"),
      LOC_Desc = FLocText("VEEngineCfgClient", "10021_LOC_Desc", "二代引擎强化版本，性能部分得到明显提升。"),
      SourceIDList = {50001},
      MaxBuildTime = 5,
      SubAttrPool = {
        2001,
        2002,
        2003
      },
      SpecialEffectLibID = {1012},
      CostCurrency = {
        {Id = 1, Count = 5000}
      }
    },
    ["10022"] = {
      Name = "10022",
      ID = 10022,
      LOC_Name = FLocText("VEEngineCfgClient", "10022_LOC_Name", "临界引擎"),
      Quality = 5,
      SubType = 1,
      Icon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/T_ItemIcon_M_376.T_ItemIcon_M_376"),
      LOC_Desc = FLocText("VEEngineCfgClient", "10022_LOC_Desc", "接近完美的引擎，拥有近乎完美的平衡能力，充能后装备在机车上，为乘骑者带来压倒性的能力提升。"),
      SourceIDList = {50001},
      MaxBuildTime = 5,
      SubAttrPool = {
        2011,
        2012,
        2013
      },
      SpecialEffectLibID = {1030, 1031},
      CostCurrency = {
        {Id = 1, Count = 10000}
      }
    },
    ["10030"] = {
      Name = "10030",
      ID = 10030,
      LOC_Name = FLocText("VEEngineCfgClient", "10030_LOC_Name", "毁灭引擎"),
      Quality = 5,
      SubType = 1,
      Icon = FGameAssetID("/Game/SMG/Art/UI/UIAtlas/Dynamic/Item/Item_M/T_ItemIcon_M_376.T_ItemIcon_M_376"),
      LOC_Desc = FLocText("VEEngineCfgClient", "10030_LOC_Desc", "临界引擎的强化版本，整体性能已经超越理论上限。"),
      SourceIDList = {50001},
      MaxBuildTime = 5,
      SubAttrPool = {
        2011,
        2012,
        2013
      },
      SpecialEffectLibID = {1030, 1031},
      CostCurrency = {
        {Id = 1, Count = 10000}
      }
    }
  }
}
