local FGameAssetClass = UE.FGameAssetClass
local FLocText = UE.FLocText
return {
  count = 136,
  rows = {
    ["1"] = {
      Name = "1",
      TargetID = 1,
      LOC_Des = FLocText("TargetPickerCfgClient", "1_LOC_Des", ""),
      TargetName = "GameMode",
      TargetType = 3,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["10"] = {
      Name = "10",
      TargetID = 10,
      LOC_Des = FLocText("TargetPickerCfgClient", "10_LOC_Des", ""),
      TargetName = "所有怪物",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["11"] = {
      Name = "11",
      TargetID = 11,
      LOC_Des = FLocText("TargetPickerCfgClient", "11_LOC_Des", ""),
      TargetName = "所有玩家",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["12"] = {
      Name = "12",
      TargetID = 12,
      LOC_Des = FLocText("TargetPickerCfgClient", "12_LOC_Des", ""),
      TargetName = "作用自己",
      TargetType = 2,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["13"] = {
      Name = "13",
      TargetID = 13,
      LOC_Des = FLocText("TargetPickerCfgClient", "13_LOC_Des", ""),
      TargetName = "所有玩家除了自己",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["14"] = {
      Name = "14",
      TargetID = 14,
      LOC_Des = FLocText("TargetPickerCfgClient", "14_LOC_Des", ""),
      TargetName = "所有怪物,包含自己",
      TargetType = 0,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["15"] = {
      Name = "15",
      TargetID = 15,
      LOC_Des = FLocText("TargetPickerCfgClient", "15_LOC_Des", ""),
      TargetName = "所有玩家（忽略Immu）",
      TargetType = 1,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["16"] = {
      Name = "16",
      TargetID = 16,
      LOC_Des = FLocText("TargetPickerCfgClient", "16_LOC_Des", ""),
      TargetName = "死亡等待被吸入的怪物",
      TargetType = 0,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {
        "State.Death.WaitInhale"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "{\"bIncludeDeathShowActor\":true}",
      ServerScript = "",
      CanBeChange = 0
    },
    ["17"] = {
      Name = "17",
      TargetID = 17,
      LOC_Des = FLocText("TargetPickerCfgClient", "17_LOC_Des", ""),
      TargetName = "所有怪中锁一个",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["18"] = {
      Name = "18",
      TargetID = 18,
      LOC_Des = FLocText("TargetPickerCfgClient", "18_LOC_Des", ""),
      TargetName = "所有普通怪物",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "Team.Enemy.Common"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["19"] = {
      Name = "19",
      TargetID = 19,
      LOC_Des = FLocText("TargetPickerCfgClient", "19_LOC_Des", ""),
      TargetName = "所有精英怪物",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "Team.Enemy.Elite"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["20"] = {
      Name = "20",
      TargetID = 20,
      LOC_Des = FLocText("TargetPickerCfgClient", "20_LOC_Des", ""),
      TargetName = "所有Boss怪物",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "Team.Enemy.Boss"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["21"] = {
      Name = "21",
      TargetID = 21,
      LOC_Des = FLocText("TargetPickerCfgClient", "21_LOC_Des", ""),
      TargetName = "所有未破韧怪中锁一个",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "State.BPBreak"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["22"] = {
      Name = "22",
      TargetID = 22,
      LOC_Des = FLocText("TargetPickerCfgClient", "22_LOC_Des", ""),
      TargetName = "所有怪物（排除Immu）",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "TargetPicker.Immu",
        "TargetPicker.Immu.IgnoreTeammate"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["100"] = {
      Name = "100",
      TargetID = 100,
      LOC_Des = FLocText("TargetPickerCfgClient", "100_LOC_Des", ""),
      TargetName = "玩家主控角色",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {
        "Team.Player.Main"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["101"] = {
      Name = "101",
      TargetID = 101,
      LOC_Des = FLocText("TargetPickerCfgClient", "101_LOC_Des", ""),
      TargetName = "仇恨最高的玩家角色",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_Threat.BP_TP_Threat"),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["102"] = {
      Name = "102",
      TargetID = 102,
      LOC_Des = FLocText("TargetPickerCfgClient", "102_LOC_Des", ""),
      TargetName = "所有玩家角色（AOE）\n朝向/指向活着的玩家里最靠队形中间的",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 3000.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["103"] = {
      Name = "103",
      TargetID = 103,
      LOC_Des = FLocText("TargetPickerCfgClient", "103_LOC_Des", ""),
      TargetName = "怪物死亡爆炸炸到其他怪，最多3只",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 3,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_Round.BP_TP_Round"),
      BP_Params = [[
{
"FilterDistance":310.0
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["104"] = {
      Name = "104",
      TargetID = 104,
      LOC_Des = FLocText("TargetPickerCfgClient", "104_LOC_Des", ""),
      TargetName = "随机选一名HP>0的玩家角色（正式）\n有前排Tag的优先（临时）\n蓝图提供逻辑",
      TargetType = 1,
      SelfTags = {
        "TargetPicker.CheckRow"
      },
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_Monster.BP_TP_Monster"),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["105"] = {
      Name = "105",
      TargetID = 105,
      LOC_Des = FLocText("TargetPickerCfgClient", "105_LOC_Des", ""),
      TargetName = "随机一个怪，排除掉发射物，用于给敌人治疗",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Item.Projectile"
      },
      ShapeType = 1,
      ShapeSize = 3000.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":0,
            "Value":0,
            "ValueType":0
        },
        {
            "Name": "HP",
            "Compare":2,
            "Value":0.999,
            "ValueType":1
        }
    ]
}]],
      Sorters = [[
{   
 "MESSORDER":
    {
		"bFromStart":true,
        "Num":0
    }
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["106"] = {
      Name = "106",
      TargetID = 106,
      LOC_Des = FLocText("TargetPickerCfgClient", "106_LOC_Des", ""),
      TargetName = "作用怪物自己",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = [[
{
    "DISTANCE":
    {
        "bDescend":false
    }
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["107"] = {
      Name = "107",
      TargetID = 107,
      LOC_Des = FLocText("TargetPickerCfgClient", "107_LOC_Des", ""),
      TargetName = "随机找2个玩家",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = [[
{   
 "MESSORDER":
    {
		"bFromStart":true,
        "Num":100
    }
}]],
      Num = 2,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["108"] = {
      Name = "108",
      TargetID = 108,
      LOC_Des = FLocText("TargetPickerCfgClient", "108_LOC_Des", ""),
      TargetName = "中心以及相邻的最多3个目标（冲击波、鲸鱼波浪）",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_Center.BP_TP_Center"),
      BP_Params = [[
{
"Count":3
}]],
      ServerScript = "",
      CanBeChange = 1
    },
    ["109"] = {
      Name = "109",
      TargetID = 109,
      LOC_Des = FLocText("TargetPickerCfgClient", "109_LOC_Des", ""),
      TargetName = "随机找2个玩家,并按左右排序",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = [[
{   
 "MESSORDER":
    {
		"bFromStart":true,
        "Num":0
    }
}]],
      Num = 2,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_LeftRightSort.BP_TP_LeftRightSort"),
      BP_Params = [[
{
"FromLeft":false
}]],
      ServerScript = "",
      CanBeChange = 1
    },
    ["110"] = {
      Name = "110",
      TargetID = 110,
      LOC_Des = FLocText("TargetPickerCfgClient", "110_LOC_Des", ""),
      TargetName = "找到最符合给定角度的目标",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Script/SMG.SMGTargetPicker_Angle"),
      BP_Params = [[
{
"Angle":3
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["111"] = {
      Name = "111",
      TargetID = 111,
      LOC_Des = FLocText("TargetPickerCfgClient", "111_LOC_Des", ""),
      TargetName = "找HP最低的玩家角色",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Item.Projectile"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":0,
            "Value":0,
            "ValueType":0
        }
    ]
}]],
      Sorters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["112"] = {
      Name = "112",
      TargetID = 112,
      LOC_Des = FLocText("TargetPickerCfgClient", "112_LOC_Des", ""),
      TargetName = "搜索ID为xx的怪物目标，\n书本Break用（找同类）",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "MONSTER":
    [{
            "MonsterID": 121002,
            "bIncludeBreak" : false
        }
    ]
}]],
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["113"] = {
      Name = "113",
      TargetID = 113,
      LOC_Des = FLocText("TargetPickerCfgClient", "113_LOC_Des", ""),
      TargetName = "召唤来的小怪找自己的召唤者",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Team.Player"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_Spawner.BP_TP_Spawner"),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["147"] = {
      Name = "147",
      TargetID = 147,
      LOC_Des = FLocText("TargetPickerCfgClient", "147_LOC_Des", ""),
      TargetName = "召唤者找自己的召唤物",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Team.Player"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_Child.BP_TP_Child"),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["114"] = {
      Name = "114",
      TargetID = 114,
      LOC_Des = FLocText("TargetPickerCfgClient", "114_LOC_Des", ""),
      TargetName = "当前枪口指向最近的",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "TargetPicker.NormalATKPickImmu",
        "State.HPLock"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Script/SMG.SMGTargetPicker_Angle"),
      BP_Params = "{\"bUseWeaponAngle\":true}",
      ServerScript = "",
      CanBeChange = 0
    },
    ["115"] = {
      Name = "115",
      TargetID = 115,
      LOC_Des = FLocText("TargetPickerCfgClient", "115_LOC_Des", ""),
      TargetName = "反击最后一个打你的人",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_LastTakedamageActor.BP_TP_LastTakedamageActor"),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["116"] = {
      Name = "116",
      TargetID = 116,
      LOC_Des = FLocText("TargetPickerCfgClient", "116_LOC_Des", ""),
      TargetName = "校园Boss标记的单位（占位）",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":0,
            "Value":0,
            "ValueType":0
        }
    ]
}]],
      Sorters = [[
{
    "DISTANCE":
    {
        "bDescend":false
    }
}]],
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_KillChild.BP_TP_KillChild"),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["117"] = {
      Name = "117",
      TargetID = 117,
      LOC_Des = FLocText("TargetPickerCfgClient", "117_LOC_Des", ""),
      TargetName = "找HP绝对值最低的玩家",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_LowestHP.BP_TP_LowestHP"),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["118"] = {
      Name = "118",
      TargetID = 118,
      LOC_Des = FLocText("TargetPickerCfgClient", "118_LOC_Des", ""),
      TargetName = "校园Boss标记的单位（占位）",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":0,
            "Value":0,
            "ValueType":0
        }
    ]
}]],
      Sorters = [[
{
    "DISTANCE":
    {
        "bDescend":false
    }
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_KillChild.BP_TP_KillChild"),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["119"] = {
      Name = "119",
      TargetID = 119,
      LOC_Des = FLocText("TargetPickerCfgClient", "119_LOC_Des", ""),
      TargetName = "找所在路点指向夹角最小的目标",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_AITP_Group.BP_AITP_Group"),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["120"] = {
      Name = "120",
      TargetID = 120,
      LOC_Des = FLocText("TargetPickerCfgClient", "120_LOC_Des", ""),
      TargetName = "找所有与自身颜色相同的怪（除了boss）",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Team.Enemy.Boss"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_SameArmorTypeEnemy.BP_TP_SameArmorTypeEnemy"),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["121"] = {
      Name = "121",
      TargetID = 121,
      LOC_Des = FLocText("TargetPickerCfgClient", "121_LOC_Des", ""),
      TargetName = "选定仇恨最高，不交叉排序（功能挪服务器中，暂时随机",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_RandomPlayer.BP_TP_RandomPlayer"),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["122"] = {
      Name = "122",
      TargetID = 122,
      LOC_Des = FLocText("TargetPickerCfgClient", "122_LOC_Des", ""),
      TargetName = "以仇恨权重抽选1名玩家角色",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["123"] = {
      Name = "123",
      TargetID = 123,
      LOC_Des = FLocText("TargetPickerCfgClient", "123_LOC_Des", ""),
      TargetName = "选择目标周围紧邻的3个敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 3,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_Round.BP_TP_Round"),
      BP_Params = [[
{
"FilterDistance":310.0
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["124"] = {
      Name = "124",
      TargetID = 124,
      LOC_Des = FLocText("TargetPickerCfgClient", "124_LOC_Des", ""),
      TargetName = "随机选择1个敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{   
 "MESSORDER":
    {
		"bFromStart":true,
        "Num":100
    }
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["125"] = {
      Name = "125",
      TargetID = 125,
      LOC_Des = FLocText("TargetPickerCfgClient", "125_LOC_Des", ""),
      TargetName = "ATK最高的玩家角色",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":0,
            "Value":0,
            "ValueType":0
        }
    ]
}]],
      Sorters = [[
{
    "ATTRI":
    [
        {
            "Name": "ATK",
            "bDescend": true
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["126"] = {
      Name = "126",
      TargetID = 126,
      LOC_Des = FLocText("TargetPickerCfgClient", "126_LOC_Des", ""),
      TargetName = "所有怪物,除了自己",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["127"] = {
      Name = "127",
      TargetID = 127,
      LOC_Des = FLocText("TargetPickerCfgClient", "127_LOC_Des", ""),
      TargetName = "血量小于50%的普通怪物",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Team.Enemy.Elite",
        "Team.Enemy.Boss"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":2,
            "Value":0.5,
            "ValueType":1
        }
    ]
}]],
      Sorters = "",
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["128"] = {
      Name = "128",
      TargetID = 128,
      LOC_Des = FLocText("TargetPickerCfgClient", "128_LOC_Des", ""),
      TargetName = "队长",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {
        "Team.Player.Lead"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["129"] = {
      Name = "129",
      TargetID = 129,
      LOC_Des = FLocText("TargetPickerCfgClient", "129_LOC_Des", ""),
      TargetName = "怪物死亡爆炸伤害角色（最多3个）",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 3,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_Round.BP_TP_Round"),
      BP_Params = [[
{
"FilterDistance":310.0
}]],
      ServerScript = "",
      CanBeChange = 1
    },
    ["130"] = {
      Name = "130",
      TargetID = 130,
      LOC_Des = FLocText("TargetPickerCfgClient", "130_LOC_Des", ""),
      TargetName = "场上所有actor",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_AllChar.BP_TP_AllChar"),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["131"] = {
      Name = "131",
      TargetID = 131,
      LOC_Des = FLocText("TargetPickerCfgClient", "131_LOC_Des", ""),
      TargetName = "搜索ID为xx的怪物目标，王座立体声索怪用",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "MONSTER":
    [{
            "MonsterID": 13110101,
            "bIncludeBreak" : false
        }
    ]
}]],
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["132"] = {
      Name = "132",
      TargetID = 132,
      LOC_Des = FLocText("TargetPickerCfgClient", "132_LOC_Des", ""),
      TargetName = "搜索ID为xx的怪物目标，王座立体声索怪用",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "MONSTER":
    [{
            "MonsterID": 13120101,
            "bIncludeBreak" : false
        }
    ]
}]],
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["133"] = {
      Name = "133",
      TargetID = 133,
      LOC_Des = FLocText("TargetPickerCfgClient", "133_LOC_Des", ""),
      TargetName = "搜索ID为xx的怪物目标，王座立体声索怪用",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "MONSTER":
    [{
            "MonsterID": 13130101,
            "bIncludeBreak" : false
        }
    ]
}]],
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["134"] = {
      Name = "134",
      TargetID = 134,
      LOC_Des = FLocText("TargetPickerCfgClient", "134_LOC_Des", ""),
      TargetName = "Threat最高的玩家角色",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":0,
            "Value":0,
            "ValueType":0
        }
    ]
}]],
      Sorters = [[
{
    "ATTRI":
    [
        {
            "Name": "Threat",
            "bDescend": true
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["135"] = {
      Name = "135",
      TargetID = 135,
      LOC_Des = FLocText("TargetPickerCfgClient", "135_LOC_Des", ""),
      TargetName = "搜索莫里哀二阶段精英",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "MONSTER":
    [{
            "MonsterID": 132004,
            "bIncludeBreak" : false
        }
    ]
}]],
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["136"] = {
      Name = "136",
      TargetID = 136,
      LOC_Des = FLocText("TargetPickerCfgClient", "136_LOC_Des", ""),
      TargetName = "带有tag.SummonedGround的敌人（除了自己）",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "State.Enemy.SummonedGround"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["137"] = {
      Name = "137",
      TargetID = 137,
      LOC_Des = FLocText("TargetPickerCfgClient", "137_LOC_Des", ""),
      TargetName = "随机选择1个敌人（除了自己和精英怪）",
      TargetType = 0,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {},
      TagBlacklist = {
        "Team.Enemy.Elite"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{   
 "MESSORDER":
    {
		"bFromStart":true,
        "Num":0
    }
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["138"] = {
      Name = "138",
      TargetID = 138,
      LOC_Des = FLocText("TargetPickerCfgClient", "138_LOC_Des", ""),
      TargetName = "搜索boss类型",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_MonsterType.BP_TP_MonsterType"),
      BP_Params = [[
{
"AIFilterType":"AFType",
"AIType":"Boss"
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["139"] = {
      Name = "139",
      TargetID = 139,
      LOC_Des = FLocText("TargetPickerCfgClient", "139_LOC_Des", ""),
      TargetName = "所有怪物，除了boss",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Team.Enemy.Boss"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["140"] = {
      Name = "140",
      TargetID = 140,
      LOC_Des = FLocText("TargetPickerCfgClient", "140_LOC_Des", ""),
      TargetName = "带有tag.groupLink的敌人（除了自己）",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "State.AI.GroupLink"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["141"] = {
      Name = "141",
      TargetID = 141,
      LOC_Des = FLocText("TargetPickerCfgClient", "141_LOC_Des", ""),
      TargetName = "搜索elite类型6",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_MonsterType_Elite.BP_TP_MonsterType_Elite"),
      BP_Params = [[
{
"AIFilterType":"AFType",
"AIType":"Elite"
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["142"] = {
      Name = "142",
      TargetID = 142,
      LOC_Des = FLocText("TargetPickerCfgClient", "142_LOC_Des", ""),
      TargetName = "处于死亡状态的怪物",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_DeathMonster.BP_TP_DeathMonster"),
      BP_Params = [[
{
"AIFilterType":"AFTag",
"Tags":["State.Death"]
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["143"] = {
      Name = "143",
      TargetID = 143,
      LOC_Des = FLocText("TargetPickerCfgClient", "143_LOC_Des", ""),
      TargetName = "剧情关-玩家角色Nana",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {
        "TargetPicker.Char.Nana"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
 { "TAG":
    {
	"Tags":["TargetPicker.Char.Nana"],
        "bDescend":true
    }
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["144"] = {
      Name = "144",
      TargetID = 144,
      LOC_Des = FLocText("TargetPickerCfgClient", "144_LOC_Des", ""),
      TargetName = "剧情关-玩家角色ADD",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {
        "TargetPicker.Char.ADD"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
 { "TAG":
    {
	"Tags":["TargetPicker.Char.ADD"],
        "bDescend":true
    }
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["145"] = {
      Name = "145",
      TargetID = 145,
      LOC_Des = FLocText("TargetPickerCfgClient", "145_LOC_Des", ""),
      TargetName = "剧情关-玩家角色UC",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {
        "TargetPicker.Char.UC"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
 { "TAG":
    {
	"Tags":["TargetPicker.Char.UC"],
        "bDescend":true
    }
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["146"] = {
      Name = "146",
      TargetID = 146,
      LOC_Des = FLocText("TargetPickerCfgClient", "146_LOC_Des", ""),
      TargetName = "ATK最高的玩家角色不包含自己",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":0,
            "Value":0,
            "ValueType":0
        }
    ]
}]],
      Sorters = [[
{
    "ATTRI":
    [
        {
            "Name": "ATK",
            "bDescend": true
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["148"] = {
      Name = "148",
      TargetID = 148,
      LOC_Des = FLocText("TargetPickerCfgClient", "148_LOC_Des", ""),
      TargetName = "护盾最高的玩家",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Script/SMG.SMGTargetPicker_HightestShield"),
      BP_Params = "",
      ServerScript = "picker/highestshield.lua",
      CanBeChange = 1
    },
    ["149"] = {
      Name = "149",
      TargetID = 149,
      LOC_Des = FLocText("TargetPickerCfgClient", "149_LOC_Des", ""),
      TargetName = "怪物死亡爆炸炸到其他怪，最多4只",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 4,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_Explode.BP_TP_Explode"),
      BP_Params = [[
{
"FilterDistance":195
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["150"] = {
      Name = "150",
      TargetID = 150,
      LOC_Des = FLocText("TargetPickerCfgClient", "150_LOC_Des", ""),
      TargetName = "搜索ID为xx的怪物目标，\n放逐怪死亡时找所有被放逐者",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "MONSTER":
    [{
            "MonsterID": 142012,
            "bIncludeBreak" : true
        }
    ]
}]],
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["151"] = {
      Name = "151",
      TargetID = 151,
      LOC_Des = FLocText("TargetPickerCfgClient", "151_LOC_Des", ""),
      TargetName = "随机选择3个敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{   
 "MESSORDER":
    {
		"bFromStart":true,
        "Num":100
    }
}]],
      Num = 3,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["152"] = {
      Name = "152",
      TargetID = 152,
      LOC_Des = FLocText("TargetPickerCfgClient", "152_LOC_Des", ""),
      TargetName = "选择目标周围紧邻的3个敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 1,
      ShapeSize = 500.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 3,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["153"] = {
      Name = "153",
      TargetID = 153,
      LOC_Des = FLocText("TargetPickerCfgClient", "153_LOC_Des", ""),
      TargetName = "选择所有break状态的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "State.BPBreak"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["154"] = {
      Name = "154",
      TargetID = 154,
      LOC_Des = FLocText("TargetPickerCfgClient", "154_LOC_Des", ""),
      TargetName = "所有非击破状态的普通怪物",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "Team.Enemy.Common"
      },
      TagBlacklist = {
        "State.BPBreak"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["155"] = {
      Name = "155",
      TargetID = 155,
      LOC_Des = FLocText("TargetPickerCfgClient", "155_LOC_Des", ""),
      TargetName = "怪物死亡爆炸炸到其他怪，最多4只，距离更大",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Buff.Clear.Block"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 4,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_TP_Explode.BP_TP_Explode"),
      BP_Params = [[
{
"FilterDistance":300
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["156"] = {
      Name = "156",
      TargetID = 156,
      LOC_Des = FLocText("TargetPickerCfgClient", "156_LOC_Des", ""),
      TargetName = "选择离目标最近的3个敌人（测试）",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
 {
"DISTANCE":
    {
        "bDescend":false
    }
}]],
      Num = 3,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["157"] = {
      Name = "157",
      TargetID = 157,
      LOC_Des = FLocText("TargetPickerCfgClient", "157_LOC_Des", ""),
      TargetName = "选择上下左右相邻路点的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 4,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_AITP_DirectionWayID.BP_AITP_DirectionWayID"),
      BP_Params = [[
{
  "Directions": [
    "Up",
    "Down",
    "Left",
    "Right"
  ],
  "OffsetPos": 1,
  "bIncludeSelf": false
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["158"] = {
      Name = "158",
      TargetID = 158,
      LOC_Des = FLocText("TargetPickerCfgClient", "158_LOC_Des", ""),
      TargetName = "移动状态（带有Buff.Move的敌人",
      TargetType = 0,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {"Buff.Move"},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["159"] = {
      Name = "159",
      TargetID = 159,
      LOC_Des = FLocText("TargetPickerCfgClient", "159_LOC_Des", ""),
      TargetName = "选择自己和上方相邻路点的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_AITP_DirectionWayIDUP.BP_AITP_DirectionWayIDUP"),
      BP_Params = [[
{
  "Directions": [
    "Up"
  ],
  "OffsetPos": 1,
  "bIncludeSelf": true
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["160"] = {
      Name = "160",
      TargetID = 160,
      LOC_Des = FLocText("TargetPickerCfgClient", "160_LOC_Des", ""),
      TargetName = "选择上方相邻路点的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_AITP_DirectionWayIDUPOnly.BP_AITP_DirectionWayIDUPOnly"),
      BP_Params = [[
{
  "Directions": [
    "Up"
  ],
  "OffsetPos": 1,
  "bIncludeSelf": false
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["161"] = {
      Name = "161",
      TargetID = 161,
      LOC_Des = FLocText("TargetPickerCfgClient", "161_LOC_Des", ""),
      TargetName = "处于蓄力中的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "State.Charging"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["162"] = {
      Name = "162",
      TargetID = 162,
      LOC_Des = FLocText("TargetPickerCfgClient", "162_LOC_Des", ""),
      TargetName = "血量小于60%的玩家角色",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":2,
            "Value":0.6,
            "ValueType":1
        }
    ]
}]],
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["163"] = {
      Name = "163",
      TargetID = 163,
      LOC_Des = FLocText("TargetPickerCfgClient", "163_LOC_Des", ""),
      TargetName = "搜索通学路路灯",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "MONSTER":
    [{
            "MonsterID": 1002,
            "bIncludeBreak" : false
        }
    ]
}]],
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["164"] = {
      Name = "164",
      TargetID = 164,
      LOC_Des = FLocText("TargetPickerCfgClient", "164_LOC_Des", ""),
      TargetName = "搜索学海无涯黑板",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "MONSTER":
    [{
            "MonsterID": 1025,
            "bIncludeBreak" : false
        }
    ]
}]],
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["165"] = {
      Name = "165",
      TargetID = 165,
      LOC_Des = FLocText("TargetPickerCfgClient", "165_LOC_Des", ""),
      TargetName = "选择下方相邻路点的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_AITP_DirectionWayIDDownOnly.BP_AITP_DirectionWayIDDownOnly"),
      BP_Params = [[
{
  "Directions": [
    "Down"
  ],
  "OffsetPos": 1,
  "bIncludeSelf": false
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["166"] = {
      Name = "166",
      TargetID = 166,
      LOC_Des = FLocText("TargetPickerCfgClient", "166_LOC_Des", ""),
      TargetName = "选择附骨buff层数为3的玩家",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 4,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_AITP_BuffWithLayer.BP_AITP_BuffWithLayer"),
      BP_Params = [[
{
"BuffID":2000129,
"BuffLayer":3,
"CompareType":0
}]],
      ServerScript = "",
      CanBeChange = 1
    },
    ["167"] = {
      Name = "167",
      TargetID = 167,
      LOC_Des = FLocText("TargetPickerCfgClient", "167_LOC_Des", ""),
      TargetName = "ATK最高的玩家角色",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":0,
            "Value":0,
            "ValueType":0
        }
    ]
}]],
      Sorters = [[
{
    "ATTRI":
    [
        {
            "Name": "SHIELD",
            "bDescend": true
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["168"] = {
      Name = "168",
      TargetID = 168,
      LOC_Des = FLocText("TargetPickerCfgClient", "168_LOC_Des", ""),
      TargetName = "同时行动的其他敌人（除了自己",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "Skill.MonsterTeam"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["169"] = {
      Name = "169",
      TargetID = 169,
      LOC_Des = FLocText("TargetPickerCfgClient", "169_LOC_Des", ""),
      TargetName = "同时行动的所有敌人（包括自己",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "Skill.MonsterTeam"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["170"] = {
      Name = "170",
      TargetID = 170,
      LOC_Des = FLocText("TargetPickerCfgClient", "170_LOC_Des", ""),
      TargetName = "带有Mazecore的敌人（公交虫）",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "State.BossSpecial.MazeCore"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["171"] = {
      Name = "171",
      TargetID = 171,
      LOC_Des = FLocText("TargetPickerCfgClient", "171_LOC_Des", ""),
      TargetName = "无视immu随机选择1个common敌人",
      TargetType = 0,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {},
      TagBlacklist = {
        "Team.Enemy.Elite",
        "Team.Enemy.Boss"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{   
 "MESSORDER":
    {
		"bFromStart":true,
        "Num":0
    }
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["172"] = {
      Name = "172",
      TargetID = 172,
      LOC_Des = FLocText("TargetPickerCfgClient", "172_LOC_Des", ""),
      TargetName = "无视immu选择所有common敌人",
      TargetType = 0,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {},
      TagBlacklist = {
        "Team.Enemy.Elite",
        "Team.Enemy.Boss"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{   
 "MESSORDER":
    {
		"bFromStart":true,
        "Num":0
    }
}]],
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["173"] = {
      Name = "173",
      TargetID = 173,
      LOC_Des = FLocText("TargetPickerCfgClient", "173_LOC_Des", ""),
      TargetName = "无视immu选择所有boss敌人",
      TargetType = 0,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {
        "Team.Enemy.Boss"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{   
 "MESSORDER":
    {
		"bFromStart":true,
        "Num":0
    }
}]],
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["174"] = {
      Name = "174",
      TargetID = 174,
      LOC_Des = FLocText("TargetPickerCfgClient", "174_LOC_Des", ""),
      TargetName = "公交虫Boss_JK集火锁定",
      TargetType = 1,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {
        "State.BossSpecial.BusFocusATK"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["175"] = {
      Name = "175",
      TargetID = 175,
      LOC_Des = FLocText("TargetPickerCfgClient", "175_LOC_Des", ""),
      TargetName = "找HP最低的玩家角色（包含自己）",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Item.Projectile"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":0,
            "Value":0,
            "ValueType":0
        }
    ]
}]],
      Sorters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["176"] = {
      Name = "176",
      TargetID = 176,
      LOC_Des = FLocText("TargetPickerCfgClient", "176_LOC_Des", ""),
      TargetName = "带有Buff.Mark.Default（默认标记tag）的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "Buff.Mark.Default"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["177"] = {
      Name = "177",
      TargetID = 177,
      LOC_Des = FLocText("TargetPickerCfgClient", "177_LOC_Des", ""),
      TargetName = "无视immu随机选择1个没被击破的common敌人",
      TargetType = 0,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {},
      TagBlacklist = {
        "Team.Enemy.Elite",
        "Team.Enemy.Boss",
        "State.BPBreak"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{   
 "MESSORDER":
    {
		"bFromStart":true,
        "Num":0
    }
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["178"] = {
      Name = "178",
      TargetID = 178,
      LOC_Des = FLocText("TargetPickerCfgClient", "178_LOC_Des", ""),
      TargetName = "所有怪物,除了自己（无视immu）",
      TargetType = 0,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["179"] = {
      Name = "179",
      TargetID = 179,
      LOC_Des = FLocText("TargetPickerCfgClient", "179_LOC_Des", ""),
      TargetName = "以仇恨权重抽选1名玩家角色",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["180"] = {
      Name = "180",
      TargetID = 180,
      LOC_Des = FLocText("TargetPickerCfgClient", "180_LOC_Des", ""),
      TargetName = "以仇恨权重抽选2名玩家角色",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 2,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["181"] = {
      Name = "181",
      TargetID = 181,
      LOC_Des = FLocText("TargetPickerCfgClient", "181_LOC_Des", ""),
      TargetName = "以仇恨权重抽选3名玩家角色",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 3,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["182"] = {
      Name = "182",
      TargetID = 182,
      LOC_Des = FLocText("TargetPickerCfgClient", "182_LOC_Des", ""),
      TargetName = "作用于Boss自己（无视immu）",
      TargetType = 0,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {
        "Team.Enemy.Boss"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = [[
{
    "DISTANCE":
    {
        "bDescend":false
    }
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["184"] = {
      Name = "184",
      TargetID = 184,
      LOC_Des = FLocText("TargetPickerCfgClient", "184_LOC_Des", ""),
      TargetName = "满血的玩家角色",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":3,
            "Value":1,
            "ValueType":1
        }
    ]
}]],
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["185"] = {
      Name = "185",
      TargetID = 185,
      LOC_Des = FLocText("TargetPickerCfgClient", "185_LOC_Des", ""),
      TargetName = "带有tag.BreakWhale的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "MonsterState.BreakWhale"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["186"] = {
      Name = "186",
      TargetID = 186,
      LOC_Des = FLocText("TargetPickerCfgClient", "186_LOC_Des", ""),
      TargetName = "带有tag.WhaleDiveJellyfish的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "MonsterState.WhaleDiveJellyfish"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["187"] = {
      Name = "187",
      TargetID = 187,
      LOC_Des = FLocText("TargetPickerCfgClient", "187_LOC_Des", ""),
      TargetName = "选择拥有至少1层附骨buff的全体玩家",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 4,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_AITP_BuffWithLayer.BP_AITP_BuffWithLayer"),
      BP_Params = [[
{
  "BuffID": 2000129,
  "BuffLayer": 1,
  "CompareType": 5
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["188"] = {
      Name = "188",
      TargetID = 188,
      LOC_Des = FLocText("TargetPickerCfgClient", "188_LOC_Des", ""),
      TargetName = "血量小于30%的血量最少的怪物",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "TargetPicker.Immu",
        "State.HPLock"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":2,
            "Value":0.3,
            "ValueType":1
        }
    ]
}]],
      Sorters = [[
{
    "ATTRIPERCENT":
    [{
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["189"] = {
      Name = "189",
      TargetID = 189,
      LOC_Des = FLocText("TargetPickerCfgClient", "189_LOC_Des", ""),
      TargetName = "带有tag.BreakWhaleSummon的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "MonsterState.BreakWhaleSummon"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["190"] = {
      Name = "190",
      TargetID = 190,
      LOC_Des = FLocText("TargetPickerCfgClient", "190_LOC_Des", ""),
      TargetName = "鹿希尼亚炮击转火筛选用1,BREAK下血量最多的",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "State.BPBreak"
      },
      TagBlacklist = {
        "TargetPicker.Immu",
        "TargetPicker.Immu.IgnoreTeammate"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRI": [
        {
            "Name": "HP",
            "bDescend": true
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["191"] = {
      Name = "191",
      TargetID = 191,
      LOC_Des = FLocText("TargetPickerCfgClient", "191_LOC_Des", ""),
      TargetName = "鹿希尼亚炮击转火筛选用2,血量最多的",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "TargetPicker.Immu",
        "TargetPicker.Immu.IgnoreTeammate"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRI": [
        {
            "Name": "HP",
            "bDescend": true
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["192"] = {
      Name = "192",
      TargetID = 192,
      LOC_Des = FLocText("TargetPickerCfgClient", "192_LOC_Des", ""),
      TargetName = "纯随机",
      TargetType = 1,
      SelfTags = {
        "TargetPicker.IgnorePickImmu"
      },
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 1
    },
    ["193"] = {
      Name = "193",
      TargetID = 193,
      LOC_Des = FLocText("TargetPickerCfgClient", "193_LOC_Des", ""),
      TargetName = "选择自己和下方相邻路点的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_AITP_DirectionWayIDUP.BP_AITP_DirectionWayIDUP"),
      BP_Params = [[
{
  "Directions": [
    "Down"
  ],
  "OffsetPos": 1,
  "bIncludeSelf": true
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["194"] = {
      Name = "194",
      TargetID = 194,
      LOC_Des = FLocText("TargetPickerCfgClient", "194_LOC_Des", ""),
      TargetName = "选择自己和左方相邻路点的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_AITP_DirectionWayIDUP.BP_AITP_DirectionWayIDUP"),
      BP_Params = [[
{
  "Directions": [
    "Left"
  ],
  "OffsetPos": 1,
  "bIncludeSelf": true
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["195"] = {
      Name = "195",
      TargetID = 195,
      LOC_Des = FLocText("TargetPickerCfgClient", "195_LOC_Des", ""),
      TargetName = "选择自己和右方相邻路点的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass("/Game/SMG/Core/Ability/TargetPicker/BP_AITP_DirectionWayIDUP.BP_AITP_DirectionWayIDUP"),
      BP_Params = [[
{
  "Directions": [
    "Right"
  ],
  "OffsetPos": 1,
  "bIncludeSelf": true
}]],
      ServerScript = "",
      CanBeChange = 0
    },
    ["196"] = {
      Name = "196",
      TargetID = 196,
      LOC_Des = FLocText("TargetPickerCfgClient", "196_LOC_Des", ""),
      TargetName = "带有Skill.MonsterTeam的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "Skill.MonsterTeam"
      },
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["200"] = {
      Name = "200",
      TargetID = 200,
      LOC_Des = FLocText("TargetPickerCfgClient", "200_LOC_Des", ""),
      TargetName = "角色AI索敌专用",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Buff.SkillPickImmu"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRIPERCENT":
    [
        {
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["1010101"] = {
      Name = "1010101",
      TargetID = 1010101,
      LOC_Des = FLocText("TargetPickerCfgClient", "1010101_LOC_Des", ""),
      TargetName = "暂时替代威胁值最大怪物\nATK和HP双排序",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = [[
{
    "ATTRI":
    [
        {
            "Name": "ATK",
            "bDescend": true
        },
        {
            "Name": "HP",
            "bDescend": true
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["1020101"] = {
      Name = "1020101",
      TargetID = 1020101,
      LOC_Des = FLocText("TargetPickerCfgClient", "1020101_LOC_Des", ""),
      TargetName = "找10个离自己最近的AI",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = [[
{
    "DISTANCE":
    {
        "bDescend":false
    }
}]],
      Num = 10,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["1020103"] = {
      Name = "1020103",
      TargetID = 1020103,
      LOC_Des = FLocText("TargetPickerCfgClient", "1020103_LOC_Des", ""),
      TargetName = "找1个敌人和450范围内最近的另一个敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 450.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = [[
{
    "DISTANCE":
    {
        "bDescend":false
    }
}]],
      Num = 2,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["1020201"] = {
      Name = "1020201",
      TargetID = 1020201,
      LOC_Des = FLocText("TargetPickerCfgClient", "1020201_LOC_Des", ""),
      TargetName = "400范围的AI",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 1,
      ShapeSize = 400.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["1070301"] = {
      Name = "1070301",
      TargetID = 1070301,
      LOC_Des = FLocText("TargetPickerCfgClient", "1070301_LOC_Des", ""),
      TargetName = "佐拉雷霆连载\n范围以内离自己最近的3个AI",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 1,
      ShapeSize = 20000.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = [[
{     "BUFF":
    {
        "Whitelist":[1070101]
    }
}]],
      Sorters = [[
{
    "DISTANCE":
    {
        "bDescend":false
    }
}]],
      Num = 3,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["1070402"] = {
      Name = "1070402",
      TargetID = 1070402,
      LOC_Des = FLocText("TargetPickerCfgClient", "1070402_LOC_Des", ""),
      TargetName = "佐拉雷霆连载\n范围以内离自己最近的2个怪",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 1,
      ShapeSize = 20000.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = [[
{
    "DISTANCE":
    {
        "bDescend":false
    }
}]],
      Num = 2,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900000"] = {
      Name = "900000",
      TargetID = 900000,
      LOC_Des = FLocText("TargetPickerCfgClient", "900000_LOC_Des", ""),
      TargetName = "100以内离自己最远的AI",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 1,
      ShapeSize = 100.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = [[
{
    "DISTANCE":
    {
        "bDescend":true
    }
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900001"] = {
      Name = "900001",
      TargetID = 900001,
      LOC_Des = FLocText("TargetPickerCfgClient", "900001_LOC_Des", ""),
      TargetName = "400范围;\nHP大于100 SP小于20%;的AI",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 1,
      ShapeSize = 400.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = [[
{
    "ATTRI":
    [
        {
            "Name": "HP",
            "Compare":0,
            "Value":100,
            "ValueType":0
        },
        {
            "Name": "SP",
            "Compare":1,
            "Value":0.2,
            "ValueType":1
        }
    ]
}]],
      Sorters = "",
      Num = 0,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900002"] = {
      Name = "900002",
      TargetID = 900002,
      LOC_Des = FLocText("TargetPickerCfgClient", "900002_LOC_Des", ""),
      TargetName = "nana技能",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Item.Projectile",
        "Team.Enemy.BodyPart"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRI":
    [{
            "Name": "ATK",
            "bDescend": false
        }
    ]
}]],
      Num = 3,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900003"] = {
      Name = "900003",
      TargetID = 900003,
      LOC_Des = FLocText("TargetPickerCfgClient", "900003_LOC_Des", ""),
      TargetName = "nana技能召唤星星索敌",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Item.Summon"
      },
      ShapeType = 1,
      ShapeSize = 0.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = "",
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900004"] = {
      Name = "900004",
      TargetID = 900004,
      LOC_Des = FLocText("TargetPickerCfgClient", "900004_LOC_Des", ""),
      TargetName = "许愿星子技能回血",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRIPERCENT":
    [{
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900005"] = {
      Name = "900005",
      TargetID = 900005,
      LOC_Des = FLocText("TargetPickerCfgClient", "900005_LOC_Des", ""),
      TargetName = "血量最少的怪",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Item.Projectile"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRIPERCENT":
    [{
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900006"] = {
      Name = "900006",
      TargetID = 900006,
      LOC_Des = FLocText("TargetPickerCfgClient", "900006_LOC_Des", ""),
      TargetName = "攻击力最高的怪",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRI":
    [{
            "Name": "ATK",
            "bDescend": true
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900007"] = {
      Name = "900007",
      TargetID = 900007,
      LOC_Des = FLocText("TargetPickerCfgClient", "900007_LOC_Des", ""),
      TargetName = "伤害通道关联技能选择附近怪物进行关联",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 1,
      ShapeSize = 20000.0,
      Offset = {
        0.0,
        0.0,
        0.0
      },
      Filters = "",
      Sorters = [[
{
    "DISTANCE":
    {
        "bDescend":false
    }
}]],
      Num = 4,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900008"] = {
      Name = "900008",
      TargetID = 900008,
      LOC_Des = FLocText("TargetPickerCfgClient", "900008_LOC_Des", ""),
      TargetName = "血量比例最少的队友",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRIPERCENT":
    [{
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900009"] = {
      Name = "900009",
      TargetID = 900009,
      LOC_Des = FLocText("TargetPickerCfgClient", "900009_LOC_Des", ""),
      TargetName = "血量最少的队友",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRI":
    [{
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900010"] = {
      Name = "900010",
      TargetID = 900010,
      LOC_Des = FLocText("TargetPickerCfgClient", "900010_LOC_Des", ""),
      TargetName = "血量百分比最少的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRIPERCENT":
    [{
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900011"] = {
      Name = "900011",
      TargetID = 900011,
      LOC_Des = FLocText("TargetPickerCfgClient", "900011_LOC_Des", ""),
      TargetName = "亚纪子特殊开火用（敌人血量由低到高排序）",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRIPERCENT":
    [{
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900012"] = {
      Name = "900012",
      TargetID = 900012,
      LOC_Des = FLocText("TargetPickerCfgClient", "900012_LOC_Des", ""),
      TargetName = "玩家队伍血量比例最少的(包括自己)",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRIPERCENT":
    [{
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900013"] = {
      Name = "900013",
      TargetID = 900013,
      LOC_Des = FLocText("TargetPickerCfgClient", "900013_LOC_Des", ""),
      TargetName = "血量最多的怪",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Item.Projectile",
        "TargetPicker.Immu"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRI":
    [{
            "Name": "HP",
            "bDescend": true
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900014"] = {
      Name = "900014",
      TargetID = 900014,
      LOC_Des = FLocText("TargetPickerCfgClient", "900014_LOC_Des", ""),
      TargetName = "血量最少的怪（剔除自己）",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Item.Projectile"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRIPERCENT":
    [{
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 1,
      bRemoveSelf = true,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900015"] = {
      Name = "900015",
      TargetID = 900015,
      LOC_Des = FLocText("TargetPickerCfgClient", "900015_LOC_Des", ""),
      TargetName = "按照行列获取敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = [[
{
"FindColumn":true
}]],
      ServerScript = "picker/MonsterRowCol.lua",
      CanBeChange = 0
    },
    ["900016"] = {
      Name = "900016",
      TargetID = 900016,
      LOC_Des = FLocText("TargetPickerCfgClient", "900016_LOC_Des", ""),
      TargetName = "获取Bp最大或最小的敌人",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {
        "Item.Projectile",
        "TargetPicker.Immu"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = "",
      Num = 1,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = [[
{
"bFindMost":true
}]],
      ServerScript = "picker/FilterBpBreak.lua",
      CanBeChange = 0
    },
    ["900017"] = {
      Name = "900017",
      TargetID = 900017,
      LOC_Des = FLocText("TargetPickerCfgClient", "900017_LOC_Des", ""),
      TargetName = "血量比例最少的2名rider--娜娜小技能用",
      TargetType = 1,
      SelfTags = {},
      TagWhitelist = {},
      TagBlacklist = {},
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRIPERCENT":
    [{
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 2,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    },
    ["900018"] = {
      Name = "900018",
      TargetID = 900018,
      LOC_Des = FLocText("TargetPickerCfgClient", "900018_LOC_Des", ""),
      TargetName = "穿透用，击破状态下+血量百分比递增的怪物列表",
      TargetType = 0,
      SelfTags = {},
      TagWhitelist = {
        "State.BPBreak"
      },
      TagBlacklist = {
        "Item.Projectile",
        "TargetPicker.Immu",
        "TargetPicker.Immu.IgnoreTeammate"
      },
      ShapeType = 0,
      ShapeSize = 0.0,
      Offset = {},
      Filters = "",
      Sorters = [[
{
    "ATTRIPERCENT":
    [{
            "Name": "HP",
            "bDescend": false
        }
    ]
}]],
      Num = 0,
      bRemoveSelf = false,
      BP_Path = FGameAssetClass(""),
      BP_Params = "",
      ServerScript = "",
      CanBeChange = 0
    }
  }
}
