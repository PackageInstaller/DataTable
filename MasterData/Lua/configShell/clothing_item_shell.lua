local this = class("clothing_item_shell", G_BaseConfig)
local core = G_Tables.TDClothingItemTable.GetInstance()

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
  typeId = 1,
  TypeDesc = 2,
  order = 3,
  point = 4,
  hideHead = 5,
  rarity = 6,
  voice = 7,
  pointPosOffSetM = 8,
  pointrotationOffSetM = 9,
  pointScaleM = 10,
  resPathM = 11,
  weaponAvatarM = 12,
  timelineWeaponM = 13,
  clothingAvatarM = 14,
  clothingHairM = 15,
  nameM = 16,
  clothingAstM = 17,
  funcDescM = 18,
  DescM = 19,
  iconM = 20,
  previewM = 21,
  maleColor = 22,
  nestCoopTeamM = 23,
  nestCoopTeamActionM = 24,
  pointPosOffSetF = 25,
  pointrotationOffSetF = 26,
  pointScaleF = 27,
  resPathF = 28,
  stocks = 29,
  weaponAvatarF = 30,
  timelineWeaponF = 31,
  clothingAvatarF = 32,
  clothingHairF = 33,
  nameF = 34,
  clothingAstF = 35,
  funcDescF = 36,
  DescF = 37,
  iconF = 38,
  previewF = 39,
  femaleColor = 40,
  nestCoopTeamF = 41,
  nestCoopTeamActionF = 42,
  teamPic = 43,
  way = 44,
  clothingGetBg = 45,
  wayDesc = 46,
  occupy = 47,
  maleHairRecommendColorIds = 48,
  maleEyeRecommendColorIds = 49,
  femaleHairRecommendColorIds = 50,
  femaleEyeRecommendColorIds = 51,
  stockingRecommendIds = 52,
  eyeMatIds = 53,
  matParamAsset = 54,
  comboPicPos1 = 55,
  comboPicPos2 = 56,
  comboPicPos3 = 57,
  comboPicPos4 = 58,
  unitPositionGet = 59,
  unitRotationGet = 60,
  unitScale = 61,
  blend_weight_boy = 62,
  local_inertia_boy = 63,
  blend_weight_girl = 64,
  local_inertia_girl = 65
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getTypeid(offset)
  return core:GetInt(offset, this.indexMap.typeId)
end

function this:_getTypedesc(offset)
  local langStr = G_TableMgrIns:GetLangStr("clothing_item", core:GetVString(offset, this.indexMap.TypeDesc))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "TypeDesc")
end

function this:_getOrder(offset)
  return core:GetInt(offset, this.indexMap.order)
end

function this:_getPoint(offset)
  return core:GetVString(offset, this.indexMap.point).value
end

function this:_getHidehead(offset)
  return core:GetBool(offset, this.indexMap.hideHead)
end

function this:_getRarity(offset)
  return core:GetInt(offset, this.indexMap.rarity)
end

function this:_getVoice(offset)
  return core:GetVString(offset, this.indexMap.voice).value
end

function this:_getPointposoffsetm(offset)
  local str = core:GetVString(offset, this.indexMap.pointPosOffSetM).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getPointrotationoffsetm(offset)
  local str = core:GetVString(offset, this.indexMap.pointrotationOffSetM).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getPointscalem(offset)
  local str = core:GetVString(offset, this.indexMap.pointScaleM).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getRespathm(offset)
  return core:GetVString(offset, this.indexMap.resPathM).value
end

function this:_getWeaponavatarm(offset)
  local str = core:GetVString(offset, this.indexMap.weaponAvatarM).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceListStr)
end

function this:_getTimelineweaponm(offset)
  return core:GetVString(offset, this.indexMap.timelineWeaponM).value
end

function this:_getClothingavatarm(offset)
  return core:GetVString(offset, this.indexMap.clothingAvatarM).value
end

function this:_getClothinghairm(offset)
  return core:GetVString(offset, this.indexMap.clothingHairM).value
end

function this:_getNamem(offset)
  local langStr = G_TableMgrIns:GetLangStr("clothing_item", core:GetVString(offset, this.indexMap.nameM))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "nameM")
end

function this:_getClothingastm(offset)
  local str = core:GetVString(offset, this.indexMap.clothingAstM).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "string", "string")
end

function this:_getFuncdescm(offset)
  local langStr = G_TableMgrIns:GetLangStr("clothing_item", core:GetVString(offset, this.indexMap.funcDescM))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "funcDescM")
end

function this:_getDescm(offset)
  local langStr = G_TableMgrIns:GetLangStr("clothing_item", core:GetVString(offset, this.indexMap.DescM))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "DescM")
end

function this:_getIconm(offset)
  local str = core:GetVString(offset, this.indexMap.iconM).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getPreviewm(offset)
  local str = core:GetVString(offset, this.indexMap.previewM).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getMalecolor(offset)
  local str = core:GetVString(offset, this.indexMap.maleColor).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getNestcoopteamm(offset)
  local str = core:GetVString(offset, this.indexMap.nestCoopTeamM).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getNestcoopteamactionm(offset)
  return core:GetVString(offset, this.indexMap.nestCoopTeamActionM).value
end

function this:_getPointposoffsetf(offset)
  local str = core:GetVString(offset, this.indexMap.pointPosOffSetF).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getPointrotationoffsetf(offset)
  local str = core:GetVString(offset, this.indexMap.pointrotationOffSetF).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getPointscalef(offset)
  local str = core:GetVString(offset, this.indexMap.pointScaleF).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getRespathf(offset)
  return core:GetVString(offset, this.indexMap.resPathF).value
end

function this:_getStocks(offset)
  return core:GetBool(offset, this.indexMap.stocks)
end

function this:_getWeaponavatarf(offset)
  local str = core:GetVString(offset, this.indexMap.weaponAvatarF).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceListStr)
end

function this:_getTimelineweaponf(offset)
  return core:GetVString(offset, this.indexMap.timelineWeaponF).value
end

function this:_getClothingavatarf(offset)
  return core:GetVString(offset, this.indexMap.clothingAvatarF).value
end

function this:_getClothinghairf(offset)
  return core:GetVString(offset, this.indexMap.clothingHairF).value
end

function this:_getNamef(offset)
  local langStr = G_TableMgrIns:GetLangStr("clothing_item", core:GetVString(offset, this.indexMap.nameF))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "nameF")
end

function this:_getClothingastf(offset)
  local str = core:GetVString(offset, this.indexMap.clothingAstF).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "string", "string")
end

function this:_getFuncdescf(offset)
  local langStr = G_TableMgrIns:GetLangStr("clothing_item", core:GetVString(offset, this.indexMap.funcDescF))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "funcDescF")
end

function this:_getDescf(offset)
  local langStr = G_TableMgrIns:GetLangStr("clothing_item", core:GetVString(offset, this.indexMap.DescF))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "DescF")
end

function this:_getIconf(offset)
  local str = core:GetVString(offset, this.indexMap.iconF).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getPreviewf(offset)
  local str = core:GetVString(offset, this.indexMap.previewF).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getFemalecolor(offset)
  local str = core:GetVString(offset, this.indexMap.femaleColor).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getNestcoopteamf(offset)
  local str = core:GetVString(offset, this.indexMap.nestCoopTeamF).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getNestcoopteamactionf(offset)
  return core:GetVString(offset, this.indexMap.nestCoopTeamActionF).value
end

function this:_getTeampic(offset)
  local str = core:GetVString(offset, this.indexMap.teamPic).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceListStr)
end

function this:_getWay(offset)
  local str = core:GetVString(offset, this.indexMap.way).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getClothinggetbg(offset)
  local str = core:GetVString(offset, this.indexMap.clothingGetBg).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getWaydesc(offset)
  local langStrList = G_TableMgrIns:GetListLangStr("clothing_item", core:GetVString(offset, this.indexMap.wayDesc))
  return G_ConfigParser.ParseConfigStr(langStrList, G_ConfigConst.ParseType.listLangstring, "clothing_item")
end

function this:_getOccupy(offset)
  local str = core:GetVString(offset, this.indexMap.occupy).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getMalehairrecommendcolorids(offset)
  local str = core:GetVString(offset, this.indexMap.maleHairRecommendColorIds).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getMaleeyerecommendcolorids(offset)
  local str = core:GetVString(offset, this.indexMap.maleEyeRecommendColorIds).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getFemalehairrecommendcolorids(offset)
  local str = core:GetVString(offset, this.indexMap.femaleHairRecommendColorIds).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getFemaleeyerecommendcolorids(offset)
  local str = core:GetVString(offset, this.indexMap.femaleEyeRecommendColorIds).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getStockingrecommendids(offset)
  local str = core:GetVString(offset, this.indexMap.stockingRecommendIds).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getEyematids(offset)
  local str = core:GetVString(offset, this.indexMap.eyeMatIds).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getMatparamasset(offset)
  local str = core:GetVString(offset, this.indexMap.matParamAsset).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "string")
end

function this:_getCombopicpos1(offset)
  local str = core:GetVString(offset, this.indexMap.comboPicPos1).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getCombopicpos2(offset)
  local str = core:GetVString(offset, this.indexMap.comboPicPos2).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getCombopicpos3(offset)
  local str = core:GetVString(offset, this.indexMap.comboPicPos3).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getCombopicpos4(offset)
  local str = core:GetVString(offset, this.indexMap.comboPicPos4).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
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

function this:_getBlend_weight_boy(offset)
  local str = core:GetVString(offset, this.indexMap.blend_weight_boy).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getLocal_inertia_boy(offset)
  local str = core:GetVString(offset, this.indexMap.local_inertia_boy).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getBlend_weight_girl(offset)
  local str = core:GetVString(offset, this.indexMap.blend_weight_girl).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getLocal_inertia_girl(offset)
  local str = core:GetVString(offset, this.indexMap.local_inertia_girl).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  typeId = this._getTypeid,
  TypeDesc = this._getTypedesc,
  order = this._getOrder,
  point = this._getPoint,
  hideHead = this._getHidehead,
  rarity = this._getRarity,
  voice = this._getVoice,
  pointPosOffSetM = this._getPointposoffsetm,
  pointrotationOffSetM = this._getPointrotationoffsetm,
  pointScaleM = this._getPointscalem,
  resPathM = this._getRespathm,
  weaponAvatarM = this._getWeaponavatarm,
  timelineWeaponM = this._getTimelineweaponm,
  clothingAvatarM = this._getClothingavatarm,
  clothingHairM = this._getClothinghairm,
  nameM = this._getNamem,
  clothingAstM = this._getClothingastm,
  funcDescM = this._getFuncdescm,
  DescM = this._getDescm,
  iconM = this._getIconm,
  previewM = this._getPreviewm,
  maleColor = this._getMalecolor,
  nestCoopTeamM = this._getNestcoopteamm,
  nestCoopTeamActionM = this._getNestcoopteamactionm,
  pointPosOffSetF = this._getPointposoffsetf,
  pointrotationOffSetF = this._getPointrotationoffsetf,
  pointScaleF = this._getPointscalef,
  resPathF = this._getRespathf,
  stocks = this._getStocks,
  weaponAvatarF = this._getWeaponavatarf,
  timelineWeaponF = this._getTimelineweaponf,
  clothingAvatarF = this._getClothingavatarf,
  clothingHairF = this._getClothinghairf,
  nameF = this._getNamef,
  clothingAstF = this._getClothingastf,
  funcDescF = this._getFuncdescf,
  DescF = this._getDescf,
  iconF = this._getIconf,
  previewF = this._getPreviewf,
  femaleColor = this._getFemalecolor,
  nestCoopTeamF = this._getNestcoopteamf,
  nestCoopTeamActionF = this._getNestcoopteamactionf,
  teamPic = this._getTeampic,
  way = this._getWay,
  clothingGetBg = this._getClothinggetbg,
  wayDesc = this._getWaydesc,
  occupy = this._getOccupy,
  maleHairRecommendColorIds = this._getMalehairrecommendcolorids,
  maleEyeRecommendColorIds = this._getMaleeyerecommendcolorids,
  femaleHairRecommendColorIds = this._getFemalehairrecommendcolorids,
  femaleEyeRecommendColorIds = this._getFemaleeyerecommendcolorids,
  stockingRecommendIds = this._getStockingrecommendids,
  eyeMatIds = this._getEyematids,
  matParamAsset = this._getMatparamasset,
  comboPicPos1 = this._getCombopicpos1,
  comboPicPos2 = this._getCombopicpos2,
  comboPicPos3 = this._getCombopicpos3,
  comboPicPos4 = this._getCombopicpos4,
  unitPositionGet = this._getUnitpositionget,
  unitRotationGet = this._getUnitrotationget,
  unitScale = this._getUnitscale,
  blend_weight_boy = this._getBlend_weight_boy,
  local_inertia_boy = this._getLocal_inertia_boy,
  blend_weight_girl = this._getBlend_weight_girl,
  local_inertia_girl = this._getLocal_inertia_girl
}
return this
