local WorldStageMainModel, Super = NewClass("WorldStageMainModel", BaseModel)

function WorldStageMainModel:ctor()
  Super.ctor(self)
end

function WorldStageMainModel:OnInit()
  self:OnReset()
  EventMgr.Instance.OnProtoMsgResponse:RegisterEvent(System.fn(self, self._OnProtoMsgResponse))
end

function WorldStageMainModel:OnReset()
  self._stageGroupId = 0
  self._stageId = 0
  self._stageData = nil
end

function WorldStageMainModel:SetStageInfo(stageGroupId, stageId, stageData)
  self._stageGroupId = stageGroupId
  self._stageId = stageId
  self._stageData = stageData
end

function WorldStageMainModel:GetStageGroupId()
  return self._stageGroupId
end

function WorldStageMainModel:GetStageId()
  return self._stageId
end

function WorldStageMainModel:GetStageData()
  return self._stageData
end

function WorldStageMainModel:GetStageGroupType()
  local cfg = DT.StageGroup[self._stageGroupId]
  return cfg and cfg.Type or 0
end

function WorldStageMainModel:OnPlayerAttrsChanged()
  self:LocalNotify(NotifyId.OnWorldStageMainHpChanged)
  self:LocalNotify(NotifyId.OnWorldStageMainCardCountChanged)
  self:LocalNotify(NotifyId.OnWorldStageMainEnergyChanged)
  self:LocalNotify(NotifyId.OnWorldStageMainRelicSlotLimitChanged)
end

function WorldStageMainModel:OnCurrencyChanged()
  self:LocalNotify(NotifyId.OnWorldStageMainGoldChanged)
end

function WorldStageMainModel:OnRespawn()
  self:LocalNotify(NotifyId.OnWorldStageMainRespawn)
end

function WorldStageMainModel:OnCardCountChanged()
  self:LocalNotify(NotifyId.OnWorldStageMainCardCountChanged)
end

function WorldStageMainModel:OnRelicKeyChanged()
  self:LocalNotify(NotifyId.OnWorldStageMainRelicKeyChanged)
end

function WorldStageMainModel:_OnProtoMsgResponse(funcName)
  if "OnSyncWorldTaskData" == funcName or "OnSyncWorldStats" == funcName or "OnRespawn" == funcName then
    self:LocalNotify(NotifyId.OnWorldStageDailyChallengeTaskNeedRefresh)
  elseif "OnSyncWorldAchivementData" == funcName then
    self:LocalNotify(NotifyId.OnWorldStageAchievementDataChanged)
  end
end

function WorldStageMainModel:NotifyRailWayWorldChanged()
  self:LocalNotify(NotifyId.OnCopyChapterRailWayChanged)
end

return WorldStageMainModel
