local this = class("account_initial_shell", G_BaseConfig)
local core = G_Tables.TDAccountInitialTable.GetInstance()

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
  itemId = 1,
  param = 2,
  itemId_tishen = 3
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getItemid(offset)
  local str = core:GetVString(offset, this.indexMap.itemId).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getParam(offset)
  local str = core:GetVString(offset, this.indexMap.param).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getItemid_tishen(offset)
  local str = core:GetVString(offset, this.indexMap.itemId_tishen).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  itemId = this._getItemid,
  param = this._getParam,
  itemId_tishen = this._getItemid_tishen
}
return this
