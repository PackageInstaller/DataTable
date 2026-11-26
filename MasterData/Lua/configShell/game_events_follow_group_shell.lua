local this = class("game_events_follow_group_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsFollowGroupTable.GetInstance()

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
  showType = 1,
  followReward = 2
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getShowtype(offset)
  local str = core:GetVString(offset, this.indexMap.showType).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getFollowreward(offset)
  local str = core:GetVString(offset, this.indexMap.followReward).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  showType = this._getShowtype,
  followReward = this._getFollowreward
}
return this
