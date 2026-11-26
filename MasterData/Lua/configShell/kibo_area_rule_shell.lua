local this = class("kibo_area_rule_shell", G_BaseConfig)
local core = G_Tables.TDKiboAreaRuleTable.GetInstance()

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
  kiboAreaId = 1,
  mainKiboId = 2,
  mainKiboProbKey = 3,
  itemId = 4,
  duration = 5
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getKiboareaid(offset)
  local str = core:GetVString(offset, this.indexMap.kiboAreaId).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getMainkiboid(offset)
  return core:GetInt(offset, this.indexMap.mainKiboId)
end

function this:_getMainkiboprobkey(offset)
  return core:GetInt(offset, this.indexMap.mainKiboProbKey)
end

function this:_getItemid(offset)
  return core:GetInt(offset, this.indexMap.itemId)
end

function this:_getDuration(offset)
  return core:GetInt(offset, this.indexMap.duration)
end

this.keyToMethodsMap = {
  id = this._getId,
  kiboAreaId = this._getKiboareaid,
  mainKiboId = this._getMainkiboid,
  mainKiboProbKey = this._getMainkiboprobkey,
  itemId = this._getItemid,
  duration = this._getDuration
}
return this
