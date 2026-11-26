local this = class("mobile_version_adaptation_shell", G_BaseConfig)
local core = G_Tables.TDMobileVersionAdaptationTable.GetInstance()

function this:getLineOffset(key)
  return core:GetRowOffset(key)
end

function this:getLen()
  return core.count or 0
end

function this:getKeys()
  return core:GetKeysEnumerator()
end

this.indexMap = {
  id = 0,
  DeviceName = 1,
  Range = 2,
  Rangex = 3
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getDevicename(offset)
  return core:GetVString(offset, this.indexMap.DeviceName).value
end

function this:_getRange(offset)
  return core:GetInt(offset, this.indexMap.Range)
end

function this:_getRangex(offset)
  return core:GetInt(offset, this.indexMap.Rangex)
end

this.keyToMethodsMap = {
  id = this._getId,
  DeviceName = this._getDevicename,
  Range = this._getRange,
  Rangex = this._getRangex
}
return this
