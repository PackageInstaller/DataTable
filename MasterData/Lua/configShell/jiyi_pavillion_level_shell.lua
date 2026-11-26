local this = class("jiyi_pavillion_level_shell", G_BaseConfig)
local core = G_Tables.TDJiyiPavillionLevelTable.GetInstance()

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
  open_time = 1,
  upgrade_cost_gold = 2,
  idle_reward = 3
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getOpen_time(offset)
  return core:GetInt(offset, this.indexMap.open_time)
end

function this:_getUpgrade_cost_gold(offset)
  return core:GetInt(offset, this.indexMap.upgrade_cost_gold)
end

function this:_getIdle_reward(offset)
  return core:GetInt(offset, this.indexMap.idle_reward)
end

this.keyToMethodsMap = {
  id = this._getId,
  open_time = this._getOpen_time,
  upgrade_cost_gold = this._getUpgrade_cost_gold,
  idle_reward = this._getIdle_reward
}
return this
