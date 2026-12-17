local FLocText = UE.FLocText
return {
  count = 3,
  is_array = true,
  rows = {
    {
      Name = "201",
      ID = 201,
      RankId = 700000,
      MinValue = 1,
      MaxValue = 10,
      RewardItem = {
        {Id = 2, Count = 5000},
        {Id = 1091221, Count = 200},
        {Id = 1091621, Count = 200},
        {Id = 12004, Count = 150},
        {Id = 7000008, Count = 1}
      },
      LOC_Des = FLocText("RankRewardCfgClient", "201_LOC_Des", "第1名~第10名")
    },
    {
      Name = "202",
      ID = 202,
      RankId = 700000,
      MinValue = 11,
      MaxValue = 50,
      RewardItem = {
        {Id = 2, Count = 4000},
        {Id = 1091221, Count = 160},
        {Id = 1091621, Count = 160},
        {Id = 12004, Count = 120},
        {Id = 7000008, Count = 1}
      },
      LOC_Des = FLocText("RankRewardCfgClient", "202_LOC_Des", "第11名~第50名")
    },
    {
      Name = "203",
      ID = 203,
      RankId = 700000,
      MinValue = 51,
      MaxValue = 100,
      RewardItem = {
        {Id = 2, Count = 3000},
        {Id = 1091221, Count = 120},
        {Id = 1091621, Count = 120},
        {Id = 12004, Count = 90}
      },
      LOC_Des = FLocText("RankRewardCfgClient", "203_LOC_Des", "第51名~第100名")
    }
  }
}
