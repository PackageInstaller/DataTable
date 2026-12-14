local StageRequest, Super = System.NewClass("StageRequest", ProtoBase)

function StageRequest:Startup()
  Super.Startup(self)
end

function StageRequest:Shutdown()
  Super.Shutdown(self)
end

function StageRequest:ClearData()
  Super.ClearData(self)
end

function StageRequest:GetStageInfo(featureID, copyID)
  Logger.Info("StageRequest.GetStageInfo", featureID, copyID)
  return NetworkMgr.Instance.Stage:GetStageInfo(featureID, copyID)
end

function StageRequest:GetStageInfoList(stageGroupIDList)
  Logger.Info("StageRequest.GetStageInfoList", table.concat(stageGroupIDList, ","))
  return NetworkMgr.Instance.Stage:GetStageInfoList(stageGroupIDList)
end

function StageRequest:Enter(stageID, teamIdx, assistAwakerTid, playerUid, extraParams)
  Logger.Info("StageRequest.Enter : ", stageID, teamIdx, assistAwakerTid, playerUid, table.tostring(extraParams or {}))
  return NetworkMgr.Instance.Stage:Enter(stageID, teamIdx, assistAwakerTid or 0, playerUid or 0, extraParams or {})
end

function StageRequest:EnterStageSecondMode(stageID, teamIdx, assistAwakerTid, playerUid)
  Logger.Info("StageRequest.EnterStageSecondMode : ", stageID, teamIdx, assistAwakerTid, playerUid)
  return NetworkMgr.Instance.Stage:EnterStageSecondMode(stageID, teamIdx, assistAwakerTid or 0, playerUid or 0)
end

function StageRequest:EnterSpecialStage(stageID, tAwakerTids, keeperSkillItem, teamIdx)
  Logger.Info("StageRequest.EnterSpecialStage", stageID, table.tostring(tAwakerTids), keeperSkillItem, teamIdx)
  return NetworkMgr.Instance.Stage:EnterSpecialStage(stageID, tAwakerTids, keeperSkillItem, teamIdx)
end

function StageRequest:UnlockStageByItem(stageID)
  Logger.Info("StageRequest.UnlockStageByItem", stageID)
  return NetworkMgr.Instance.Stage:UnlockStageByItem(stageID)
end

function StageRequest:UnlockStageGroupByItem(stageGroupId)
  Logger.Info("StageRequest.UnlockStageGroupByItem", stageGroupId)
  return NetworkMgr.Instance.Stage:UnlockStageGroupByItem(stageGroupId)
end

function StageRequest:Sweep(stageID, count, teamId)
  Logger.Info("StageRequest.MoppingUp", stageID, count, teamId)
  return NetworkMgr.Instance.Stage:MoppingUp(stageID, count, teamId)
end

function StageRequest:OnExit(stageID)
  Logger.Info("StageRequest.OnExit:", stageID)
  return NetworkMgr.Instance.Stage:Exit(stageID)
end

function StageRequest:OnSaveAndExit(stageID)
  Logger.Info("StageRequest.OnSaveAndExit:", stageID)
  return NetworkMgr.Instance.Stage:OnSaveAndExit(stageID)
end

function StageRequest:AwardProgress(copyID)
  Logger.Debug("StageRequest.ReqAwardProgress", copyID)
  return NetworkMgr.Instance.Stage:SendStageGroupStarList(copyID)
end

function StageRequest:AwardGet(copyID, star)
  Logger.Info("StageRequest.AwardGet", copyID, star)
  return NetworkMgr.Instance.Stage:GainStageGroupStarRw(copyID, star)
end

function StageRequest:OnGainUnlockStageGroupReward(stageGroupTid)
  Logger.Proto("[ac]StageRequest:OnGainUnlockStageGroupReward stageGroupTid=%s", stageGroupTid)
  return NetworkMgr.Instance.Stage:GainUnlockStageGroupReward(stageGroupTid)
end

function StageRequest:GetStageSpecialAwakerData(specialTeamId)
  Logger.Proto("StageRequest:GetStageSpecialAwakerData specialTeamId=%s", specialTeamId)
  return NetworkMgr.Instance.Stage:GetStageSpecialAwakerData(specialTeamId)
end

return StageRequest
