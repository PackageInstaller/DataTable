local this = class("pagePetFavorDetail", G_UIPageBase)
local _petFavorabilityTpl = L_GameTpl:getPetFavorabilityTpl()
local _petAttributeinheritanceTpl = L_GameTpl:getPetAttributeinheritanceTpl()
local _battleInfoTpl = L_GameTpl:getBattleInfoTpl()
local _heroTpl = L_GameTpl:getHeroTpl()
local _heroClothTpl = L_GameTpl:getHeroClothingTpl()

function this.bind()
  return {
    txt_favorLv = "",
    txt_favorVal = "",
    txt_hero = "",
    go_locked = false,
    go_favorTips = false,
    txt_favorTips = "",
    go_currentLvTips = false,
    txt_favorLvDesc1 = "",
    txt_favorLvDesc2 = "",
    txt_curSelectFavorLv = "",
    toggle_showAttrs = false,
    go_icon_hero = false,
    img_hero = "",
    list_attr1 = {
      moduleName = "pages/pet/cellAttrItem"
    },
    list_attr2 = {
      moduleName = "pages/pet/cellAttrItem"
    },
    favorLevelList = {
      moduleName = "pages/HeroPanel/favorability/cellHeroFavorabilityLevel"
    },
    go_left = false,
    go_right = false
  }
end

function this.methods()
  return {
    onClick_close = function(self)
      self:escHandle()
    end,
    onClick_close1 = function(self)
      self:escHandle()
    end,
    favorLevelList = {
      selectLevel = function(self, id)
        if self.selectLevel ~= id then
          self:setSelectLevel(id)
        end
      end
    },
    onClick_left = function(self)
      self:setSelectLevel(self.selectLevel - 1, true)
    end,
    onClick_right = function(self)
      self:setSelectLevel(self.selectLevel + 1, true)
    end
  }
end

function this:preOpen(options)
  self.petGuid = options.petGuid
  self.petItem = L_PetStore:getPetItem(self.petGuid)
  self.bPlayCloseAnim = true
  self:initPage()
  L_AudioUtil.playSound("Play_SFX_System_UI_Bond_LeveleMove")
end

function this:initPage()
  self.curLevel = self.petItem:petFavorLv()
  local curExp = self.petItem:petFavorVal()
  self.bind.txt_favorLv = tostring(self.petItem:petFavorLv())
  if _petFavorabilityTpl:getIsMaxLv(self.curLevel) then
    self.bind.txt_favorVal = L_WordsTpl:getValue("notice_pagePetFavorDetail")
  else
    self.bind.txt_favorVal = string.format("%d/%d", curExp, _petFavorabilityTpl:getUpgradeExp(self.curLevel))
  end
  self:setSelectLevel(self.curLevel)
  self:refreshLevelArea()
  self:foucsLevelIndex(true)
end

function this:foucsLevelIndex(bOpen)
  local maxLevel = _petFavorabilityTpl:getMaxLv()
  if self.selectLevel > 2 and self.selectLevel < maxLevel - 2 then
    self.bindComponents.levelTableView:FocusItemIndex(self.selectLevel - 3)
  end
  if self.selectLevel >= maxLevel - 2 then
    self.bindComponents.levelTableView.horizontalNormalizedPosition = 1
    if bOpen then
      Timer.once(0.1, function()
        self.bindComponents.levelTableView.horizontalNormalizedPosition = 1
      end, self, self.gameObject)
    end
  end
end

function this:setSelectLevel(level, isToCell)
  local maxLevel = _petFavorabilityTpl:getMaxLv()
  if level <= 1 then
    level = 1
    self.bind.go_left = false
    self.bind.go_right = true
  end
  if maxLevel <= level then
    level = maxLevel
    self.bind.go_left = true
    self.bind.go_right = false
  end
  if 1 < level and maxLevel > level then
    self.bind.go_left = true
    self.bind.go_right = true
  end
  if self.selectLevel == level then
    return
  end
  self.selectLevel = level
  for i = 1, #self.bind.favorLevelList do
    local favorabilityLevel = self.bind.favorLevelList:getValue(i, "level")
    self.bind.favorLevelList:change(i, {
      selected = favorabilityLevel == self.selectLevel
    })
  end
  if isToCell then
    self.bindComponents.levelScroll:ScrollToCell(self.selectLevel - 3, 500)
  end
  self:refreshDetailArea()
end

function this:refreshDetailArea()
  if self.lastSelectLevel ~= nil then
    self.bindComponents.switchAnimation:Stop()
    if self.lastSelectLevel > self.selectLevel then
      self.bindComponents.switchAnimation:Play("anim_petfavor_content_show_left02")
      L_AudioUtil.playSound("Play_SFX_System_UI_Bond_LeveleTurn")
    end
    if self.lastSelectLevel < self.selectLevel then
      self.bindComponents.switchAnimation:Play("anim_petfavor_content_show_right02")
      L_AudioUtil.playSound("Play_SFX_System_UI_Bond_LeveleTurn")
    end
  end
  self.lastSelectLevel = self.selectLevel
  self.bind.go_currentLvTips = self.curLevel == self.selectLevel
  self.bind.go_locked = self.curLevel < self.selectLevel
  self.bind.txt_curSelectFavorLv = L_GameTpl:getWordsTpl():getTplById("ui_pet_favor_level") .. tostring(self.selectLevel)
  self.bind.txt_favorLvDesc1 = _petFavorabilityTpl:getDesc(self.selectLevel)
  self.bind.txt_favorLvDesc2 = L_WordsTpl:getValue("ui_kibo_friendly_tips_01")
  self.bind.go_favorTips = self.curLevel < self.selectLevel
  if self.curLevel < self.selectLevel then
    self.bind.txt_favorTips = L_WordsTpl:getValue("ui_favor_unsatisified", {
      [0] = _petFavorabilityTpl:getUpgradeExp(self.selectLevel - 1)
    })
  end
  self:refreshPetAttrInherent(self.selectLevel)
end

function this:refreshPetAttrInherent(favorLv)
  local heroId = self.petItem:getHeroId()
  local heroInfo = L_HeroStore:getHero(heroId)
  if heroInfo then
    self.bind.go_icon_hero = true
    local heroStore = L_HeroStore
    local heroConfigId = heroStore:getHeroConfigId(heroInfo)
    local heroTpl = _heroTpl:getTplById(heroConfigId)
    self.bind.txt_hero = heroTpl.name
    local modName = L_PlayerStore:getPlayerModHeadImgName()
    if heroStore:getHeroGuid(heroInfo) == heroStore:getDefaultHeroGuid() and not string.isEmpty(modName) then
      self.bind.img_hero = ""
      L_PhotoManager:fillMainHead(self, self.bindComponents.ImgHead.gameObject, nil, L_Const.avatarTextureIndex.head, function()
        self.bindComponents.ImgHead.gameObject:SetActive(true)
      end)
    else
      L_PhotoManager:releaseHead(self)
      self.bindComponents.ImgHead.gameObject:SetActive(true)
      local clothingId = AzurWorld.heroMgr:GetUsingClothingId(heroStore:getHeroGuid(heroInfo), heroConfigId)
      self.bind.img_hero = L_GameUtil.getAvatarTexturePath(clothingId, L_Const.resourceIndexOfAvatarTextureInHeroTpl.headBig)
    end
    local inheritAttr = L_PetStore:getAttrInheritFromHero(heroInfo, favorLv)
    local inheritAttrList = {}
    for petAttrId, value in pairs(inheritAttr) do
      if 0 < value then
        local tpl = _battleInfoTpl:getTplById(petAttrId)
        local showValue = _battleInfoTpl:getShowTxt(petAttrId, value)
        table.insert(inheritAttrList, {
          attrIcon = _battleInfoTpl:getIcon(tpl),
          value = string.concat("+", showValue),
          name = _battleInfoTpl:getName(tpl),
          sortId = petAttrId
        })
      end
    end
    table.sort(inheritAttrList, function(a, b)
      return a.sortId < b.sortId
    end)
    self.bind.toggle_showAttrs = 0 < #inheritAttrList
    self.bind.list_attr1:clear()
    self.bind.list_attr1:insert_array(inheritAttrList)
  end
  local effectHeroMap = _petFavorabilityTpl:getLvEffectHero(favorLv)
  local effectHeroList = {}
  for attrId, value in pairs(effectHeroMap) do
    local tpl = _battleInfoTpl:getTplById(attrId)
    local showValue = _battleInfoTpl:getShowTxt(attrId, value)
    table.insert(effectHeroList, {
      attrIcon = _battleInfoTpl:getIcon(tpl),
      value = string.concat("+", showValue),
      name = _battleInfoTpl:getName(tpl),
      sortId = attrId
    })
  end
  table.sort(effectHeroList, function(a, b)
    return a.sortId < b.sortId
  end)
  self.bind.list_attr2:clear()
  self.bind.list_attr2:insert_array(effectHeroList)
end

function this:refreshLevelArea()
  self.bind.favorLevelList:clear()
  local levelData = {}
  local maxLevel = _petFavorabilityTpl:getMaxLv()
  for i = 1, maxLevel do
    table.insert(levelData, {
      level = i,
      selected = i == self.selectLevel,
      hideRight = i == maxLevel
    })
  end
  self.bind.favorLevelList:insert_array(levelData)
end

function this:escHandle()
  if self.bPlayCloseAnim == false then
    L_UI:close(self.pageName)
    return
  end
  self.bPlayCloseAnim = false
  self.bindComponents.closeAnimation:Stop()
  self.bindComponents.closeAnimation:Play("anim_petfavor_close")
  self:newOrResetTimer("closeTimer", function()
    L_UI:close(self.pageName)
  end, 0.2)
end

function this:close()
  L_PhotoManager:clearPhotoEntity(self)
  self:stopTimer("closeTimer")
  self.bindComponents.closeAnimation:Stop()
  L_AudioUtil.playSound("Play_SFX_System_UI_General_Frame_Close")
end

return this
