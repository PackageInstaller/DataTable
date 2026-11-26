local this = class("game_events_cul_event_wanted_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsCulEventWantedTable.GetInstance()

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
  systemid = 1,
  wantedicon = 2,
  posid = 3,
  shopid = 4,
  eventid = 5,
  bounty = 6,
  difficulty = 7
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getSystemid(offset)
  return core:GetInt(offset, this.indexMap.systemid)
end

function this:_getWantedicon(offset)
  return core:GetInt(offset, this.indexMap.wantedicon)
end

function this:_getPosid(offset)
  return core:GetInt(offset, this.indexMap.posid)
end

function this:_getShopid(offset)
  return core:GetInt(offset, this.indexMap.shopid)
end

function this:_getEventid(offset)
  local str = core:GetVString(offset, this.indexMap.eventid).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getBounty(offset)
  return core:GetInt(offset, this.indexMap.bounty)
end

function this:_getDifficulty(offset)
  return core:GetInt(offset, this.indexMap.difficulty)
end

this.keyToMethodsMap = {
  id = this._getId,
  systemid = this._getSystemid,
  wantedicon = this._getWantedicon,
  posid = this._getPosid,
  shopid = this._getShopid,
  eventid = this._getEventid,
  bounty = this._getBounty,
  difficulty = this._getDifficulty
}
return this
