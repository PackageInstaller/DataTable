local this = class("complain_battle_info_shell", G_BaseConfig)
local core = G_Tables.TDComplainBattleInfoTable.GetInstance()

function this:getLineOffset(key)
  return core:GetRowOffset(key)
end

function this:getLen()
  return core.count or 0
end

function this:getKeys()
  return core:GetKeysEnumerator()
end

this.indexMap = {id = 0, complainAttrID = 1}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getComplainattrid(offset)
  return core:GetVString(offset, this.indexMap.complainAttrID).value
end

this.keyToMethodsMap = {
  id = this._getId,
  complainAttrID = this._getComplainattrid
}
return this
