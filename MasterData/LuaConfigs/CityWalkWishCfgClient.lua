local FLocText = UE.FLocText
return {
  count = 8,
  rows = {
    ["101"] = {
      Name = "101",
      ID = 101,
      Type = 1,
      CD = 2,
      Param1 = 200,
      Param2 = 0,
      LOC_Desc = FLocText("CityWalkWishCfgClient", "101_LOC_Desc", "在本次邂逅中，获得%d约会积分。"),
      WishParam = {
        {
          Stage = 1,
          Param1 = 200,
          Param2 = 0
        },
        {
          Stage = 2,
          Param1 = 300,
          Param2 = 0
        },
        {
          Stage = 3,
          Param1 = 400,
          Param2 = 0
        }
      }
    },
    ["102"] = {
      Name = "102",
      ID = 102,
      Type = 2,
      CD = 2,
      Param1 = 60,
      Param2 = 0,
      LOC_Desc = FLocText("CityWalkWishCfgClient", "102_LOC_Desc", "在本次邂逅中，累计消耗%d点精力。"),
      WishParam = {
        {
          Stage = 1,
          Param1 = 60,
          Param2 = 0
        },
        {
          Stage = 2,
          Param1 = 90,
          Param2 = 0
        },
        {
          Stage = 3,
          Param1 = 120,
          Param2 = 0
        }
      }
    },
    ["103"] = {
      Name = "103",
      ID = 103,
      Type = 3,
      CD = 2,
      Param1 = 30,
      Param2 = 0,
      LOC_Desc = FLocText("CityWalkWishCfgClient", "103_LOC_Desc", "在本次邂逅中，不选择基础得分高于%d的选项。"),
      WishParam = {}
    },
    ["104"] = {
      Name = "104",
      ID = 104,
      Type = 4,
      CD = 2,
      Param1 = 2,
      Param2 = 0,
      LOC_Desc = FLocText("CityWalkWishCfgClient", "104_LOC_Desc", "在本次邂逅中，使任一心之容器的等级提高%d级。"),
      WishParam = {
        {
          Stage = 1,
          Param1 = 2,
          Param2 = 0
        },
        {
          Stage = 2,
          Param1 = 2,
          Param2 = 0
        },
        {
          Stage = 3,
          Param1 = 2,
          Param2 = 0
        }
      }
    },
    ["105"] = {
      Name = "105",
      ID = 105,
      Type = 5,
      CD = 2,
      Param1 = 2,
      Param2 = 0,
      LOC_Desc = FLocText("CityWalkWishCfgClient", "105_LOC_Desc", "在本次邂逅中，替换%d次灵感牌。"),
      WishParam = {
        {
          Stage = 2,
          Param1 = 2,
          Param2 = 0
        },
        {
          Stage = 3,
          Param1 = 2,
          Param2 = 0
        }
      }
    },
    ["106"] = {
      Name = "106",
      ID = 106,
      Type = 6,
      CD = 2,
      Param1 = 1,
      Param2 = 0,
      LOC_Desc = FLocText("CityWalkWishCfgClient", "106_LOC_Desc", "在本次邂逅中，放弃%d次奖励。"),
      WishParam = {
        {
          Stage = 2,
          Param1 = 1,
          Param2 = 0
        },
        {
          Stage = 3,
          Param1 = 1,
          Param2 = 0
        }
      }
    },
    ["107"] = {
      Name = "107",
      ID = 107,
      Type = 7,
      CD = 2,
      Param1 = 0,
      Param2 = 0,
      LOC_Desc = FLocText("CityWalkWishCfgClient", "107_LOC_Desc", "在本次邂逅中，未进入Fever状态。"),
      WishParam = {
        {
          Stage = 1,
          Param1 = 0,
          Param2 = 0
        },
        {
          Stage = 2,
          Param1 = 0,
          Param2 = 0
        },
        {
          Stage = 3,
          Param1 = 0,
          Param2 = 0
        }
      }
    },
    ["109"] = {
      Name = "109",
      ID = 109,
      Type = 8,
      CD = 2,
      Param1 = 14,
      Param2 = 0,
      LOC_Desc = FLocText("CityWalkWishCfgClient", "109_LOC_Desc", "在本次邂逅中，不选择精力消耗高于%d的选项。"),
      WishParam = {
        {
          Stage = 1,
          Param1 = 14,
          Param2 = 0
        },
        {
          Stage = 2,
          Param1 = 21,
          Param2 = 0
        },
        {
          Stage = 3,
          Param1 = 28,
          Param2 = 0
        }
      }
    }
  }
}
