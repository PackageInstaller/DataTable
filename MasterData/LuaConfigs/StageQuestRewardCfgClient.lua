local FLocText = UE.FLocText
return {
  count = 7,
  rows = {
    ["2010"] = {
      Name = "2010",
      ID = 2010,
      RewardCurrency = {},
      RewardItem = {
        {Id = 1013, Count = 5}
      },
      LOC_RewardsDesc = FLocText("StageQuestRewardCfgClient", "2010_LOC_RewardsDesc", "任务进度")
    },
    ["2020"] = {
      Name = "2020",
      ID = 2020,
      RewardCurrency = {},
      RewardItem = {
        {Id = 1011, Count = 10},
        {Id = 7011, Count = 50}
      },
      LOC_RewardsDesc = FLocText("StageQuestRewardCfgClient", "2020_LOC_RewardsDesc", "任务进度")
    },
    ["2030"] = {
      Name = "2030",
      ID = 2030,
      RewardCurrency = {
        {Id = 2, Count = 1200}
      },
      RewardItem = {
        {Id = 1301120, Count = 1},
        {Id = 7011, Count = 50}
      },
      LOC_RewardsDesc = FLocText("StageQuestRewardCfgClient", "2030_LOC_RewardsDesc", "任务进度")
    },
    ["2040"] = {
      Name = "2040",
      ID = 2040,
      RewardCurrency = {},
      RewardItem = {
        {Id = 3001053, Count = 1},
        {Id = 1200000, Count = 5}
      },
      LOC_RewardsDesc = FLocText("StageQuestRewardCfgClient", "2040_LOC_RewardsDesc", "任务进度")
    },
    ["2050"] = {
      Name = "2050",
      ID = 2050,
      RewardCurrency = {},
      RewardItem = {
        {Id = 1240001, Count = 1},
        {Id = 1190101, Count = 5},
        {Id = 1091824, Count = 10}
      },
      LOC_RewardsDesc = FLocText("StageQuestRewardCfgClient", "2050_LOC_RewardsDesc", "任务进度")
    },
    ["2060"] = {
      Name = "2060",
      ID = 2060,
      RewardCurrency = {},
      RewardItem = {
        {Id = 1013, Count = 10},
        {Id = 1190102, Count = 5}
      },
      LOC_RewardsDesc = FLocText("StageQuestRewardCfgClient", "2060_LOC_RewardsDesc", "任务进度")
    },
    ["2070"] = {
      Name = "2070",
      ID = 2070,
      RewardCurrency = {},
      RewardItem = {
        {Id = 7000016, Count = 1},
        {Id = 1191000, Count = 5}
      },
      LOC_RewardsDesc = FLocText("StageQuestRewardCfgClient", "2070_LOC_RewardsDesc", "任务进度")
    }
  }
}
