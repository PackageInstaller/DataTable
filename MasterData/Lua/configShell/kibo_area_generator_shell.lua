local this = class("kibo_area_generator_shell", G_BaseConfig)
local core = G_Tables.TDKiboAreaGeneratorTable.GetInstance()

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
  timelimit = 1,
  ruleIdSet = 2,
  selectedCount = 3
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getTimelimit(offset)
  local str = core:GetVString(offset, this.indexMap.timelimit).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getRuleidset(offset)
  local str = core:GetVString(offset, this.indexMap.ruleIdSet).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getSelectedcount(offset)
  return core:GetInt(offset, this.indexMap.selectedCount)
end

this.keyToMethodsMap = {
  id = this._getId,
  timelimit = this._getTimelimit,
  ruleIdSet = this._getRuleidset,
  selectedCount = this._getSelectedcount
}
return this
