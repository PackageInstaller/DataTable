local System = require("System.System")
local readonly = System.readonly
local ClientPush = readonly({
  [18731] = {
    ID = 18731,
    CnID = "推送@体力满",
    BaseSortID = 1,
    Title = "ClientPush_18731_Title|灵啡肽补充完毕",
    Body = "ClientPush_18731_Body|灵啡肽已补充完毕，继续您的调查之旅吧。",
    Trigger = "EnergyFull",
    Interval = 3
  },
  [18736] = {
    ID = 18736,
    CnID = "推送@委派任务完成",
    BaseSortID = 2,
    Title = "ClientPush_18736_Title|派遣任务完成",
    Body = "ClientPush_18736_Body|有已完成的派遣任务，尽快查验任务成果吧。",
    Trigger = "TaskFinish",
    Interval = 3
  },
  [18734] = {
    ID = 18734,
    CnID = "推送@资源可领取",
    BaseSortID = 3,
    Title = "ClientPush_18734_Title|资源可领取",
    Body = "ClientPush_18734_Body|研究中心有资源准备完毕了，快来领取吧。",
    Trigger = "ResourceCollect",
    Interval = 3
  },
  [18735] = {
    ID = 18735,
    CnID = "推送@离线24个小时",
    BaseSortID = 4,
    Title = "ClientPush_18735_Title|弥萨格通信",
    Body = "ClientPush_18735_Body|守密人，一切都好吗？大家在等着你传来的好消息。",
    Trigger = "OfflineXHours",
    TriggerArgs = {24}
  },
  [18733] = {
    ID = 18733,
    CnID = "推送@离线48个小时",
    BaseSortID = 5,
    Title = "ClientPush_18733_Title|弥萨格通信",
    Body = "ClientPush_18733_Body|守密人，任务执行得还顺利吗？拉蒙娜已经做好了启程的准备，正在等待你加入下一次调查。",
    Trigger = "OfflineXHours",
    TriggerArgs = {48}
  },
  [18732] = {
    ID = 18732,
    CnID = "推送@离线72个小时",
    BaseSortID = 6,
    Title = "ClientPush_18732_Title|弥萨格通信",
    Body = "ClientPush_18732_Body|守密人，你已经很久没回弥萨格报到了，大家都很想见到你。",
    Trigger = "OfflineXHours",
    TriggerArgs = {72}
  },
  [152413] = {
    ID = 152413,
    CnID = "推送@兑换商店刷新提醒",
    BaseSortID = 7,
    Title = "ClientPush_152413_Title|FROM:拉蒙娜",
    Body = "ClientPush_152413_Body|守密人，兑换商店重新进货了。嗯……有需要的物资就赶紧去采购吧。",
    Trigger = "ChangeShopUpdagte"
  },
  [152408] = {
    ID = 152408,
    CnID = "推送@融灾禁区赛季结束提醒",
    BaseSortID = 8,
    Title = "ClientPush_152408_Title|FROM:拉蒙娜",
    Body = "ClientPush_152408_Body|守密人，本赛季「融灾禁区」的封锁倒计时只剩下24小时了，记得留意一下。",
    Trigger = "RestrictedZoneSeasonExpire",
    TriggerArgs = {24}
  },
  [152409] = {
    ID = 152409,
    CnID = "推送@幻梦深潜赛季任务提醒",
    BaseSortID = 9,
    Title = "ClientPush_152409_Title|FROM:拉蒙娜",
    Body = "ClientPush_152409_Body|守密人，本赛季「幻梦深潜」距离结束还有24h，保持清醒，去完成剩下的任务吧。",
    Trigger = "PhantasmalDiveSeasonTaskExpire",
    TriggerArgs = {24}
  },
  [152410] = {
    ID = 152410,
    CnID = "推送@相位对弈预组模式赛季任务提醒",
    BaseSortID = 10,
    Title = "ClientPush_152410_Title|FROM:拉蒙娜",
    Body = "ClientPush_152410_Body|守密人，相位对弈赛季倒计时24h，预组任务尚未完成，策略不该留下漏洞。",
    Trigger = "AllPickSeasonTaskExpire",
    TriggerArgs = {24}
  },
  [152414] = {
    ID = 152414,
    CnID = "推送@相位对弈轮选模式赛季任务提醒",
    BaseSortID = 11,
    Title = "ClientPush_152414_Title|FROM:拉蒙娜",
    Body = "ClientPush_152414_Body|守密人，相位对弈赛季倒计时24h，轮选任务尚未完成，策略不该留下漏洞。",
    Trigger = "DraftPickSeasonTaskExpire",
    TriggerArgs = {24}
  },
  [152412] = {
    ID = 152412,
    CnID = "推送@疾驰的欢愉专列赛季任务提醒",
    BaseSortID = 12,
    Title = "ClientPush_152412_Title|FROM:拉蒙娜",
    Body = "ClientPush_152412_Body|守密人，「疾驰的欢愉专列」距离终点站只剩最后24h了。面板上还有未完成的赛季任务。",
    Trigger = "TrainSeasonTaskExpire",
    TriggerArgs = {24}
  },
  [152411] = {
    ID = 152411,
    CnID = "推送@学园礼赠更新提醒",
    BaseSortID = 13,
    Title = "ClientPush_152411_Title|FROM:拉蒙娜",
    Body = "ClientPush_152411_Body|守密人，弥萨格刚发放的礼品已经送达了，去「学园礼赠」查收一下吧。",
    Trigger = "GiftsfromMythagUpdate",
    TriggerArgs = {3}
  }
})
return ClientPush
