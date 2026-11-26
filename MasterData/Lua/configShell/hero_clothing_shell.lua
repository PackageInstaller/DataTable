local this = class("hero_clothing_shell", G_BaseConfig)
local core = G_Tables.TDHeroClothingTable.GetInstance()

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
  clothingid = 0,
  hero = 1,
  order = 2,
  battleInfo = 3,
  rank = 4,
  isUnlock = 5,
  name = 6,
  funcDesc = 7,
  Desc = 8,
  icon = 9,
  voice = 10,
  rarity = 11,
  way = 12,
  wayDesc = 13,
  preview = 14,
  illustration = 15,
  illustrationSpine = 16,
  recommendST = 17,
  recommendET = 18,
  unitId = 19,
  avatarTexture = 20,
  weaponDefault = 21,
  weaponSlots = 22,
  uiperform = 23,
  uibackground = 24,
  uibackgroundColor = 25,
  uibackgroundGift = 26,
  levelUpParam = 27,
  StarlinkParam = 28,
  unitPositionGet = 29,
  unitRotationGet = 30,
  unitScale = 31,
  shopGradeDesc = 32,
  shopGradeTitle = 33,
  shopGradeIcon = 34,
  shopGradeScenebgPic = 35,
  shopGradeotherDesc = 36,
  clothingGetBg = 37,
  videoCover = 38,
  clothingVideo = 39,
  gachaVideo = 40,
  gachaVideolength = 41,
  gachaSpine = 42,
  gachatext = 43,
  gachavoiceevent = 44,
  resourceoffset = 45,
  comboPicPos1 = 46,
  comboPicPos2 = 47,
  camPre = 48,
  gamepad_light_id = 49,
  blend_weight = 50,
  local_inertia = 51
}

function this:_getClothingid(offset)
  return core:GetInt(offset, this.indexMap.clothingid)
end

function this:_getHero(offset)
  return core:GetInt(offset, this.indexMap.hero)
end

function this:_getOrder(offset)
  return core:GetInt(offset, this.indexMap.order)
end

function this:_getBattleinfo(offset)
  return core:GetInt(offset, this.indexMap.battleInfo)
end

function this:_getRank(offset)
  return core:GetInt(offset, this.indexMap.rank)
end

function this:_getIsunlock(offset)
  return core:GetInt(offset, this.indexMap.isUnlock)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("hero_clothing", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getFuncdesc(offset)
  local langStr = G_TableMgrIns:GetLangStr("hero_clothing", core:GetVString(offset, this.indexMap.funcDesc))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "funcDesc")
end

function this:_getDesc(offset)
  local langStr = G_TableMgrIns:GetLangStr("hero_clothing", core:GetVString(offset, this.indexMap.Desc))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "Desc")
end

function this:_getIcon(offset)
  local str = core:GetVString(offset, this.indexMap.icon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getVoice(offset)
  return core:GetVString(offset, this.indexMap.voice).value
end

function this:_getRarity(offset)
  return core:GetInt(offset, this.indexMap.rarity)
end

function this:_getWay(offset)
  local str = core:GetVString(offset, this.indexMap.way).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getWaydesc(offset)
  local langStrList = G_TableMgrIns:GetListLangStr("hero_clothing", core:GetVString(offset, this.indexMap.wayDesc))
  return G_ConfigParser.ParseConfigStr(langStrList, G_ConfigConst.ParseType.listLangstring, "hero_clothing")
end

function this:_getPreview(offset)
  local str = core:GetVString(offset, this.indexMap.preview).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getIllustration(offset)
  local str = core:GetVString(offset, this.indexMap.illustration).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getIllustrationspine(offset)
  local str = core:GetVString(offset, this.indexMap.illustrationSpine).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getRecommendst(offset)
  return core:GetVString(offset, this.indexMap.recommendST).value
end

function this:_getRecommendet(offset)
  return core:GetVString(offset, this.indexMap.recommendET).value
end

function this:_getUnitid(offset)
  return core:GetInt(offset, this.indexMap.unitId)
end

function this:_getAvatartexture(offset)
  local str = core:GetVString(offset, this.indexMap.avatarTexture).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 12)
end

function this:_getWeapondefault(offset)
  return core:GetInt(offset, this.indexMap.weaponDefault)
end

function this:_getWeaponslots(offset)
  local str = core:GetVString(offset, this.indexMap.weaponSlots).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "string")
end

function this:_getUiperform(offset)
  local str = core:GetVString(offset, this.indexMap.uiperform).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getUibackground(offset)
  local str = core:GetVString(offset, this.indexMap.uibackground).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getUibackgroundcolor(offset)
  return core:GetVString(offset, this.indexMap.uibackgroundColor).value
end

function this:_getUibackgroundgift(offset)
  local str = core:GetVString(offset, this.indexMap.uibackgroundGift).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getLevelupparam(offset)
  local str = core:GetVString(offset, this.indexMap.levelUpParam).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getStarlinkparam(offset)
  local str = core:GetVString(offset, this.indexMap.StarlinkParam).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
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

function this:_getShopgradedesc(offset)
  local langStr = G_TableMgrIns:GetLangStr("hero_clothing", core:GetVString(offset, this.indexMap.shopGradeDesc))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "shopGradeDesc")
end

function this:_getShopgradetitle(offset)
  local langStrList = G_TableMgrIns:GetListLangStr("hero_clothing", core:GetVString(offset, this.indexMap.shopGradeTitle))
  return G_ConfigParser.ParseConfigStr(langStrList, G_ConfigConst.ParseType.listLangstring, "hero_clothing")
end

function this:_getShopgradeicon(offset)
  local str = core:GetVString(offset, this.indexMap.shopGradeIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceListStr)
end

function this:_getShopgradescenebgpic(offset)
  local str = core:GetVString(offset, this.indexMap.shopGradeScenebgPic).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getShopgradeotherdesc(offset)
  local langStrList = G_TableMgrIns:GetListLangStr("hero_clothing", core:GetVString(offset, this.indexMap.shopGradeotherDesc))
  return G_ConfigParser.ParseConfigStr(langStrList, G_ConfigConst.ParseType.listLangstring, "hero_clothing")
end

function this:_getClothinggetbg(offset)
  local str = core:GetVString(offset, this.indexMap.clothingGetBg).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getVideocover(offset)
  local str = core:GetVString(offset, this.indexMap.videoCover).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getClothingvideo(offset)
  local str = core:GetVString(offset, this.indexMap.clothingVideo).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getGachavideo(offset)
  local str = core:GetVString(offset, this.indexMap.gachaVideo).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 2)
end

function this:_getGachavideolength(offset)
  return core:GetInt(offset, this.indexMap.gachaVideolength)
end

function this:_getGachaspine(offset)
  local str = core:GetVString(offset, this.indexMap.gachaSpine).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getGachatext(offset)
  local langStr = G_TableMgrIns:GetLangStr("hero_clothing", core:GetVString(offset, this.indexMap.gachatext))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "gachatext")
end

function this:_getGachavoiceevent(offset)
  return core:GetVString(offset, this.indexMap.gachavoiceevent).value
end

function this:_getResourceoffset(offset)
  local str = core:GetVString(offset, this.indexMap.resourceoffset).value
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

function this:_getCampre(offset)
  return core:GetVString(offset, this.indexMap.camPre).value
end

function this:_getGamepad_light_id(offset)
  local str = core:GetVString(offset, this.indexMap.gamepad_light_id).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getBlend_weight(offset)
  local str = core:GetVString(offset, this.indexMap.blend_weight).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getLocal_inertia(offset)
  local str = core:GetVString(offset, this.indexMap.local_inertia).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

this.keyToMethodsMap = {
  clothingid = this._getClothingid,
  hero = this._getHero,
  order = this._getOrder,
  battleInfo = this._getBattleinfo,
  rank = this._getRank,
  isUnlock = this._getIsunlock,
  name = this._getName,
  funcDesc = this._getFuncdesc,
  Desc = this._getDesc,
  icon = this._getIcon,
  voice = this._getVoice,
  rarity = this._getRarity,
  way = this._getWay,
  wayDesc = this._getWaydesc,
  preview = this._getPreview,
  illustration = this._getIllustration,
  illustrationSpine = this._getIllustrationspine,
  recommendST = this._getRecommendst,
  recommendET = this._getRecommendet,
  unitId = this._getUnitid,
  avatarTexture = this._getAvatartexture,
  weaponDefault = this._getWeapondefault,
  weaponSlots = this._getWeaponslots,
  uiperform = this._getUiperform,
  uibackground = this._getUibackground,
  uibackgroundColor = this._getUibackgroundcolor,
  uibackgroundGift = this._getUibackgroundgift,
  levelUpParam = this._getLevelupparam,
  StarlinkParam = this._getStarlinkparam,
  unitPositionGet = this._getUnitpositionget,
  unitRotationGet = this._getUnitrotationget,
  unitScale = this._getUnitscale,
  shopGradeDesc = this._getShopgradedesc,
  shopGradeTitle = this._getShopgradetitle,
  shopGradeIcon = this._getShopgradeicon,
  shopGradeScenebgPic = this._getShopgradescenebgpic,
  shopGradeotherDesc = this._getShopgradeotherdesc,
  clothingGetBg = this._getClothinggetbg,
  videoCover = this._getVideocover,
  clothingVideo = this._getClothingvideo,
  gachaVideo = this._getGachavideo,
  gachaVideolength = this._getGachavideolength,
  gachaSpine = this._getGachaspine,
  gachatext = this._getGachatext,
  gachavoiceevent = this._getGachavoiceevent,
  resourceoffset = this._getResourceoffset,
  comboPicPos1 = this._getCombopicpos1,
  comboPicPos2 = this._getCombopicpos2,
  camPre = this._getCampre,
  gamepad_light_id = this._getGamepad_light_id,
  blend_weight = this._getBlend_weight,
  local_inertia = this._getLocal_inertia
}
return this
