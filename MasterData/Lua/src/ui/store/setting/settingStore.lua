local this = class("settingStore", G_BaseStore)
this:importPartialClass(require(L_R.store .. "setting.settingState"))
this.saveKey = {
  setting_normal = "setting_%s_%s",
  setting_startPos = "setting_startPos_%s",
  setting_pos = "setting_pos_%s",
  setting_startPos_joystickObj = "setting_startPos_joystickObj",
  setting_pos_joystickObj = "setting_pos_joystickObj"
}
this.event = {
  refreshEquipment = "refreshEquipment",
  refreshSceneQuality = "refreshQuality",
  refreshBright = "refreshBright",
  refreshContrast = "refreshContrast",
  refreshSaturation = "refreshSaturation",
  changeKey = "changeKey",
  showStateChange = "showStateChange",
  refreshMultiPlayerNum = "refreshMultiPlayerNum"
}
this.resolutions = {}

function this:ctor()
  self.adapter = nil
  self:injectAdapter()
  this.super.ctor(self)
end

function this:clear()
end

function this:injectAdapter()
  local equip = L_DeviceTpl:getEquipment()
  if equip == L_Const.equipment.mobile then
    self.adapter = require(L_R.store .. "setting.adapter.settingAdapter_mobile").new()
  else
    self.adapter = require(L_R.store .. "setting.adapter.settingAdapter_pc").new()
  end
end

function this:setMoveBlockControlConfig(joyStickRectPos, childControlPosList)
  for i, v in pairs(childControlPosList) do
    self:setPrefsString(self:getKeyWithPlayerId(string.format(self.saveKey.setting_pos, i)), string.concat(v.x, "_", v.y))
  end
  local str = string.concat(joyStickRectPos.x, "_", joyStickRectPos.y)
  self:setPrefsString(self:getKeyWithPlayerId(self.saveKey.setting_pos_joystickObj), str)
end

function this:setStartMoveBlockControlConfig(joyStickRectPos, childControlPosList)
  for i, v in ipairs(childControlPosList) do
    self:setPrefsString(self:getKeyWithPlayerId(string.format(self.saveKey.setting_startPos, i)), string.concat(v.x, "_", v.y))
  end
  self:setPrefsString(self:getKeyWithPlayerId(self.saveKey.setting_startPos_joystickObj), string.concat(joyStickRectPos.x, "_", joyStickRectPos.y))
end

function this:setSoftCamera()
  local camTactics = C_CameraManager.GetTactics(C_ECameraType.NewWorld)
  if camTactics then
    camTactics:RefreshSoftCamera()
  end
end

function this:setLoginSave(selectedServerId, selectedServerName)
  if selectedServerId then
    self:setPrefsInt(L_Const.prefsKey.serverId, selectedServerId)
  end
  if selectedServerName then
    self:setPrefsString(L_Const.prefsKey.serverName, selectedServerName)
  end
end

function this:setClearCache()
  self:deleteKey(L_Const.prefsKey.firstSetTemp)
  self:deleteKey(L_Const.prefsKey.playerAccount)
  self:deleteKey(L_Const.prefsKey.serverId)
  self:deleteKey(L_Const.prefsKey.serverName)
  self:deleteKey(L_Const.prefsKey.curTraceTask)
  self:deleteKey(L_Const.prefsKey.lastPlayerId)
end

function this:setCurTraceTask(number)
  self:setPrefsInt(L_Const.prefsKey.curTraceTask, number)
end

function this:setPrefsString(str, val)
  C_PlayerPrefsUtility.SetString(str, val)
end

function this:setPrefsInt(str, int)
  C_PlayerPrefsUtility.SetInt(str, int)
end

function this:setPrefsBool(str, bool)
  C_PlayerPrefsUtility.SetBool(str, bool)
end

function this:deleteKey(key)
  C_PlayerPrefsUtility.DeleteKey(key)
end

function this:_deleteAll()
  C_PlayerPrefsUtility.DeleteAll()
end

function this:getIsExistsLangPack(value)
  return true
end

function this:getIsExistsLangPackByTag(tag)
  return C_PlayerPrefsUtility.GetBool(tag)
end

function this:getLangPackSize(value)
  return 0
end

function this:getLangPackSizeByTag(tag)
  return 0
end

function this:downLangPack(value)
end

function this:setCurrentPack(value)
end

function this:getCurrentLangPackDownSize()
  return 0
end

function this:getIsLangPackDownComplete()
  return true
end

function this:getCurrentLangPackSize()
  return 0
end

local languageText = ""

function this:setSelectLangText(lang)
  languageText = lang
end

function this:getSelectLangText()
  return languageText
end

function this:byteToGBText(size)
  if size == nil or size == 0 then
    return "0"
  end
  local gb = size / 1073741824
  if 0.01 <= gb then
    return string.format("%.2f GB", gb)
  else
    local kb = size / 1024
    return string.format("%.2f KB", kb)
  end
end

function this:deleteLangPack(lang)
  return true
end

function this:setbright(value)
  local res = tonumber(value)
  if res <= 50 then
    res = 0.012 * res + 0.4
  else
    res = 0.036 * res - 0.8
  end
  C_GlobalEffectMgr.SetBSCBright(res)
end

function this:setSaturation(value)
  local res = tonumber(value)
  if res <= 50 then
    res = 0.12 * res - 6
  else
    res = 0.08 * res - 4
  end
  C_GlobalEffectMgr.SetBSCSaturation(res)
end

function this:setContrast(value)
  local res = tonumber(value)
  res = 0.04 * res - 2
  C_GlobalEffectMgr.SetBSCContrast(res)
end

function this:setHighestQuality()
  CS.Lens.Gameplay.Setting.GameSettingUtil.SetHighestQuality()
end

function this:revertQuality()
  CS.Lens.Gameplay.Setting.GameSettingUtil.RevertQuality()
end

function this:setTempRenderScale(v)
  v = tostring(v)
  CS.Lens.Gameplay.Setting.GameSettingUtil.SetTempRenderScale(v)
end

function this:revertRenderScale()
  CS.Lens.Gameplay.Setting.GameSettingUtil.RevertRenderScale()
end

function this:setCaptureSetting()
  CS.Lens.Gameplay.Setting.GameSettingUtil.SetCaptureSetting()
end

function this:revertCaptureSetting()
  CS.Lens.Gameplay.Setting.GameSettingUtil.RevertCaptureSetting()
end

return this
