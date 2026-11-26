local this = class("game_events_cul_shoptype_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsCulShoptypeTable.GetInstance()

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
  type = 3,
  iscredit = 4,
  introductionid = 5,
  maxcount = 6,
  icon = 7
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_cul_shoptype", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getSystemid(offset)
  return core:GetInt(offset, this.indexMap.systemId)
end

function this:_getType(offset)
  return core:GetInt(offset, this.indexMap.type)
end

function this:_getIscredit(offset)
  return core:GetInt(offset, this.indexMap.iscredit)
end

function this:_getIntroductionid(offset)
  return core:GetInt(offset, this.indexMap.introductionid)
end

function this:_getMaxcount(offset)
  return core:GetInt(offset, this.indexMap.maxcount)
end

function this:_getIcon(offset)
  local str = core:GetVString(offset, this.indexMap.icon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

this.keyToMethodsMap = {
  id = this._getId,
  name = this._getName,
  systemId = this._getSystemid,
  type = this._getType,
  iscredit = this._getIscredit,
  introductionid = this._getIntroductionid,
  maxcount = this._getMaxcount,
  icon = this._getIcon
}
return this
