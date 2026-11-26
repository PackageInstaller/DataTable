local this = class("pet_train_tips_shell", G_BaseConfig)
local core = G_Tables.TDPetTrainTipsTable.GetInstance()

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
  probabilityMin = 1,
  probabilityMax = 2,
  probabilityTip = 3
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getProbabilitymin(offset)
  return core:GetInt(offset, this.indexMap.probabilityMin)
end

function this:_getProbabilitymax(offset)
  return core:GetInt(offset, this.indexMap.probabilityMax)
end

function this:_getProbabilitytip(offset)
  local langStr = G_TableMgrIns:GetLangStr("pet_train_tips", core:GetVString(offset, this.indexMap.probabilityTip))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "probabilityTip")
end

this.keyToMethodsMap = {
  id = this._getId,
  probabilityMin = this._getProbabilitymin,
  probabilityMax = this._getProbabilitymax,
  probabilityTip = this._getProbabilitytip
}
return this
