local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 34,
  rows = {
    ["11"] = {
      Name = "11",
      ID = 11,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "11_LOC_Name", "初见礼"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "11_LOC_Desc", "游戏开始时，获得一个随机心札。"),
      SkillId = 50011,
      Type = 3,
      Cost = 1,
      Prerequisites = {},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_01.T_Dynamic_Image_Talent_01")
    },
    ["21"] = {
      Name = "21",
      ID = 21,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "21_LOC_Name", "小额预算"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "21_LOC_Desc", "初始{{Icon:Gold}}提高{{Effect[0].Param1}}。"),
      SkillId = 50021,
      Type = 1,
      Cost = 1,
      Prerequisites = {11},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_09.T_Dynamic_Image_Talent_09")
    },
    ["22"] = {
      Name = "22",
      ID = 22,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "22_LOC_Name", "默契"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "22_LOC_Desc", "初始{{Icon:DialLv}}提高{{Effect[0].Param1}}。"),
      SkillId = 50022,
      Type = 1,
      Cost = 1,
      Prerequisites = {11},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_05.T_Dynamic_Image_Talent_05")
    },
    ["23"] = {
      Name = "23",
      ID = 23,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "23_LOC_Name", "印象分"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "23_LOC_Desc", "得分率+{{Effect[0].Param1|pct}}。"),
      SkillId = 50023,
      Type = 1,
      Cost = 1,
      Prerequisites = {11},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_013.T_Dynamic_Image_Talent_013")
    },
    ["24"] = {
      Name = "24",
      ID = 24,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "24_LOC_Name", "小额预算"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "24_LOC_Desc", "初始{{Icon:Gold}}提高{{Effect[0].Param1}}。"),
      SkillId = 50024,
      Type = 1,
      Cost = 1,
      Prerequisites = {11},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_09.T_Dynamic_Image_Talent_09")
    },
    ["25"] = {
      Name = "25",
      ID = 25,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "25_LOC_Name", "默契"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "25_LOC_Desc", "初始{{Icon:DialLv}}提高{{Effect[0].Param1}}。"),
      SkillId = 50025,
      Type = 1,
      Cost = 1,
      Prerequisites = {11},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_05.T_Dynamic_Image_Talent_05")
    },
    ["26"] = {
      Name = "26",
      ID = 26,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "26_LOC_Name", "印象分"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "26_LOC_Desc", "得分率+{{Effect[0].Param1|pct}}。"),
      SkillId = 50026,
      Type = 1,
      Cost = 1,
      Prerequisites = {11},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_013.T_Dynamic_Image_Talent_013")
    },
    ["31"] = {
      Name = "31",
      ID = 31,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "31_LOC_Name", "悉心"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "31_LOC_Desc", "获得{{Effect[0].Param2}}次重置奖励的机会。"),
      SkillId = 50031,
      Type = 2,
      Cost = 3,
      Prerequisites = {
        21,
        22,
        23
      },
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_08.T_Dynamic_Image_Talent_08")
    },
    ["32"] = {
      Name = "32",
      ID = 32,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "32_LOC_Name", "悉心"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "32_LOC_Desc", "获得{{Effect[0].Param2}}次重置奖励的机会。"),
      SkillId = 50032,
      Type = 2,
      Cost = 3,
      Prerequisites = {
        24,
        25,
        26
      },
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_08.T_Dynamic_Image_Talent_08")
    },
    ["41"] = {
      Name = "41",
      ID = 41,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "41_LOC_Name", "勇气"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "41_LOC_Desc", "初始{{Icon:Heart}}上限提高{{Effect[0].Param1}}点。"),
      SkillId = 50041,
      Type = 2,
      Cost = 3,
      Prerequisites = {31},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_014.T_Dynamic_Image_Talent_014")
    },
    ["42"] = {
      Name = "42",
      ID = 42,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "42_LOC_Name", "小额预算"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "42_LOC_Desc", "初始{{Icon:Gold}}提高{{Effect[0].Param1}}。"),
      SkillId = 50042,
      Type = 1,
      Cost = 1,
      Prerequisites = {31},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_09.T_Dynamic_Image_Talent_09")
    },
    ["43"] = {
      Name = "43",
      ID = 43,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "43_LOC_Name", "默契"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "43_LOC_Desc", "初始{{Icon:DialLv}}提高{{Effect[0].Param1}}。"),
      SkillId = 50043,
      Type = 1,
      Cost = 1,
      Prerequisites = {31},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_05.T_Dynamic_Image_Talent_05")
    },
    ["44"] = {
      Name = "44",
      ID = 44,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "44_LOC_Name", "惊喜礼"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "44_LOC_Desc", "进入第{{Effect[0].Param1}}个邂逅行程时，获得一次心札奖励。"),
      SkillId = 50044,
      Type = 3,
      Cost = 5,
      Prerequisites = {31, 32},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_03.T_Dynamic_Image_Talent_03")
    },
    ["45"] = {
      Name = "45",
      ID = 45,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "45_LOC_Name", "印象分"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "45_LOC_Desc", "得分率+{{Effect[0].Param1|pct}}。"),
      SkillId = 50045,
      Type = 1,
      Cost = 1,
      Prerequisites = {32},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_013.T_Dynamic_Image_Talent_013")
    },
    ["46"] = {
      Name = "46",
      ID = 46,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "46_LOC_Name", "小额预算"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "46_LOC_Desc", "初始{{Icon:Gold}}提高{{Effect[0].Param1}}。"),
      SkillId = 50046,
      Type = 1,
      Cost = 1,
      Prerequisites = {32},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_09.T_Dynamic_Image_Talent_09")
    },
    ["47"] = {
      Name = "47",
      ID = 47,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "47_LOC_Name", "勇气"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "47_LOC_Desc", "初始{{Icon:Heart}}上限提高{{Effect[0].Param1}}点。"),
      SkillId = 50047,
      Type = 2,
      Cost = 3,
      Prerequisites = {32},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_014.T_Dynamic_Image_Talent_014")
    },
    ["51"] = {
      Name = "51",
      ID = 51,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "51_LOC_Name", "默契"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "51_LOC_Desc", "初始{{Icon:DialLv}}提高{{Effect[0].Param1}}。"),
      SkillId = 50051,
      Type = 1,
      Cost = 1,
      Prerequisites = {42},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_05.T_Dynamic_Image_Talent_05")
    },
    ["52"] = {
      Name = "52",
      ID = 52,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "52_LOC_Name", "小额预算"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "52_LOC_Desc", "初始{{Icon:Gold}}提高{{Effect[0].Param1}}。"),
      SkillId = 50052,
      Type = 1,
      Cost = 1,
      Prerequisites = {42, 43},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_09.T_Dynamic_Image_Talent_09")
    },
    ["53"] = {
      Name = "53",
      ID = 53,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "53_LOC_Name", "印象分"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "53_LOC_Desc", "得分率+{{Effect[0].Param1|pct}}。"),
      SkillId = 50053,
      Type = 1,
      Cost = 1,
      Prerequisites = {43},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_013.T_Dynamic_Image_Talent_013")
    },
    ["54"] = {
      Name = "54",
      ID = 54,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "54_LOC_Name", "默契"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "54_LOC_Desc", "初始{{Icon:DialLv}}提高{{Effect[0].Param1}}。"),
      SkillId = 50054,
      Type = 1,
      Cost = 1,
      Prerequisites = {45},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_05.T_Dynamic_Image_Talent_05")
    },
    ["55"] = {
      Name = "55",
      ID = 55,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "55_LOC_Name", "小额预算"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "55_LOC_Desc", "初始{{Icon:Gold}}提高{{Effect[0].Param1}}。"),
      SkillId = 50055,
      Type = 1,
      Cost = 1,
      Prerequisites = {45, 46},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_09.T_Dynamic_Image_Talent_09")
    },
    ["56"] = {
      Name = "56",
      ID = 56,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "56_LOC_Name", "印象分"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "56_LOC_Desc", "得分率+{{Effect[0].Param1|pct}}。"),
      SkillId = 50056,
      Type = 1,
      Cost = 1,
      Prerequisites = {46},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_013.T_Dynamic_Image_Talent_013")
    },
    ["61"] = {
      Name = "61",
      ID = 61,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "61_LOC_Name", "印象分"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "61_LOC_Desc", "得分率+{{Effect[0].Param1|pct}}。"),
      SkillId = 50061,
      Type = 1,
      Cost = 1,
      Prerequisites = {51},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_013.T_Dynamic_Image_Talent_013")
    },
    ["62"] = {
      Name = "62",
      ID = 62,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "62_LOC_Name", "幸运顾客"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "62_LOC_Desc", "首次进入购物行程时，获得{{Effect[0].Param1}}{{Icon:Gold}}。"),
      SkillId = 50062,
      Type = 2,
      Cost = 5,
      Prerequisites = {51, 52},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_011.T_Dynamic_Image_Talent_011")
    },
    ["63"] = {
      Name = "63",
      ID = 63,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "63_LOC_Name", "默契"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "63_LOC_Desc", "初始{{Icon:DialLv}}提高{{Effect[0].Param1}}。"),
      SkillId = 50063,
      Type = 1,
      Cost = 1,
      Prerequisites = {52},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_05.T_Dynamic_Image_Talent_05")
    },
    ["64"] = {
      Name = "64",
      ID = 64,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "64_LOC_Name", "小额预算"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "64_LOC_Desc", "初始{{Icon:Gold}}提高{{Effect[0].Param1}}。"),
      SkillId = 50064,
      Type = 1,
      Cost = 1,
      Prerequisites = {53},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_09.T_Dynamic_Image_Talent_09")
    },
    ["65"] = {
      Name = "65",
      ID = 65,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "65_LOC_Name", "佳境"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "65_LOC_Desc", "{{Icon:DialLv}}首次达到{{Effect[0].Param1}}/{{Effect[0].Param2}}级时，额外获得一次特别赠礼。"),
      SkillId = 50065,
      Type = 2,
      Cost = 5,
      Prerequisites = {53, 54},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_02.T_Dynamic_Image_Talent_02")
    },
    ["66"] = {
      Name = "66",
      ID = 66,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "66_LOC_Name", "印象分"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "66_LOC_Desc", "得分率+{{Effect[0].Param1|pct}}。"),
      SkillId = 50066,
      Type = 1,
      Cost = 1,
      Prerequisites = {54},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_013.T_Dynamic_Image_Talent_013")
    },
    ["67"] = {
      Name = "67",
      ID = 67,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "67_LOC_Name", "默契"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "67_LOC_Desc", "初始{{Icon:DialLv}}提高{{Effect[0].Param1}}。"),
      SkillId = 50067,
      Type = 1,
      Cost = 1,
      Prerequisites = {55},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_05.T_Dynamic_Image_Talent_05")
    },
    ["68"] = {
      Name = "68",
      ID = 68,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "68_LOC_Name", "探寻"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "68_LOC_Desc", "珍稀奖品的出现概率提升。"),
      SkillId = 50068,
      Type = 2,
      Cost = 5,
      Prerequisites = {55, 56},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_07.T_Dynamic_Image_Talent_07")
    },
    ["69"] = {
      Name = "69",
      ID = 69,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "69_LOC_Name", "小额预算"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "69_LOC_Desc", "初始{{Icon:Gold}}提高{{Effect[0].Param1}}。"),
      SkillId = 50069,
      Type = 1,
      Cost = 1,
      Prerequisites = {56},
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_09.T_Dynamic_Image_Talent_09")
    },
    ["71"] = {
      Name = "71",
      ID = 71,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "71_LOC_Name", "一期一会"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "71_LOC_Desc", "首次使某个心札栏位提升至Lv.3时，该栏位会再提升1级。\n使用该栏位中的心札时，额外获得{{Effect[0].Param3|pct}}{{Icon:DialLv}}的得分。"),
      SkillId = 50071,
      Type = 3,
      Cost = 7,
      Prerequisites = {
        61,
        62,
        63
      },
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_012.T_Dynamic_Image_Talent_012")
    },
    ["72"] = {
      Name = "72",
      ID = 72,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "72_LOC_Name", "首因效应"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "72_LOC_Desc", "每个邂逅行程的首次目标直接获得{{Effect[0].Param1|pct}}的目标得分。"),
      SkillId = 50072,
      Type = 3,
      Cost = 7,
      Prerequisites = {
        64,
        65,
        66
      },
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_06.T_Dynamic_Image_Talent_06")
    },
    ["73"] = {
      Name = "73",
      ID = 73,
      LOC_Name = FLocText("WheelWalkTalentCfgClient", "73_LOC_Name", "心动回响"),
      LOC_Desc = FLocText("WheelWalkTalentCfgClient", "73_LOC_Desc", "每完成3次顶阶目标，获得{{Icon:StaminaTemp}}。"),
      SkillId = 50073,
      Type = 3,
      Cost = 7,
      Prerequisites = {
        67,
        68,
        69
      },
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Talent/T_Dynamic_Image_Talent_010.T_Dynamic_Image_Talent_010")
    }
  }
}
