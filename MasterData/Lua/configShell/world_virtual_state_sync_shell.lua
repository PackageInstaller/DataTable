local this = class("world_virtual_state_sync_shell", G_BaseConfig)
local core = G_Tables.TDWorldVirtualStateSyncTable.GetInstance()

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
  scene_id = 1,
  and_condition = 2,
  or_condition = 3,
  result = 4
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getScene_id(offset)
  return core:GetInt(offset, this.indexMap.scene_id)
end

function this:_getAnd_condition(offset)
  local str = core:GetVString(offset, this.indexMap.and_condition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getOr_condition(offset)
  local str = core:GetVString(offset, this.indexMap.or_condition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getResult(offset)
  local str = core:GetVString(offset, this.indexMap.result).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  scene_id = this._getScene_id,
  and_condition = this._getAnd_condition,
  or_condition = this._getOr_condition,
  result = this._getResult
}
return this
