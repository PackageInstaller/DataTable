local this = class("game_events_cul_value_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsCulValueTable.GetInstance()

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
  systemId = 1,
  defaultvalue = 2
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getSystemid(offset)
  return core:GetInt(offset, this.indexMap.systemId)
end

function this:_getDefaultvalue(offset)
  return core:GetInt(offset, this.indexMap.defaultvalue)
end

this.keyToMethodsMap = {
  id = this._getId,
  systemId = this._getSystemid,
  defaultvalue = this._getDefaultvalue
}
return this
