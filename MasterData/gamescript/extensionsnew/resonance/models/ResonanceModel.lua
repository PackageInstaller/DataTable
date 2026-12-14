local ResonanceModel = NewClass("ResonanceModel", BaseModel)

local function GetCurrLevelCfg(tId)
  local resonanceConfig = DT.Resonance[tId]
  if not resonanceConfig or not resonanceConfig.data_list then
    return nil
  end
  local lv = math.max(1, ResonanceDataUtils.GetResonanceLevel(tId))
  return resonanceConfig.data_list[lv]
end

function ResonanceModel:OnInit()
end

function ResonanceModel:OnReset()
  self._resonanceGroupId = nil
  self._selectResonanceID = 0
end

function ResonanceModel:SetContext(resonanceGroupId)
  self._resonanceGroupId = resonanceGroupId
  self._selectResonanceID = 0
end

function ResonanceModel:GetResonanceGroupId()
  return self._resonanceGroupId
end

function ResonanceModel:GetSelectResonanceID()
  return self._selectResonanceID
end

function ResonanceModel:SetSelectResonanceID(selectResonanceID)
  self._selectResonanceID = selectResonanceID
  self:Notify(NotifyId.OnResonanceSelectChanged, selectResonanceID)
end

function ResonanceModel:GetResonancesList()
  return ResonanceDataUtils.GetResonanceConfigByGroupId(self._resonanceGroupId)
end

function ResonanceModel:GetResonanceName(tId)
  return ResonanceDataUtils.GetResonanceName(tId)
end

function ResonanceModel:GetResonanceLevel(tId)
  return ResonanceDataUtils.GetResonanceLevel(tId)
end

function ResonanceModel:GetResonanceMaxLevel(tId)
  return ResonanceDataUtils.GetResonanceMaxLevel(tId)
end

function ResonanceModel:GetResonanceLevelProgress(tId)
  local currLv = ResonanceDataUtils.GetResonanceLevel(tId)
  local maxLevel = ResonanceDataUtils.GetResonanceMaxLevel(tId)
  return currLv .. "/" .. maxLevel
end

function ResonanceModel:GetResonanceLevelsConfig(tId)
  local resonanceConfig = DT.Resonance[tId]
  if not resonanceConfig then
    return
  end
  return resonanceConfig.data_list
end

function ResonanceModel:GetResonanceIcon(tId)
  local lvCfg = GetCurrLevelCfg(tId)
  return lvCfg and lvCfg.Icon
end

function ResonanceModel:GetResonanceUnlockIcon(tId)
  local lvCfg = GetCurrLevelCfg(tId)
  return lvCfg and lvCfg.UnlockIcon
end

function ResonanceModel:GetResonanceUnactionIcon(tId)
  local lvCfg = GetCurrLevelCfg(tId)
  return lvCfg and lvCfg.UnactIcon
end

function ResonanceModel:GetResonanceType(tId)
  local lvCfg = GetCurrLevelCfg(tId)
  return lvCfg and lvCfg.Type
end

function ResonanceModel:GetResonanceLevelDesc(tId, level)
  local levelConfigs = self:GetResonanceLevelsConfig(tId)
  local lvCfg = levelConfigs and levelConfigs[level]
  if not lvCfg then
    return ""
  end
  return string.format("Lv.%d   %s", level, LT.Text(lvCfg.Desc))
end

function ResonanceModel:GetResonanceLevelDescColorType(tId, level)
  local currLv = ResonanceDataUtils.GetResonanceLevel(tId)
  if level < currLv then
    return 1
  end
  if level == currLv then
    return 2
  end
  return 3
end

function ResonanceModel:GetResonanceStory(tId)
  local levelConfigs = self:GetResonanceLevelsConfig(tId)
  local lvCfg = levelConfigs and levelConfigs[1]
  if not lvCfg then
    return ""
  end
  return LT.Text(lvCfg.Story)
end

function ResonanceModel:CheckResonanceMaxLevel(tId)
  return ResonanceDataUtils.IsResonanceArriveMaxLevel(tId)
end

function ResonanceModel:CheckResonanceUpgradeMaterialEnough(tId)
  return ResonanceDataUtils.IsResonanceUpgradeMaterialEnough(tId)
end

function ResonanceModel:CheckResonanceUpgradeButtonState(tId)
  local resonance = ResonanceDataUtils.GetResonance(tId)
  if resonance.isDefaultActiveResonace and self:CheckResonanceMaxLevel(tId) then
    return CommonDefine.BtnType.Unclickable
  end
  if not ResonanceDataUtils.IsResonanceUnLocked(tId) then
    return CommonDefine.BtnType.High
  end
  if self:CheckResonanceMaxLevel(tId) then
    return CommonDefine.BtnType.Unclickable
  end
  return CommonDefine.BtnType.Normal
end

function ResonanceModel:GetResonanceUpgradeButtonStateText(tId)
  local resonance = ResonanceDataUtils.GetResonance(tId)
  if resonance.isDefaultActiveResonace and self:CheckResonanceMaxLevel(tId) then
    return "<color=#ffffff>" .. LT.Text("ResonanceActiveDefault") .. "</color>"
  end
  if not ResonanceDataUtils.IsResonanceUnLocked(tId) then
    return "<color=#ffffff>" .. LT.Text("ResonanceUnlockText") .. "</color>"
  end
  if self:CheckResonanceMaxLevel(tId) then
    return "<color=#ffffff>" .. LT.Text("ResonanceArriveMaxLevelText") .. "</color>"
  end
  if 0 == ResonanceDataUtils.GetResonanceLevel(tId) then
    return LT.Text("ResonanceActiveText")
  end
  return LT.Text("ResonanceUpgradeText")
end

function ResonanceModel:GetResonanceGroupTotalLevel()
  return ResonanceDataUtils.GetResonanceGroupTotalLevel(self._resonanceGroupId)
end

return ResonanceModel
