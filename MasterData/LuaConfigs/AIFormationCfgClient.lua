local FGameAssetClass = UE.FGameAssetClass
return {
  count = 15,
  rows = {
    ["101"] = {
      Name = "101",
      AIFormationID = 101,
      Desc = "正三角",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Triangle_02.BP_AIFormation_Triangle_02")
    },
    ["102"] = {
      Name = "102",
      AIFormationID = 102,
      Desc = "右三角",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Triangle_03.BP_AIFormation_Triangle_03")
    },
    ["201"] = {
      Name = "201",
      AIFormationID = 201,
      Desc = "十字双层",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Cross_01.BP_AIFormation_Cross_01")
    },
    ["202"] = {
      Name = "202",
      AIFormationID = 202,
      Desc = "十字单层",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Cross_2.BP_AIFormation_Cross_2")
    },
    ["301"] = {
      Name = "301",
      AIFormationID = 301,
      Desc = "垂直9点",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Vertical_01.BP_AIFormation_Vertical_01")
    },
    ["302"] = {
      Name = "302",
      AIFormationID = 302,
      Desc = "垂直3点",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Vertical_2.BP_AIFormation_Vertical_2")
    },
    ["401"] = {
      Name = "401",
      AIFormationID = 401,
      Desc = "水平6点",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Horizon_01.BP_AIFormation_Horizon_01")
    },
    ["402"] = {
      Name = "402",
      AIFormationID = 402,
      Desc = "水平3点",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Horizon_2.BP_AIFormation_Horizon_2")
    },
    ["501"] = {
      Name = "501",
      AIFormationID = 501,
      Desc = "正方形",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Square_1.BP_AIFormation_Square_1")
    },
    ["601"] = {
      Name = "601",
      AIFormationID = 601,
      Desc = "环形",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Annulus_1.BP_AIFormation_Annulus_1")
    },
    ["602"] = {
      Name = "602",
      AIFormationID = 602,
      Desc = "收缩环",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Annulus_2.BP_AIFormation_Annulus_2")
    },
    ["603"] = {
      Name = "603",
      AIFormationID = 603,
      Desc = "不规则圆筒",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Annulus_3.BP_AIFormation_Annulus_3")
    },
    ["701"] = {
      Name = "701",
      AIFormationID = 701,
      Desc = "绕圈-中距离-速度30",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Circle_Base.BP_AIFormation_Circle_Base")
    },
    ["702"] = {
      Name = "702",
      AIFormationID = 702,
      Desc = "绕圈-远距离-速度30",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Circle_Far.BP_AIFormation_Circle_Far")
    },
    ["703"] = {
      Name = "703",
      AIFormationID = 703,
      Desc = "绕圈-螺旋",
      BP = FGameAssetClass("/Game/SMG/AI/AIFormation/BP_AIFormation_Circle_long.BP_AIFormation_Circle_long")
    }
  }
}
