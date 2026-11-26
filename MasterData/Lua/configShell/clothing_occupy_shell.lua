local this = class("clothing_occupy_shell", G_BaseConfig)
local core = G_Tables.TDClothingOccupyTable.GetInstance()

function this:getLineOffset(key)
  return core:GetRowOffset(key)
end

function this:getLen()
  return core.count or 0
end

function this:getKeys()
  return core:GetKeysEnumerator()
end

this.indexMap = {id = 0, partId = 1}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getPartid(offset)
  return core:GetInt(offset, this.indexMap.partId)
end

this.keyToMethodsMap = {
  id = this._getId,
  partId = this._getPartid
}
return this
