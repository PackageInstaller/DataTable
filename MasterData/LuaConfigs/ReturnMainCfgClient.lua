local FGameAssetID = UE.FGameAssetID
return {
  count = 1,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      ActivityType = 26,
      MinLevel = 10,
      MinOfflineDays = 14,
      MinIntervalDays = 40,
      DurationDays = 14,
      NeedMainQuestId = 202206,
      DialogueAsset = FGameAssetID("/Game/SMG/Art/Mini/DLG/ReturnActivity/DLG_ReturnActivity_01.DLG_ReturnActivity_01"),
      ReturnReward = {
        "2;100",
        "3270007;1",
        "7011;100",
        "7012;100",
        "1003;5",
        "10803;5"
      },
      OpenTime = {seconds = 1787083201},
      EndTime = {seconds = 1819828800}
    }
  }
}
