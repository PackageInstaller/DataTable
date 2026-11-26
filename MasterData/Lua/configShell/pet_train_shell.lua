local this = class("pet_train_shell", G_BaseConfig)
local core = G_Tables.TDPetTrainTable.GetInstance()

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
  petrare = 1,
  starsoulgroupid = 2,
  weight = 3
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getPetrare(offset)
  return core:GetInt(offset, this.indexMap.petrare)
end

function this:_getStarsoulgroupid(offset)
  return core:GetInt(offset, this.indexMap.starsoulgroupid)
end

function this:_getWeight(offset)
  local str = core:GetVString(offset, this.indexMap.weight).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  petrare = this._getPetrare,
  starsoulgroupid = this._getStarsoulgroupid,
  weight = this._getWeight
}
return this
