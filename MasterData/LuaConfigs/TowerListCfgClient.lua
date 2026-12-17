local FLocText = UE.FLocText
return {
  count = 5,
  is_array = true,
  rows = {
    {
      Name = "1",
      ID = 1,
      LOC_Name = FLocText("TowerListCfgClient", "1_LOC_Name", "本源支柱"),
      Type = 1,
      ShowDamageTypes = 0,
      UnlockConditions = {},
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      EnableAlbum = true,
      SupportDamageTypes = {},
      DailyChallengeTimes = 0,
      RewardID = 2
    },
    {
      Name = "2",
      ID = 2,
      LOC_Name = FLocText("TowerListCfgClient", "2_LOC_Name", "贪著之域"),
      Type = 1,
      ShowDamageTypes = 2,
      UnlockConditions = {101701},
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      EnableAlbum = true,
      SupportDamageTypes = {
        2,
        3,
        4
      },
      DailyChallengeTimes = 0,
      RewardID = 1012
    },
    {
      Name = "3",
      ID = 3,
      LOC_Name = FLocText("TowerListCfgClient", "3_LOC_Name", "虚谎之域"),
      Type = 1,
      ShowDamageTypes = 3,
      UnlockConditions = {101701},
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      EnableAlbum = true,
      SupportDamageTypes = {
        3,
        4,
        5
      },
      DailyChallengeTimes = 0,
      RewardID = 1012
    },
    {
      Name = "4",
      ID = 4,
      LOC_Name = FLocText("TowerListCfgClient", "4_LOC_Name", "邪见之域"),
      Type = 1,
      ShowDamageTypes = 5,
      UnlockConditions = {101701},
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      EnableAlbum = true,
      SupportDamageTypes = {
        5,
        3,
        4
      },
      DailyChallengeTimes = 0,
      RewardID = 1012
    },
    {
      Name = "5",
      ID = 5,
      LOC_Name = FLocText("TowerListCfgClient", "5_LOC_Name", "愚想之域"),
      Type = 1,
      ShowDamageTypes = 4,
      UnlockConditions = {101701},
      OpenTime = {seconds = 0},
      EndTime = {seconds = 0},
      EnableAlbum = true,
      SupportDamageTypes = {
        4,
        5,
        3
      },
      DailyChallengeTimes = 0,
      RewardID = 1012
    }
  }
}
