local this = class("pet_catchitem_world_shell", G_BaseConfig)
local core = G_Tables.TDPetCatchitemWorldTable.GetInstance()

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
  worldDifficultyPlus = 2,
  areaPlus = 3
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getType(offset)
  return core:GetInt(offset, this.indexMap.type)
end

function this:_getWorlddifficultyplus(offset)
  return core:GetInt(offset, this.indexMap.worldDifficultyPlus)
end

function this:_getAreaplus(offset)
  local str = core:GetVString(offset, this.indexMap.areaPlus).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  type = this._getType,
  worldDifficultyPlus = this._getWorlddifficultyplus,
  areaPlus = this._getAreaplus
}
return this
