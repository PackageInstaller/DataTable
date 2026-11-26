local this = class("heropet_interim_group_shell", G_BaseConfig)
local core = G_Tables.TDHeropetInterimGroupTable.GetInstance()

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
  force = 1,
  hero_id = 2,
  pet_id = 3,
  control = 4
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getForce(offset)
  return core:GetInt(offset, this.indexMap.force)
end

function this:_getHero_id(offset)
  local str = core:GetVString(offset, this.indexMap.hero_id).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getPet_id(offset)
  local str = core:GetVString(offset, this.indexMap.pet_id).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getControl(offset)
  return core:GetInt(offset, this.indexMap.control)
end

this.keyToMethodsMap = {
  id = this._getId,
  force = this._getForce,
  hero_id = this._getHero_id,
  pet_id = this._getPet_id,
  control = this._getControl
}
return this
