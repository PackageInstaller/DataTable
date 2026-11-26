local this = class("game_events_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsTable.GetInstance()

function this:getLineOffset(key)
  return core:GetRowOffset(key)
end

function this:getLen()
  return core.count or 0
end

function this:getKeys()
  return core:GetKeysEnumerator()
end

this.indexMap = {
  id = 0,
  show = 1,
  name = 2,
  type = 3,
  sort = 4,
  systemId = 5,
  unlockShow = 6,
  preShowCondition = 7,
  quickUnlock = 8,
  quickUnlockTips = 9,
  condition = 10,
  lockText = 11,
  lockJump = 12,
  eventClosed = 13,
  closedTipsEmailId = 14,
  guideTaskId = 15,
  endTaskId = 16,
  filterMarkId = 17,
  commonJump = 18,
  tabBg = 19,
  tabImg = 20,
  typeIcon = 21,
  endShowType = 22,
  timelimit = 23,
  fakeTime = 24,
  autoWindow = 25,
  desc = 26,
  dropList = 27,
  rewardShow = 28,
  help = 29,
  eventKV = 30,
  eventTittle = 31,
  eventShare = 32,
  eventShareQR = 33,
  eventShareDrop = 34,
  currencyid = 35,
  ptShopId = 36,
  ptCurrencyId = 37,
  ptCurrencyMax = 38,
  param = 39,
  loopType = 40,
  loopInterval = 41,
  loopTime = 42,
  rewardShowIcon = 43,
  rewardShowTips = 44,
  buttonIcon = 45,
  ptShopIcon = 46,
  ptShopName = 47,
  taskIcon = 48,
  taskName = 49,
  taskJump = 50,
  paramIcon = 51,
  paramName = 52,
  paramJump = 53,
  timeRGB = 54,
  decRGB = 55,
  rewardShowRGB = 56,
  jumpRGB = 57,
  ptTaskRGB = 58
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getShow(offset)
  return core:GetInt(offset, this.indexMap.show)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getType(offset)
  return core:GetInt(offset, this.indexMap.type)
end

function this:_getSort(offset)
  return core:GetInt(offset, this.indexMap.sort)
end

function this:_getSystemid(offset)
  return core:GetInt(offset, this.indexMap.systemId)
end

function this:_getUnlockshow(offset)
  return core:GetInt(offset, this.indexMap.unlockShow)
end

function this:_getPreshowcondition(offset)
  local str = core:GetVString(offset, this.indexMap.preShowCondition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.listCondition)
end

function this:_getQuickunlock(offset)
  local str = core:GetVString(offset, this.indexMap.quickUnlock).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.listCondition)
end

function this:_getQuickunlocktips(offset)
  return core:GetInt(offset, this.indexMap.quickUnlockTips)
end

function this:_getCondition(offset)
  local str = core:GetVString(offset, this.indexMap.condition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.listCondition)
end

function this:_getLocktext(offset)
  local langStrList = G_TableMgrIns:GetListLangStr("game_events", core:GetVString(offset, this.indexMap.lockText))
  return G_ConfigParser.ParseConfigStr(langStrList, G_ConfigConst.ParseType.listLangstring, "game_events")
end

function this:_getLockjump(offset)
  local str = core:GetVString(offset, this.indexMap.lockJump).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getEventclosed(offset)
  local str = core:GetVString(offset, this.indexMap.eventClosed).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.listCondition)
end

function this:_getClosedtipsemailid(offset)
  return core:GetInt(offset, this.indexMap.closedTipsEmailId)
end

function this:_getGuidetaskid(offset)
  return core:GetInt(offset, this.indexMap.guideTaskId)
end

function this:_getEndtaskid(offset)
  return core:GetInt(offset, this.indexMap.endTaskId)
end

function this:_getFiltermarkid(offset)
  return core:GetInt(offset, this.indexMap.filterMarkId)
end

function this:_getCommonjump(offset)
  return core:GetInt(offset, this.indexMap.commonJump)
end

function this:_getTabbg(offset)
  local str = core:GetVString(offset, this.indexMap.tabBg).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getTabimg(offset)
  local str = core:GetVString(offset, this.indexMap.tabImg).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getTypeicon(offset)
  local str = core:GetVString(offset, this.indexMap.typeIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getEndshowtype(offset)
  return core:GetInt(offset, this.indexMap.endShowType)
end

function this:_getTimelimit(offset)
  return core:GetInt(offset, this.indexMap.timelimit)
end

function this:_getFaketime(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events", core:GetVString(offset, this.indexMap.fakeTime))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "fakeTime")
end

function this:_getAutowindow(offset)
  return core:GetInt(offset, this.indexMap.autoWindow)
end

function this:_getDesc(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events", core:GetVString(offset, this.indexMap.desc))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "desc")
end

function this:_getDroplist(offset)
  local str = core:GetVString(offset, this.indexMap.dropList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getRewardshow(offset)
  local str = core:GetVString(offset, this.indexMap.rewardShow).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getHelp(offset)
  return core:GetInt(offset, this.indexMap.help)
end

function this:_getEventkv(offset)
  local str = core:GetVString(offset, this.indexMap.eventKV).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getEventtittle(offset)
  local str = core:GetVString(offset, this.indexMap.eventTittle).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getEventshare(offset)
  return core:GetBool(offset, this.indexMap.eventShare)
end

function this:_getEventshareqr(offset)
  local str = core:GetVString(offset, this.indexMap.eventShareQR).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getEventsharedrop(offset)
  return core:GetInt(offset, this.indexMap.eventShareDrop)
end

function this:_getCurrencyid(offset)
  return core:GetInt(offset, this.indexMap.currencyid)
end

function this:_getPtshopid(offset)
  return core:GetInt(offset, this.indexMap.ptShopId)
end

function this:_getPtcurrencyid(offset)
  return core:GetInt(offset, this.indexMap.ptCurrencyId)
end

function this:_getPtcurrencymax(offset)
  return core:GetInt(offset, this.indexMap.ptCurrencyMax)
end

function this:_getParam(offset)
  local str = core:GetVString(offset, this.indexMap.param).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getLooptype(offset)
  return core:GetInt(offset, this.indexMap.loopType)
end

function this:_getLoopinterval(offset)
  return core:GetInt(offset, this.indexMap.loopInterval)
end

function this:_getLooptime(offset)
  return core:GetInt(offset, this.indexMap.loopTime)
end

function this:_getRewardshowicon(offset)
  local str = core:GetVString(offset, this.indexMap.rewardShowIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 0)
end

function this:_getRewardshowtips(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events", core:GetVString(offset, this.indexMap.rewardShowTips))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "rewardShowTips")
end

function this:_getButtonicon(offset)
  local str = core:GetVString(offset, this.indexMap.buttonIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 0)
end

function this:_getPtshopicon(offset)
  local str = core:GetVString(offset, this.indexMap.ptShopIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 0)
end

function this:_getPtshopname(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events", core:GetVString(offset, this.indexMap.ptShopName))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "ptShopName")
end

function this:_getTaskicon(offset)
  local str = core:GetVString(offset, this.indexMap.taskIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 0)
end

function this:_getTaskname(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events", core:GetVString(offset, this.indexMap.taskName))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "taskName")
end

function this:_getTaskjump(offset)
  return core:GetInt(offset, this.indexMap.taskJump)
end

function this:_getParamicon(offset)
  local str = core:GetVString(offset, this.indexMap.paramIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 0)
end

function this:_getParamname(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events", core:GetVString(offset, this.indexMap.paramName))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "paramName")
end

function this:_getParamjump(offset)
  return core:GetInt(offset, this.indexMap.paramJump)
end

function this:_getTimergb(offset)
  return core:GetVString(offset, this.indexMap.timeRGB).value
end

function this:_getDecrgb(offset)
  return core:GetVString(offset, this.indexMap.decRGB).value
end

function this:_getRewardshowrgb(offset)
  return core:GetVString(offset, this.indexMap.rewardShowRGB).value
end

function this:_getJumprgb(offset)
  return core:GetVString(offset, this.indexMap.jumpRGB).value
end

function this:_getPttaskrgb(offset)
  return core:GetVString(offset, this.indexMap.ptTaskRGB).value
end

this.keyToMethodsMap = {
  id = this._getId,
  show = this._getShow,
  name = this._getName,
  type = this._getType,
  sort = this._getSort,
  systemId = this._getSystemid,
  unlockShow = this._getUnlockshow,
  preShowCondition = this._getPreshowcondition,
  quickUnlock = this._getQuickunlock,
  quickUnlockTips = this._getQuickunlocktips,
  condition = this._getCondition,
  lockText = this._getLocktext,
  lockJump = this._getLockjump,
  eventClosed = this._getEventclosed,
  closedTipsEmailId = this._getClosedtipsemailid,
  guideTaskId = this._getGuidetaskid,
  endTaskId = this._getEndtaskid,
  filterMarkId = this._getFiltermarkid,
  commonJump = this._getCommonjump,
  tabBg = this._getTabbg,
  tabImg = this._getTabimg,
  typeIcon = this._getTypeicon,
  endShowType = this._getEndshowtype,
  timelimit = this._getTimelimit,
  fakeTime = this._getFaketime,
  autoWindow = this._getAutowindow,
  desc = this._getDesc,
  dropList = this._getDroplist,
  rewardShow = this._getRewardshow,
  help = this._getHelp,
  eventKV = this._getEventkv,
  eventTittle = this._getEventtittle,
  eventShare = this._getEventshare,
  eventShareQR = this._getEventshareqr,
  eventShareDrop = this._getEventsharedrop,
  currencyid = this._getCurrencyid,
  ptShopId = this._getPtshopid,
  ptCurrencyId = this._getPtcurrencyid,
  ptCurrencyMax = this._getPtcurrencymax,
  param = this._getParam,
  loopType = this._getLooptype,
  loopInterval = this._getLoopinterval,
  loopTime = this._getLooptime,
  rewardShowIcon = this._getRewardshowicon,
  rewardShowTips = this._getRewardshowtips,
  buttonIcon = this._getButtonicon,
  ptShopIcon = this._getPtshopicon,
  ptShopName = this._getPtshopname,
  taskIcon = this._getTaskicon,
  taskName = this._getTaskname,
  taskJump = this._getTaskjump,
  paramIcon = this._getParamicon,
  paramName = this._getParamname,
  paramJump = this._getParamjump,
  timeRGB = this._getTimergb,
  decRGB = this._getDecrgb,
  rewardShowRGB = this._getRewardshowrgb,
  jumpRGB = this._getJumprgb,
  ptTaskRGB = this._getPttaskrgb
}
return this
