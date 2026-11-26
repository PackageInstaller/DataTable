local this = class("accessory_subdesc_shell", G_BaseConfig)
local core = G_Tables.TDAccessorySubdescTable.GetInstance()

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
  Id = 0,
  battleInfo = 1,
  desc = 2
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.Id)
end

function this:_getBattleinfo(offset)
  return core:GetInt(offset, this.indexMap.battleInfo)
end

function this:_getDesc(offset)
  local langStr = G_TableMgrIns:GetLangStr("accessory_subdesc", core:GetVString(offset, this.indexMap.desc))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "desc")
end

this.keyToMethodsMap = {
  Id = this._getId,
  battleInfo = this._getBattleinfo,
  desc = this._getDesc
}
return this
