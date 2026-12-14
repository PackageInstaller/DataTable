local WorldStageEventOptionModel = NewClass("WorldStageEventOptionModel")

function WorldStageEventOptionModel:ctor(optionDisplayList)
  self._optionDisplayList = optionDisplayList or {}
  self._curShowIdx = 1
end

function WorldStageEventOptionModel:Init()
end

function WorldStageEventOptionModel:Reset()
  self._optionDisplayList = {}
  self._curShowIdx = 1
end

function WorldStageEventOptionModel:GetCurShowIdx()
  return self._curShowIdx
end

function WorldStageEventOptionModel:SetCurShowIdx(idx)
  local count = #self._optionDisplayList
  if count <= 1 then
    return
  end
  if idx < 1 then
    idx = count
  elseif count < idx then
    idx = 1
  end
  self._curShowIdx = idx
end

function WorldStageEventOptionModel:GetCurShowData()
  return self._optionDisplayList[self._curShowIdx]
end

function WorldStageEventOptionModel:GetCfgName()
  local data = self:GetCurShowData()
  return data and data.cfgName
end

function WorldStageEventOptionModel:GetArgList()
  local data = self:GetCurShowData()
  return data and data.content or {}
end

function WorldStageEventOptionModel:GetCurShowType()
  local cfgName = self:GetCfgName()
  local argList = self:GetArgList()
  if cfgName == CommonDefine.DisplayType.Skill then
    return CommonDefine.WorldEventOptionType.DisplayCardList
  elseif 1 == #argList then
    return CommonDefine.WorldEventOptionType.DisplayPanel
  end
  return CommonDefine.WorldEventOptionType.DisplayListPanel
end

function WorldStageEventOptionModel:GetDisplayCount()
  return #self._optionDisplayList
end

function WorldStageEventOptionModel:_GetDisplayConfig(cfgName, cfgId)
  if cfgName == CommonDefine.DisplayType.RelicConfig then
    return DT.RelicConfig[cfgId]
  elseif cfgName == CommonDefine.DisplayType.EnchantConfig then
    return DT.EnchantConfig[cfgId]
  elseif cfgName == CommonDefine.DisplayType.Skill then
    return DT.Skill[cfgId]
  end
  return nil
end

function WorldStageEventOptionModel:GetDisplayName(cfgName, cfgId)
  local config = self:_GetDisplayConfig(cfgName, cfgId)
  if config then
    return LT.Text(config.Name)
  end
  return ""
end

function WorldStageEventOptionModel:GetDisplaySubName(cfgName, cfgId)
  local config = self:_GetDisplayConfig(cfgName, cfgId)
  if not config then
    return ""
  end
  if cfgName == CommonDefine.DisplayType.RelicConfig then
    local relicTypeMap = CommonDefine.GetRelicTypeNameMap()
    return relicTypeMap[config.Quality] or ""
  elseif cfgName == CommonDefine.DisplayType.EnchantConfig then
    local enchantTypeMap = CommonDefine.GetEnchantTypeNameMap()
    return enchantTypeMap[config.Quality] or ""
  end
  return ""
end

function WorldStageEventOptionModel:GetDisplayDescription(cfgName, cfgId)
  local ok, out = pcall(function()
    if cfgName == CommonDefine.DisplayType.RelicConfig then
      return RelicDataUtils.GetRelicDesc(cfgId, DataCenter.playerData.DRole.level) or ""
    elseif cfgName == CommonDefine.DisplayType.EnchantConfig then
      return SkillUtils.GetEnchantDesc(cfgId) or ""
    else
      local config = self:_GetDisplayConfig(cfgName, cfgId)
      return config and config.Desc or ""
    end
  end)
  if ok and type(out) == "string" then
    return out
  end
  return ""
end

function WorldStageEventOptionModel:GetDisplaySpecialDesc(cfgName, cfgId)
  local config = self:_GetDisplayConfig(cfgName, cfgId)
  if config then
    return LT.Text(config.StoryDesc or "")
  end
  return ""
end

function WorldStageEventOptionModel:GetDisplayIcon(cfgName, cfgId)
  local config = self:_GetDisplayConfig(cfgName, cfgId)
  if config then
    return config.Icon
  end
  return nil
end

return WorldStageEventOptionModel
