local this = class("modulePetFeed", G_UIModuleBase)
local _petLevelTpl = L_GameTpl:getPetLevelTpl()
local _petFavorabilityTpl = L_GameTpl:getPetFavorabilityTpl()
local _petTpl = L_GameTpl:getPetTpl()
local petGradeTpl = L_GameTpl:getPetGradeTpl()
local petRankTpl = L_GameTpl:getPetRankTpl()
local uiTopBarTpl = L_GameTpl:getUiTopBarTpl()
local C_Profiler = CS.UnityEngine.Profiling.Profiler
local materialDefaultArea = "MaterialDefaultArea"
local FEED_ANIM_BOOL_LEVELUP = "levelup"
local FEED_ANIM_BOOL_ATTRIBUTEUP = "attributeup"
local FEED_ANIM_TRIGGER_BOXRATINGUP = "boxratingup"
local FEED_ANIM_TRIGGER_STAR = "star"
local FEED_ANIM_TRIGGER_REFRESH = "Refresh"
local ATTR_RADAR_TWEEN_DELAY = 0.23
local GENE_PAGE_OPEN_DELAY = 0.5
local ATTR_TALENT_CELL_UP_ANIM_DELAY = 0.5
local PET_RADAR_LAYOUT_TWEEN_DURATION = 0.165

function this.bind()
  return {
    txt_materialToggleName = "",
    materialToggle = {
      type = "toggleModule",
      moduleMaterial = {
        assetName = "UI/Pages/Pet/modulePetAttributeFruit",
        moduleName = "pages/pet/modulePetAttributeFruit"
      }
    },
    modulePetFeedInfoBox = {
      moduleName = "pages/pet/new/modulePetFeedInfoBox"
    },
    modulePetBoxAttrInfo = {
      moduleName = "pages/pet/new/modulePetBoxAttrInfo"
    },
    modulePetGeneSkills = {
      moduleName = "pages/pet/new/modulePetNewGeneInfo"
    },
    module_pixelIcon = {
      moduleName = "pages/pet/modulePetPixelIcon"
    },
    active_btnCultivate = true,
    active_rootFavor = false,
    txt_favor = "",
    active_unLockDes = false,
    txt_unLockDes = "",
    go_emptyNode = false,
    go_canEvo = false,
    go_notEvo = false,
    go_fullTips = false,
    active_train = false,
    active_trainLock = false,
    reddotTrainActive = false,
    go_reachMaxLevel = false,
    txt_reachMaxLevel = "",
    go_root = true,
    gradeBgPre = "",
    icon_grade_rank_pre = ""
  }
end

function this.methods()
  return {
    onClick_btnCultivate = function(self)
      self:onClickCultivate()
    end,
    onClick_empty = function(self)
      local modulePetAttributeFruit = self.modules.materialToggle[self.bind.txt_materialToggleName]
      if modulePetAttributeFruit then
        if modulePetAttributeFruit:closeRecommendList() then
          return
        end
        modulePetAttributeFruit:resetFilterState()
        modulePetAttributeFruit:resetSelectNum()
      end
      self:closeMaterialModule()
    end,
    onClick_canEvo = function(self)
      self:onClick_evo()
    end,
    onClick_notEvo = function(self)
      self:onClick_evo()
    end,
    onClick_train = function(self)
      self:onclick_train()
    end,
    onClick_trainLock = function(self)
      self:onclick_trainLock()
    end
  }
end

function this:open()
  this.super.open(self)
  self.dailyFavorateMax = L_GameTpl:getGameConstTpl():getData("PET_FAVORABILITY_MAX", L_Const.GameTplType.int)
  L_PetStore:listenCallFunc(L_PetStore.event.petComprehensionLvUp, self.onPetComprehensionLvUp, self)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPetFruitFavorLvUp, self.onEventMessageRefreshPetFruitFavorLvUp, self)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPet, self.onEvent_refreshPet, self)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPetGeneMutation, self.onEvent_refreshPetGeneMutation, self)
  self:_setFeedRootAnimBools(false, false)
end

function this:show()
  self.bind.active_btnCultivate = true
  self:closeMaterialModule()
  if self.petGuid then
    self:refreshEvoBtnState(L_PetStore:getPetItem(self.petGuid))
    self:refreshCurPetGeneFullTips()
  end
  self:refreshTrainBtnState()
end

function this:refreshTrainBtnState()
  local petItem = L_PetStore:getPetItem(self.petGuid)
  local tpl = petItem and _petTpl:getTplById(petItem.id)
  local canShowTrain = tpl == nil or tpl.isSpecial ~= 1
  local isTrainOpen = C_IntegrateMgr.SystemUnlockModule:getSystemIsOpen(L_SystemConst.enum.petTrain)
  self.bind.active_train = canShowTrain and isTrainOpen
  self.bind.active_trainLock = canShowTrain and not isTrainOpen
  if math.isEmpty(self.petGuid) then
    if self._trainReddotKey then
      L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetTrainReddot, self._onTrainReddotUpdated)
      self._trainReddotKey = nil
    end
    self.bind.reddotTrainActive = false
    return
  end
  local key = string.format(L_ReddotManager.DotDef.PetTrainPet, self.petGuid)
  if self._trainReddotKey == nil then
    self._onTrainReddotUpdated = self._onTrainReddotUpdated or handler(self, self.onTrainReddotUpdated)
    L_PetStore:initPetTrainReddotListeners()
    L_PetStore:listenCallFunc(L_PetStore.event.refreshPetTrainReddot, self._onTrainReddotUpdated)
  end
  self._trainReddotKey = key
  self:onTrainReddotChanged(L_ReddotManager:getRedDotState(key))
end

function this:onTrainReddotUpdated(dotDef, nodes)
  if dotDef == L_ReddotManager.DotDef.PetTrainPet then
    self:onTrainReddotChanged(nodes[self.petGuid] ~= nil)
  end
end

function this:onTrainReddotChanged(active)
  self.bind.reddotTrainActive = self.bind.active_train and active == true
end

function this:setShowPetGuid(petGuid)
  local isSwitchPet = self.petGuid ~= nil and self.petGuid ~= petGuid
  self.petGuid = petGuid
  self._lastAttrFruitSelectNumMap = nil
  local modulePetFeedInfoBox = self.modules.modulePetFeedInfoBox
  modulePetFeedInfoBox:setShowPetGuid(petGuid)
  local modulePetBoxAttrInfo = self.modules.modulePetBoxAttrInfo
  if modulePetBoxAttrInfo then
    modulePetBoxAttrInfo:setGuid(petGuid)
  end
  if self.modules.module_pixelIcon then
    self.modules.module_pixelIcon:setGuid(petGuid)
  end
  self:refreshPetGeneSkills()
  self:refreshEvoBtnState(L_PetStore:getPetItem(petGuid))
  self:refreshTrainBtnState()
  if isSwitchPet then
    self:_triggerFeedAnimatorRefresh()
  end
end

function this:getPetBoxAttrInfo()
  return self.modules.modulePetBoxAttrInfo
end

function this:_getBoxRating()
  local modulePetFeedInfoBox = self.modules.modulePetFeedInfoBox
  return modulePetFeedInfoBox and modulePetFeedInfoBox.modules and modulePetFeedInfoBox.modules.modulePetBoxRating
end

function this:prepareFeedGradeTween(oldGrade)
  local rating = self:_getBoxRating()
  if rating and rating.prepareGradeTween then
    rating:prepareGradeTween(oldGrade, self.petGuid)
  end
end

function this:cancelFeedGradeTweenHold()
  local rating = self:_getBoxRating()
  if rating and rating.cancelGradeTweenHold then
    rating:cancelGradeTweenHold()
  end
end

function this:_finishFeedGradeTween()
  local rating = self:_getBoxRating()
  if rating and rating.finishGradeTween then
    rating:finishGradeTween()
  end
end

function this:_playGradeValueTweenIfChanged(oldGrade)
  local rating = self:_getBoxRating()
  if not rating then
    return
  end
  if oldGrade == nil then
    self:cancelFeedGradeTweenHold()
    return
  end
  local newGrade = L_PetStore:getPetGradeNew(self.petGuid) or 0
  if newGrade == oldGrade then
    self:cancelFeedGradeTweenHold()
    return
  end
  if rating.playGradeValueTween then
    rating:playGradeValueTween(oldGrade, newGrade)
  end
end

function this:refreshUI()
  self.bind.active_btnCultivate = true
  self:closeMaterialModule()
  self:refreshEvoBtnState(L_PetStore:getPetItem(self.petGuid))
  self:refreshTrainBtnState()
  self:RefreshPetLevelLimit()
  self:refreshPetGeneSkills()
  if not self.lockRefresh then
    if self.bind.txt_materialToggleName ~= "" then
      local modulePetAttributeFruit = self.modules.materialToggle[self.bind.txt_materialToggleName]
      modulePetAttributeFruit:setInfos({
        petGuid = self.petGuid,
        parent = self
      })
      modulePetAttributeFruit:refreshUI()
    end
    local modulePetFeedInfoBox = self.modules.modulePetFeedInfoBox
    modulePetFeedInfoBox:refreshUI()
  end
end

function this:RefreshPetLevelLimit()
  local petItem = L_PetStore:getPetItem(self.petGuid)
  if not petItem or petItem.lv >= L_PetStore:getPetMaxLevel() then
    self.bind.go_reachMaxLevel = false
    return
  end
  if petItem.lv >= L_PetStore:getPetMaxLevel(true) then
    local tpl = _petLevelTpl:getTplById(petItem.lv + 1)
    local condition = _petLevelTpl:getCondition(tpl)
    local bCompelte = self:_queryLevelLimitCond(condition)
    if not bCompelte then
      local limitLevel = condition[2]
      self.bind.txt_reachMaxLevel = L_WordsTpl:getValue("ui_pet_maxlevellimittips", {
        [0] = L_GameUtil.fillColor(tostring(limitLevel), "#ffa200")
      })
      self.bind.go_reachMaxLevel = true
      self.bind.go_fullTips = false
    else
      self.bind.go_reachMaxLevel = false
    end
  else
    self.bind.go_reachMaxLevel = false
  end
end

function this:onPetExpItemSelectNumChange(selectInfo, preUseFruitInfoList)
  local modulePetFeedInfoBox = self.modules.modulePetFeedInfoBox
  modulePetFeedInfoBox:onPetExpItemSelectNumChange(selectInfo, preUseFruitInfoList)
  self:refreshAttrFruitPreview(preUseFruitInfoList)
end

function this:onPetAttrFruitSelectNumChange(preUseFruitInfoList)
  self:refreshAttrFruitPreview(preUseFruitInfoList)
  self:_playAttrFruitSelectCellAnim(preUseFruitInfoList)
end

function this:_playAttrFruitSelectCellAnim(preUseFruitInfoList)
  local modulePetBoxAttrInfo = self.modules.modulePetBoxAttrInfo
  if modulePetBoxAttrInfo == nil or modulePetBoxAttrInfo.playAttrTalentUpAnim == nil then
    return
  end
  local lastNumMap = self._lastAttrFruitSelectNumMap or {}
  local curNumMap = {}
  local increasedItemIds = {}
  for _, info in pairs(preUseFruitInfoList or {}) do
    local itemId = info.itemId
    local itemNum = info.itemNum or 0
    curNumMap[itemId] = itemNum
    if itemNum > (lastNumMap[itemId] or 0) then
      increasedItemIds[itemId] = true
    end
  end
  self._lastAttrFruitSelectNumMap = curNumMap
  if table.isEmpty(increasedItemIds) then
    return
  end
  local petFeedItemTpl = L_GameTpl:getPetFeedItemTpl()
  local playedEnum = {}
  local hasPlayedAnim = false
  for itemId, _ in pairs(increasedItemIds) do
    local attrEnumList = petFeedItemTpl:getTargetFruitItemAddComprehensionAttrEnumNumList(itemId)
    for _, attrEnumId in ipairs(attrEnumList or {}) do
      if not playedEnum[attrEnumId] then
        playedEnum[attrEnumId] = true
        modulePetBoxAttrInfo:playAttrTalentUpAnim(attrEnumId)
        if not hasPlayedAnim then
          hasPlayedAnim = true
          L_AudioUtil.playSound("Play_SFX_System_UI_QibotGrowth_Stats_Up")
        end
      end
    end
  end
end

function this:refreshAttrFruitPreview(preUseFruitInfoList)
  local modulePetBoxAttrInfo = self.modules.modulePetBoxAttrInfo
  if not modulePetBoxAttrInfo then
    return
  end
  local previewLv
  local modulePetFeedInfoBox = self.modules.modulePetFeedInfoBox
  local modulePetLevelInfo = modulePetFeedInfoBox and modulePetFeedInfoBox.modules.modulePetLevelInfo
  if modulePetLevelInfo then
    previewLv = modulePetLevelInfo:getCurrentLv()
  end
  local pet = L_PetStore:getPetItem(self.petGuid)
  local previewMap = L_PetStore:getPetAttrFruitPreviewPropertyDeltaMap(pet, preUseFruitInfoList, previewLv)
  modulePetBoxAttrInfo:setPreviewPropertyDeltaMap(previewMap)
end

function this:getPetGuid()
  return self.petGuid
end

function this:checkPetCanFeed()
  local serverData = L_PetStore:getPetItem(self.petGuid)
  return serverData ~= nil and not serverData:getPetAbilityLimited()
end

function this:checkPetRiding(petGuid)
  if math.isEmpty(petGuid) then
    return false
  end
  local playerData = AzurWorld.playerMgr.myPlayerData
  local mountData = playerData.mountData
  return playerData:GetPlayerIsInRidingFlow() and mountData and mountData.mountGuid == petGuid
end

function this:close()
  if self._trainReddotKey then
    L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetTrainReddot, self._onTrainReddotUpdated)
    self._trainReddotKey = nil
  end
  self.bind.reddotTrainActive = false
  L_PetStore:unListenCallFunc(L_PetStore.event.petComprehensionLvUp, self.onPetComprehensionLvUp)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetFruitFavorLvUp, self.onEventMessageRefreshPetFruitFavorLvUp)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPet, self.onEvent_refreshPet)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetGeneMutation, self.onEvent_refreshPetGeneMutation)
  if self._lvLimitCondNode then
    L_ConditionManager:unRegist(self._lvLimitCondNode, "modulePetFeed_lvLimit")
    self._lvLimitCondNode = nil
    self._lvLimitCondKey = nil
    self._lvLimitCondState = nil
  end
  L_TimerManager:clearTimer(self)
  self:_resetFeedPlayFlow()
  self:_finishFeedGradeTween()
  self:setNodesVisibleWhenOpenMaterial(true)
end

function this:_queryLevelLimitCond(condition)
  if table.isEmpty(condition) then
    return true
  end
  local condKey = table.concat(condition, ",")
  if self._lvLimitCondKey ~= condKey then
    if self._lvLimitCondNode then
      L_ConditionManager:unRegist(self._lvLimitCondNode, "modulePetFeed_lvLimit")
      self._lvLimitCondNode = nil
    end
    self._lvLimitCondKey = condKey
    self._lvLimitCondState = nil
    self._lvLimitCondNode = L_ConditionManager:registPermanent("modulePetFeed_lvLimit", condition, self.onLvLimitCondChanged, self)
  end
  if self._lvLimitCondState == nil then
    self._lvLimitCondState = L_ConditionManager:singleIsComplete(condition)
  end
  return self._lvLimitCondState
end

function this:onLvLimitCondChanged(state)
  self._lvLimitCondState = state
  self:RefreshPetLevelLimit()
end

function this:setLockGeneSkillsRefresh(lock)
  self.lockGeneSkillsRefresh = lock == true
  if not self.lockGeneSkillsRefresh then
    self:refreshPetGeneSkills()
  end
end

function this:refreshPetGeneSkills()
  if math.isEmpty(self.petGuid) then
    return
  end
  if self.lockGeneSkillsRefresh then
    return
  end
  local modulePetGeneSkills = self.modules.modulePetGeneSkills
  if modulePetGeneSkills then
    modulePetGeneSkills:setPreviewNewTagOnly(true)
    modulePetGeneSkills:setGuid(self.petGuid)
    modulePetGeneSkills:setUseTipBubble(true)
  end
  self:refreshCurPetGeneFullTips()
end

local _petDnaMaxNum = tonumber(L_GameTpl:getGameConstTpl():getData("PET_DNA_MAX_NUM", L_Const.GameTplType.int)) or 0

function this:isGeneFruitPreviewActive()
  local modulePetGeneSkills = self.modules.modulePetGeneSkills
  if not modulePetGeneSkills or not modulePetGeneSkills.preUseGeneFruitInfoList then
    return false
  end
  return #modulePetGeneSkills.preUseGeneFruitInfoList > 0
end

function this:refreshCurPetGeneFullTips()
  if self:isGeneFruitPreviewActive() then
    self:refreshGeneFullTips(false)
    return
  end
  if math.isEmpty(self.petGuid) or _petDnaMaxNum <= 0 then
    self:refreshGeneFullTips(false)
    return
  end
  local petItem = L_PetStore:getPetItem(self.petGuid)
  local geneInfos = petItem and petItem.gene_infos or {}
  local geneNum = 0
  for _, _ in pairs(geneInfos) do
    geneNum = geneNum + 1
  end
  self:refreshGeneFullTips(geneNum >= _petDnaMaxNum)
end

function this:onPetGeneFruitSelectNumChange(preUseGeneFruitInfoList)
  local modulePetGeneSkills = self.modules.modulePetGeneSkills
  if modulePetGeneSkills then
    modulePetGeneSkills:setPreUseGeneFruitInfoList(preUseGeneFruitInfoList)
  end
  self:refreshCurPetGeneFullTips()
end

function this:clearPetGeneFruitPreview()
  local modulePetGeneSkills = self.modules.modulePetGeneSkills
  if modulePetGeneSkills then
    modulePetGeneSkills:setPreUseGeneFruitInfoList({})
  end
  self:refreshCurPetGeneFullTips()
end

function this:onEvent_refreshPet(pet)
  if pet.guid ~= self.petGuid then
    return
  end
  self:refreshPetGeneSkills()
end

function this:onEvent_refreshPetGeneMutation(petGuid)
  if petGuid ~= self.petGuid then
    return
  end
  self:refreshPetGeneSkills()
end

function this:onEventMessageRefreshPetFruitFavorLvUp(msg)
  if string.isEmpty(msg) or self.petGuid ~= msg.petGuid then
    return
  end
  local fruitFavor = msg.newFavorVal - msg.oldFavorVal
  if msg.isFavorLvUp then
    local upFavorExp = 0
    if msg.newFavorLv > 1 then
      for i = msg.oldFavorLv, msg.newFavorLv do
        if i ~= msg.newFavorLv then
          upFavorExp = upFavorExp + _petFavorabilityTpl:getUpgradeExp(i)
        end
      end
      upFavorExp = upFavorExp - msg.oldFavorVal
    end
    fruitFavor = msg.newFavorVal + upFavorExp
  end
  if fruitFavor ~= 0 then
    self:showFruitFavor(msg.isFavorLvUp, fruitFavor)
  end
end

function this:showFruitFavor(isFavorLvUp, fruitFavor)
  if isFavorLvUp then
    local msg = CS.Lens.Gameplay.UI.FlymsgPetFavorLevelUp.PetFavorLevelUpMsg()
    msg.petGuid = self.petGuid
    msg.isLeft = true
    AzurWorld.FlymsgManager:Enqueue(L_ShowQueueConst.flyMsgType.petFavorLevelUpMsg, msg)
  end
  C_AudioManager.Play("Play_SFX_System_UI_Qibo_Like_LikeUp")
  self.bind.txt_favor = tostring(fruitFavor)
  L_TimerManager:newOrResetTimer(self, "showFruit", function()
    self.bind.active_rootFavor = true
  end, 0.22)
  L_TimerManager:newOrResetTimer(self, "hideFruit", function()
    self.bind.active_rootFavor = false
  end, 2)
end

function this:onPetComprehensionLvUp()
  self:refreshUI()
  local skipAttrSetGuid = self.isAttrUpgrading or self._deferAttrRadarRefresh or self._attrRadarTweenStarted
  local modulePetBoxAttrInfo = self.modules.modulePetBoxAttrInfo
  if not skipAttrSetGuid and modulePetBoxAttrInfo and self.petGuid then
    modulePetBoxAttrInfo:setGuid(self.petGuid)
  end
  if not self.lockRefresh then
    self._attrRadarTweenStarted = false
    local modulePetAttributeFruit = self.modules.materialToggle[self.bind.txt_materialToggleName]
    if modulePetAttributeFruit then
      modulePetAttributeFruit:resetSelectNum()
    end
  end
end

function this:playPetFeedItemEffect(params)
  if not self.isBind then
    return
  end
end

function this:_resetFeedPlayFlow()
  L_TimerManager:stopTimer(self, "attrRadarTween")
  L_TimerManager:stopTimer(self, "genePageOpen")
  L_TimerManager:stopTimer(self, "attrTalentCellUp")
  self._pendingGenePageOpen = nil
  self._pendingGenePageIsChangeMode = false
  self._waitingFeedAnimForGene = false
  self._genePageDelayReady = true
  self._deferAttrRadarRefresh = false
  self._attrRadarTweenStarted = false
  self._pendingAttrUpEnumIds = nil
  self:_setFeedRootAnimBools(false, false)
end

function this:beginFeedGenePageFlow(needWait)
  L_TimerManager:stopTimer(self, "genePageOpen")
  self._pendingGenePageOpen = nil
  self._pendingGenePageIsChangeMode = false
  self._waitingFeedAnimForGene = needWait == true
  self._genePageDelayReady = not self._waitingFeedAnimForGene
end

function this:openGenePageAfterFeedAnim(openFunc, isChangeMode)
  if type(openFunc) ~= "function" then
    return
  end
  self._pendingGenePageOpen = openFunc
  self._pendingGenePageIsChangeMode = isChangeMode == true
  self:_tryOpenPendingGenePage()
end

function this:_tryOpenPendingGenePage()
  if self._pendingGenePageOpen == nil then
    return
  end
  if self._waitingFeedAnimForGene and not self._genePageDelayReady then
    return
  end
  local openFunc = self._pendingGenePageOpen
  self._pendingGenePageOpen = nil
  self._pendingGenePageIsChangeMode = false
  self._waitingFeedAnimForGene = false
  if self.isBind then
    openFunc()
  end
end

function this:_setFeedRootAnimBools(isLevelUp, isAttrUp)
  local animator = self.bindComponents and self.bindComponents.animator
  if not L_CommonUtil.isValid(animator) then
    return
  end
  animator:SetBool(FEED_ANIM_BOOL_LEVELUP, isLevelUp == true)
  animator:SetBool(FEED_ANIM_BOOL_ATTRIBUTEUP, isAttrUp == true)
end

function this:_triggerFeedAnimatorRefresh()
  local animator = self.bindComponents and self.bindComponents.animator
  if not L_CommonUtil.isValid(animator) then
    return
  end
  self:_setFeedRootAnimBools(false, false)
  animator:ResetTrigger(FEED_ANIM_TRIGGER_BOXRATINGUP)
  animator:ResetTrigger(FEED_ANIM_TRIGGER_STAR)
  animator:ResetTrigger(FEED_ANIM_TRIGGER_REFRESH)
  animator:SetTrigger(FEED_ANIM_TRIGGER_REFRESH)
end

function this:_setGradePreIconsByOldGrade(oldGrade)
  if oldGrade == nil then
    return
  end
  local petItem = L_PetStore:getPetItem(self.petGuid)
  if not petItem then
    return
  end
  local petCfg = _petTpl:getTplById(petItem.id)
  local petRank = petCfg and _petTpl:getPetStage(petCfg) or 1
  local petRare = petCfg and petCfg.petrare or 0
  local gradeRank = L_PetStore:calGradeRank(oldGrade, petRank, petRare)
  local gradeTpl = petGradeTpl:getTplById(gradeRank)
  if not gradeTpl then
    return
  end
  self.bind.gradeBgPre = petGradeTpl:getGradeBackground(gradeTpl)
  self.bind.icon_grade_rank_pre = petGradeTpl:getGradeScore(gradeTpl)
end

function this:_playFeedRootAnimator(params)
  self:_setGradePreIconsByOldGrade(params.oldGrade)
  self:_playGradeValueTweenIfChanged(params.oldGrade)
  local animator = self.bindComponents and self.bindComponents.animator
  if not L_CommonUtil.isValid(animator) then
    return
  end
  local isLevelUp = params.isPetLevelUp == true
  local isAttrUp = self.isAttrUpgrading and params.isPetAttrUp
  self:_setFeedRootAnimBools(isLevelUp, isAttrUp)
  animator:ResetTrigger(FEED_ANIM_TRIGGER_BOXRATINGUP)
  if params.isRatingUp then
    animator:SetTrigger(FEED_ANIM_TRIGGER_BOXRATINGUP)
  end
  animator:ResetTrigger(FEED_ANIM_TRIGGER_STAR)
  animator:SetTrigger(FEED_ANIM_TRIGGER_STAR)
  animator:Play("Int", 0, 0)
end

function this:playFeedRatingAnimIfChanged(oldGrade)
  local newGrade = L_PetStore:getPetGradeNew(self.petGuid) or 0
  if newGrade == (oldGrade or 0) then
    self:cancelFeedGradeTweenHold()
    return
  end
  self:_playFeedRootAnimator({isRatingUp = true, oldGrade = oldGrade})
end

function this:_onFeedAnimStarted(params)
  if not self._waitingFeedAnimForGene then
    return
  end
  local hasUpgradeAnim = params.isPetLevelUp or params.isPetAttrUp or 0 < (params.addExp or 0)
  if hasUpgradeAnim then
    L_TimerManager:newOrResetTimer(self, "genePageOpen", function()
      self._genePageDelayReady = true
      self:_tryOpenPendingGenePage()
    end, GENE_PAGE_OPEN_DELAY)
  else
    self._genePageDelayReady = true
    self:_tryOpenPendingGenePage()
  end
end

function this:captureAttrUpEnumIds()
  self._pendingAttrUpEnumIds = nil
  local modulePetBoxAttrInfo = self.modules.modulePetBoxAttrInfo
  if modulePetBoxAttrInfo == nil or modulePetBoxAttrInfo.getAttrUpEnumIds == nil then
    return
  end
  local attrEnumIdList = modulePetBoxAttrInfo:getAttrUpEnumIds()
  if table.isEmpty(attrEnumIdList) then
    return
  end
  self._pendingAttrUpEnumIds = attrEnumIdList
end

function this:_playPendingAttrUpCellAnim()
  local attrEnumIdList = self._pendingAttrUpEnumIds
  self._pendingAttrUpEnumIds = nil
  if table.isEmpty(attrEnumIdList) then
    return
  end
  local modulePetBoxAttrInfo = self.modules.modulePetBoxAttrInfo
  if modulePetBoxAttrInfo == nil or modulePetBoxAttrInfo.playAttrTalentUpAnim == nil then
    return
  end
  for _, attrEnumId in ipairs(attrEnumIdList) do
    modulePetBoxAttrInfo:playAttrTalentUpAnim(attrEnumId)
  end
end

function this:_scheduleAttrUpCellAnim()
  if table.isEmpty(self._pendingAttrUpEnumIds) then
    return
  end
  L_TimerManager:newOrResetTimer(self, "attrTalentCellUp", function()
    if not self.isBind then
      return
    end
    self:_playPendingAttrUpCellAnim()
  end, ATTR_TALENT_CELL_UP_ANIM_DELAY)
end

function this:_scheduleAttrRadarTween()
  self._deferAttrRadarRefresh = true
  self._attrRadarTweenStarted = false
  L_TimerManager:newOrResetTimer(self, "attrRadarTween", function()
    self._deferAttrRadarRefresh = false
    self._attrRadarTweenStarted = true
    if not self.isBind then
      return
    end
    local attrInfo = self.modules.modulePetBoxAttrInfo
    if attrInfo and self.petGuid then
      attrInfo:setGuid(self.petGuid)
    end
  end, ATTR_RADAR_TWEEN_DELAY)
end

function this:onFeedPet(params)
  params = params or {}
  self:_playFeedRootAnimator(params)
  self:_onFeedAnimStarted(params)
  local playAttrUp = self.isAttrUpgrading and params.isPetAttrUp
  if playAttrUp then
    self:_scheduleAttrRadarTween()
  end
  local isAttrOnly = playAttrUp and not params.isPetLevelUp and (params.addExp or 0) <= 0
  if params.isPetLevelUp and params.isPetAttrUp then
    self:playPetBoxLevelUpFx(params)
    self:playPetLevelUpAnim(params, nil, function()
      L_TimerManager:newOrResetTimer(self, "attrLevelUp", function()
        self:playPetFeedItemEffect(params)
        self:feedPetSuccess(params)
      end, 0)
    end)
  elseif 0 < (params.addExp or 0) then
    if params.isPetLevelUp or params.isPetAttrUp then
      self:playPetBoxLevelUpFx(params)
    end
    self:playPetLevelUpAnim(params, function()
      self:feedPetSuccess(params)
    end)
  elseif params.isPetAttrUp then
    self:playPetBoxLevelUpFx(params)
    L_TimerManager:newOrResetTimer(self, "attrLevelUp", function()
      self:playPetFeedItemEffect(params)
      self:feedPetSuccess(params)
      self:_playPendingAttrUpCellAnim()
    end, 0.5)
  else
    self:feedPetSuccess(params)
  end
  if playAttrUp and not isAttrOnly then
    self:_scheduleAttrUpCellAnim()
  end
end

function this:playPetLevelUpAnim(params, callback, upCallback)
  local modulePetFeedInfoBox = self.modules.modulePetFeedInfoBox
  modulePetFeedInfoBox:playPetLevelUpAnim(params, callback, upCallback)
end

function this:playPetBoxLevelUpFx(params)
  if not params then
    return
  end
  if not params.isPetLevelUp then
    return
  end
  local petItem = L_PetStore:getPetItem(self.petGuid)
  local isMaxLv = petItem and petItem.lv >= L_PetStore:getPetMaxLevel()
  local modulePetFeedInfoBox = self.modules.modulePetFeedInfoBox
  local modulePetLevelInfo = modulePetFeedInfoBox and modulePetFeedInfoBox.modules.modulePetLevelInfo
  if modulePetLevelInfo and modulePetLevelInfo.playLevelUpFx then
    modulePetLevelInfo:playLevelUpFx(isMaxLv)
  end
end

function this:feedPetSuccess(params)
  local petItem = L_PetStore:getPetItem(self.petGuid)
  if petItem then
    L_PetStore:playPetVoiceSound(petItem.id, L_PetConst.PetSystemVoiceType.Upgrade)
  end
  self:setIsLvUpgrading(false)
  self:setIsAttrUpgrading(false)
  self:onPetComprehensionLvUp()
end

function this:setIsLvUpgrading(isLvUpgrading)
  self.isLvUpgrading = isLvUpgrading
  if self.isLvUpgrading or self.isAttrUpgrading then
    self.lockRefresh = true
  else
    self.lockRefresh = false
  end
end

function this:setIsAttrUpgrading(isAttrUpgrading)
  self.isAttrUpgrading = isAttrUpgrading
  if self.isLvUpgrading or self.isAttrUpgrading then
    self.lockRefresh = true
  else
    self.lockRefresh = false
  end
end

function this:hide()
  L_TimerManager:stopTimer(self, "attrRadarTween")
  L_TimerManager:stopTimer(self, "genePageOpen")
  L_TimerManager:stopTimer(self, "attrTalentCellUp")
  self._deferAttrRadarRefresh = false
  self._attrRadarTweenStarted = false
  self._pendingAttrUpEnumIds = nil
  self:_setFeedRootAnimBools(false, false)
  self:_finishFeedGradeTween()
  if self.isLvUpgrading or self.isAttrUpgrading then
    L_TimerManager:stopTimer(self, "attrLevelUp")
    local modulePetFeedInfoBox = self.modules.modulePetFeedInfoBox
    local anim = modulePetFeedInfoBox and modulePetFeedInfoBox.bindComponents and modulePetFeedInfoBox.bindComponents.anim
    if anim then
      local clipName = "anim_petfeed_feed_show"
      anim:Play(clipName)
      local animState = anim.get_Item and anim:get_Item(clipName)
      if animState then
        animState.normalizedTime = 1
        anim:Sample()
      end
      anim:Stop()
    end
    self:feedPetSuccess()
  end
  if self._pendingGenePageIsChangeMode then
    self._pendingGenePageOpen = nil
    self._pendingGenePageIsChangeMode = false
    self._waitingFeedAnimForGene = false
    return
  end
  self._genePageDelayReady = true
  self._waitingFeedAnimForGene = false
  self:_tryOpenPendingGenePage()
end

function this:getPetEvoData()
  if math.isEmpty(self.petGuid) then
    return nil, nil
  end
  local petItem = L_PetStore:getPetItem(self.petGuid)
  if petItem == nil then
    return nil, nil
  end
  return petItem, petRankTpl:getchildren(petItem.id)
end

function this:checkPetCanShowEvo(petItem)
  if petItem == nil then
    return false
  end
  local rankData = petRankTpl:getchildren(petItem.id)
  if table.isEmpty(rankData) then
    return false
  end
  local nextPetId = rankData.nextPetId
  local levelNeed = rankData.levelNeed
  if math.isEmpty(nextPetId) or levelNeed == nil then
    return false
  end
  return levelNeed <= petItem.lv
end

function this:checkPetCanStartEvolution(petItem, rankData)
  if petItem == nil or table.isEmpty(rankData) then
    return false
  end
  if math.isEmpty(rankData.nextPetId) then
    return false
  end
  if petItem:getPetAbilityLimited() then
    return false
  end
  local levelNeed = rankData.levelNeed
  if levelNeed == nil or levelNeed > petItem.lv then
    return false
  end
  if self:checkPetHasEvoItemConfig(rankData) then
    return petItem:checkCanEvo()
  end
  return true
end

function this:refreshEvoBtnState(petItem)
  local canStartEvo = false
  if petItem ~= nil then
    canStartEvo = self:checkPetCanStartEvolution(petItem, petRankTpl:getchildren(petItem.id))
  end
  self.bind.go_canEvo = canStartEvo
  self.bind.go_notEvo = not canStartEvo
end

function this:checkPetHasEvoItemConfig(rankData)
  local costItems = rankData.rankBreakthroughItem or {}
  for i = 1, #costItems do
    local itemInfo = costItems[i]
    local itemId
    if #itemInfo == 2 then
      itemId = itemInfo[1]
    elseif #itemInfo == 3 then
      itemId = itemInfo[2]
    end
    if not math.isEmpty(itemId) then
      return true
    end
  end
  return false
end

function this:getPetEvolutionReqData()
  return {
    u64 = self.petGuid
  }
end

function this:getPetEvoUpgradePreviewData(petItem, rankData, levelNotMatch, hasEvoItemConfig)
  return {
    reqData = self:getPetEvolutionReqData(),
    petGuid = self.petGuid,
    petItem = petItem,
    rankData = rankData,
    nextPetId = rankData.nextPetId,
    levelNeed = rankData.levelNeed,
    levelNotMatch = levelNotMatch,
    hasEvoItemConfig = hasEvoItemConfig,
    evoItemList = rankData.rankBreakthroughItem or {}
  }
end

function this:showPetEvoUpgradePreview(previewData)
  if previewData == nil then
    return
  end
  self.evoUpgradePreviewData = previewData
  L_UI:open("pagePetEvoTip", previewData)
end

function this:onClickCultivate()
  if not C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.petFruitLevel) then
    return
  end
  if not self:checkPetCanFeed() then
    L_FlyMsgManager:showNormalMsgByKey("notice_kibo_suppression_can_not_upgrade")
    return
  end
  C_Profiler.BeginSample("PetFruit.Open.Total")
  C_Profiler.BeginSample("PetFruit.Open.Prepare")
  C_AudioManager.Play("Play_SFX_System_UI_General_Halfscreen_Open")
  self.bind.active_btnCultivate = false
  self.bind.active_rootFavor = false
  self.bind.active_favorUpItem = false
  self.bind.txt_materialToggleName = "moduleMaterial"
  C_Profiler.EndSample()
  C_Profiler.BeginSample("PetFruit.Open.SetInfos")
  self.modules.materialToggle[self.bind.txt_materialToggleName]:setInfos({
    petGuid = self.petGuid,
    parent = self
  })
  C_UIPageAreaStateMachine.instance:PushArea(self.parent.parent.pageName, materialDefaultArea)
  C_Profiler.EndSample()
  C_Profiler.BeginSample("PetFruit.Open.RefreshUI")
  self.modules.materialToggle[self.bind.txt_materialToggleName]:refreshUI()
  C_Profiler.EndSample()
  C_Profiler.BeginSample("PetFruit.Open.UpdateVisibility")
  self.fruitShow = true
  self.bind.go_emptyNode = true
  self:setNodesVisibleWhenOpenMaterial(false)
  C_Profiler.EndSample()
  C_Profiler.EndSample()
end

function this:onClick_evo()
  local petItem, rankData = self:getPetEvoData()
  if petItem == nil or table.isEmpty(rankData) then
    return
  end
  if math.isEmpty(rankData.nextPetId) then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_evolution_no_next"))
    return
  end
  if not self:checkPetCanFeed() then
    L_FlyMsgManager:showNormalMsgByKey("notice_kibo_suppression_can_not_upgrade")
    return
  end
  if self:checkPetRiding(self.petGuid) then
    L_FlyMsgManager:showNormalMsgByKey("notice_evolution_ride_limit")
    return
  end
  local levelNeed = rankData.levelNeed
  local levelNotMatch = levelNeed == nil or levelNeed > petItem.lv
  local hasEvoItemConfig = self:checkPetHasEvoItemConfig(rankData)
  if levelNotMatch or hasEvoItemConfig then
    self:showPetEvoUpgradePreview(self:getPetEvoUpgradePreviewData(petItem, rankData, levelNotMatch, hasEvoItemConfig))
    return
  end
  L_PetStore:showPetEvolutionConfirm(function()
    self:startPetEvolution(petItem)
  end)
end

function this:onclick_train()
  local isTrainOpen = C_IntegrateMgr.SystemUnlockModule:getSystemIsOpen(L_SystemConst.enum.petTrain)
  if not isTrainOpen then
    C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.petTrain)
    return
  end
  if not self:checkPetCanFeed() then
    L_FlyMsgManager:showNormalMsgByKey("notice_kibo_suppression_can_not_upgrade")
    return
  end
  local page = L_UI:getPage("pagePet")
  if page and page.openPetTrain then
    page:openPetTrain(self.petGuid)
  end
end

function this:onclick_trainLock()
  C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.petTrain)
end

function this:startPetEvolution(petItem)
  if self.isRankUpRequesting then
    return
  end
  if L_BattleDataManager:checkPlayerBattle() then
    L_FlyMsgManager:showNormalMsg(L_BattleDataManager:getBattleBlockTips(L_Const.BattleBlockType.PetEvolutionEntrance), 0)
    return
  end
  if self:checkPetRiding(self.petGuid) then
    L_FlyMsgManager:showNormalMsgByKey("notice_evolution_ride_limit")
    return
  end
  local oldSkillInfo = L_PetStore:getPetSkills(petItem, false, false, true)
  local oldPetData = table.clone(petItem)
  local data = self:getPetEvolutionReqData()
  self.isRankUpRequesting = true
  L_PetStore:setIsPlayingTimeLine(true)
  L_PetStore:req_changeRankUpPet(data, function(rspData, errorCode)
    self.isRankUpRequesting = false
    if errorCode ~= L_Const.errorCode.ErrCodeSucc or not self.isBind then
      L_PetStore:setIsPlayingTimeLine(false)
      return
    end
    local pet = L_PetStore:getPetItem(self.petGuid)
    local triggerCommonGetPet = L_CatalogStore and L_CatalogStore._triggerCommonGetPet
    if pet ~= nil and triggerCommonGetPet ~= nil then
      triggerCommonGetPet(L_CatalogStore, pet)
    end
    L_UI:open("pagePetEvo", {
      guid = self.petGuid,
      prePetData = oldPetData,
      oldSkillInfo = oldSkillInfo
    })
  end)
end

function this:refreshGeneFullTips(isFull)
  self.bind.go_fullTips = isFull and not self.bind.go_reachMaxLevel
end

function this:closeMaterialModule()
  self._lastAttrFruitSelectNumMap = nil
  local wasOpen = self.fruitShow
  self.bind.txt_materialToggleName = ""
  self.fruitShow = false
  self.bind.go_emptyNode = false
  if wasOpen then
    C_UIPageAreaStateMachine.instance:PopArea(self.parent.parent.pageName, materialDefaultArea)
    self:setNodesVisibleWhenOpenMaterial(true)
  end
end

function this:setNodesVisibleWhenOpenMaterial(visible)
  self.parent:setTabListShow(visible)
  self.parent.bind.active_topBar = visible and C_IntegrateMgr.SystemUnlockModule:check(L_SystemConst.enum.petFruitStrengthen)
end

function this:tweenPetRadarLayout(isPetTrainOpen, isPartnerListOpen)
  local rectTransform = self.bindComponents and self.bindComponents.sixDimensionsAnimRT
  if not L_CommonUtil.isValid(rectTransform) then
    return
  end
  local anchoredPosition = C_Vector2(0, 0)
  local scale = 1
  if isPetTrainOpen then
    if C_AppConfigManager.IsPcPlatformForUI then
      anchoredPosition = C_Vector2(-109, isPartnerListOpen and 56 or -61)
    else
      anchoredPosition = C_Vector2(-34, isPartnerListOpen and 95 or -48)
      scale = 0.84
    end
  end
  rectTransform:DOKill()
  rectTransform:DOAnchorPos(anchoredPosition, PET_RADAR_LAYOUT_TWEEN_DURATION):SetEase(Tweening.Ease.InOutCubic)
  rectTransform:DOScale(scale, PET_RADAR_LAYOUT_TWEEN_DURATION):SetEase(Tweening.Ease.InOutCubic)
end

return this
