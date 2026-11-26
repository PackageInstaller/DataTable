local this = class("game_events_cul_goodstype_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsCulGoodstypeTable.GetInstance()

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
  name = 1,
  systemId = 2,
  clienttype = 3,
  limitbyday = 4,
  limitbyall = 5,
  limitbydaytips = 6,
  limitbyalltips = 7,
  limitshoptips = 8
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_cul_goodstype", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getSystemid(offset)
  return core:GetInt(offset, this.indexMap.systemId)
end

function this:_getClienttype(offset)
  return core:GetInt(offset, this.indexMap.clienttype)
end

function this:_getLimitbyday(offset)
  return core:GetInt(offset, this.indexMap.limitbyday)
end

function this:_getLimitbyall(offset)
  return core:GetInt(offset, this.indexMap.limitbyall)
end

function this:_getLimitbydaytips(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_cul_goodstype", core:GetVString(offset, this.indexMap.limitbydaytips))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "limitbydaytips")
end

function this:_getLimitbyalltips(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_cul_goodstype", core:GetVString(offset, this.indexMap.limitbyalltips))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "limitbyalltips")
end

function this:_getLimitshoptips(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_cul_goodstype", core:GetVString(offset, this.indexMap.limitshoptips))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "limitshoptips")
end

this.keyToMethodsMap = {
  id = this._getId,
  name = this._getName,
  systemId = this._getSystemid,
  clienttype = this._getClienttype,
  limitbyday = this._getLimitbyday,
  limitbyall = this._getLimitbyall,
  limitbydaytips = this._getLimitbydaytips,
  limitbyalltips = this._getLimitbyalltips,
  limitshoptips = this._getLimitshoptips
}
return this
