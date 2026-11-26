local this = class("pet_customized_shell", G_BaseConfig)
local core = G_Tables.TDPetCustomizedTable.GetInstance()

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
  level = 1,
  petId = 2,
  builderRule = 3,
  petAttr = 4,
  isRelease = 5,
  starColorParam = 6,
  colorParam = 7,
  petskin = 8,
  lightParam = 9,
  skillCountType = 10,
  skillCount = 11,
  starsoul_group = 12,
  starsoul_node = 13,
  talentDnaType = 14,
  talentDna = 15,
  dnaType = 16,
  dna = 17,
  skillType = 18,
  breakSkillList = 19,
  signatureSkillList = 20,
  skillList = 21,
  laborScoreType = 22,
  laborScore = 23,
  homeTalent = 24,
  mountType = 25,
  mountSpeed = 26,
  starlinkCard = 27
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getLevel(offset)
  return core:GetInt(offset, this.indexMap.level)
end

function this:_getPetid(offset)
  return core:GetInt(offset, this.indexMap.petId)
end

function this:_getBuilderrule(offset)
  return core:GetInt(offset, this.indexMap.builderRule)
end

function this:_getPetattr(offset)
  local str = core:GetVString(offset, this.indexMap.petAttr).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getIsrelease(offset)
  return core:GetBool(offset, this.indexMap.isRelease)
end

function this:_getStarcolorparam(offset)
  local str = core:GetVString(offset, this.indexMap.starColorParam).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getColorparam(offset)
  local str = core:GetVString(offset, this.indexMap.colorParam).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getPetskin(offset)
  return core:GetInt(offset, this.indexMap.petskin)
end

function this:_getLightparam(offset)
  return core:GetInt(offset, this.indexMap.lightParam)
end

function this:_getSkillcounttype(offset)
  return core:GetInt(offset, this.indexMap.skillCountType)
end

function this:_getSkillcount(offset)
  local str = core:GetVString(offset, this.indexMap.skillCount).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getStarsoul_group(offset)
  return core:GetInt(offset, this.indexMap.starsoul_group)
end

function this:_getStarsoul_node(offset)
  return core:GetInt(offset, this.indexMap.starsoul_node)
end

function this:_getTalentdnatype(offset)
  return core:GetInt(offset, this.indexMap.talentDnaType)
end

function this:_getTalentdna(offset)
  return core:GetInt(offset, this.indexMap.talentDna)
end

function this:_getDnatype(offset)
  return core:GetInt(offset, this.indexMap.dnaType)
end

function this:_getDna(offset)
  local str = core:GetVString(offset, this.indexMap.dna).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getSkilltype(offset)
  return core:GetInt(offset, this.indexMap.skillType)
end

function this:_getBreakskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.breakSkillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getSignatureskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.signatureSkillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getSkilllist(offset)
  local str = core:GetVString(offset, this.indexMap.skillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getLaborscoretype(offset)
  return core:GetInt(offset, this.indexMap.laborScoreType)
end

function this:_getLaborscore(offset)
  local str = core:GetVString(offset, this.indexMap.laborScore).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getHometalent(offset)
  return core:GetInt(offset, this.indexMap.homeTalent)
end

function this:_getMounttype(offset)
  return core:GetInt(offset, this.indexMap.mountType)
end

function this:_getMountspeed(offset)
  return core:GetInt(offset, this.indexMap.mountSpeed)
end

function this:_getStarlinkcard(offset)
  return core:GetInt(offset, this.indexMap.starlinkCard)
end

this.keyToMethodsMap = {
  id = this._getId,
  level = this._getLevel,
  petId = this._getPetid,
  builderRule = this._getBuilderrule,
  petAttr = this._getPetattr,
  isRelease = this._getIsrelease,
  starColorParam = this._getStarcolorparam,
  colorParam = this._getColorparam,
  petskin = this._getPetskin,
  lightParam = this._getLightparam,
  skillCountType = this._getSkillcounttype,
  skillCount = this._getSkillcount,
  starsoul_group = this._getStarsoul_group,
  starsoul_node = this._getStarsoul_node,
  talentDnaType = this._getTalentdnatype,
  talentDna = this._getTalentdna,
  dnaType = this._getDnatype,
  dna = this._getDna,
  skillType = this._getSkilltype,
  breakSkillList = this._getBreakskilllist,
  signatureSkillList = this._getSignatureskilllist,
  skillList = this._getSkilllist,
  laborScoreType = this._getLaborscoretype,
  laborScore = this._getLaborscore,
  homeTalent = this._getHometalent,
  mountType = this._getMounttype,
  mountSpeed = this._getMountspeed,
  starlinkCard = this._getStarlinkcard
}
return this
