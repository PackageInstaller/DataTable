local this = class("gamepad_light_curve_shell", G_BaseConfig)
local core = G_Tables.TDGamepadLightCurveTable.GetInstance()

function this:getLineOffset(key)
  return core:GetRowOffset(key)
end

function this:getLen()
  return core.count or 0
end

function this:getKeys()
  return core:GetKeysEnumerator()
end

this.indexMap = {id = 0, path = 1}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getPath(offset)
  return core:GetVString(offset, this.indexMap.path).value
end

this.keyToMethodsMap = {
  id = this._getId,
  path = this._getPath
}
return this
