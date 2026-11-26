local this = class("heroTotalProperty", G_UIModuleBase)
local AU = require("ui.manager.attribute.attributeUtil")
local _heroLevelTpl = L_GameTpl:getHeroLevelTpl()
local talentRankTpl = L_GameTpl:getTalentRankTpl()
local battleInfoTpl = L_GameTpl:getBattleInfoTpl()
local _fightProhibitTbl = L_GameTpl:getFightProhibitTpl()
local _heroInterimTpl = L_GameTpl:getHeroInterimTpl()
local _lineReviewHiddenClothingHeroId = 107001

function this.bind()
  return {
    color_nationBg = C_Color(1, 1, 1, 1),
    nation = "BSCommon/tex_icon_nation_01",
    heroName = "",
    currentLv = "",
    maxLv = "",
    lvSlider = 0,
    lvUpBtn = true,
    heroPropertyItem = {
      moduleName = "pages/Pet/cellAttrItem"
    },
    moduleHeroShowStar = {
      moduleName = "pages/HeroPanel/moduleHeroShowStar"
    },
    nameDecalText = "",
    skillList = {
      moduleName = "pages/heroPanel/skill/cellHeroSkillIcon"
    },
    curExpValueText = "",
    maxExpValueText = "",
    rankText = "",
    rankList = {},
    go_GiveGift = false,
    go_resetModBtn = false,
    go_heroCustomClothes = false,
    go_HeroClothing = false,
    go_HeroClothingNew = false,
    active_singleElement = false,
    active_doubleElement = false,
    img_elementBG = "",
    img_mainElementBG = "",
    img_subElementBG = "",
    img_professionIcon = "",
    txt_profession = "",
    img_heroGradeBg = "",
    img_grade = "",
    go_arrow = false,
    txt_heroGrade = "",
    moduleHeroFavorabilityArea = {
      moduleName = "pages/heroPanel/moduleHeroFavorabilityArea"
    }
  }
end

function this.methods()
  return {
    onClick_detailsBtn = function(self)
      local parent = self.parent
      local showCur = parent:showCurrentProperty()
      L_UI:open("pageHeroProperty", {
        heroConfigId = self.heroConfigId,
        heroGuid = parent.heroGuid,
        isPreview = parent:isPreviewMode() and (showCur == nil or showCur == false),
        bTrail = showCur and showCur == true
      })
    end,
    onClick_levelUpBtn = function(self)
      self.parent:onClickLevelUp()
    end,
    onClick_professionIcon = function(self)
      local heroId = self:getHeroId()
      L_UI:open("pageElementalRestraint", {
        heroTplId = self.heroConfigId,
        initTab = 1
      })
    end,
    skillList = {
      onClick = function(self, bind)
        local skillId = bind.skillId
        L_UI:open("pageSkillInfo", {
          isPreview = self.parent:isPreviewMode(),
          hero = self.parent:getHero(self:getHeroId()),
          skillId = skillId,
          skillList = self.skillList
        })
      end
    },
    onClick_TalentBtn = function(self)
      if self.parent:isPreviewMode() then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("cannotcheck"))
        return
      end
      local hero = self.parent:getHero(self:getHeroId())
      L_HeroManager:showHeroSelection(L_Const.heroModuleType.Talent, L_HeroStore:getHeroGuid(hero))
    end,
    OnClick_btnGift = function(self)
      L_HeroVoiceManager:stopHeroVoice()
      L_UI:open("PageGiveGift", {
        heroID = self.parent:getModeController():getSelectConfigId(),
        heroGuid = self.parent.heroGuid,
        openCallback = function()
          if self.parent.parent and self.parent.parent.isBind then
            self.parent.parent.bind.goAniRoot = false
          end
        end,
        failure_jump = self:GetSourceLuaPageOptions("failure_jump")
      })
    end,
    onClick_resetMod = function(self)
    end,
    onClick_decorate = function(self)
      local isUnlock = C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.mainHeroClothing)
      if not isUnlock then
        return
      end
      if self:GetSourceLuaPageOptions("failure_jump") then
        L_FlyMsgManager:showNormalMsgByKey("common_jump_ban_tips")
        return
      end
      if L_GameUtil.checkClothingBlocked() then
        return
      end
      L_UI:open("pageCustomClothes")
    end,
    onClick_heroClothing = function(self)
      if self:GetSourceLuaPageOptions("failure_jump") then
        L_FlyMsgManager:showNormalMsgByKey("common_jump_ban_tips")
        return
      end
      if L_GameUtil.checkClothingBlocked() then
        return
      end
      local heroId = AzurWorld.heroMgr:GetHero(self.parent.heroGuid).configId
      L_UI:open("pageHeroClothing", {heroId = heroId})
    end,
    onClick_singleElement = function(self)
      L_UI:open("pageElementalRestraint", {
        heroTplId = self.heroConfigId,
        initTab = 0
      })
    end,
    onClick_doubleElement = function(self)
      L_UI:open("pageElementalRestraint", {
        heroTplId = self.heroConfigId,
        initTab = 0
      })
    end,
    onClick_heroGrade = function(self)
      if not self.parent.parent:checkCanShowGrade() then
        return
      end
      self.parent.parent:on_BottomFuncSelChange(L_Const.heroModuleType.Grade)
    end
  }
end

function this:getHeroLv()
  local hero = self.parent:getHero(self:getHeroId())
  return L_HeroStore:getHeroLevel(hero)
end

function this:getHeroId()
  return self.parent.heroGuid
end

function this:open()
  self.isFirstOpen = true
  self.bind.txt_heroGrade = L_WordsTpl:getValue("ui_hero_dec_03")
  self:onOpenForGamepad()
end

function this:close()
  self:onCloseForGamepad()
end

function this:show()
  local isPreview = self.parent:isPreviewMode()
  if not isPreview then
    local defaultHeroGuid = L_HeroStore:getDefaultHeroGuid()
    if self.parent.heroGuid ~= defaultHeroGuid then
      self:refreshHeroClothing()
    end
  end
end

function this:refreshHeroProperty()
  local hero = self.parent:getHero(self:getHeroId(), self.parent:showCurrentProperty())
  self.heroConfigId = hero.configId
  if self.parent:isPreviewMode() and self.isFirstOpen then
    local heroId = self:getHeroId()
    local hero = self.parent:getHero(heroId)
    local lv = L_HeroStore:getHeroLevel(hero)
    if lv == 1 then
    end
    self.isFirstOpen = false
  end
  self:refreshHeroPropertyTotal()
  self:refreshHeroProfession()
  self:refreshHeroGrade()
  self:refreshCustomHeroVisibility()
  local favorArea = self.modules.moduleHeroFavorabilityArea
  if favorArea then
    favorArea:setData(self.parent.heroGuid, self.heroConfigId, self.parent:getModeController(), function()
      L_HeroVoiceManager:stopHeroVoice()
      L_UI:open("PageGiveGift", {
        heroID = self.parent:getModeController():getSelectConfigId(),
        heroGuid = self.parent.heroGuid,
        openCallback = function()
          if self.parent.parent and self.parent.parent.isBind then
            self.parent.parent.bind.goAniRoot = false
          end
        end,
        failure_jump = self:GetSourceLuaPageOptions("failure_jump")
      })
    end, C_IntegrateMgr.SystemUnlockModule:getOnlySystemUnlock(L_SystemConst.enum.heroFavorability))
  end
  favorArea:refreshHeroFavorabilityInfo()
  self.bind.go_GiveGift = false
  self.bind.go_resetModBtn = false
  self.bind.go_HeroClothing = false
  local isPreview = self.parent:isPreviewMode()
  if not isPreview then
    local isPageTypeNotDetail = self.parent.parent.options.pageType ~= L_Const.heroPageType.DetailMode
    local defaultHeroGuid = L_HeroStore:getDefaultHeroGuid()
    local isDefaultHero = self.parent.heroGuid == defaultHeroGuid
    if isPageTypeNotDetail then
      if isDefaultHero then
        self:refreshResetActive()
      else
        self:refreshGiftActive()
      end
    end
    if not isDefaultHero then
      self:refreshHeroClothing()
    end
  end
end

function this:playTotalPreviewAnimation(isMax)
end

function this:refreshHeroProfession()
  local heroTpl = L_GameTpl:getHeroTpl()
  local heroId = self:getHeroId()
  local hero = self.parent:getHero(heroId)
  local tpl = heroTpl:getTplById(self.heroConfigId)
  local elementId = heroTpl:getElement(tpl)
  local subElementId = heroTpl:getSubElement(tpl)
  local doubleElement = subElementId ~= nil and 0 < subElementId
  local _elementTypeTpl = L_GameTpl:getElementTypeTpl()
  local mainElementTypeTpl = _elementTypeTpl:getTplById(elementId)
  if doubleElement then
    self.bind.active_doubleElement = true
    self.bind.active_singleElement = false
    local subElementTypeTpl = _elementTypeTpl:getTplById(subElementId)
    self.bind.img_mainElementBG = _elementTypeTpl:getElementIcon(mainElementTypeTpl, L_Const.elementIconType.main)
    self.bind.img_subElementBG = _elementTypeTpl:getElementIcon(subElementTypeTpl, L_Const.elementIconType.sub)
  else
    self.bind.active_doubleElement = false
    self.bind.active_singleElement = true
    self.bind.img_elementBG = _elementTypeTpl:getElementIcon(mainElementTypeTpl, L_Const.elementIconType.single)
  end
  local position = heroTpl:getPosition(tpl)
  local professionTpl = L_GameTpl:getProfessionTpl()
  self.bind.nameDecalText = heroTpl:getEnglishName(tpl)
  local nationId = heroTpl:getNations(tpl)
  local groupsTpl = L_GameTpl:getGroupsTpl()
  local iconPath = groupsTpl:getIcon(groupsTpl:getTplById(nationId), L_Const.nationTextureIndex.nationLarge)
  if not string.isEmpty(iconPath) then
    self.bind.nation = iconPath
  end
  local positionTpl = professionTpl:getTplById(position)
  self.bind.img_professionIcon = professionTpl:getIcon(positionTpl, 2)
  self.bind.txt_profession = professionTpl:getName(positionTpl)
  local clothingId = AzurWorld.heroMgr:GetUsingClothingId(self:getHeroId(), self.heroConfigId)
  local clothingData = L_GameTpl:getHeroClothingTpl():getTplById(clothingId)
  if clothingData ~= nil then
    local _, backgroundColor = C_ColorUtility.TryParseHtmlString(clothingData.uibackgroundColor)
    self.bind.color_nationBg = backgroundColor
  end
end

function this:refreshHeroGrade()
  local heroId = self:getHeroId()
  local hero = self.parent:getHero(heroId, self.parent:showCurrentProperty())
  local heroGrade = L_HeroStore:getHeroStar(hero)
  self.bind.go_arrow = heroGrade ~= 0
  self.bind.img_grade = "UI/Page/HeroDetail/tex_hero_icon_star_0" .. heroGrade + 2 .. ".png"
  for i = 1, 6 do
    self.bind["active_heroGradeStar" .. tostring(i)] = heroGrade >= i
  end
  self.bind.img_heroGradeBg = string.format("UI/Texture/HeroGradeBg/tex_herodetail_bg_%s.png", self.heroConfigId)
  local normalMode = not self.parent:isPreviewMode() and not self.parent:showCurrentProperty()
  if normalMode then
    AzurWorld.RedDotMgr:BindRedDotRenderer(string.format("HeroGrade_%s", self.parent.heroGuid), self.bindComponents.redotNormalGrade.gameObject)
  else
    self.bindComponents.redotNormalGrade.gameObject:SetActive(normalMode)
  end
end

function this:refreshHeroPropertyTotal()
  L_ProfilerUtil.BeginSample("lua perfHeroLvUp totalProperty.refreshHeroPropertyTotal")
  local attId = battleInfoTpl:getShowTypeOutsideAttrs()
  self.bind.gold = false
  self.bind.expCount = ""
  local heroId = self:getHeroId()
  local hero = self.parent:getHero(heroId)
  local isPreview = self.parent:isPreviewMode()
  local showCurrent = self.parent:showCurrentProperty()
  local rank = L_HeroStore:getHeroRank(hero)
  local heroExp = L_HeroStore:getHeroExp(hero)
  self.bind.rankText = L_Const.Number2Roma[rank]
  local valueList = {}
  local propertyData = {}
  local totalValues = {}
  local heroData = AzurWorld.heroMgr:GetHero(heroId)
  if isPreview then
    if not showCurrent then
      local heroPreview = AU.dictToTable(C_AttributeManager:ParseHeroConfigAtt(heroId, L_HeroStore:getHeroLevel(hero)))
      valueList = heroPreview
    else
      local csEntity = L_PlayerManager:getAllHeroCsEntity()[heroId]
      if csEntity then
        local aliveProperty = csEntity.data.aliveProperty
        for i, v in pairs(attId) do
          local current = aliveProperty:GetBattlePropertyCurrentValue(v)
          if table.containsValue(L_Const.SpecialAttList, v) then
            valueList[v] = v == 5 and math.floor(current) or math.round(current)
          else
            valueList[v] = math.round(current)
          end
        end
      end
    end
  else
    for _, battleInfoId in ipairs(attId) do
      local success, totalValue = C_GameUtil.TryGetHeroDisplayAttrTotal(heroData, battleInfoId)
      if success then
        totalValues[battleInfoId] = totalValue
      end
    end
  end
  for i, v in ipairs(attId) do
    local battleInfo = battleInfoTpl:getTplById(v)
    local value = totalValues[v] or valueList[v]
    if value ~= nil then
      if battleInfoTpl:getIsRatio(battleInfo) == 1 and 0 < value and value < 100 then
        value = value * 10000
      end
      value = C_GameUtil.GetDisplayAttrShowValue(v, value)
    end
    table.insert(propertyData, {
      attrIcon = battleInfoTpl:getIcon(battleInfo),
      value = battleInfoTpl:getShowTxtInt(v, value),
      name = battleInfoTpl:getName(battleInfo),
      color_bg = C_Color(1, 1, 1, i % 2 == 1 and 0.7 or 0.5)
    })
  end
  self.bind.heroPropertyItem:clear()
  self.bind.heroPropertyItem:insert_array(propertyData)
  local configId = heroId
  local data = heroData
  if data ~= nil then
    configId = data.configId
    hero.lv = data.lv
  end
  if showCurrent and C_GameUtil.IsMainHero(configId) then
    self.bind.heroName = L_PlayerStore:getPlayerName()
  elseif isPreview then
    self.bind.heroName = L_HeroManager:getHeroName(heroId, configId)
  else
    self.bind.heroName = L_HeroManager:getHeroName(heroId)
  end
  local heroConfigId = hero.configId
  if showCurrent == true then
    heroConfigId = C_DataUtil.GetUuid2ConfigId(hero.guid)
    heroConfigId = _heroInterimTpl:getHeroId(_heroInterimTpl:getTplById(heroConfigId))
  end
  local heroTpl = L_GameTpl:getHeroTpl()
  local tpl = heroTpl:getTplById(heroConfigId)
  self.modules.moduleHeroShowStar:refreshStar(heroTpl:getRarity(tpl) + 1)
  local lv = L_HeroStore:getHeroLevel(hero)
  if showCurrent then
    self.maxLv = lv
  else
    self.maxLv = _heroLevelTpl:getMaxLvByCondition()
  end
  self.bind.currentLv = self:lvChange(lv, self.maxLv)
  self.bind.maxLv = string.format("/%d", self.maxLv)
  local tpl = _heroLevelTpl:getTplById(lv)
  local tplExp = _heroLevelTpl:getExp(tpl)
  local lvMax = _heroLevelTpl:getMaxLv()
  if isPreview then
    if lv == lvMax then
      self.bind.lvSlider = 1
      self.bind.curExpValueText = "MAX"
      self.bind.maxExpValueText = "/MAX"
    else
      self.bind.lvSlider = 0
      self.bind.curExpValueText = tostring(heroExp)
      self.bind.maxExpValueText = string.format("/%d", tplExp)
    end
  elseif lv == lvMax then
    self.bind.lvSlider = 1
    self.bind.lvUpBtn = false
    self.bind.curExpValueText = "MAX"
    self.bind.maxExpValueText = "/MAX"
  elseif lv == self.maxLv then
    self.bind.active_expValueText = true
    self.bind.lvSlider = 0
    self.bind.lvUpBtn = true
    self.bind.curExpValueText = "0"
    self.bind.maxExpValueText = string.format("/%d", tplExp)
  else
    self.bind.lvSlider = heroExp / tplExp
    self.bind.lvUpBtn = true
    self.bind.curExpValueText = tostring(heroExp)
    self.bind.maxExpValueText = string.format("/%d", tplExp)
  end
  if self.bind.lvUpBtn == true then
    self.bind.lvUpBtn = not self.parent:isPreviewMode()
  end
  self:skillListSet()
  self:refreshRankList(hero)
  L_ProfilerUtil.EndSample()
end

function this:lvChange(lv, limitLv)
  if lv < 10 then
    return string.format("0%d", lv)
  end
  return tostring(lv)
end

function this:sliderChange(value)
  return 0.1 + value * 0.8
end

function this:skillListSet()
  self.bind.skillList:clear()
  local hero = self.parent:getHero(self:getHeroId(), true)
  local skillMap = L_HeroManager:getHeroSystemSkillList(hero)
  local skillTpl = L_GameTpl:getSkillTpl()
  local skillLevelTpl = L_GameTpl:getSkillLevelTpl()
  self.skillList = {}
  local index = 0
  local lvMaxTxt = L_WordsTpl:getValue("menu_common_lvMax")
  local lvPrefixTxt = L_WordsTpl:getValue("info_char_lv")
  for i, skill in ipairs(skillMap) do
    if 5 < i then
      break
    end
    local skillId = skill.skillId
    local tpl = skillTpl:getTplById(skillId)
    local level = skill.skillLevel
    local type = skillTpl:getSkillDisplayType(tpl)
    local isMaxLevel = level >= skillLevelTpl:getMaxLevelById(skillId)
    local levelTxt = isMaxLevel and lvMaxTxt or string.format("%s%s", lvPrefixTxt, level)
    table.insert(self.skillList, {
      levelTxt = levelTxt,
      levelNum = level,
      iconPath = skillTpl:getIcon(tpl),
      borderImgColor = L_Const.skillBorderIcon[type],
      isLevel = true,
      isblankBg = true,
      levelText = levelTxt,
      heroId = self.heroGuid,
      skillId = skillId,
      index = index,
      isPreview = true
    })
    index = index + 1
  end
  self.bind.skillList:insert_array(self.skillList)
end

function this:skillListChoice(id)
  local skillList = self.bind.skillList
  for i = 1, #skillList do
    skillList:change(i, {
      choice = skillList:getValue(i, "skillId") == id
    })
  end
end

function this:refreshRankList(hero)
  local rankTpl = talentRankTpl:getHeroRankTpl(self.heroConfigId, L_HeroStore:getHeroRank(hero))
  local itemsNum = #talentRankTpl:getRankBreakthroughItem(rankTpl)
  local runes = L_HeroStore:getHeroRuneIds(hero)
  local temp = {}
  local activateRuneNum = 0
  for i = 1, itemsNum do
    table.insert(temp, {})
    if not math.isEmpty(runes[i]) then
      activateRuneNum = activateRuneNum + 1
    end
  end
  self.bind.rankList:clear()
  self.bind.rankList:insert_array(temp)
  local rankList = self.bind.rankList
  for i = 1, #rankList do
    local cell = rankList:getItemCls(i)
    cell.bindComponents.toggle_activateRank.isOn = i <= activateRuneNum
  end
end

function this:refreshGiftActive()
  local isNeedShowGift = C_IntegrateMgr.SystemUnlockModule:Check(L_SystemConst.enum.present)
  self.bind.go_GiveGift = false
  self.bind.go_giftReddot = false
  AzurWorld.RedDotMgr:BindRedDotRenderer("Gift_" .. self.parent.heroGuid, self.bindComponents.redotNormal.gameObject)
end

function this:refreshHeroClothing()
  local heroGuid = self.parent.heroGuid
  local curHeroId = AzurWorld.heroMgr:GetHero(heroGuid).configId
  local _heroClothingTpl = L_GameTpl:getHeroClothingTpl()
  local isNeedShow = self:getNeedShowHeroClothing(heroGuid, curHeroId, _heroClothingTpl)
  self.bind.go_HeroClothing = isNeedShow
  self.bindComponents.redDotHeroClothing.gameObject:SetActive(false)
  self.bind.go_HeroClothingNew = false
  if isNeedShow then
    local key = string.format("HeroClothing_%s", heroGuid)
    AzurWorld.RedDotMgr:BindRedDotRenderer(key, self.bindComponents.redDotHeroClothing.gameObject)
    local hasRedDot = AzurWorld.RedDotMgr:GetRedDotState(key)
    local isNew = false
    if not hasRedDot then
      for k, v in pairs(_heroClothingTpl.data) do
        local heroId = _heroClothingTpl:getHero(v)
        if k ~= heroId and heroId == curHeroId and AzurWorld.heroMgr:IsHeroClothingNew(v.clothingid) then
          isNew = true
          break
        end
      end
    end
    self.bind.go_HeroClothingNew = isNew
  end
end

function this:getNeedShowHeroClothing(heroGuid, curHeroId, _heroClothingTpl)
  local isNeedShow = false
  if curHeroId == _lineReviewHiddenClothingHeroId and CS.Azur.VersionCheck.VersionCheckHelper.IsInLineReviewState() then
    return isNeedShow
  end
  local unlock = C_IntegrateMgr.SystemUnlockModule:Check(L_SystemConst.enum.heroClothing)
  if not unlock then
    return isNeedShow
  end
  for k, v in pairs(_heroClothingTpl.data) do
    local heroId = _heroClothingTpl:getHero(v)
    if k ~= heroId and heroId == curHeroId and v.isUnlock then
      isNeedShow = true
      break
    end
  end
  return isNeedShow
end

function this:refreshResetActive()
end

function this:refreshCustomHeroVisibility()
  local isPreview = self.parent:isPreviewMode()
  if isPreview then
    self.bind.go_heroCustomClothes = not isPreview
    return
  end
  local defaultHeroGuid = L_HeroStore:getDefaultHeroGuid()
  self.bind.go_heroCustomClothes = self.parent.heroGuid == defaultHeroGuid
end

function this:onOpenForGamepad()
  local uiNavBinding = self.bindComponents.UINavigationBinding
  if uiNavBinding then
    self.onNavAreaChangeHandler = handler(self, self.onNavAreaChange)
    uiNavBinding:OnNavAreaChangeDelegate("+", self.onNavAreaChangeHandler)
    local pageName = self:getModulePageName()
    if string.isEmpty(pageName) then
      return
    end
    if C_UIPageAreaStateMachine.instance:IsCurrentArea(pageName, L_Const.heroPageGamepadAreaName.detail) then
      uiNavBinding.navigationEnabled = true
    end
  end
end

function this:onCloseForGamepad()
  local uiNavBinding = self.bindComponents.UINavigationBinding
  if uiNavBinding and self.onNavAreaChangeHandler then
    uiNavBinding:OnNavAreaChangeDelegate("-", self.onNavAreaChangeHandler)
    self.onNavAreaChangeHandler = nil
  end
end

function this:onNavAreaChange(areaName)
  if areaName ~= L_Const.heroPageGamepadAreaName.nav then
    return
  end
  local skillList = self.modules.skillList
  if table.isEmpty(skillList) then
    return
  end
  local btns = {
    lvUp = self.bindComponents.btn_lvUp,
    singleElement = self.bindComponents.btn_singleElement,
    doubleElement = self.bindComponents.btn_doubleElement,
    profession = self.bindComponents.btn_profession,
    talent = self.bindComponents.btn_talent,
    more = self.bindComponents.btn_more,
    grade = self.bindComponents.btn_heroGrade
  }
  local btnMore = btns.more
  local skillCount = #skillList
  for index, skill in pairs(skillList) do
    local btnMain = skill.bindComponents.btn_main
    if index == 1 then
      local moreNav = btnMore.navigation
      if moreNav then
        moreNav.selectOnDown = btnMain
        btnMore.navigation = moreNav
      end
    end
    local navigation = btnMain.navigation
    if navigation then
      navigation.mode = Unity.UI.Navigation.Mode.Explicit
      navigation.selectOnUp = btnMore
      navigation.selectOnLeft = 1 < index and skillList[index - 1].bindComponents.btn_main or nil
      navigation.selectOnRight = index < skillCount and skillList[index + 1].bindComponents.btn_main or nil
      btnMain.navigation = navigation
    end
  end
  local lvUpNav = btns.lvUp.navigation
  local talentNav = btns.talent.navigation
  if not lvUpNav or not talentNav then
    return
  end
  local doubleElement = self.bind.active_doubleElement
  if doubleElement then
    lvUpNav.selectOnLeft = btns.doubleElement
    talentNav.selectOnUp = btns.doubleElement
  else
    lvUpNav.selectOnLeft = btns.singleElement
    talentNav.selectOnUp = btns.singleElement
  end
  btns.lvUp.navigation = lvUpNav
  btns.talent.navigation = talentNav
  local gradeNav = btns.grade.navigation
  local proNav = btns.profession.navigation
  if not gradeNav or not proNav then
    return
  end
  if self.bind.lvUpBtn then
    gradeNav.selectOnUp = btns.lvUp
    proNav.selectOnDown = btns.lvUp
  else
    gradeNav.selectOnUp = btns.profession
    proNav.selectOnDown = btns.talent
  end
  btns.grade.navigation = gradeNav
  btns.profession.navigation = proNav
end

return this
