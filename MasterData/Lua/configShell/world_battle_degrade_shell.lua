local this = class("world_battle_degrade_shell", G_BaseConfig)
local core = G_Tables.TDWorldBattleDegradeTable.GetInstance()

function this:getLineOffset(key)
  return core:GetRowOffset(key)
end

function this:getLen()
  return core.count or 0
end

function this:getKeys()
  return core:GetKeysEnumerator()
end

this.indexMap = {id = 0, degradeParam = 1}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getDegradeparam(offset)
  return core:GetInt(offset, this.indexMap.degradeParam)
end

this.keyToMethodsMap = {
  id = this._getId,
  degradeParam = this._getDegradeparam
}
return this
