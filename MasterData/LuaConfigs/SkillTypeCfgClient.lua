local FLocText = UE.FLocText
return {
  count = 4,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      SkillType = 5,
      LOC_Name = FLocText("SkillTypeCfgClient", "1_LOC_Name", "普通攻击"),
      CharacterQuality = 4,
      CharacterStage = 1,
      LOC_LockDesc = FLocText("SkillTypeCfgClient", "1_LOC_LockDesc", "")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      SkillType = 0,
      LOC_Name = FLocText("SkillTypeCfgClient", "2_LOC_Name", "特技"),
      CharacterQuality = 4,
      CharacterStage = 1,
      LOC_LockDesc = FLocText("SkillTypeCfgClient", "2_LOC_LockDesc", "")
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      SkillType = 1,
      LOC_Name = FLocText("SkillTypeCfgClient", "3_LOC_Name", "绝技"),
      CharacterQuality = 4,
      CharacterStage = 1,
      LOC_LockDesc = FLocText("SkillTypeCfgClient", "3_LOC_LockDesc", "")
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      SkillType = 2,
      LOC_Name = FLocText("SkillTypeCfgClient", "4_LOC_Name", "被动"),
      CharacterQuality = 4,
      CharacterStage = 1,
      LOC_LockDesc = FLocText("SkillTypeCfgClient", "4_LOC_LockDesc", "")
    }
  }
}
