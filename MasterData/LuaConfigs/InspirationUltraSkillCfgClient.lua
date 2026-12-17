local FLocText = UE.FLocText
return {
  count = 24,
  rows = {
    ["111"] = {
      Name = "111",
      ID = "11",
      Rank = "1",
      Impacts = {101111},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "111_LOC_RewardDesc", "填满心之容器后，有概率获得<Pink_Regular_20>额外奖励</>。")
    },
    ["112"] = {
      Name = "112",
      ID = "11",
      Rank = "2",
      Impacts = {101112, 101122},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "112_LOC_RewardDesc", "填满心之容器后，有概率获得<Pink_Regular_20>额外奖励</>。\n填满心之容器后，获得的奖励将更为优质。")
    },
    ["113"] = {
      Name = "113",
      ID = "11",
      Rank = "3",
      Impacts = {101113, 101123},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "113_LOC_RewardDesc", "填满心之容器后，有概率获得<Pink_Regular_20>额外奖励</>。\n填满心之容器后，获得的奖励将更为优质，并有机会出现<Pink_Regular_20>永久暴击增益效果！</>")
    },
    ["121"] = {
      Name = "121",
      ID = "12",
      Rank = "1",
      Impacts = {101211},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "121_LOC_RewardDesc", "使获得的灵感能够堆叠，附属灵感将<Pink_Regular_20>额外触发基础得分</>。")
    },
    ["122"] = {
      Name = "122",
      ID = "12",
      Rank = "2",
      Impacts = {101212, 101222},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "122_LOC_RewardDesc", "使获得的灵感能够堆叠，附属灵感将<Pink_Regular_20>额外触发基础得分</>。\n选取奖励时，有机会能获得<Pink_Regular_20>两项奖励</>。")
    },
    ["123"] = {
      Name = "123",
      ID = "12",
      Rank = "3",
      Impacts = {101213, 101223},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "123_LOC_RewardDesc", "使获得的灵感能够堆叠，附属灵感将<Pink_Regular_20>额外触发基础得分</>。\n选取奖励时，有机会能获得<Pink_Regular_20>三项奖励</>！")
    },
    ["211"] = {
      Name = "211",
      ID = "21",
      Rank = "1",
      Impacts = {102111},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "211_LOC_RewardDesc", "心之容器的剩余进度较少时，能够<Pink_Regular_20>直接填满全部进度</>。")
    },
    ["212"] = {
      Name = "212",
      ID = "21",
      Rank = "2",
      Impacts = {102112, 102122},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "212_LOC_RewardDesc", "心之容器的剩余进度较少时，能够<Pink_Regular_20>直接填满全部进度</>。\n当前进度较低时，心之容器的<Pink_Regular_20>得分效果提高</>。")
    },
    ["213"] = {
      Name = "213",
      ID = "21",
      Rank = "3",
      Impacts = {102113, 102123},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "213_LOC_RewardDesc", "心之容器的剩余进度较少时，能够<Pink_Regular_20>直接填满全部进度</>。\n当前进度较低时，心之容器的<Pink_Regular_20>得分效果大幅提高</>。")
    },
    ["221"] = {
      Name = "221",
      ID = "22",
      Rank = "1",
      Impacts = {102211},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "221_LOC_RewardDesc", "周期性地提高部分灵感的<Pink_Regular_20>得分率</>。")
    },
    ["222"] = {
      Name = "222",
      ID = "22",
      Rank = "2",
      Impacts = {102212, 102222},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "222_LOC_RewardDesc", "周期性地提高部分灵感的<Pink_Regular_20>得分率</>。\n填满<Pink_Regular_20>粉色</>心之容器后，随机提高其他心之容器的得分。")
    },
    ["223"] = {
      Name = "223",
      ID = "22",
      Rank = "3",
      Impacts = {102213, 102223},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "223_LOC_RewardDesc", "周期性地提高全部灵感的<Pink_Regular_20>得分率</>。\n填满<Pink_Regular_20>任意</>心之容器后，随机提高其他心之容器的得分。")
    },
    ["311"] = {
      Name = "311",
      ID = "31",
      Rank = "1",
      Impacts = {103111},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "311_LOC_RewardDesc", "选项消耗的精力降低，并且能够额外<Pink_Regular_20>选取多个选项</>。")
    },
    ["312"] = {
      Name = "312",
      ID = "31",
      Rank = "2",
      Impacts = {103112, 103122},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "312_LOC_RewardDesc", "选项消耗的精力降低，并且能够额外<Pink_Regular_20>选取多个选项</>。\n选项生效时，心之容器的<Pink_Regular_20>得分效果提高</>。")
    },
    ["313"] = {
      Name = "313",
      ID = "31",
      Rank = "3",
      Impacts = {103113, 103123},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "313_LOC_RewardDesc", "选项消耗的精力降低，并且能够额外<Pink_Regular_20>选取多个选项</>。\n选项生效时，心之容器的<Pink_Regular_20>得分效果提高</>，该效果更为持续。")
    },
    ["321"] = {
      Name = "321",
      ID = "32",
      Rank = "1",
      Impacts = {103211},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "321_LOC_RewardDesc", "问答阶段，一个闲余的<Pink_Regular_20>粉色</>选项会<Pink_Regular_20>额外生效</>。")
    },
    ["322"] = {
      Name = "322",
      ID = "32",
      Rank = "2",
      Impacts = {103212, 103222},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "322_LOC_RewardDesc", "问答阶段，一个闲余的<Pink_Regular_20>粉色</>选项会<Pink_Regular_20>额外生效</>。\n<Pink_Regular_20>粉色</>灵感的基础得分，能够额外<Pink_Regular_20>百分比提高</>心之容器的得分。")
    },
    ["323"] = {
      Name = "323",
      ID = "32",
      Rank = "3",
      Impacts = {103213, 103223},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "323_LOC_RewardDesc", "问答阶段，所有闲余的<Pink_Regular_20>粉色</>选项会<Pink_Regular_20>额外生效</>。\n<Pink_Regular_20>粉色</>灵感的基础得分，能够额外<Pink_Regular_20>百分比提高</>心之容器的得分。")
    },
    ["411"] = {
      Name = "411",
      ID = "41",
      Rank = "1",
      Impacts = {104111},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "411_LOC_RewardDesc", "灵感<Pink_Regular_20>暴击</>时，会连续触发<Pink_Regular_20>追加得分</>。")
    },
    ["412"] = {
      Name = "412",
      ID = "41",
      Rank = "2",
      Impacts = {104112, 104122},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "412_LOC_RewardDesc", "灵感<Pink_Regular_20>暴击</>时，会连续触发<Pink_Regular_20>追加得分</>。\n提高所有灵感的<Pink_Regular_20>暴击加成</>。")
    },
    ["413"] = {
      Name = "413",
      ID = "41",
      Rank = "3",
      Impacts = {104113, 104123},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "413_LOC_RewardDesc", "灵感<Pink_Regular_20>暴击</>时，会连续触发<Pink_Regular_20>追加得分</>，并<Pink_Regular_20>回复精力</>。\n提高所有灵感的<Pink_Regular_20>暴击加成</>。")
    },
    ["421"] = {
      Name = "421",
      ID = "42",
      Rank = "1",
      Impacts = {104211},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "421_LOC_RewardDesc", "【情绪共鸣】有概率协同其他灵感触发<Pink_Regular_20>追加得分</>。")
    },
    ["422"] = {
      Name = "422",
      ID = "42",
      Rank = "2",
      Impacts = {104212},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "422_LOC_RewardDesc", "【情绪共鸣】有概率协同其他灵感触发<Pink_Regular_20>追加得分</>，并提高自身得分率。")
    },
    ["423"] = {
      Name = "423",
      ID = "42",
      Rank = "3",
      Impacts = {104213},
      LOC_RewardDesc = FLocText("InspirationUltraSkillCfgClient", "423_LOC_RewardDesc", "<Pink_Regular_20>任意灵感</>均有概率协同其他灵感触发<Pink_Regular_20>追加得分</>，并提高自身得分率。")
    }
  }
}
