local this = class("pet_shell", G_BaseConfig)
local core = G_Tables.TDPetTable.GetInstance()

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
  name = 1,
  unitId = 2,
  element = 3,
  egg = 4,
  petrare = 5,
  specialDna = 6,
  petTalentDna = 7,
  race = 8,
  petStage = 9,
  isRename = 10,
  isRelease = 11,
  isSpecial = 12,
  battleTag = 13,
  size = 14,
  desc = 15,
  unitRotationType = 16,
  houseType = 17,
  bodyType = 18,
  unitPositionGet = 19,
  unitRotationGet = 20,
  unitScale = 21,
  unitPosition = 22,
  unitCameraPosition = 23,
  starsoulId = 24,
  starsoulItem = 25,
  starsoulCamPosition = 26,
  starsoulCamRotation = 27,
  petIcon = 28,
  petPixelIcon = 29,
  petPixelPosition = 30,
  kiboBoxCardIcon = 31,
  kiboBoxCardIconSp = 32,
  kiboCardIcon = 33,
  kiboCardIconSp = 34,
  kiboMultiTeamHubCardIcon = 35,
  kiboMultiTeamHubCardFv = 36,
  kiboMultiTeamHubCardBg = 37,
  petTalkIcon = 38,
  nameSp = 39,
  petTalkIconSp = 40,
  petIconSp = 41,
  petPixelIconSp = 42,
  petPixelPositionSp = 43,
  gradeScoreSp = 44,
  petSpecial = 45,
  petSpecialWeight = 46,
  petColorParam = 47,
  petColorName = 48,
  attrRecommend = 49,
  gradeScore = 50,
  IsCatch = 51,
  catchHP = 52,
  catchModulus = 53,
  catchRadianModulus = 54,
  growthAttribute = 55,
  baseAttribute = 56,
  dna = 57,
  dnaRecommend = 58,
  isMutation = 59,
  isBattle = 60,
  petStayType = 61,
  stayTime = 62,
  behaviorType = 63,
  signatureSkillList = 64,
  blinkSkillList = 65,
  skillListCount = 66,
  skillList = 67,
  rPropertyskillCount = 68,
  rPropertyskillList = 69,
  fPropertyskillList = 70,
  breakSkillList = 71,
  fixedSkillList = 72,
  mountSkill = 73,
  skillBytesPath = 74,
  propertyId = 75,
  collisionType = 76,
  kiboDuelTag = 77,
  kiboSkillList = 78,
  bPropertyskillList = 79,
  kiboBPropertyskillList = 80,
  aimRange = 81,
  kiboArenaBaseTemplateID = 82,
  cf = 83,
  kiboSetTime = 84,
  kiboType = 85,
  kiboAutoCastSkill = 86,
  kiboBaseAttribute = 87,
  feature = 88,
  petlongIcon = 89,
  puzzleType = 90,
  petPuzzleIcon = 91,
  speciesId = 92,
  worldProperty = 93,
  moveType = 94,
  defaultMoveType = 95,
  iconographyNum = 96,
  iconographyNumSuffix = 97,
  iconographyshow = 98,
  iconographyTaskId = 99,
  iconographyUnitPosition = 100,
  iconographyDrop = 101,
  iconographyMapPos = 102,
  kiboDnaList = 103,
  noShadow = 104,
  petDailyRefreshProb = 105,
  petOnceRefreshProb = 106,
  petNestProb = 107,
  petFoundleEffect = 108,
  iconographyreportreward = 109,
  iconographyreporttimes = 110,
  iconographyreportnormalreward = 111,
  showPetSceneOffset = 112,
  showPetUIOffset = 113,
  petAudio = 114,
  petskin = 115,
  exploreNotice = 116
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("pet", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getUnitid(offset)
  return core:GetInt(offset, this.indexMap.unitId)
end

function this:_getElement(offset)
  local str = core:GetVString(offset, this.indexMap.element).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getEgg(offset)
  return core:GetInt(offset, this.indexMap.egg)
end

function this:_getPetrare(offset)
  return core:GetInt(offset, this.indexMap.petrare)
end

function this:_getSpecialdna(offset)
  local str = core:GetVString(offset, this.indexMap.specialDna).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPettalentdna(offset)
  local str = core:GetVString(offset, this.indexMap.petTalentDna).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getRace(offset)
  local str = core:GetVString(offset, this.indexMap.race).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPetstage(offset)
  return core:GetInt(offset, this.indexMap.petStage)
end

function this:_getIsrename(offset)
  return core:GetBool(offset, this.indexMap.isRename)
end

function this:_getIsrelease(offset)
  return core:GetBool(offset, this.indexMap.isRelease)
end

function this:_getIsspecial(offset)
  return core:GetInt(offset, this.indexMap.isSpecial)
end

function this:_getBattletag(offset)
  local str = core:GetVString(offset, this.indexMap.battleTag).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getSize(offset)
  return core:GetInt(offset, this.indexMap.size)
end

function this:_getDesc(offset)
  local langStr = G_TableMgrIns:GetLangStr("pet", core:GetVString(offset, this.indexMap.desc))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "desc")
end

function this:_getUnitrotationtype(offset)
  return core:GetInt(offset, this.indexMap.unitRotationType)
end

function this:_getHousetype(offset)
  return core:GetInt(offset, this.indexMap.houseType)
end

function this:_getBodytype(offset)
  return core:GetInt(offset, this.indexMap.bodyType)
end

function this:_getUnitpositionget(offset)
  local str = core:GetVString(offset, this.indexMap.unitPositionGet).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getUnitrotationget(offset)
  local str = core:GetVString(offset, this.indexMap.unitRotationGet).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getUnitscale(offset)
  return core:GetInt(offset, this.indexMap.unitScale)
end

function this:_getUnitposition(offset)
  local str = core:GetVString(offset, this.indexMap.unitPosition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getUnitcameraposition(offset)
  local str = core:GetVString(offset, this.indexMap.unitCameraPosition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getStarsoulid(offset)
  return core:GetInt(offset, this.indexMap.starsoulId)
end

function this:_getStarsoulitem(offset)
  return core:GetInt(offset, this.indexMap.starsoulItem)
end

function this:_getStarsoulcamposition(offset)
  local str = core:GetVString(offset, this.indexMap.starsoulCamPosition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getStarsoulcamrotation(offset)
  local str = core:GetVString(offset, this.indexMap.starsoulCamRotation).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPeticon(offset)
  local str = core:GetVString(offset, this.indexMap.petIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getPetpixelicon(offset)
  local str = core:GetVString(offset, this.indexMap.petPixelIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getPetpixelposition(offset)
  local str = core:GetVString(offset, this.indexMap.petPixelPosition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getKiboboxcardicon(offset)
  local str = core:GetVString(offset, this.indexMap.kiboBoxCardIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 5)
end

function this:_getKiboboxcardiconsp(offset)
  local str = core:GetVString(offset, this.indexMap.kiboBoxCardIconSp).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceListStr)
end

function this:_getKibocardicon(offset)
  local str = core:GetVString(offset, this.indexMap.kiboCardIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 2)
end

function this:_getKibocardiconsp(offset)
  local str = core:GetVString(offset, this.indexMap.kiboCardIconSp).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceListStr)
end

function this:_getKibomultiteamhubcardicon(offset)
  local str = core:GetVString(offset, this.indexMap.kiboMultiTeamHubCardIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getKibomultiteamhubcardfv(offset)
  return core:GetVString(offset, this.indexMap.kiboMultiTeamHubCardFv).value
end

function this:_getKibomultiteamhubcardbg(offset)
  local str = core:GetVString(offset, this.indexMap.kiboMultiTeamHubCardBg).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getPettalkicon(offset)
  local str = core:GetVString(offset, this.indexMap.petTalkIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getNamesp(offset)
  local langStrList = G_TableMgrIns:GetListLangStr("pet", core:GetVString(offset, this.indexMap.nameSp))
  return G_ConfigParser.ParseConfigStr(langStrList, G_ConfigConst.ParseType.listLangstring, "pet")
end

function this:_getPettalkiconsp(offset)
  local str = core:GetVString(offset, this.indexMap.petTalkIconSp).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceListStr)
end

function this:_getPeticonsp(offset)
  local str = core:GetVString(offset, this.indexMap.petIconSp).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceListStr)
end

function this:_getPetpixeliconsp(offset)
  local str = core:GetVString(offset, this.indexMap.petPixelIconSp).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceListStr)
end

function this:_getPetpixelpositionsp(offset)
  local str = core:GetVString(offset, this.indexMap.petPixelPositionSp).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getGradescoresp(offset)
  local str = core:GetVString(offset, this.indexMap.gradeScoreSp).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPetspecial(offset)
  local str = core:GetVString(offset, this.indexMap.petSpecial).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPetspecialweight(offset)
  local str = core:GetVString(offset, this.indexMap.petSpecialWeight).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getPetcolorparam(offset)
  local str = core:GetVString(offset, this.indexMap.petColorParam).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getPetcolorname(offset)
  local langStr = G_TableMgrIns:GetLangStr("pet", core:GetVString(offset, this.indexMap.petColorName))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "petColorName")
end

function this:_getAttrrecommend(offset)
  local str = core:GetVString(offset, this.indexMap.attrRecommend).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getGradescore(offset)
  return core:GetInt(offset, this.indexMap.gradeScore)
end

function this:_getIscatch(offset)
  return core:GetBool(offset, this.indexMap.IsCatch)
end

function this:_getCatchhp(offset)
  return core:GetInt(offset, this.indexMap.catchHP)
end

function this:_getCatchmodulus(offset)
  return core:GetInt(offset, this.indexMap.catchModulus)
end

function this:_getCatchradianmodulus(offset)
  return core:GetInt(offset, this.indexMap.catchRadianModulus)
end

function this:_getGrowthattribute(offset)
  local str = core:GetVString(offset, this.indexMap.growthAttribute).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getBaseattribute(offset)
  local str = core:GetVString(offset, this.indexMap.baseAttribute).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getDna(offset)
  local str = core:GetVString(offset, this.indexMap.dna).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getDnarecommend(offset)
  local str = core:GetVString(offset, this.indexMap.dnaRecommend).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getIsmutation(offset)
  return core:GetBool(offset, this.indexMap.isMutation)
end

function this:_getIsbattle(offset)
  return core:GetBool(offset, this.indexMap.isBattle)
end

function this:_getPetstaytype(offset)
  return core:GetInt(offset, this.indexMap.petStayType)
end

function this:_getStaytime(offset)
  return core:GetInt(offset, this.indexMap.stayTime)
end

function this:_getBehaviortype(offset)
  return core:GetInt(offset, this.indexMap.behaviorType)
end

function this:_getSignatureskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.signatureSkillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getBlinkskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.blinkSkillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getSkilllistcount(offset)
  return core:GetInt(offset, this.indexMap.skillListCount)
end

function this:_getSkilllist(offset)
  local str = core:GetVString(offset, this.indexMap.skillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getRpropertyskillcount(offset)
  return core:GetInt(offset, this.indexMap.rPropertyskillCount)
end

function this:_getRpropertyskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.rPropertyskillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getFpropertyskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.fPropertyskillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getBreakskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.breakSkillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getFixedskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.fixedSkillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getMountskill(offset)
  local str = core:GetVString(offset, this.indexMap.mountSkill).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getSkillbytespath(offset)
  local str = core:GetVString(offset, this.indexMap.skillBytesPath).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceListStr)
end

function this:_getPropertyid(offset)
  return core:GetInt(offset, this.indexMap.propertyId)
end

function this:_getCollisiontype(offset)
  return core:GetInt(offset, this.indexMap.collisionType)
end

function this:_getKibodueltag(offset)
  local str = core:GetVString(offset, this.indexMap.kiboDuelTag).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getKiboskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.kiboSkillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getBpropertyskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.bPropertyskillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getKibobpropertyskilllist(offset)
  local str = core:GetVString(offset, this.indexMap.kiboBPropertyskillList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getAimrange(offset)
  local str = core:GetVString(offset, this.indexMap.aimRange).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getKiboarenabasetemplateid(offset)
  return core:GetInt(offset, this.indexMap.kiboArenaBaseTemplateID)
end

function this:_getCf(offset)
  return core:GetVString(offset, this.indexMap.cf).value
end

function this:_getKibosettime(offset)
  return core:GetInt(offset, this.indexMap.kiboSetTime)
end

function this:_getKibotype(offset)
  return core:GetInt(offset, this.indexMap.kiboType)
end

function this:_getKiboautocastskill(offset)
  return core:GetBool(offset, this.indexMap.kiboAutoCastSkill)
end

function this:_getKibobaseattribute(offset)
  local str = core:GetVString(offset, this.indexMap.kiboBaseAttribute).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getFeature(offset)
  local str = core:GetVString(offset, this.indexMap.feature).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPetlongicon(offset)
  local str = core:GetVString(offset, this.indexMap.petlongIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getPuzzletype(offset)
  local str = core:GetVString(offset, this.indexMap.puzzleType).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPetpuzzleicon(offset)
  local str = core:GetVString(offset, this.indexMap.petPuzzleIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getSpeciesid(offset)
  return core:GetInt(offset, this.indexMap.speciesId)
end

function this:_getWorldproperty(offset)
  local str = core:GetVString(offset, this.indexMap.worldProperty).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "string", "number")
end

function this:_getMovetype(offset)
  local str = core:GetVString(offset, this.indexMap.moveType).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getDefaultmovetype(offset)
  return core:GetInt(offset, this.indexMap.defaultMoveType)
end

function this:_getIconographynum(offset)
  return core:GetInt(offset, this.indexMap.iconographyNum)
end

function this:_getIconographynumsuffix(offset)
  return core:GetVString(offset, this.indexMap.iconographyNumSuffix).value
end

function this:_getIconographyshow(offset)
  return core:GetInt(offset, this.indexMap.iconographyshow)
end

function this:_getIconographytaskid(offset)
  local str = core:GetVString(offset, this.indexMap.iconographyTaskId).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getIconographyunitposition(offset)
  local str = core:GetVString(offset, this.indexMap.iconographyUnitPosition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getIconographydrop(offset)
  local str = core:GetVString(offset, this.indexMap.iconographyDrop).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getIconographymappos(offset)
  local str = core:GetVString(offset, this.indexMap.iconographyMapPos).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getKibodnalist(offset)
  local str = core:GetVString(offset, this.indexMap.kiboDnaList).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getNoshadow(offset)
  local str = core:GetVString(offset, this.indexMap.noShadow).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "string")
end

function this:_getPetdailyrefreshprob(offset)
  local str = core:GetVString(offset, this.indexMap.petDailyRefreshProb).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getPetoncerefreshprob(offset)
  local str = core:GetVString(offset, this.indexMap.petOnceRefreshProb).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getPetnestprob(offset)
  local str = core:GetVString(offset, this.indexMap.petNestProb).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getPetfoundleeffect(offset)
  return core:GetInt(offset, this.indexMap.petFoundleEffect)
end

function this:_getIconographyreportreward(offset)
  local str = core:GetVString(offset, this.indexMap.iconographyreportreward).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getIconographyreporttimes(offset)
  return core:GetInt(offset, this.indexMap.iconographyreporttimes)
end

function this:_getIconographyreportnormalreward(offset)
  local str = core:GetVString(offset, this.indexMap.iconographyreportnormalreward).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getShowpetsceneoffset(offset)
  local str = core:GetVString(offset, this.indexMap.showPetSceneOffset).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getShowpetuioffset(offset)
  local str = core:GetVString(offset, this.indexMap.showPetUIOffset).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPetaudio(offset)
  return core:GetInt(offset, this.indexMap.petAudio)
end

function this:_getPetskin(offset)
  return core:GetInt(offset, this.indexMap.petskin)
end

function this:_getExplorenotice(offset)
  local langStr = G_TableMgrIns:GetLangStr("pet", core:GetVString(offset, this.indexMap.exploreNotice))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "exploreNotice")
end

this.keyToMethodsMap = {
  id = this._getId,
  name = this._getName,
  unitId = this._getUnitid,
  element = this._getElement,
  egg = this._getEgg,
  petrare = this._getPetrare,
  specialDna = this._getSpecialdna,
  petTalentDna = this._getPettalentdna,
  race = this._getRace,
  petStage = this._getPetstage,
  isRename = this._getIsrename,
  isRelease = this._getIsrelease,
  isSpecial = this._getIsspecial,
  battleTag = this._getBattletag,
  size = this._getSize,
  desc = this._getDesc,
  unitRotationType = this._getUnitrotationtype,
  houseType = this._getHousetype,
  bodyType = this._getBodytype,
  unitPositionGet = this._getUnitpositionget,
  unitRotationGet = this._getUnitrotationget,
  unitScale = this._getUnitscale,
  unitPosition = this._getUnitposition,
  unitCameraPosition = this._getUnitcameraposition,
  starsoulId = this._getStarsoulid,
  starsoulItem = this._getStarsoulitem,
  starsoulCamPosition = this._getStarsoulcamposition,
  starsoulCamRotation = this._getStarsoulcamrotation,
  petIcon = this._getPeticon,
  petPixelIcon = this._getPetpixelicon,
  petPixelPosition = this._getPetpixelposition,
  kiboBoxCardIcon = this._getKiboboxcardicon,
  kiboBoxCardIconSp = this._getKiboboxcardiconsp,
  kiboCardIcon = this._getKibocardicon,
  kiboCardIconSp = this._getKibocardiconsp,
  kiboMultiTeamHubCardIcon = this._getKibomultiteamhubcardicon,
  kiboMultiTeamHubCardFv = this._getKibomultiteamhubcardfv,
  kiboMultiTeamHubCardBg = this._getKibomultiteamhubcardbg,
  petTalkIcon = this._getPettalkicon,
  nameSp = this._getNamesp,
  petTalkIconSp = this._getPettalkiconsp,
  petIconSp = this._getPeticonsp,
  petPixelIconSp = this._getPetpixeliconsp,
  petPixelPositionSp = this._getPetpixelpositionsp,
  gradeScoreSp = this._getGradescoresp,
  petSpecial = this._getPetspecial,
  petSpecialWeight = this._getPetspecialweight,
  petColorParam = this._getPetcolorparam,
  petColorName = this._getPetcolorname,
  attrRecommend = this._getAttrrecommend,
  gradeScore = this._getGradescore,
  IsCatch = this._getIscatch,
  catchHP = this._getCatchhp,
  catchModulus = this._getCatchmodulus,
  catchRadianModulus = this._getCatchradianmodulus,
  growthAttribute = this._getGrowthattribute,
  baseAttribute = this._getBaseattribute,
  dna = this._getDna,
  dnaRecommend = this._getDnarecommend,
  isMutation = this._getIsmutation,
  isBattle = this._getIsbattle,
  petStayType = this._getPetstaytype,
  stayTime = this._getStaytime,
  behaviorType = this._getBehaviortype,
  signatureSkillList = this._getSignatureskilllist,
  blinkSkillList = this._getBlinkskilllist,
  skillListCount = this._getSkilllistcount,
  skillList = this._getSkilllist,
  rPropertyskillCount = this._getRpropertyskillcount,
  rPropertyskillList = this._getRpropertyskilllist,
  fPropertyskillList = this._getFpropertyskilllist,
  breakSkillList = this._getBreakskilllist,
  fixedSkillList = this._getFixedskilllist,
  mountSkill = this._getMountskill,
  skillBytesPath = this._getSkillbytespath,
  propertyId = this._getPropertyid,
  collisionType = this._getCollisiontype,
  kiboDuelTag = this._getKibodueltag,
  kiboSkillList = this._getKiboskilllist,
  bPropertyskillList = this._getBpropertyskilllist,
  kiboBPropertyskillList = this._getKibobpropertyskilllist,
  aimRange = this._getAimrange,
  kiboArenaBaseTemplateID = this._getKiboarenabasetemplateid,
  cf = this._getCf,
  kiboSetTime = this._getKibosettime,
  kiboType = this._getKibotype,
  kiboAutoCastSkill = this._getKiboautocastskill,
  kiboBaseAttribute = this._getKibobaseattribute,
  feature = this._getFeature,
  petlongIcon = this._getPetlongicon,
  puzzleType = this._getPuzzletype,
  petPuzzleIcon = this._getPetpuzzleicon,
  speciesId = this._getSpeciesid,
  worldProperty = this._getWorldproperty,
  moveType = this._getMovetype,
  defaultMoveType = this._getDefaultmovetype,
  iconographyNum = this._getIconographynum,
  iconographyNumSuffix = this._getIconographynumsuffix,
  iconographyshow = this._getIconographyshow,
  iconographyTaskId = this._getIconographytaskid,
  iconographyUnitPosition = this._getIconographyunitposition,
  iconographyDrop = this._getIconographydrop,
  iconographyMapPos = this._getIconographymappos,
  kiboDnaList = this._getKibodnalist,
  noShadow = this._getNoshadow,
  petDailyRefreshProb = this._getPetdailyrefreshprob,
  petOnceRefreshProb = this._getPetoncerefreshprob,
  petNestProb = this._getPetnestprob,
  petFoundleEffect = this._getPetfoundleeffect,
  iconographyreportreward = this._getIconographyreportreward,
  iconographyreporttimes = this._getIconographyreporttimes,
  iconographyreportnormalreward = this._getIconographyreportnormalreward,
  showPetSceneOffset = this._getShowpetsceneoffset,
  showPetUIOffset = this._getShowpetuioffset,
  petAudio = this._getPetaudio,
  petskin = this._getPetskin,
  exploreNotice = this._getExplorenotice
}
return this
