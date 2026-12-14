local CopyChapterModel, Super = NewClass("CopyChapterModel", BaseModel)
local Difficulty = CommonDefine.Difficulty

function CopyChapterModel:OnReset()
  self._hardMode = Difficulty.Normal
  self._stageGroupId = nil
  self._groupIdMap = nil
  self._groupIdList = nil
  Super.OnReset(self)
end

function CopyChapterModel:OnInit()
  self:OnReset()
end

function CopyChapterModel:GetHardMode()
  return self._hardMode
end

function CopyChapterModel:GetStageGroupId()
  return self._stageGroupId
end

function CopyChapterModel:GetRelatedStageGroupId(difficulty)
  return CopyDataUtils.GetMainCopyRelatedGroupId(self._stageGroupId, difficulty)
end

function CopyChapterModel:SetStageGroupId(stageGroupId)
  if self._stageGroupId == stageGroupId then
    return
  end
  self._stageGroupId = stageGroupId
  self._groupIdList = nil
  self:LocalNotify(NotifyId.OnCopyChapterStageGroupChanged, stageGroupId)
end

function CopyChapterModel:SetHardMode(newHardMode)
  if newHardMode == self._hardMode then
    return
  end
  self._hardMode = newHardMode
  self._groupIdList = nil
  if not self._stageGroupId then
    return
  end
  local groupIdMap = self:_GetGroupIdMap()
  local temp = groupIdMap[self._stageGroupId]
  local newStageGroupId = temp and temp[newHardMode] or self._stageGroupId
  if newStageGroupId ~= self._stageGroupId then
    self._stageGroupId = newStageGroupId
    self:LocalNotify(NotifyId.OnCopyChapterStageGroupChanged, newStageGroupId)
  end
end

function CopyChapterModel:GetPanelStageList(stageGroupId)
  local stageList = MainCopyDataUtils.GetChapterEntryStageList(stageGroupId)
  local panelStageList = {}
  local totalIndex = #stageList
  for index, stageData in ipairs(stageList) do
    table.insert(panelStageList, {
      stageData = stageData,
      index = index,
      totalIndex = totalIndex
    })
  end
  if 1 == #panelStageList then
    table.insert(panelStageList, 1, {})
  end
  table.insert(panelStageList, {})
  return panelStageList
end

function CopyChapterModel:GetPreStageGroup(stageGroupId)
  local groupIdList = self:_GetGroupIdList()
  for i, groupId in ipairs(groupIdList) do
    if groupId == stageGroupId then
      local preId = groupIdList[i - 1]
      if preId and CopyDataUtils.IsPrologue(preId) and (PlayerDataUtils.IsJpZone() or PlayerDataUtils.IsGlobalZone()) then
        return nil
      end
      return preId
    end
  end
end

function CopyChapterModel:GetNextStageGroup(stageGroupId)
  local groupIdList = self:_GetGroupIdList()
  for i, groupId in ipairs(groupIdList) do
    if groupId == stageGroupId then
      local nextGroupId = groupIdList[i + 1]
      if nextGroupId then
        local featureId = self:_GetFeatureId()
        local _, isUnlocked = PlayerDataUtils.IsFeatureUnlock(featureId, nextGroupId)
        if not isUnlocked then
          return
        end
        return nextGroupId
      end
      return
    end
  end
end

function CopyChapterModel:GetStageGroupName(stageGroupId)
  local stageGroupCfg = CopyDataUtils.GetStageGroupConfig(stageGroupId)
  if not stageGroupCfg then
    return ""
  end
  return LT.Text(stageGroupCfg.Name)
end

function CopyChapterModel:GetStageGroupChapter(stageGroupId)
  if not stageGroupId then
    return ""
  end
  if not CopyDataUtils.IsNewStageChapter(stageGroupId) then
    return CopyDataUtils.GetMainCopyName(MainCopyDataUtils.GetGroupId2Index()[stageGroupId])
  else
    local cfg = CopyDataUtils.GetStageGroupConfig(stageGroupId)
    if not cfg then
      return ""
    end
    return LT.Textf("MainLines_Chapterx", cfg.Sequence)
  end
end

function CopyChapterModel:IsHaveMap(stageId)
  local stageCfg = DT.Stage[stageId]
  return stageCfg.Map
end

function CopyChapterModel:GetStarCount(stageData)
  return stageData.star
end

function CopyChapterModel:_GetGroupIdMap()
  if self._groupIdMap then
    return self._groupIdMap
  end
  local groupIdMap = {}
  local copyType = CommonDefine.StageGroupType.MainCopy
  for groupId, groupInfo in pairs(DT.StageGroup) do
    if groupInfo.Type == copyType and groupInfo.HardMode then
      local hardId = groupInfo.HardMode[Difficulty.Hard] or groupId
      local superId = groupInfo.HardMode[Difficulty.Super] or groupId
      local temp = {}
      temp[Difficulty.Normal] = groupId
      temp[Difficulty.Hard] = hardId
      temp[Difficulty.Super] = superId
      groupIdMap[groupId] = temp
      groupIdMap[hardId] = temp
      groupIdMap[superId] = temp
    end
  end
  self._groupIdMap = groupIdMap
  return groupIdMap
end

function CopyChapterModel:_GetGroupIdList()
  if self._groupIdList then
    return self._groupIdList
  end
  local stageGroupCfg = CopyDataUtils.GetStageGroupConfig(self._stageGroupId)
  local chapterName = stageGroupCfg and stageGroupCfg.StageChapterText
  self._groupIdList = CopyDataUtils.CalculateChapterIndex(self._hardMode, chapterName)
  return self._groupIdList
end

function CopyChapterModel:_GetFeatureId()
  local featureId = CommonDefine.FeatureId.MainCopy
  if self._hardMode == Difficulty.Hard then
    featureId = CommonDefine.FeatureId.MainCopyHard
  elseif self._hardMode == Difficulty.Super then
    featureId = CommonDefine.FeatureId.MainCopyCrazy
  end
  return featureId
end

return CopyChapterModel
