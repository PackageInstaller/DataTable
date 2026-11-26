local this = class("game_events_cul_shop_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsCulShopTable.GetInstance()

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
  desc = 2,
  icon = 3,
  typeicon = 4,
  systemId = 5,
  staringId = 6,
  type = 7,
  order = 8,
  goodstype = 9,
  cost = 10,
  debt = 11,
  latesttime = 12,
  duration = 13
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_cul_shop", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getDesc(offset)
  local langStrList = G_TableMgrIns:GetListLangStr("game_events_cul_shop", core:GetVString(offset, this.indexMap.desc))
  return G_ConfigParser.ParseConfigStr(langStrList, G_ConfigConst.ParseType.listLangstring, "game_events_cul_shop")
end

function this:_getIcon(offset)
  local str = core:GetVString(offset, this.indexMap.icon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getTypeicon(offset)
  local str = core:GetVString(offset, this.indexMap.typeicon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getSystemid(offset)
  return core:GetInt(offset, this.indexMap.systemId)
end

function this:_getStaringid(offset)
  local str = core:GetVString(offset, this.indexMap.staringId).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getType(offset)
  return core:GetInt(offset, this.indexMap.type)
end

function this:_getOrder(offset)
  return core:GetInt(offset, this.indexMap.order)
end

function this:_getGoodstype(offset)
  return core:GetInt(offset, this.indexMap.goodstype)
end

function this:_getCost(offset)
  return core:GetInt(offset, this.indexMap.cost)
end

function this:_getDebt(offset)
  local str = core:GetVString(offset, this.indexMap.debt).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getLatesttime(offset)
  return core:GetInt(offset, this.indexMap.latesttime)
end

function this:_getDuration(offset)
  return core:GetInt(offset, this.indexMap.duration)
end

this.keyToMethodsMap = {
  id = this._getId,
  name = this._getName,
  desc = this._getDesc,
  icon = this._getIcon,
  typeicon = this._getTypeicon,
  systemId = this._getSystemid,
  staringId = this._getStaringid,
  type = this._getType,
  order = this._getOrder,
  goodstype = this._getGoodstype,
  cost = this._getCost,
  debt = this._getDebt,
  latesttime = this._getLatesttime,
  duration = this._getDuration
}
return this
