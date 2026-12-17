local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 16,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      Unlock = 1,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "1_LOC_Name", "深夜拉面摊"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_Mini_BG_Kuaicandian02.T_Mini_BG_Kuaicandian02"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "1_LOC_Desc", "暖黄的灯光照亮了夜晚，街上飘来浓郁的骨汤香气。你们停下脚步一看，原来是一间温馨的拉面小馆。\n\n门前的海报上写着：“大胃王行动——在规定时间内吃完超大碗拉面，除了享受免单之外，小店还将奉上惊喜奖励。”\n\n“美食……免单……惊喜？！”艾冻冻咽了咽口水，目光灼灼地看向你。"),
      Options = {
        {
          OptionIDs = {101},
          IsRandom = false
        },
        {
          OptionIDs = {102},
          IsRandom = false
        }
      }
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      Unlock = 1,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "2_LOC_Name", "惊喜促销"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/Dating_business/T_Mini_Date_BusinessStreet_Stage.T_Mini_Date_BusinessStreet_Stage"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "2_LOC_Desc", "刚迈进商场，“周年庆！全场折上折！”的促销广播就迎头响了起来。\n\n“哦？这种地方，居然有这么诱人的价格！”米思媞指着海报上醒目的折扣，用手肘顶了顶你——\n\n“机会难得，咱们不得好好薅上一把？”"),
      Options = {
        {
          OptionIDs = {
            211,
            221,
            231,
            241
          },
          IsRandom = true
        },
        {
          OptionIDs = {212, 222},
          IsRandom = false
        }
      }
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      Unlock = 1,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "3_LOC_Name", "魔术之夜"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_BG_Nana_zhanbu_BF.T_BG_Nana_zhanbu_BF"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "3_LOC_Desc", "聚光灯下，娜娜两手间的纸牌仿佛被无形的丝线牵引，在空中散开又收拢。\n\n她手腕轻翻，一张纸牌悄然飘落于你身前……“这位幸运观众，别让我等太久哦？”\n\n你走上舞台。娜娜微微一笑，摊开掌心：“接下来的表演需要您的配合，请借我一样东西吧~”"),
      Options = {
        {
          OptionIDs = {301},
          IsRandom = false
        },
        {
          OptionIDs = {302},
          IsRandom = false
        }
      }
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      Unlock = 1,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "4_LOC_Name", "乐园终场"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_Mini_BG_Youleyuan_Night_.T_Mini_BG_Youleyuan_Night_"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "4_LOC_Desc", "乐园烟花秀即将开始。暖场的城堡灯光亮起，与漫天星斗遥相辉映。\n\n闭园广播却在这时响起：“各位游客请注意，本日最后一轮摩天轮即将关闭排队通道——”\n\n“诶诶？！摩天轮……白天还没来得及坐呢！”艾冻冻的目光在天空和队伍之间徘徊，陷入了纠结……"),
      Options = {
        {
          OptionIDs = {401},
          IsRandom = false
        },
        {
          OptionIDs = {402},
          IsRandom = false
        }
      }
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      Unlock = 1,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "5_LOC_Name", "书页与夜色"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/DLG/Mainstory/Chapter2/Temp/2-EX/T_motis-EX05_4.T_motis-EX05_4"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "5_LOC_Desc", "夜色渐浓，亚纪子从店里的书架间抽出一本小说，挨着你坐下。\n\n“……外面是什么声音？”忽然，吆喝声一阵阵涌进来，引得你们频频抬头。\n\n“这个点，或许是夜市开了。”亚纪子抬眼看向你，“好奇的话，我陪前辈出去走走吧？”"),
      Options = {
        {
          OptionIDs = {501},
          IsRandom = false
        },
        {
          OptionIDs = {502},
          IsRandom = false
        }
      }
    },
    ["6"] = {
      Name = "6",
      ID = 6,
      Unlock = 1,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "6_LOC_Name", "樱花小径"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_Mini_BG_ShikibuStreet6.T_Mini_BG_ShikibuStreet6"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "6_LOC_Desc", "夕阳把街道染成了金粉色。路旁的樱花树上挂满了祈愿牌，风一吹就叮叮咚咚响成一片。\n\n“哼，景色还不赖。”游希抖了抖肩上的花瓣，“先说好，打卡留念这么煽情的事，我就陪你这么一次哦！”"),
      Options = {
        {
          OptionIDs = {601},
          IsRandom = false
        },
        {
          OptionIDs = {602},
          IsRandom = false
        }
      }
    },
    ["7"] = {
      Name = "7",
      ID = 7,
      Unlock = 1,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "7_LOC_Name", "潮声与火光"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/DLG/Mainstory/Chapter2/Temp/2-EX/T_motis_Ex02_3.T_motis_Ex02_3"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "7_LOC_Desc", "圆月从海上升起的时候，你们用树枝和石头搭的烤架也点上火了。\n\n普罗米一边盯着燃烧的篝火，一边用树枝戳了戳你：“领航员，晚上的海会不会不太一样？”\n\n她看着海面，忽然站了起来：“走，去捕点白天捕不到的鱼，改善伙食吧。”"),
      Options = {
        {
          OptionIDs = {701},
          IsRandom = false
        },
        {
          OptionIDs = {702},
          IsRandom = false
        }
      }
    },
    ["8"] = {
      Name = "8",
      ID = 8,
      Unlock = 0,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "8_LOC_Name", "深夜据点"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/DLG/Mainstory/Chapter2/Temp/2-EX/T_EX01_1.T_EX01_1"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "8_LOC_Desc", "窗外夜色渐深。暖黄的灯光下，笔记本上的夜游计划才勾掉一半。\n\n信誓旦旦要通宵作战的普罗米，此刻趴在桌边，呼吸逐渐变得绵长。\n\n少女睡眼惺忪地抬起头，“唔……结束了？”\n\n这样静谧的夜晚，正适合去下一个地点。但也许……陪她待在秘密据点也不错？"),
      Options = {
        {
          OptionIDs = {801},
          IsRandom = false
        },
        {
          OptionIDs = {802},
          IsRandom = false
        }
      }
    },
    ["9"] = {
      Name = "9",
      ID = 9,
      Unlock = 0,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "9_LOC_Name", "旧街有约"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/Dating_ThemePark/T_Mini_Date_ThemePark_Market.T_Mini_Date_ThemePark_Market"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "9_LOC_Desc", "逛完了步行街，总得带点纪念品回去吧。\n\n亚纪子托起下巴，飞快地说：“有意思的店，我记得三家——”\n\n陶艺坊的蓝釉杯，甜品店的可露丽，照相馆的胶卷相片。\n\n咳……你看了看手中的预算，默默把“全都要”三个字咽了回去。"),
      Options = {
        {
          OptionIDs = {901},
          IsRandom = false
        },
        {
          OptionIDs = {902},
          IsRandom = false
        },
        {
          OptionIDs = {903},
          IsRandom = false
        }
      }
    },
    ["99"] = {
      Name = "99",
      ID = 99,
      Unlock = 0,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "99_LOC_Name", "旧街有约"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/Dating_ThemePark/T_Mini_Date_ThemePark_Market.T_Mini_Date_ThemePark_Market"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "99_LOC_Desc", "你们再次走进步行街，蓝釉杯、草莓牌和照相馆，三块熟悉的招牌依次映入眼帘。\n\n亚纪子忽然想起，上次订做的东西应该已经完成了。\n\n她转过头来，笑着问你：\"前辈还记得是哪一家店吗？\""),
      Options = {
        {
          OptionIDs = {911921},
          IsRandom = false
        },
        {
          OptionIDs = {912922},
          IsRandom = false
        },
        {
          OptionIDs = {913923},
          IsRandom = false
        }
      }
    },
    ["10"] = {
      Name = "10",
      ID = 10,
      Unlock = 1,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "10_LOC_Name", "沙滩对决"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_Mini_BG_Beach.T_Mini_BG_Beach"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "10_LOC_Desc", "海浪没过你们脚背，又沿着沙滩一层层退去。米思媞捡起贝壳在沙地上划出一条分界线——\n\n“领航员，用堆城堡来一决高下吧！”\n\n你们开始埋头施工，她一边堆塔，一边紧张地看着你的工程进度：“堆得那么着急，小心不堪一击！”\n\n话音未落，一层浪花卷上岸，两座城堡同时摇摇欲坠……"),
      Options = {
        {
          OptionIDs = {1001},
          IsRandom = false
        },
        {
          OptionIDs = {1002},
          IsRandom = false
        }
      }
    },
    ["11"] = {
      Name = "11",
      ID = 11,
      Unlock = 0,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "11_LOC_Name", "刮开好运"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_Mini_BG_OceanShop.T_Mini_BG_OceanShop"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "11_LOC_Desc", "“新品尝鲜”，你们远远看到了湖畔小铺的试吃活动。\n\n凑近一瞧，柜台上摆着一叠刮刮卡，旁边立着本期的奖池清单。\n\n“我才不是那么容易被诱惑的人呢……什、什么，这么多奖励？！”\n\n艾冻冻嘴上说着，奔向甜品的脚步还是在奖池前停住了……要试试吗？"),
      Options = {
        {
          OptionIDs = {1101},
          IsRandom = false
        },
        {
          OptionIDs = {1112, 1122},
          IsRandom = false
        }
      }
    },
    ["12"] = {
      Name = "12",
      ID = 12,
      Unlock = 0,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "12_LOC_Name", "返潮之夜"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/DLG/Mainstory/Chapter2/Temp/2-EX/T_motis-EX04_Tempt2.T_motis-EX04_Tempt2"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "12_LOC_Desc", "月光下，你们沿着退潮后的水岸散步。\n\n{partner} 不时蹲下来，捡起浪花冲上来的贝壳，将它们轻轻捏在手心。\n\n满月挂在海面上方。你看着她低头挑拣的侧脸，心里忽然涌上一股冲动……"),
      Options = {
        {
          OptionIDs = {1201},
          IsRandom = false
        },
        {
          OptionIDs = {1202},
          IsRandom = false
        }
      }
    },
    ["13"] = {
      Name = "13",
      ID = 13,
      Unlock = 1,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "13_LOC_Name", "彩街行动"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/Textures/BG/T_Mini_Date_OldStreet_Painting.T_Mini_Date_OldStreet_Painting"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "13_LOC_Desc", "彩色楼墙、涂鸦和外露管线挤在一起，整片街区像一张还没画完的朋克海报。\n\n巷道蜿蜒，游希却一副了然于心的样子，带着你左拐右穿，步子越走越快。\n\n忽然，她跳上台阶，向一面褪色的墙画挑了挑眉：“啧，这配色也太没精神了吧！”"),
      Options = {
        {
          OptionIDs = {1301},
          IsRandom = false
        },
        {
          OptionIDs = {1302},
          IsRandom = false
        }
      }
    },
    ["14"] = {
      Name = "14",
      ID = 14,
      Unlock = 0,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "14_LOC_Name", "海幕晚宴"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/EnvBp/BP_Mini_Aquarium_02.BP_Mini_Aquarium_02_C"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "14_LOC_Desc", "水族馆的潮汐餐厅以巨幅观景窗闻名。用餐中途，会有鱼群从桌前悠悠经过。\n\n服务生取出菜单，向你们展示特色服务——\n\n奢华套餐【蓝境之约】：主厨定制纪念日全餐，含限定甜点，另附伴手礼一份；\n\n演出套餐【逐光洄游】：观景窗正中的特设席位，每日限时发放名额。"),
      Options = {
        {
          OptionIDs = {1401},
          IsRandom = false
        },
        {
          OptionIDs = {1402},
          IsRandom = false
        }
      }
    },
    ["15"] = {
      Name = "15",
      ID = 15,
      Unlock = 0,
      LOC_Name = FLocText("WheelWalkEventCfgClient", "15_LOC_Name", "水母秘境"),
      Icon = FGameAssetID("/Game/SMG/Art/Mini/EnvBp/BP_Mini_Aquarium_04.BP_Mini_Aquarium_04_C"),
      LOC_Desc = FLocText("WheelWalkEventCfgClient", "15_LOC_Desc", "临近闭馆，你和{partner}循着指示牌找出口，意外发现了一道半掩的侧门。\n\n往深处走，游客的声音越来越远，只剩设备的低鸣，和一片幽蓝的水光。\n\n原来这是一片未开放的展池。光线明暗不定，成群水母悬在触手可及的地方。突然，某种力量驱使你把手伸向水面……"),
      Options = {
        {
          OptionIDs = {1501},
          IsRandom = false
        },
        {
          OptionIDs = {1502},
          IsRandom = false
        }
      }
    }
  }
}
