local table = _ENV.table
local WorldRequest, Super = System.NewClass("WorldRequest", ProtoBase)

function WorldRequest:Startup()
  Super.Startup(self)
end

function WorldRequest:Shutdown()
  Super.Shutdown(self)
end

function WorldRequest:ClearData()
  Super.ClearData(self)
end

function WorldRequest:OnTriggerEvent(evuuid)
  Logger.Info("OnTriggerEvent: 事件触发 evUid=%s", evuuid)
  local data, errcode = NetworkMgr.Instance.GearEvent:OnTriggerEvent(evuuid)
  return data, errcode
end

function WorldRequest:OnEventOptionHandle(optionTid, isPlot)
  isPlot = isPlot or 0
  Logger.Info("OnEventOptionHandle: OptionTid=%s isPlot=%s", optionTid, isPlot)
  local data, errcode = NetworkMgr.Instance.GearEvent:OnOptionHandle(optionTid, isPlot)
  return data, errcode
end

function WorldRequest:OnHandleEffect(uid, params)
  Logger.Info("WorldRequest:OnHandleEffect: ", uid, table.tostring(params, "  ", "  "))
  local data, errcode = NetworkMgr.Instance.WorldEffect:HandleEffect(uid, params)
  return data, errcode
end

function WorldRequest:SelectChaosRelic(tid)
  Logger.Info("WorldRequest:SelectChaosRelic: ", tid)
  local data, errcode = NetworkMgr.Instance.WorldRelic:SelectChaosRelic(tid)
  return data, errcode
end

function WorldRequest:OnCheckCondition(conditionStr)
  Logger.Info("OnCheckCondition: conditionStr=%s", conditionStr)
  local data, errcode = NetworkMgr.Instance.GearEvent:OnCheckCondition(conditionStr)
  return data, errcode
end

function WorldRequest:OnEventShopHandle(itemUid, shopType)
  Logger.Info("OnEventShopHandle: itemUid=%s shopType=%s", itemUid, shopType)
  local data, errcode = NetworkMgr.Instance.GearEvent:OnShopHandle(itemUid, shopType)
  return data, errcode
end

function WorldRequest:OnEventCampRestHandle()
  Logger.Info("OnEventCampRestHandle ")
  local data, errcode = NetworkMgr.Instance.GearEvent:OnCampHandle(1, 0)
  return data, errcode
end

function WorldRequest:OnEventNodeRefresh(refreshType)
  Logger.Info("OnEventRefresh : carduuid=%s %s", refreshType)
  local data, errcode = NetworkMgr.Instance.GearEvent:OnNodeRefresh(refreshType or "")
  return data, errcode
end

function WorldRequest:OnRpgBattleEnd(battleRet, battleData)
  Logger.Info("OnRpgBattleEnd: ret=%s data=%s", battleRet, table.tostring(battleData))
  local data, errcode = NetworkMgr.Instance.GearEvent:OnBattleRet(battleRet, battleData or {})
  return data, errcode
end

function WorldRequest:OnGainEventPrize(prizes, giveUpGold)
  Logger.Info("OnGainEventPrize: data=%s, giveUpGold:%s", table.tostring(prizes), tostring(giveUpGold))
  local data, errcode = NetworkMgr.Instance.GearEvent:OnGainEventPrize(prizes, giveUpGold)
  return data, errcode
end

function WorldRequest:OnGainEventAllPrize(data)
  Logger.Info("OnGainEventAllPrize: data = %s", table.tostring(data))
  local ret_data, errcode = NetworkMgr.Instance.GearEvent:OnGainEventPrize(data)
  return ret_data, errcode
end

function WorldRequest:OnRelicHandle(evUid, relicList, changeRelicList)
  Logger.Info("OnRelicHandle: evUid=%s relicList%s, changeRelicList=%s", evUid, table.tostring(relicList, "", ""), table.tostring(changeRelicList or {}, "", ""))
  local data, errcode = NetworkMgr.Instance.GearEvent:OnRelicHandle(evUid, relicList, changeRelicList or {})
  return data, errcode
end

function WorldRequest:OnEventHandle(param)
  Logger.Info("%sOnEventHandle: param=%s", self.__name, table.tostring(param, "", ""))
  return NetworkMgr.Instance.GearEvent:OnEventHandle(param)
end

function WorldRequest:PutRune(uid, runeTid)
  Logger.Info("WorldRequest:PutRune: ", self.__name, uid, runeTid)
  return NetworkMgr.Instance.WorldCards:PutRune(uid, runeTid)
end

function WorldRequest:OnGiveupNode(evUid)
  Logger.Info("%sOnGiveupNode: evUid=%s", self.__name, evUid)
  return NetworkMgr.Instance.GearEvent:OnGiveupNode(evUid)
end

function WorldRequest:OnSyncRoleAttr(data)
  Logger.Info("OnSyncRoleAttr: data = %s", table.tostring(data))
  local ret_data, errcode = NetworkMgr.Instance.WorldRoles:OnRoleAttr(data)
  return ret_data, errcode
end

function WorldRequest:OnAddCard(info)
  Logger.Info("OnAddCard: cardTid %s", table.tostring(info))
  local data, errcode = NetworkMgr.Instance.WorldCards:OnClientByAddCard(info)
  return data, errcode
end

function WorldRequest:OnPlotSayHandle(dialogTid, eventUid)
  Logger.Info("OnPlotSayHandle: dialogTid %s, %s", dialogTid, eventUid)
  local data, errcode = NetworkMgr.Instance.GearEvent:OnPlotSayHandle(dialogTid, eventUid)
  return data, errcode
end

function WorldRequest:OnPlotSayEnd(dialogTid)
  Logger.Info("OnPlotSayEnd: dialogTid %s", dialogTid)
  local data, errcode = NetworkMgr.Instance.City:OnPlotSayEnd(dialogTid, 0)
  return data, errcode
end

function WorldRequest:OnShowCopiesTask()
  local data, errcode = NetworkMgr.Instance.WorldCourse:OnShowCopiesTask()
  return data, errcode
end

function WorldRequest:OnGainFinishPrize(unitTid)
  Logger.Info("OnGainFinishPrize: unitTid:%s", unitTid)
  local data, errcode = NetworkMgr.Instance.WorldCourse:OnGainFinishPrize(unitTid)
  return data, errcode
end

function WorldRequest:OnShowModuleList()
  local data, errcode = NetworkMgr.Instance.WorldCourse:OnShowModuleList()
  return data, errcode
end

function WorldRequest:OnShowModule(moduleTid)
  Logger.Info("显示课题分某个模块数据,请求: moduleTid:%s", moduleTid)
  local data, errcode = NetworkMgr.Instance.WorldCourse:OnShowModule(moduleTid)
  return data, errcode
end

function WorldRequest:OnGetCurKeepRelicData()
  Logger.Info("OnGetCurKeepRelicData discard discard discard discard discard discard discard discard discard discard")
end

function WorldRequest:OnSetCurKeepRelicData(index, relicUid)
  Logger.Info("OnGetCurKeepRelicData")
  local data, errcode = NetworkMgr.Instance.WorldRelic:SetKeepRelic(index, relicUid)
  return data, errcode
end

function WorldRequest:OnChooseGameRelics(relicTids)
  Logger.Info("OnChooseGameRelics")
  local data, errcode = NetworkMgr.Instance.WorldRelic:ChooseGameRelics(relicTids)
  return data, errcode
end

function WorldRequest:OnMove(x, y)
  return NetworkMgr.Instance.Map:OnMove(x, y)
end

function WorldRequest:GetWorldResonanceGroup()
  Logger.Info("WorldRequest:GetWorldResonanceGroup")
  local data, errcode = NetworkMgr.Instance.WorldTalent:GetWorldResonanceGroup()
  return data, errcode
end

function WorldRequest:OnGearChoose(uid, index)
  Logger.Info("OnStageEventChoose param=" .. uid, index)
  return NetworkMgr.Instance.GearMgr:OnChoose(uid, index)
end

function WorldRequest:OnTrigger(uid, extraParams)
  Logger.Info("WorldRequest.OnTrigger", uid, table.tostring(extraParams), debug.traceback())
  return NetworkMgr.Instance.GearMgr:OnTrigger(uid, extraParams)
end

function WorldRequest:OnGearHandle(...)
  Logger.Info("WorldRequest:OnGearHandle", table.tostring({
    ...
  }))
  return NetworkMgr.Instance.GearMgr:OnHandle(...)
end

function WorldRequest:OnGearGainBattlePrize(param)
  Logger.Info("OnGearGainBattlePrize", table.tostring(param))
  return NetworkMgr.Instance.GearMgr:OnGainBattlePrize(param)
end

function WorldRequest:OnGearShopRefresh(params)
  Logger.Info("OnGearShopRefresh: params=%s", table.tostring(params))
  return NetworkMgr.Instance.GearMgr:OnShopRefresh(params)
end

function WorldRequest:OnShopCustomCmd()
  Logger.Info("OnShopCustomCmd")
  return NetworkMgr.Instance.GearMgr:OnShopCustomCmd()
end

function WorldRequest:OnEnhanceRelic(params)
  Logger.Info("OnEnhanceRelic: params=%s", table.tostring(params))
  return NetworkMgr.Instance.GearMgr:OnEnhanceRelic(params)
end

function WorldRequest:OnCmdChooseTarget(cmdUid, uids)
  return NetworkMgr.Instance.CmdMgr:OnCmdChooseTarget(cmdUid, uids)
end

function WorldRequest:OnPlotEnd()
  Logger.Info("%s OnPlotEnd", self.__name)
  return NetworkMgr.Instance.Map:OnPlotEnd()
end

function WorldRequest:OnGearClose(uid)
  Logger.Info("%s OnGearClose", self.__name)
  return NetworkMgr.Instance.GearMgr:OnClose(uid)
end

function WorldRequest:OnRevive(chooseRet)
  Logger.Proto("%s OnRevive: chooseRet=%s", self.__name, chooseRet)
  return NetworkMgr.Instance.WorldRoles.OnRevive(chooseRet)
end

function WorldRequest:OnReceiveCommand(msgId, msgData)
  Logger.Info("Battle ,请求: msg:%s", msgId, table.tostring(msgData, "", ""))
  NetworkMgr.Instance.Battle.OnReceiveCommand(msgId, msgData or {})
  return true
end

function WorldRequest:StartBattle(boolVal)
  Logger.Info("Battle ,请求: msg:StartBattle:%s", boolVal)
  return NetworkMgr.Instance.Battle:StartBattle(boolVal)
end

function WorldRequest:AfterInitBattleRender()
  Logger.Info("Battle ,请求: msg:AfterInitBattleRender")
  NetworkMgr.Instance.Battle.AfterInitBattleRender()
end

function WorldRequest:ExitBattle()
  Logger.Info("Battle ,请求: msg:ExitBattle")
  local data, errcode = NetworkMgr.Instance.Battle:ExitBattle()
  return data, errcode
end

return WorldRequest
