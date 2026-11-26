local this = class("gamepad_light_shell", G_BaseConfig)
local core = G_Tables.TDGamepadLightTable.GetInstance()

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
  curve = 1,
  color = 2,
  duration = 3,
  loop = 4,
  blend = 5,
  retrigger = 6,
  maxStackCount = 7
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getCurve(offset)
  return core:GetVString(offset, this.indexMap.curve).value
end

function this:_getColor(offset)
  local str = core:GetVString(offset, this.indexMap.color).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getDuration(offset)
  return core:GetFloat(offset, this.indexMap.duration)
end

function this:_getLoop(offset)
  return core:GetInt(offset, this.indexMap.loop)
end

function this:_getBlend(offset)
  return core:GetInt(offset, this.indexMap.blend)
end

function this:_getRetrigger(offset)
  return core:GetInt(offset, this.indexMap.retrigger)
end

function this:_getMaxstackcount(offset)
  return core:GetInt(offset, this.indexMap.maxStackCount)
end

this.keyToMethodsMap = {
  id = this._getId,
  curve = this._getCurve,
  color = this._getColor,
  duration = this._getDuration,
  loop = this._getLoop,
  blend = this._getBlend,
  retrigger = this._getRetrigger,
  maxStackCount = this._getMaxstackcount
}
return this
