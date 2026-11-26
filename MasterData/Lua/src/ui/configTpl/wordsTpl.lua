local this = class("wordsTpl")
local table = G_Tables.TDWordsTable

local function isValidWords(val)
  return L_CommonUtil.isValid(val) and L_CommonUtil.isValid(val.words) and val.words.langKey ~= 0
end

local function tryGetInjectorOverride(key, paras)
  if not IS_EDITOR then
    return nil
  end
  local bridge = CS.Azur.Gameplay.EditorTool.LocalizationInjector.LocalizationInjectorBridge
  if bridge == nil then
    return nil
  end
  local override = bridge.GetOverride(key)
  if override == nil then
    return nil
  end
  if paras then
    return L_Lang:fmt(override, paras)
  end
  return override
end

function this:init(config)
end

function this:getTplById(id, paras)
  local val = table.GetData(id)
  if not isValidWords(val) then
    local override = tryGetInjectorOverride(id, paras)
    if override ~= nil then
      return override
    end
  end
  return L_Config:provider(val.words, paras)
end

function this:getValue(key, paras)
  local val = table.GetData(key)
  if not isValidWords(val) then
    local override = tryGetInjectorOverride(key, paras)
    if override ~= nil then
      return override
    end
    return key
  end
  return L_Config:provider(val.words, paras)
end

function this:getValueParam(key, ...)
  local val = table.GetData(key)
  local paras = {}
  local index = 0
  for _, v in pairs({
    ...
  }) do
    paras[index] = v
    index = index + 1
  end
  if not isValidWords(val) then
    local override = tryGetInjectorOverride(key, paras)
    if override ~= nil then
      return override
    end
  end
  return L_Config:provider(val.words, paras)
end

function this:getRawValue(key)
  return table.GetData(key)
end

function this:getAllData()
  return nil
end

return this
