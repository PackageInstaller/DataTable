local FGameAssetClass = UE.FGameAssetClass
local FLocText = UE.FLocText
return {
  count = 3,
  rows = {
    ["101"] = {
      Name = "101",
      ID = 101,
      LOC_Des = FLocText("TriggerCfgClient", "101_LOC_Des", "测试物件"),
      BP = FGameAssetClass(""),
      Buffs = {
        1,
        2,
        3
      },
      HP = 500
    },
    ["10010"] = {
      Name = "10010",
      ID = 10010,
      LOC_Des = FLocText("TriggerCfgClient", "10010_LOC_Des", "爆炸物1"),
      BP = FGameAssetClass("/Game/SMG/Items/Triggers/BP_Trigger_Damageable.BP_Trigger_Damageable"),
      Buffs = {
        1,
        2,
        3
      },
      HP = 500
    },
    ["90001"] = {
      Name = "90001",
      ID = 90001,
      LOC_Des = FLocText("TriggerCfgClient", "90001_LOC_Des", "火车"),
      BP = FGameAssetClass(""),
      Buffs = {},
      HP = 0
    }
  }
}
