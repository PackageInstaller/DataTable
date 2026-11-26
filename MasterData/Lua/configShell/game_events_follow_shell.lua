local this = class("game_events_follow_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsFollowTable.GetInstance()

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
  name = 2,
  icon = 3,
  sdk = 4,
  followBlack = 5
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getType(offset)
  return core:GetInt(offset, this.indexMap.type)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_follow", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getIcon(offset)
  local str = core:GetVString(offset, this.indexMap.icon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getSdk(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_follow", core:GetVString(offset, this.indexMap.sdk))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "sdk")
end

function this:_getFollowblack(offset)
  return core:GetVString(offset, this.indexMap.followBlack).value
end

this.keyToMethodsMap = {
  id = this._getId,
  type = this._getType,
  name = this._getName,
  icon = this._getIcon,
  sdk = this._getSdk,
  followBlack = this._getFollowblack
}
return this
