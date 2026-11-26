local this = {}

function this:init()
  this.super.init(self)
  self.data = {
    cache = {}
  }
end

function this:getSetData(id)
  local val = C_GameSettingManager.GetSettingValueById(id)
  return val
end

function this:getSetNumData(id)
  local num = self:getSetData(id)
  return tonumber(num) or 0
end

function this:getKeyWithPlayerId(key)
  return string.format("%s_%s", key, L_PlayerStore:getPlayerId())
end

function this:getMoveBlockJoystickPos()
  if not self:getHasKey(self:getKeyWithPlayerId(self.saveKey.setting_pos_joystickObj)) then
    return
  end
  local joyStrArr = string.split(self:getPrefsString(self:getKeyWithPlayerId(self.saveKey.setting_pos_joystickObj)), "_")
  if table.count(joyStrArr) < 2 then
    return nil
  end
  local joyStickRectPos = L_Vector3.new(joyStrArr[1], joyStrArr[2], 0)
  return joyStickRectPos
end

function this:getMovementBlockBtnPos(key)
  if not self:getHasKey(self:getKeyWithPlayerId(self.saveKey.setting_pos_joystickObj)) then
    return
  end
  local strArr = string.split(self:getPrefsString(self:getKeyWithPlayerId(string.format(self.saveKey.setting_pos, key))), "_")
  return L_Vector3.new(strArr[1], strArr[2], 0)
end

function this:getSettingKey(pId, id)
  local key = string.format(self.saveKey.setting_normal, pId, id)
  return key
end

function this:setLastPlayerId(playerId)
  if playerId ~= nil then
    self:setPrefsString(L_Const.prefsKey.lastPlayerId, playerId)
  end
end

function this:getLastPlayerId()
  return self:getPrefsString(L_Const.prefsKey.lastPlayerId)
end

function this:getLocalAccount()
  return self:getPrefsString(L_Const.prefsKey.playerAccount)
end

function this:getPrefsString(str)
  local val = C_PlayerPrefsUtility.GetString(str)
  return val
end

function this:getPrefsInt(str)
  local val = C_PlayerPrefsUtility.GetInt(str)
  return val
end

function this:getPrefsBool(str)
  local val = C_PlayerPrefsUtility.GetBool(str)
  return val
end

function this:getHasKey(key)
  local val = C_PlayerPrefsUtility.HasKey(key)
  return val
end

return this
