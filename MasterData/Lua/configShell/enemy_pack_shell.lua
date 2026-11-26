local this = class("enemy_pack_shell", G_BaseConfig)
local core = G_Tables.TDEnemyPackTable.GetInstance()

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
  enemyId = 1,
  ECampType = 2,
  levelPolicy = 3,
  levelParameter = 4,
  levelAreaParameter = 5,
  templateID = 6,
  slotTag = 7,
  dropId = 8,
  levelStepDrop = 9,
  uncatchableType = 10,
  RefreshLimitType = 11,
  levelpressureType = 12,
  specialCreateType = 13,
  bornElement = 14,
  propertyId = 15,
  fixPropertySkillList = 16,
  randPropertySkillCount = 17,
  randPropertySkillList = 18,
  worldDifDrop = 19,
  EnableDynamicToughness = 20,
  Nmax = 21,
  ResetPolicy = 22,
  LogDynamicToughness = 23
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getEnemyid(offset)
  return core:GetInt(offset, this.indexMap.enemyId)
end

function this:_getEcamptype(offset)
  return core:GetInt(offset, this.indexMap.ECampType)
end

function this:_getLevelpolicy(offset)
  return core:GetInt(offset, this.indexMap.levelPolicy)
end

function this:_getLevelparameter(offset)
  return core:GetInt(offset, this.indexMap.levelParameter)
end

function this:_getLevelareaparameter(offset)
  local str = core:GetVString(offset, this.indexMap.levelAreaParameter).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getTemplateid(offset)
  return core:GetInt(offset, this.indexMap.templateID)
end

function this:_getSlottag(offset)
  return core:GetInt(offset, this.indexMap.slotTag)
end

function this:_getDropid(offset)
  local str = core:GetVString(offset, this.indexMap.dropId).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getLevelstepdrop(offset)
  local str = core:GetVString(offset, this.indexMap.levelStepDrop).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getUncatchabletype(offset)
  return core:GetInt(offset, this.indexMap.uncatchableType)
end

function this:_getRefreshlimittype(offset)
  return core:GetInt(offset, this.indexMap.RefreshLimitType)
end

function this:_getLevelpressuretype(offset)
  return core:GetInt(offset, this.indexMap.levelpressureType)
end

function this:_getSpecialcreatetype(offset)
  return core:GetInt(offset, this.indexMap.specialCreateType)
end

function this:_getBornelement(offset)
  local str = core:GetVString(offset, this.indexMap.bornElement).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPropertyid(offset)
  return core:GetInt(offset, this.indexMap.propertyId)
end

function this:_getFixpropertyskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.fixPropertySkillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getRandpropertyskillcount(offset)
  return core:GetInt(offset, this.indexMap.randPropertySkillCount)
end

function this:_getRandpropertyskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.randPropertySkillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getWorlddifdrop(offset)
  return core:GetInt(offset, this.indexMap.worldDifDrop)
end

function this:_getEnabledynamictoughness(offset)
  return core:GetInt(offset, this.indexMap.EnableDynamicToughness)
end

function this:_getNmax(offset)
  local str = core:GetVString(offset, this.indexMap.Nmax).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getResetpolicy(offset)
  local str = core:GetVString(offset, this.indexMap.ResetPolicy).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getLogdynamictoughness(offset)
  return core:GetBool(offset, this.indexMap.LogDynamicToughness)
end

this.keyToMethodsMap = {
  id = this._getId,
  enemyId = this._getEnemyid,
  ECampType = this._getEcamptype,
  levelPolicy = this._getLevelpolicy,
  levelParameter = this._getLevelparameter,
  levelAreaParameter = this._getLevelareaparameter,
  templateID = this._getTemplateid,
  slotTag = this._getSlottag,
  dropId = this._getDropid,
  levelStepDrop = this._getLevelstepdrop,
  uncatchableType = this._getUncatchabletype,
  RefreshLimitType = this._getRefreshlimittype,
  levelpressureType = this._getLevelpressuretype,
  specialCreateType = this._getSpecialcreatetype,
  bornElement = this._getBornelement,
  propertyId = this._getPropertyid,
  fixPropertySkillList = this._getFixpropertyskilllist,
  randPropertySkillCount = this._getRandpropertyskillcount,
  randPropertySkillList = this._getRandpropertyskilllist,
  worldDifDrop = this._getWorlddifdrop,
  EnableDynamicToughness = this._getEnabledynamictoughness,
  Nmax = this._getNmax,
  ResetPolicy = this._getResetpolicy,
  LogDynamicToughness = this._getLogdynamictoughness
}
return this
