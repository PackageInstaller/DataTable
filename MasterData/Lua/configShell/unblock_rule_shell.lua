local this = class("unblock_rule_shell", G_BaseConfig)
local core = G_Tables.TDUnblockRuleTable.GetInstance()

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
  spawnerID = 1,
  spawnerType = 2
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getSpawnerid(offset)
  return core:GetInt(offset, this.indexMap.spawnerID)
end

function this:_getSpawnertype(offset)
  return core:GetInt(offset, this.indexMap.spawnerType)
end

this.keyToMethodsMap = {
  id = this._getId,
  spawnerID = this._getSpawnerid,
  spawnerType = this._getSpawnertype
}
return this
