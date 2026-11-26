local this = class("wardrobe_eye_mat_shell", G_BaseConfig)
local core = G_Tables.TDWardrobeEyeMatTable.GetInstance()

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
  baseMapCfg = 1,
  denierCfg = 2,
  eyeMin = 3,
  eyeMax = 4,
  color5 = 5
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getBasemapcfg(offset)
  return core:GetVString(offset, this.indexMap.baseMapCfg).value
end

function this:_getDeniercfg(offset)
  return core:GetVString(offset, this.indexMap.denierCfg).value
end

function this:_getEyemin(offset)
  return core:GetFloat(offset, this.indexMap.eyeMin)
end

function this:_getEyemax(offset)
  return core:GetFloat(offset, this.indexMap.eyeMax)
end

function this:_getColor5(offset)
  return core:GetVString(offset, this.indexMap.color5).value
end

this.keyToMethodsMap = {
  id = this._getId,
  baseMapCfg = this._getBasemapcfg,
  denierCfg = this._getDeniercfg,
  eyeMin = this._getEyemin,
  eyeMax = this._getEyemax,
  color5 = this._getColor5
}
return this
