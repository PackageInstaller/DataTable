local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 16,
  rows = {
    ["101"] = {
      Name = "101",
      ID = 101,
      SkillType = 1,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "101_LOC_SkillName", "紧急转移话题·Ⅰ"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "101_LOC_SkillDesc", "可以重新随机{0}次题库"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_20.T_Dynamic_Activity_CityWalk_Icon_Inspiration_20"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_04.T_Dynamic_Dating_Skill_Icon_Bg_04"),
      SkillParams = {1}
    },
    ["102"] = {
      Name = "102",
      ID = 102,
      SkillType = 1,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "102_LOC_SkillName", "紧急转移话题·Ⅱ"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "102_LOC_SkillDesc", "可以重新随机{0}次题库"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_20.T_Dynamic_Activity_CityWalk_Icon_Inspiration_20"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_04.T_Dynamic_Dating_Skill_Icon_Bg_04"),
      SkillParams = {2}
    },
    ["201"] = {
      Name = "201",
      ID = 201,
      SkillType = 2,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "201_LOC_SkillName", "快乐感知天线"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "201_LOC_SkillDesc", "标注出欢欣（粉色）情绪倾向的回答"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_12.T_Dynamic_Activity_CityWalk_Icon_Inspiration_12"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_03.T_Dynamic_Dating_Skill_Icon_Bg_03"),
      SkillParams = {1}
    },
    ["202"] = {
      Name = "202",
      ID = 202,
      SkillType = 2,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "202_LOC_SkillName", "与你共享的宁静"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "202_LOC_SkillDesc", "标注出恬适（绿色）情绪倾向的回答"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_02.T_Dynamic_Activity_CityWalk_Icon_Inspiration_02"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_01.T_Dynamic_Dating_Skill_Icon_Bg_01"),
      SkillParams = {2}
    },
    ["203"] = {
      Name = "203",
      ID = 203,
      SkillType = 2,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "203_LOC_SkillName", "我喜欢你是寂静的"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "203_LOC_SkillDesc", "标注出沉静（蓝色）情绪倾向的回答"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_17.T_Dynamic_Activity_CityWalk_Icon_Inspiration_17"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_04.T_Dynamic_Dating_Skill_Icon_Bg_04"),
      SkillParams = {3}
    },
    ["204"] = {
      Name = "204",
      ID = 204,
      SkillType = 2,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "204_LOC_SkillName", "心意相通的热切"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "204_LOC_SkillDesc", "标注出热切（黄色）情绪倾向的回答"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_07.T_Dynamic_Activity_CityWalk_Icon_Inspiration_07"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_02.T_Dynamic_Dating_Skill_Icon_Bg_02"),
      SkillParams = {4}
    },
    ["301"] = {
      Name = "301",
      ID = 301,
      SkillType = 3,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "301_LOC_SkillName", "心动的节奏·Ⅰ"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "301_LOC_SkillDesc", "每次答题基础得分扣除{0}。达成连击后，每次选择额外获得当前连击数乘以{1}的加分。最少连续{2}次选择同一个颜色，视为连击。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_13.T_Dynamic_Activity_CityWalk_Icon_Inspiration_13"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_03.T_Dynamic_Dating_Skill_Icon_Bg_03"),
      SkillParams = {
        20,
        10,
        2
      }
    },
    ["302"] = {
      Name = "302",
      ID = 302,
      SkillType = 3,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "302_LOC_SkillName", "心动的节奏·Ⅱ"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "302_LOC_SkillDesc", "每次答题基础得分扣除{0}。达成连击后，每次选择额外获得当前连击数乘以{1}的加分。最少连续{2}次选择同一个颜色，视为连击。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_18.T_Dynamic_Activity_CityWalk_Icon_Inspiration_18"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_04.T_Dynamic_Dating_Skill_Icon_Bg_04"),
      SkillParams = {
        10,
        10,
        2
      }
    },
    ["401"] = {
      Name = "401",
      ID = 401,
      SkillType = 4,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "401_LOC_SkillName", "恋爱优等生·Ⅰ"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "401_LOC_SkillDesc", "可以标注出基础得分大于等于{0}的选项"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_13.T_Dynamic_Activity_CityWalk_Icon_Inspiration_13"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_03.T_Dynamic_Dating_Skill_Icon_Bg_03"),
      SkillParams = {25}
    },
    ["402"] = {
      Name = "402",
      ID = 402,
      SkillType = 4,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "402_LOC_SkillName", "恋爱优等生·Ⅱ"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "402_LOC_SkillDesc", "可以标注出基础得分大于等于{0}的选项"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_18.T_Dynamic_Activity_CityWalk_Icon_Inspiration_18"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_04.T_Dynamic_Dating_Skill_Icon_Bg_04"),
      SkillParams = {40}
    },
    ["403"] = {
      Name = "403",
      ID = 403,
      SkillType = 4,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "403_LOC_SkillName", "恋爱优等生·Ⅲ"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "403_LOC_SkillDesc", "可以标注出基础得分大于等于{0}的选项"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_18.T_Dynamic_Activity_CityWalk_Icon_Inspiration_18"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_04.T_Dynamic_Dating_Skill_Icon_Bg_04"),
      SkillParams = {40}
    },
    ["501"] = {
      Name = "501",
      ID = 501,
      SkillType = 5,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "501_LOC_SkillName", "心境跃迁"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "501_LOC_SkillDesc", "大心填充后，若剩余进度不足{0}%，将直接填满。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_10.T_Dynamic_Activity_CityWalk_Icon_Inspiration_10"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_02.T_Dynamic_Dating_Skill_Icon_Bg_02"),
      SkillParams = {10}
    },
    ["601"] = {
      Name = "601",
      ID = 601,
      SkillType = 6,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "601_LOC_SkillName", "二次心动"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "601_LOC_SkillDesc", "额外选择{0}个回答，单次约会最多{1}次"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_05.T_Dynamic_Activity_CityWalk_Icon_Inspiration_05"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_01.T_Dynamic_Dating_Skill_Icon_Bg_01"),
      SkillParams = {1, 1}
    },
    ["701"] = {
      Name = "701",
      ID = 701,
      SkillType = 7,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "701_LOC_SkillName", "读心术"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "701_LOC_SkillDesc", "每回合随机一个选项变为【特殊选项】，使其可获得分数+{0}%。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_19.T_Dynamic_Activity_CityWalk_Icon_Inspiration_19"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_04.T_Dynamic_Dating_Skill_Icon_Bg_04"),
      SkillParams = {10}
    },
    ["801"] = {
      Name = "801",
      ID = 801,
      SkillType = 8,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "801_LOC_SkillName", "纵情欢愉"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "801_LOC_SkillDesc", "触发【心动时刻】后，随机填充{0}%~{1}%\n随机情绪的情绪能量。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_11.T_Dynamic_Activity_CityWalk_Icon_Inspiration_11"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_03.T_Dynamic_Dating_Skill_Icon_Bg_03"),
      SkillParams = {10, 20}
    },
    ["901"] = {
      Name = "901",
      ID = 901,
      SkillType = 9,
      LOC_SkillName = FLocText("DatingSkillCfgClient", "901_LOC_SkillName", "情绪共鸣"),
      LOC_SkillDesc = FLocText("DatingSkillCfgClient", "901_LOC_SkillDesc", "当选择单一颜色的选项时，有{0}%可能将其变为双色选项，积分翻倍。"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Activity/CityWalk/Card/T_Dynamic_Activity_CityWalk_Icon_Inspiration_06.T_Dynamic_Activity_CityWalk_Icon_Inspiration_06"),
      BGIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Skill/T_Dynamic_Dating_Skill_Icon_Bg_02.T_Dynamic_Dating_Skill_Icon_Bg_02"),
      SkillParams = {25}
    }
  }
}
