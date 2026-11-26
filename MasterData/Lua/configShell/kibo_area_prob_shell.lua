local this = class("kibo_area_prob_shell", G_BaseConfig)
local core = G_Tables.TDKiboAreaProbTable.GetInstance()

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
  kiboAreaProbStep = 1,
  kiboSpecialType = 2,
  kiboAreaProbStepType = 3,
  kiboAreaProbStepNum = 4
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getKiboareaprobstep(offset)
  local str = core:GetVString(offset, this.indexMap.kiboAreaProbStep).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getKibospecialtype(offset)
  return core:GetInt(offset, this.indexMap.kiboSpecialType)
end

function this:_getKiboareaprobsteptype(offset)
  return core:GetInt(offset, this.indexMap.kiboAreaProbStepType)
end

function this:_getKiboareaprobstepnum(offset)
  local str = core:GetVString(offset, this.indexMap.kiboAreaProbStepNum).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  kiboAreaProbStep = this._getKiboareaprobstep,
  kiboSpecialType = this._getKibospecialtype,
  kiboAreaProbStepType = this._getKiboareaprobsteptype,
  kiboAreaProbStepNum = this._getKiboareaprobstepnum
}
return this
