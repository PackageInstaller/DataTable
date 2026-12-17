local FLocText = UE.FLocText
return {
  count = 2,
  rows = {
    ["100001"] = {
      Name = "100001",
      ID = 100001,
      PaidItemId = 3,
      PaidItemCount = 300,
      LOC_PaidItemDesc = FLocText("MoonCardCfgClient", "100001_LOC_PaidItemDesc", "购买后立即获得"),
      FreeItemId = 2,
      FreeItemCount = 90,
      LOC_FreeItemDesc = FLocText("MoonCardCfgClient", "100001_LOC_FreeItemDesc", "30日内每日赠送"),
      LOC_MonthCardRule = FLocText("MoonCardCfgClient", "100001_LOC_MonthCardRule", "1、每次购买至尊黑卡，可立即获得^C_300^卡蕾多之泪，并将至尊黑卡的有效期延长^C_30^天。若购买当天未处于至尊黑卡有效期内，购买后将立即获得^C_90^泪滴。\n\n2、在至尊黑卡生效期间内，每日登录游戏可领取^C_90^泪滴，奖励将在每日04:00(UTC +8)重置。在生效期间内，因为未登录游戏而未领取的奖励，不会返还。\n\n3、当至尊黑卡的剩余有效时间达到或超过180天时，将无法继续购买至尊黑卡。")
    },
    ["100002"] = {
      Name = "100002",
      ID = 100002,
      PaidItemId = 0,
      PaidItemCount = 0,
      LOC_PaidItemDesc = FLocText("MoonCardCfgClient", "100002_LOC_PaidItemDesc", ""),
      FreeItemId = 2,
      FreeItemCount = 90,
      LOC_FreeItemDesc = FLocText("MoonCardCfgClient", "100002_LOC_FreeItemDesc", ""),
      LOC_MonthCardRule = FLocText("MoonCardCfgClient", "100002_LOC_MonthCardRule", "")
    }
  }
}
