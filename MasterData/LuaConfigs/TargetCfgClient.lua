local FLocText = UE.FLocText
return {
  count = 10,
  rows = {
    ["1000"] = {
      Name = "1000",
      TargetID = 1000,
      LOC_Des = FLocText("TargetCfgClient", "1000_LOC_Des", "对敌人"),
      TargetType = 14,
      TargetFilter = [[
{
    "filterArray": 
    [
        {
            "filterClass": "/Script/SMG.SMGTargetFilterBase",
            "filterParamConfig":
            {
                "Param1": "bbbbbbbbb",
                "Param12": "ddddddd",
                "Param3": "aaaaa"
            }
        },
        {
            "filterClass": "/Game/Developers/lotharhou/BP_TargetFilterTest.BP_TargetFilterTest_C",
            "filterParamConfig":
            {
                "Param1": "sssssssss",
                "Param2": "nnnnn"
            }
        }
    ]
}]]
    },
    ["9001"] = {
      Name = "9001",
      TargetID = 9001,
      LOC_Des = FLocText("TargetCfgClient", "9001_LOC_Des", "主控玩家角色"),
      TargetType = 23,
      TargetFilter = ""
    },
    ["9002"] = {
      Name = "9002",
      TargetID = 9002,
      LOC_Des = FLocText("TargetCfgClient", "9002_LOC_Des", "所有玩家角色"),
      TargetType = 22,
      TargetFilter = ""
    },
    ["10000"] = {
      Name = "10000",
      TargetID = 10000,
      LOC_Des = FLocText("TargetCfgClient", "10000_LOC_Des", "所有敌人"),
      TargetType = 14,
      TargetFilter = ""
    },
    ["10100"] = {
      Name = "10100",
      TargetID = 10100,
      LOC_Des = FLocText("TargetCfgClient", "10100_LOC_Des", "自己附近球型范围"),
      TargetType = 20,
      TargetFilter = ""
    },
    ["1010101"] = {
      Name = "1010101",
      TargetID = 1010101,
      LOC_Des = FLocText("TargetCfgClient", "1010101_LOC_Des", "攻击力和生命值双排序"),
      TargetType = 14,
      TargetFilter = [[
{
    "filterArray": 
    [
       {
            "filterClass": "/Script/SMG.SMGTargetFilterDoubleAttributeSort",
            "filterParamConfig":
            {
                "MainAttributeName": "ATK",
                "SecondaryAttributeName":"HP",
                "bMainIsMax": "true",
                "bSecondaryIsMax": "true"
            }
        },
        {
            "filterClass": "/Script/SMG.SMGTargetFilterMaxNum",
            "filterParamConfig":
            {
                "MaxNum": "1"
            }
        }
    ]
}]]
    },
    ["1020101"] = {
      Name = "1020101",
      TargetID = 1020101,
      LOC_Des = FLocText("TargetCfgClient", "1020101_LOC_Des", "最多10个目标"),
      TargetType = 14,
      TargetFilter = [[
{
    "filterArray": 
    [
       {
            "filterClass": "/Script/SMG.SMGTargetFilterMaxNum",
            "filterParamConfig":
            {
                "MaxNum": "10"
            }
        }
    ]
}]]
    },
    ["1020201"] = {
      Name = "1020201",
      TargetID = 1020201,
      LOC_Des = FLocText("TargetCfgClient", "1020201_LOC_Des", "目标附件范围目标"),
      TargetType = 40,
      TargetFilter = [[
{
    "filterArray": 
    [
       {
            "filterClass": "/Script/SMG.SMGTargetFilterRangeTarget",
            "filterParamConfig":
            {
                "Range": "400"
            }
        }
    ]
}]]
    },
    ["1020301"] = {
      Name = "1020301",
      TargetID = 1020301,
      LOC_Des = FLocText("TargetCfgClient", "1020301_LOC_Des", "目标附件范围目标"),
      TargetType = 40,
      TargetFilter = [[
{
    "filterArray": 
    [
       {
            "filterClass": "/Script/SMG.SMGTargetFilterRangeTarget",
            "filterParamConfig":
            {
                "Range": "1"
            }
        }
    ]
}]]
    },
    ["10055"] = {
      Name = "10055",
      TargetID = 10055,
      LOC_Des = FLocText("TargetCfgClient", "10055_LOC_Des", "血量排序"),
      TargetType = 0,
      TargetFilter = [[
{
    "filterArray": 
    [
       {
            "filterClass": "/Script/SMG.SMGTargetFilterAttributeSort",
            "filterParamConfig":
            {
                "AttributeName": "HP",
                "bIsMax": "true"
            }
        }
    ]
}]]
    }
  }
}
