local this = class("common_exclusive_item_shell", G_BaseConfig)
local core = G_Tables.TDCommonExclusiveItemTable.GetInstance()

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
  type = 1,
  itemId = 2,
  groupid = 3,
  priority = 4
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getType(offset)
  return core:GetInt(offset, this.indexMap.type)
end

function this:_getItemid(offset)
  return core:GetInt(offset, this.indexMap.itemId)
end

function this:_getGroupid(offset)
  return core:GetInt(offset, this.indexMap.groupid)
end

function this:_getPriority(offset)
  return core:GetInt(offset, this.indexMap.priority)
end

this.keyToMethodsMap = {
  id = this._getId,
  type = this._getType,
  itemId = this._getItemid,
  groupid = this._getGroupid,
  priority = this._getPriority
}
return this
