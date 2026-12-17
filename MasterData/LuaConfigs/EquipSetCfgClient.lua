local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 25,
  rows = {
    ["101"] = {
      Name = "101",
      ID = 101,
      LOC_Name = FLocText("EquipSetCfgClient", "101_LOC_Name", "无梦少女"),
      LOC_Desc = FLocText("EquipSetCfgClient", "101_LOC_Desc", "马尔马拉230年出品的《无梦少女》收藏套装，内部发行版。\n由加里宁创作，径长58，讲述了某一位人造人少女的故事。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_101_1.MI_Equip_S_101_1"),
      Career = 1,
      SourceIDList = {70004},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1011,
          LOC_Desc = FLocText("EquipSetCfgClient", "101_EquipSet_Index0_LOC_Desc", "护盾效率提高<Chara_Pink_Regular_20>^C_10%^</>")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "101_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2203100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "101_EquipCharEffectSet_Index0_LOC_Desc", "装备者为友方角色添加护盾时，还会为目标施加【祝福】。\n【祝福】：处于该护盾保护下的角色每5秒恢复基于装备者最大生命值<Chara_Pink_Regular_20>^C_1.9%^</>的生命值。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "101_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["102"] = {
      Name = "102",
      ID = 102,
      LOC_Name = FLocText("EquipSetCfgClient", "102_LOC_Name", "怵惕御使"),
      LOC_Desc = FLocText("EquipSetCfgClient", "102_LOC_Desc", "卯酉线233年出品的《碎浪御使》收藏套装，236年升级复刻版。\n由贺六浑设计，径长42，讲述了历史长河中某一位被称为“特使”的卡蕾多故事。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_102_1.MI_Equip_S_102_1"),
      Career = 2,
      SourceIDList = {70002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1021,
          LOC_Desc = FLocText("EquipSetCfgClient", "102_EquipSet_Index0_LOC_Desc", "攻击力提高<Chara_Pink_Regular_20>^C_10%^</>")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "102_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2211100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "102_EquipCharEffectSet_Index0_LOC_Desc", "装备者总攻期间时伤害提高<Chara_Pink_Regular_20>^C_13%^</>，总攻持续时间每经过<Chara_Pink_Regular_20>^C_1^</>秒，伤害额外提高<Chara_Pink_Regular_20>^C_2%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "102_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["103"] = {
      Name = "103",
      ID = 103,
      LOC_Name = FLocText("EquipSetCfgClient", "103_LOC_Name", "万星行者"),
      LOC_Desc = FLocText("EquipSetCfgClient", "103_LOC_Desc", "大冢文创212年出品的《万星行者》收藏套装，232年作者纪念版。\n作品选取自211年少年绘画比赛特等奖，由加里宁（时年11岁）创作，径长58。讲述了古代卡蕾多的故事。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_103_1.MI_Equip_S_103_1"),
      Career = 3,
      SourceIDList = {70001},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1031,
          LOC_Desc = FLocText("EquipSetCfgClient", "103_EquipSet_Index0_LOC_Desc", "攻击力提高<Chara_Pink_Regular_20>^C_10%^</>")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "103_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2209100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "103_EquipCharEffectSet_Index0_LOC_Desc", "装备者对目标造成伤害时，目标每有^C_1^个减益效果，对其造成伤害提高<Chara_Pink_Regular_20>^C_3%^</>，最大计算<Chara_Pink_Regular_20>^C_8^</>个减益效果。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "103_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["104"] = {
      Name = "104",
      ID = 104,
      LOC_Name = FLocText("EquipSetCfgClient", "104_LOC_Name", "孤塔来客"),
      LOC_Desc = FLocText("EquipSetCfgClient", "104_LOC_Desc", "大冢文创224年出品的《孤塔来客》收藏套装，中央北区地域限定版。\n柄图翻自“末日钟”作品，径长58，讲述了第一次工程师内乱的故事。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_104_1.MI_Equip_S_104_1"),
      Career = 3,
      SourceIDList = {70005},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1041,
          LOC_Desc = FLocText("EquipSetCfgClient", "104_EquipSet_Index0_LOC_Desc", "生命值上限提高<Chara_Pink_Regular_20>^C_10%^</>")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "104_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2206100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "104_EquipCharEffectSet_Index0_LOC_Desc", "装备者释放绝技后全体友方角色暴击率提高<Chara_Pink_Regular_20>^C_16%^</>，持续<Chara_Pink_Regular_20>^C_15^</>秒。该效果无法叠加。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "104_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["105"] = {
      Name = "105",
      ID = 105,
      LOC_Name = FLocText("EquipSetCfgClient", "105_LOC_Name", "弃刃游侠"),
      LOC_Desc = FLocText("EquipSetCfgClient", "105_LOC_Desc", "马尔马拉226年出品的《弃刃游侠》收藏套装，231年第三次发行版。\n由青年设计师加里宁绘制，径长58，讲述了历史上某一位被称为“队长”的卡蕾多故事。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_105_1.MI_Equip_S_105_1"),
      Career = 2,
      SourceIDList = {70002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1051,
          LOC_Desc = FLocText("EquipSetCfgClient", "105_EquipSet_Index0_LOC_Desc", "生命值上限提高<Chara_Pink_Regular_20>^C_10%^</>")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "105_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2210100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "105_EquipCharEffectSet_Index0_LOC_Desc", "装备者为目标添加减益效果时，使自身获得^C_1^层【吞噬】。\n【吞噬】：最大叠加6层，满层时自动触发。使全队获得^C_1^层【爆发印记】。使全队其他队员下一次特技或绝技造成伤害提高<Chara_Pink_Regular_20>^C_33%^</>。该效果无法叠加。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "105_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["106"] = {
      Name = "106",
      ID = 106,
      LOC_Name = FLocText("EquipSetCfgClient", "106_LOC_Name", "寻香机巧"),
      LOC_Desc = FLocText("EquipSetCfgClient", "106_LOC_Desc", "马尔马拉229年出品的《寻香机巧》收藏套装，首发限定版。\n由设计师贺六浑供稿，径长58，讲述了卡蕾多机车研发早期的故事。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_106_1.MI_Equip_S_106_1"),
      Career = 2,
      SourceIDList = {70001},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1061,
          LOC_Desc = FLocText("EquipSetCfgClient", "106_EquipSet_Index0_LOC_Desc", "攻击力提高<Chara_Pink_Regular_20>^C_10%^</>")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "106_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2207100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "106_EquipCharEffectSet_Index0_LOC_Desc", "每有一个敌方单位进入破韧状态，装备者获得^C_1^层【勇猛】，最大可获得^C_4^层。\n装备者攻击处于破韧状态下的目标时会消耗全部【勇猛】，每层【勇猛】提供<Chara_Pink_Regular_20>^C_10%^</>伤害加成。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "106_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["107"] = {
      Name = "107",
      ID = 107,
      LOC_Name = FLocText("EquipSetCfgClient", "107_LOC_Name", "去国巫女"),
      LOC_Desc = FLocText("EquipSetCfgClient", "107_LOC_Desc", "卯酉线233年出品的《去国巫女》收藏套装，首次发行版。\n由净乐斋供稿，径长44，讲述了第四次交融战争在远东地区爆发时的故事。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_107_1.MI_Equip_S_107_1"),
      Career = 1,
      SourceIDList = {70004},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1071,
          LOC_Desc = FLocText("EquipSetCfgClient", "107_EquipSet_Index0_LOC_Desc", "治疗效率提高<Chara_Pink_Regular_20>^C_10%^</>")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "107_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2204100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "107_EquipCharEffectSet_Index0_LOC_Desc", "装备者成功为己方队友提供治疗效果时，全队队友获得^C_1^层【甘露】，最大可获得^C_3^层。\n【甘露】：持续30秒。持续时间结束时获得装备者最大生命值<Chara_Pink_Regular_20>^C_11%^</>的治疗效果。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "107_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["108"] = {
      Name = "108",
      ID = 108,
      LOC_Name = FLocText("EquipSetCfgClient", "108_LOC_Name", "缚锁囚人"),
      LOC_Desc = FLocText("EquipSetCfgClient", "108_LOC_Desc", "马尔马拉229年出品的《梦锁囚笼》收藏套装，现已绝版。\n由贺六浑设计，径长50，讲述了历史上某一对卡蕾多双子的陨落。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_108_1.MI_Equip_S_108_1"),
      Career = 3,
      SourceIDList = {70002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1081,
          LOC_Desc = FLocText("EquipSetCfgClient", "108_EquipSet_Index0_LOC_Desc", "生命值上限提高<Chara_Pink_Regular_20>^C_10%^</>")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "108_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2212100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "108_EquipCharEffectSet_Index0_LOC_Desc", "装备者每获得1点总攻值，装备者获得^C_1^层【梦锁】。\n开启总攻时消耗所有【梦锁】，每层【梦锁】使全队造成伤害提高<Chara_Pink_Regular_20>^C_1%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "108_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["109"] = {
      Name = "109",
      ID = 109,
      LOC_Name = FLocText("EquipSetCfgClient", "109_LOC_Name", "失落人形"),
      LOC_Desc = FLocText("EquipSetCfgClient", "109_LOC_Desc", "花甲飞驰237年出品的《失落人形》收藏套装，早鸟尝鲜版。\n原创设计，径长58，讲述了一段卡蕾多造物的故事。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_109_1.MI_Equip_S_109_1"),
      Career = 3,
      SourceIDList = {70001},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1091,
          LOC_Desc = FLocText("EquipSetCfgClient", "109_EquipSet_Index0_LOC_Desc", "生命值上限提高<Chara_Pink_Regular_20>^C_10%^</>")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "109_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2208100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "109_EquipCharEffectSet_Index0_LOC_Desc", "全队角色造成克制伤害时，装备者获得^C_1^层【灾厄】，持续<Chara_Pink_Regular_20>^C_30^</>秒。\n【灾厄】叠加至^C_3^层时，装备者获得^C_1^层【灾厄-破】。\n【灾厄-破】：下一次装备者造成伤害的削韧值额外增加1点。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "109_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["110"] = {
      Name = "110",
      ID = 110,
      LOC_Name = FLocText("EquipSetCfgClient", "110_LOC_Name", "枯心弈者"),
      LOC_Desc = FLocText("EquipSetCfgClient", "110_LOC_Desc", "大冢文创214年出品的《枯心弈者》收藏套装，至今未再版。\n画师署名加里宁，径长60，据说因影射时事，发售不久便被大冢电视台以品控不严为由宣布召回了。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_110_1.MI_Equip_S_110_1"),
      Career = 1,
      SourceIDList = {50001},
      EquipSet = {
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "110_EquipSet_Index0_LOC_Desc", "0")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "110_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 0,
          SetEffect = {},
          LOC_Desc = ""
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "110_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["111"] = {
      Name = "111",
      ID = 111,
      LOC_Name = FLocText("EquipSetCfgClient", "111_LOC_Name", "月海骑士"),
      LOC_Desc = FLocText("EquipSetCfgClient", "111_LOC_Desc", "花甲飞驰237年出品的《月海骑士》收藏套装，238年通贩版。\n画师署名贺六浑，径长58，讲述了历史长河中某一位被称为“骑士”的卡蕾多故事。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_111_1.MI_Equip_S_111_1"),
      Career = 2,
      SourceIDList = {70003},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1111,
          LOC_Desc = FLocText("EquipSetCfgClient", "111_EquipSet_Index0_LOC_Desc", "攻击力提高<Chara_Pink_Regular_20>^C_10%^</>")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "111_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2202100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "111_EquipCharEffectSet_Index0_LOC_Desc", "装备者释放特技和绝技造成伤害提高<Chara_Pink_Regular_20>^C_15%^</>。释放特技后，下一次释放绝技时造成伤害额外提高<Chara_Pink_Regular_20>^C_17%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "111_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["112"] = {
      Name = "112",
      ID = 112,
      LOC_Name = FLocText("EquipSetCfgClient", "112_LOC_Name", "律吕空贼"),
      LOC_Desc = FLocText("EquipSetCfgClient", "112_LOC_Desc", "卯酉线235年出品的《律吕空贼》收藏套装，现已绝版。\n柄图翻自画家“末日钟”经典作品，径长48，讲述了一段工程师造物的故事。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_112_1.MI_Equip_S_112_1"),
      Career = 3,
      SourceIDList = {70003},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1121,
          LOC_Desc = FLocText("EquipSetCfgClient", "112_EquipSet_Index0_LOC_Desc", "生命值上限提高<Chara_Pink_Regular_20>^C_10%^</>")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "112_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2205100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "112_EquipCharEffectSet_Index0_LOC_Desc", "装备者释放特技时会获得^C_1^层【金带】。释放绝技时消耗全部【金带】，每层【金带】使全队攻击力提高<Chara_Pink_Regular_20>^C_10%^</>，持续^C_15^秒。【金带】最多可获得^C_2^层。攻击力加成效果无法叠加。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "112_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["113"] = {
      Name = "113",
      ID = 113,
      LOC_Name = FLocText("EquipSetCfgClient", "113_LOC_Name", "枭诈巨贾"),
      LOC_Desc = FLocText("EquipSetCfgClient", "113_LOC_Desc", "大冢文创216年首次出品的《枭诈巨贾》收藏套装，227年大冢二十周年纪念版。\n设计师不详，径长58，讲述了历史长河中某一位被称为“狼牙”的卡蕾多故事。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Equip/MI_Equip_S_113_1.MI_Equip_S_113_1"),
      Career = 2,
      SourceIDList = {70005},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1131,
          LOC_Desc = FLocText("EquipSetCfgClient", "113_EquipSet_Index0_LOC_Desc", "暴击率提高<Chara_Pink_Regular_20>^C_7%^</>")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "113_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2201100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "113_EquipCharEffectSet_Index0_LOC_Desc", "装备者释放特技和绝技造成伤害暴击时，暴击伤害额外提高<Chara_Pink_Regular_20>^C_35%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "113_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["901"] = {
      Name = "901",
      ID = 901,
      LOC_Name = FLocText("EquipSetCfgClient", "901_LOC_Name", "月海骑士"),
      LOC_Desc = FLocText("EquipSetCfgClient", "901_LOC_Desc", "花甲飞驰237年出品的《月海骑士》收藏套装，238年通贩版。\n画师署名贺六浑，径长58，讲述了历史长河中某一位被称为“骑士”的卡蕾多故事。"),
      Icon = FGameAssetID("MI_Equip_S_901_1"),
      Career = 2,
      SourceIDList = {50001, 50002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1011,
          LOC_Desc = FLocText("EquipSetCfgClient", "901_EquipSet_Index0_LOC_Desc", "回能属性增加<Chara_Pink_Regular_20>^C_15%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "901_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2202100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "901_EquipCharEffectSet_Index0_LOC_Desc", "装备者释放特技和绝技造成伤害增加^C_10%^。释放特技后，下一次释放绝技时造成伤害额外提高^C_16.67%^。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "901_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["902"] = {
      Name = "902",
      ID = 902,
      LOC_Name = FLocText("EquipSetCfgClient", "902_LOC_Name", "无梦少女"),
      LOC_Desc = FLocText("EquipSetCfgClient", "902_LOC_Desc", "马尔马拉230年出品的《无梦少女》收藏套装，内部发行版。\n由加里宁创作，径长58，讲述了某一位人造人少女的故事。"),
      Icon = FGameAssetID("MI_Equip_S_902_1"),
      Career = 3,
      SourceIDList = {50001, 50002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1011,
          LOC_Desc = FLocText("EquipSetCfgClient", "902_EquipSet_Index0_LOC_Desc", "回能属性增加<Chara_Pink_Regular_20>^C_15%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "902_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2203100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "902_EquipCharEffectSet_Index0_LOC_Desc", "装备者为友方角色添加护盾时，还会为目标添加【祝福】。\n【祝福】：处于护盾保护下的角色可以持续获得攻击力加成效果，护盾每存在^C_1^秒，攻击力提升^C_1%^，直至护盾消失。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "902_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["903"] = {
      Name = "903",
      ID = 903,
      LOC_Name = FLocText("EquipSetCfgClient", "903_LOC_Name", "去国巫女"),
      LOC_Desc = FLocText("EquipSetCfgClient", "903_LOC_Desc", "卯酉线233年出品的《去国巫女》收藏套装，首次发行版。\n由净乐斋供稿，径长44，讲述了第四次交融战争在远东地区爆发时的故事。"),
      Icon = FGameAssetID("MI_Equip_S_903_1"),
      Career = 3,
      SourceIDList = {50001, 50002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1031,
          LOC_Desc = FLocText("EquipSetCfgClient", "903_EquipSet_Index0_LOC_Desc", "攻击属性增加<Chara_Pink_Regular_20>^C_15%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "903_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2204100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "903_EquipCharEffectSet_Index0_LOC_Desc", "装备者为友方角色治疗时，装备者获得^C_1^层【甘露】。每30秒自动消耗^C_1^层【甘露】 为全体友方单位恢复装备者最大体力值^C_8.23%^的体力。【甘露】最大可获得^C_3^层。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "903_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["904"] = {
      Name = "904",
      ID = 904,
      LOC_Name = FLocText("EquipSetCfgClient", "904_LOC_Name", "万星行者"),
      LOC_Desc = FLocText("EquipSetCfgClient", "904_LOC_Desc", "大冢文创212年出品的《万星行者》收藏套装，232年作者纪念版。\n作品选取自211年少年绘画比赛特等奖，由加里宁（时年11岁）创作，径长58。讲述了古代卡蕾多的故事。"),
      Icon = FGameAssetID("MI_Equip_S_904_1"),
      Career = 3,
      SourceIDList = {50001, 50002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1041,
          LOC_Desc = FLocText("EquipSetCfgClient", "904_EquipSet_Index0_LOC_Desc", "攻击属性增加<Chara_Pink_Regular_20>^C_15%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "904_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2205100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "904_EquipCharEffectSet_Index0_LOC_Desc", "装备者释放特技时会获得^C_1^层【行者】。释放绝技时消耗全部【行者】，每层【行者】使全队攻击力提升^C_10%^，持续^C_15^秒。【行者】最多可获得^C_2^层。攻击力加成效果无法叠加。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "904_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["905"] = {
      Name = "905",
      ID = 905,
      LOC_Name = FLocText("EquipSetCfgClient", "905_LOC_Name", "孤塔来客"),
      LOC_Desc = FLocText("EquipSetCfgClient", "905_LOC_Desc", "大冢文创224年出品的《孤塔来客》收藏套装，中央北区地域限定版。\n柄图翻自“末日钟”作品，径长58，讲述了第一次工程师内乱的故事。"),
      Icon = FGameAssetID("MI_Equip_S_905_1"),
      Career = 3,
      SourceIDList = {50001, 50002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1011,
          LOC_Desc = FLocText("EquipSetCfgClient", "905_EquipSet_Index0_LOC_Desc", "回能属性增加<Chara_Pink_Regular_20>^C_15%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "905_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2206100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "905_EquipCharEffectSet_Index0_LOC_Desc", "装备着释放绝技后友方角色暴击几率提升^C_17%^，持续^C_15^秒。该效果无法叠加。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "905_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["906"] = {
      Name = "906",
      ID = 906,
      LOC_Name = FLocText("EquipSetCfgClient", "906_LOC_Name", "寻香机巧"),
      LOC_Desc = FLocText("EquipSetCfgClient", "906_LOC_Desc", "马尔马拉229年出品的《寻香机巧》收藏套装，首发限定版。\n由设计师贺六浑供稿，径长58，讲述了卡蕾多机车研发早期的故事。"),
      Icon = FGameAssetID("MI_Equip_S_906_1"),
      Career = 3,
      SourceIDList = {50001, 50002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1061,
          LOC_Desc = FLocText("EquipSetCfgClient", "906_EquipSet_Index0_LOC_Desc", "攻击属性增加<Chara_Pink_Regular_20>^C_15%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "906_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2207100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "906_EquipCharEffectSet_Index0_LOC_Desc", "每有一个敌方单位进入破韧状态，装备者获得^C_1^层【勇猛】，最大可获得^C_4^层。\n装备者攻击处于破韧状态下的目标时会消耗全部【勇猛】，每层【勇猛】提供<Chara_Pink_Regular_20>^C_10%^</>伤害加成。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "906_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["907"] = {
      Name = "907",
      ID = 907,
      LOC_Name = FLocText("EquipSetCfgClient", "907_LOC_Name", "失落人形"),
      LOC_Desc = FLocText("EquipSetCfgClient", "907_LOC_Desc", "花甲飞驰237年出品的《失落人形》收藏套装，早鸟尝鲜版。\n原创设计，径长58，讲述了一段卡蕾多造物的故事。"),
      Icon = FGameAssetID("MI_Equip_S_907_1"),
      Career = 3,
      SourceIDList = {50001, 50002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1071,
          LOC_Desc = FLocText("EquipSetCfgClient", "907_EquipSet_Index0_LOC_Desc", "治疗属性增加<Chara_Pink_Regular_20>^C_15%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "907_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2208100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "907_EquipCharEffectSet_Index0_LOC_Desc", "全队角色造成克制伤害时，装备者获得^C_1^层【灾厄】，持续^C_30^秒。\n【灾厄】叠加至^C_3^层时，下一次装备者造成伤害的削韧值额外+^C_1^。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "907_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["908"] = {
      Name = "908",
      ID = 908,
      LOC_Name = FLocText("EquipSetCfgClient", "908_LOC_Name", "律吕空贼"),
      LOC_Desc = FLocText("EquipSetCfgClient", "908_LOC_Desc", "卯酉线235年出品的《律吕空贼》收藏套装，现已绝版。\n柄图翻自画家“末日钟”经典作品，径长48，讲述了一段工程师造物的故事。"),
      Icon = FGameAssetID("MI_Equip_S_908_1"),
      Career = 3,
      SourceIDList = {50001, 50002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1081,
          LOC_Desc = FLocText("EquipSetCfgClient", "908_EquipSet_Index0_LOC_Desc", "回能属性增加<Chara_Pink_Regular_20>^C_15%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "908_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2209100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "908_EquipCharEffectSet_Index0_LOC_Desc", "装备者对目标造成伤害时，目标每有^C_1^个减益效果，对其造成伤害增加^C_3%^，最大计算^C_8^个减益效果。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "908_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["909"] = {
      Name = "909",
      ID = 909,
      LOC_Name = FLocText("EquipSetCfgClient", "909_LOC_Name", "枭诈巨贾"),
      LOC_Desc = FLocText("EquipSetCfgClient", "909_LOC_Desc", "大冢文创216年首次出品的《枭诈巨贾》收藏套装，227年大冢二十周年纪念版。\n设计师不详，径长58，讲述了历史长河中某一位被称为“狼牙”的卡蕾多故事。"),
      Icon = FGameAssetID("MI_Equip_S_909_1"),
      Career = 2,
      SourceIDList = {50001, 50002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1091,
          LOC_Desc = FLocText("EquipSetCfgClient", "909_EquipSet_Index0_LOC_Desc", "攻击属性增加<Chara_Pink_Regular_20>^C_15%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "909_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2210100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "909_EquipCharEffectSet_Index0_LOC_Desc", "装备者为目标添加减益效果时，为自身添加^C_1^层【吞噬】。\n【吞噬】：最大叠加^C_6^层，满层时自动触发。为全队增加^C_1^层【爆发印记】。使全队其他队员下一次绝技和特技，造成伤害提升^C_33%^。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "909_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["910"] = {
      Name = "910",
      ID = 910,
      LOC_Name = FLocText("EquipSetCfgClient", "910_LOC_Name", "怵惕御使"),
      LOC_Desc = FLocText("EquipSetCfgClient", "910_LOC_Desc", "卯酉线233年出品的《碎浪御使》收藏套装，236年升级复刻版。\n由贺六浑设计，径长42，讲述了历史长河中某一位被称为“特使”的卡蕾多故事。"),
      Icon = FGameAssetID("MI_Equip_S_910_1"),
      Career = 3,
      SourceIDList = {50001, 50002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1011,
          LOC_Desc = FLocText("EquipSetCfgClient", "910_EquipSet_Index0_LOC_Desc", "回能属性增加<Chara_Pink_Regular_20>^C_15%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "910_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2211100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "910_EquipCharEffectSet_Index0_LOC_Desc", "装备者总攻期间时伤害提升^C_10%^，总攻持续时间每经过^C_1^秒，伤害额外提升^C_0.8%^。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "910_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["911"] = {
      Name = "911",
      ID = 911,
      LOC_Name = FLocText("EquipSetCfgClient", "911_LOC_Name", "缚锁囚人"),
      LOC_Desc = FLocText("EquipSetCfgClient", "911_LOC_Desc", "马尔马拉229年出品的《梦锁囚笼》收藏套装，现已绝版。\n由贺六浑设计，径长50，讲述了历史上某一对卡蕾多双子的陨落。"),
      Icon = FGameAssetID("MI_Equip_S_911_1"),
      Career = 3,
      SourceIDList = {50001, 50002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1111,
          LOC_Desc = FLocText("EquipSetCfgClient", "911_EquipSet_Index0_LOC_Desc", "暴击率增加<Chara_Pink_Regular_20>^C_15%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "911_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2212100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "911_EquipCharEffectSet_Index0_LOC_Desc", "每次进入总攻时全队攻击力提升^C_5%^，并在总攻结束后返还总攻值的^C_22%^。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "911_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    },
    ["912"] = {
      Name = "912",
      ID = 912,
      LOC_Name = FLocText("EquipSetCfgClient", "912_LOC_Name", "弃刃游侠"),
      LOC_Desc = FLocText("EquipSetCfgClient", "912_LOC_Desc", "马尔马拉226年出品的《弃刃游侠》收藏套装，231年第三次发行版。\n由青年设计师加里宁绘制，径长58，讲述了历史上某一位被称为“队长”的卡蕾多故事。"),
      Icon = FGameAssetID("MI_Equip_S_912_1"),
      Career = 3,
      SourceIDList = {50001, 50002},
      EquipSet = {
        {
          ReqNum = 2,
          SetEffect = 1131,
          LOC_Desc = FLocText("EquipSetCfgClient", "912_EquipSet_Index0_LOC_Desc", "效果命中增加<Chara_Pink_Regular_20>^C_15%^</>。")
        },
        {
          ReqNum = 0,
          SetEffect = 0,
          LOC_Desc = FLocText("EquipSetCfgClient", "912_EquipSet_Index1_LOC_Desc", "0")
        }
      },
      EquipCharEffectSet = {
        {
          ReqNum = 4,
          SetEffect = {"2201100"},
          LOC_Desc = FLocText("EquipSetCfgClient", "912_EquipCharEffectSet_Index0_LOC_Desc", "装备者释放特技和绝技造成伤害暴击时，暴击伤害额外增加^C_28.6%^。")
        },
        {
          ReqNum = 0,
          SetEffect = {"0", "0"},
          LOC_Desc = FLocText("EquipSetCfgClient", "912_EquipCharEffectSet_Index1_LOC_Desc", "0")
        }
      }
    }
  }
}
