local this = class("pet_train_cost_shell", G_BaseConfig)
local core = G_Tables.TDPetTrainCostTable.GetInstance()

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
  recommendAttributeCost = 1,
  notRecommendAttributeCost = 2
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getRecommendattributecost(offset)
  local str = core:GetVString(offset, this.indexMap.recommendAttributeCost).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getNotrecommendattributecost(offset)
  local str = core:GetVString(offset, this.indexMap.notRecommendAttributeCost).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  recommendAttributeCost = this._getRecommendattributecost,
  notRecommendAttributeCost = this._getNotrecommendattributecost
}
return this
