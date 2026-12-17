local FLocText = UE.FLocText
return {
  count = 5,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_SkillDesc = FLocText("CatSkillCfgClient", "1_LOC_SkillDesc", "拾取印第安牌"),
      SkillRewardID = {
        1001,
        1002,
        1003
      }
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_SkillDesc = FLocText("CatSkillCfgClient", "2_LOC_SkillDesc", "拾取芯片"),
      SkillRewardID = {
        10801,
        10802,
        10803
      }
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_SkillDesc = FLocText("CatSkillCfgClient", "3_LOC_SkillDesc", "拾取混溢晶体"),
      SkillRewardID = {7012}
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_SkillDesc = FLocText("CatSkillCfgClient", "4_LOC_SkillDesc", "拾取蛤蜊币"),
      SkillRewardID = {1}
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      LOC_SkillDesc = FLocText("CatSkillCfgClient", "5_LOC_SkillDesc", "拾取小鱼干"),
      SkillRewardID = {15}
    }
  }
}
