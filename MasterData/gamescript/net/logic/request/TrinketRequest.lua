local TrinketRequest, Super = System.NewClass("TrinketRequest", ProtoBase)

function TrinketRequest:Startup()
  Super.Startup(self)
end

function TrinketRequest:Shutdown()
  Super.Shutdown(self)
end

function TrinketRequest:ClearData()
  Super.ClearData(self)
end

function TrinketRequest:OnShowTrinket()
  Logger.Debug("TrinketRequest:OnShowTrinket()")
  return NetworkMgr.Instance.Item:OnShowTrinket()
end

function TrinketRequest:OnLock(eid)
  Logger.Debug("TrinketRequest:OnLock(%s)", eid)
  return NetworkMgr.Instance.Item:OnLock(eid)
end

function TrinketRequest:OnUnLock(eid)
  Logger.Debug("TrinketRequest:OnUnLock(%s)", eid)
  return NetworkMgr.Instance.Item:OnUnlock(eid)
end

function TrinketRequest:OnPutOnTrinket(awakerTid, eid)
  Logger.Debug("TrinketRequest:OnPutOnTrinket(%s, %s)", awakerTid, eid)
  return NetworkMgr.Instance.Item:OnPutOnTrinket(awakerTid, eid)
end

function TrinketRequest:OnTakeoffTrinket(eid)
  Logger.Debug("TrinketRequest:OnTakeoffTrinket(%d)", eid)
  return NetworkMgr.Instance.Item:OnTakeoffTrinket(eid)
end

function TrinketRequest:OnUpgradeTrinket(eid, useEids)
  Logger.Debug("TrinketRequest:OnUpgradeTrinket(%s, %s)", eid, table.tostring(useEids, "", ""))
  return NetworkMgr.Instance.Item:OnUpgradeTrinket(eid, useEids)
end

function TrinketRequest:OnChooseTrinket(eid)
  Logger.Debug("TrinketRequest:OnChooseTrinket(%s)", eid)
  return NetworkMgr.Instance.Item:OnChooseTrinket(eid)
end

function TrinketRequest:OnRecommendTrinket(awakerTid, curTeamType, curTeamIndex)
  Logger.Debug("TrinketRequest:OnRecommendTrinket(%s,%s,%s)", awakerTid, curTeamType, curTeamIndex)
  return NetworkMgr.Instance.Awaker:OnRecommendTrinket(awakerTid, curTeamType, curTeamIndex)
end

function TrinketRequest:OnTakeoffAllTrinket(awakerTid)
  Logger.Debug("TrinketRequest:OnTakeoffAllTrinket(%s)", awakerTid)
  return NetworkMgr.Instance.Awaker:OnTakeoffAllTrinket(awakerTid)
end

function TrinketRequest:OnTrainingTrinket(uid, attrsLock, isAutoSupply)
  Logger.Debug("TrinketRequest:OnTrainingTrinket(%s, %s, %s)", uid, table.tostring(attrsLock, "", ""), isAutoSupply)
  return NetworkMgr.Instance.Item:OnTrainingTrinket(uid, attrsLock, isAutoSupply or false)
end

function TrinketRequest:OnAutoTrainingTrinket(uid, attrsLock, isAutoSupply, clientMaxTimes, chooseList)
  Logger.Debug("TrinketRequest:OnAutoTrainingTrinket(%s, %s, %s, %s, %s)", uid, table.tostring(attrsLock, "", ""), isAutoSupply, clientMaxTimes, table.tostring(chooseList or {}, "", ""))
  return NetworkMgr.Instance.Item:OnAutoTrainingTrinket(uid, attrsLock, isAutoSupply, clientMaxTimes, chooseList)
end

function TrinketRequest:OnTrinketConfirmTraining(uid)
  Logger.Debug("TrinketRequest:OnTrinketConfirmTraining(%s, %s)", uid)
  return NetworkMgr.Instance.Item:OnTrinketConfirmTraining(uid)
end

function TrinketRequest:OnOpen()
  Logger.Debug("TrinketRequest:OnOpen()")
  return NetworkMgr.Instance.Trinket:OnOpen()
end

function TrinketRequest:UpdateTrinketSuit(id, name, trinkets)
  Logger.Debug("TrinketRequest:UpdateTrinketSuit(%s, %s, %s)", id, name, trinkets)
  return NetworkMgr.Instance.Trinket:UpdateTrinketSuit(id, name, trinkets)
end

function TrinketRequest:RemoveTrinketSuit(id)
  Logger.Debug("TrinketRequest:RemoveTrinketSuit(%s)", id)
  return NetworkMgr.Instance.Trinket:RemoveTrinketSuit(id)
end

function TrinketRequest:BatchBindTrinkets(awakerTid, targetTrinkets, costTrinketUids)
  Logger.Debug("TrinketRequest:BatchBindTrinkets(%s, %s, %s)", awakerTid, table.tostring(targetTrinkets, "", ""), table.tostring(costTrinketUids, "", ""))
  return NetworkMgr.Instance.Trinket:BatchBindTrinkets(awakerTid, targetTrinkets, costTrinketUids)
end

return TrinketRequest
