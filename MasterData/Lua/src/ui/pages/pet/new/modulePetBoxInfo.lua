local this = class("modulePetBoxInfo", G_UIModuleBase)
local petLearningAblityTpl = L_GameTpl:getPetLearningAblityTpl()
local petLearningEnumTpl = L_GameTpl:getPetLearingEnumTpl()
local petRankTpl = L_GameTpl:getPetRankTpl()

local function getPetInfoNavigationConfigs(self)
  local navBinding = self.bindComponents.UINavigationBinding
  local area = navBinding and navBinding:FindAreaByName("AreaPetInfo")
  return area and area.bindingConfigs
end

local function applyNavLink(config, direction, target)
  if config == nil then
    return
  end
  local nav = config.navigation
  nav[direction] = target
  config.navigation = nav
  if C_UIPageAreaStateMachine.instance:IsCurrentAreaByModule("modulePetBoxInfo", "AreaPetInfo") then
    config:Init(false)
  end
end

function this.bind()
  return {
    modulePetBoxRating = {
      moduleName = "pages/pet/new/modulePetBoxRating"
    },
    modulePetBoxName = {
      moduleName = "pages/pet/new/modulePetBoxName"
    },
    modulePetNewSimpleTags = {
      moduleName = "pages/pet/new/modulePetNewSimpleTags"
    },
    modulePetFavorability = {
      moduleName = "pages/pet/new/modulePetFavorability"
    },
    modulePetBoxAttrInfo = {
      moduleName = "pages/pet/new/modulePetBoxAttrInfo"
    },
    modulePetNewSkills = {
      moduleName = "pages/pet/new/modulePetNewSkills"
    },
    modulePetGeneSkills = {
      moduleName = "pages/pet/new/modulePetNewGeneInfo"
    },
    modulePetNewHomeTag = {
      moduleName = "pages/pet/new/modulePetNewHomeTags"
    },
    modulePetMountInfo = {
      moduleName = "pages/pet/new/modulePetMountInfo"
    },
    modulePetRaceInfo = {
      moduleName = "pages/pet/new/modulePetRaceInfo"
    },
    modulePetCard = {
      moduleName = "pages/pet/new/modulePetCard"
    },
    moduleTabInfo = {
      moduleName = "pages/pet/new/modulePetBoxTabtwo"
    },
    panel_skill = false,
    panel_info = false,
    detailBtnActive = false,
    commonDetailBtnActive = true,
    mutationBtnActive = false,
    active_btnRoot = true,
    active_skinBtn = false,
    go_evoBtn = true,
    go_canEvo = false,
    go_cantEvo = true,
    go_useMutationBtn = false,
    txt_mutationNum = "",
    go_modulePetCard = false,
    go_btnReddot = false,
    go_btnReddot1 = false,
    showEmpty = false,
    showInfoRoot = true
  }
end

function this:resetBoxInfo()
  self.isPetOpen = false
end

function this.methods()
  return {
    onClick_commonDetail = function(self)
      self:onClickDetail()
    end,
    onClick_detail = function(self)
      self:onClickDetail()
    end,
    onClick_useMutationNum = function(self)
      local petItem = L_PetStore:getPetItem(self.petGuid)
      if petItem and petItem:hasMutationGene() then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_dna_mutation_next_limit"))
        return
      end
      L_PetStore:req_CSProtoUseMutationTimes(self.petGuid, function()
        if not self.isBind then
          return
        end
        self:refreshPetProperty(self.petGuid)
      end)
    end,
    onClick_mutation = function(self)
      L_UI:open("pagePetGeneMutation", {
        petId = self.petGuid,
        playExchangeSaveIn = true
      })
    end,
    onClick_detail2 = function(self)
      self.isPetOpen = true
      L_UI:open("pagePet", {
        petId = self.petGuid,
        failure_jump = self:GetSourceLuaPageOptions("failure_jump")
      })
    end,
    onClick_skin = function(self)
      if not C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.petDecoration) then
        return
      end
      if self:GetSourceLuaPageOptions("failure_jump") then
        L_FlyMsgManager:showNormalMsgByKey("common_jump_ban_tips")
        return
      end
      if L_PetReleaseManager:getIsReleaseMode() then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_release_skin_tips"))
        return
      end
      if not self:checkPetCanChangeSkin() then
        return
      end
      L_UI:open("pagePetSkin", {
        petGuid = self.petGuid
      })
    end,
    onClick_evo = function(self)
      self:onClickEvo()
    end,
    onClick_evo2 = function(self)
      self:onClickEvo()
    end
  }
end

function this:open()
  self.isPetBoxOpening = true
  self.recoverLimit = tonumber(L_GameTpl:getGameConstTpl():getData("PET_MAXENERGY", L_Const.GameTplType.int))
  self.recoverPoint = tonumber(L_GameTpl:getGameConstTpl():getData("PET_ENERGYRECOVER", L_Const.GameTplType.int))
  self.scale = tonumber(L_GameTpl:getGameConstTpl():getData("PET_ENERGYPERSEC", L_Const.GameTplType.int))
  self.modules.moduleTabInfo:setData(1, function(bLeft)
    self:showInfo(bLeft)
    if self.bindComponents.UINavigationBinding and C_UIPageAreaStateMachine.instance:IsCurrentAreaByModule("modulePetBoxInfo", "AreaPetInfo") then
      self.bindComponents.UINavigationBinding:SetSelectedIndex(bLeft and 1 or 2)
    end
    if self.parent and self.parent.refreshBottomShortCut then
      self.parent:refreshBottomShortCut()
    end
    self:refreshBottomShortCut()
  end)
  self:showInfo(true)
end

function this:registerEvents()
  if self.isListeningEvents then
    return
  end
  self.isListeningEvents = true
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPet, self.onEvent_refreshPet, self)
  L_PetStore:listenCallFunc(L_PetStore.event.setCurPetId, self.onEvent_setCurPetId, self)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPetGeneMutation, self.onEvent_refreshPetGeneMutation, self)
  self._onBagNumChangeHandle = handler(self, self.onEvent_bagChange)
  C_BagEvent.instance:Listen(C_EBagEvent.BagChange, self._onBagNumChangeHandle)
  self._ESyncMountRouletteServerDataHandler = handler(self, self.onEvent_mountSync)
  AzurWorld.mountMgr:RegisterEvent(C_EMountEvent.ESyncMountRouletteServerData, self._ESyncMountRouletteServerDataHandler)
end

function this:unregisterEvents()
  if not self.isListeningEvents then
    return
  end
  self.isListeningEvents = false
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPet, self.onEvent_refreshPet, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.setCurPetId, self.onEvent_setCurPetId, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetGeneMutation, self.onEvent_refreshPetGeneMutation, self)
  if self._onBagNumChangeHandle then
    C_BagEvent.instance:Cancel(C_EBagEvent.BagChange, self._onBagNumChangeHandle)
    self._onBagNumChangeHandle = nil
  end
  AzurWorld.mountMgr:UnregisterEvent(C_EMountEvent.ESyncMountRouletteServerData, self._ESyncMountRouletteServerDataHandler)
end

function this:show()
  self:registerEvents()
end

function this:hide()
  L_TimerManager:clearTimer(self)
  self:unregisterEvents()
end

function this:close()
  if self._trainReddotKey then
    L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetTrainReddot, self.onTrainReddotUpdated, self)
    self._trainReddotKey = nil
  end
  self._petTrainReddotState = false
  L_TimerManager:clearTimer(self)
  self:unregisterEvents()
end

function this:onEvent_refreshPet(pet)
  if pet.guid ~= self.petGuid then
    return
  end
  self:refreshPetProperty(self.petGuid)
end

function this:onEvent_setCurPetId(petGuid)
  if petGuid == self.petGuid then
    return
  end
  self:refreshPetProperty(petGuid, true)
end

function this:onEvent_refreshPetGeneMutation(petGuid)
  if petGuid ~= self.petGuid then
    return
  end
  self:refreshPetProperty(self.petGuid)
end

function this:onEvent_mountSync()
  if math.isEmpty(self.petGuid) then
    return
  end
  self:refreshPetProperty(self.petGuid)
end

function this:onEvent_bagChange()
  if math.isEmpty(self.petGuid) then
    return
  end
  self._petStarSoulReddotState = L_PetStore:canUpgradeStarSoul(self.petGuid)
  self:refreshPetTrainReddot()
  self:refreshEvoBtnState(L_PetStore:getPetItem(self.petGuid))
end

function this:refreshPetTrainReddot()
  if math.isEmpty(self.petGuid) then
    if self._trainReddotKey then
      L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetTrainReddot, self.onTrainReddotUpdated, self)
      self._trainReddotKey = nil
    end
    self._petTrainReddotState = false
    self._petStarSoulReddotState = false
    self.bind.go_btnReddot = false
    self.bind.go_btnReddot1 = false
    return
  end
  local key = string.format(L_ReddotManager.DotDef.PetTrain, self.petGuid)
  L_PetStore:initPetTrainReddotListeners()
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPetTrainReddot, self.onTrainReddotUpdated, self)
  self._trainReddotKey = key
  self:onTrainReddotChanged(L_ReddotManager:getRedDotState(key))
end

function this:onTrainReddotUpdated(dotDef, nodes)
  if dotDef == L_ReddotManager.DotDef.PetTrain then
    self:onTrainReddotChanged(nodes[self.petGuid] ~= nil)
  end
end

function this:onTrainReddotChanged(active)
  self._petTrainReddotState = active == true and L_PetStore:isPetReddotSystemOpen(L_SystemConst.enum.petTrain)
  local showStarSoul = self._petStarSoulReddotState == true and L_PetStore:isPetReddotSystemOpen(L_SystemConst.enum.petFruitStrengthen)
  local showReddot = showStarSoul or self._petTrainReddotState
  self.bind.go_btnReddot = showReddot
  self.bind.go_btnReddot1 = showReddot
end

function this:refreshInfoTabNavigation(isBattle)
  local navBinding = self.bindComponents.UINavigationBinding
  local area = navBinding and navBinding:FindAreaByName("AreaPetInfo")
  if area == nil then
    return
  end
  local configs = area.bindingConfigs
  local downTarget = configs[isBattle and 13 or 2].bindObject
  local radarConfig = configs[16]
  local favorabilityConfig = configs[20]
  applyNavLink(radarConfig, "selectOnDown", downTarget)
  applyNavLink(favorabilityConfig, "selectOnDown", downTarget)
end

function this:refreshElementNavigation(isDoubleElement)
  local configs = getPetInfoNavigationConfigs(self)
  if configs == nil then
    return
  end
  local elementIndex = isDoubleElement and 20 or 14
  local elementTarget = configs[elementIndex].bindObject
  if elementTarget == nil then
    return
  end
  for _, index in ipairs({
    11,
    17,
    18
  }) do
    applyNavLink(configs[index], "selectOnDown", elementTarget)
  end
  applyNavLink(configs[15], "selectOnLeft", elementTarget)
  applyNavLink(configs[16], "selectOnUp", elementTarget)
end

function this:refreshSkinNavigation(isSkinVisible)
  local configs = getPetInfoNavigationConfigs(self)
  if configs == nil then
    return
  end
  local featureTagConfig = configs[15]
  local skinConfig = configs[19]
  local favorabilityConfig = configs[20]
  if featureTagConfig == nil or skinConfig == nil or favorabilityConfig == nil then
    return
  end
  local featureTagObject = featureTagConfig.bindObject
  local favorabilityObject = favorabilityConfig.bindObject
  local skinObject = skinConfig.bindObject
  local downTarget = isSkinVisible and skinObject or favorabilityObject
  local upTarget = isSkinVisible and skinObject or featureTagObject
  applyNavLink(featureTagConfig, "selectOnDown", downTarget)
  applyNavLink(favorabilityConfig, "selectOnUp", upTarget)
  applyNavLink(skinConfig, "selectOnDown", favorabilityObject)
  applyNavLink(skinConfig, "selectOnUp", featureTagObject)
end

function this:showInfo(bool)
  self.bind.panel_info = not bool
  self.bind.panel_skill = bool
  self:refreshInfoTabNavigation(bool)
  if not bool then
    self.modules.modulePetNewHomeTag:refreshIfActive(true)
    self.modules.modulePetMountInfo:refreshIfActive(true)
    self.modules.modulePetRaceInfo:refreshScrollViewEnable()
  end
end

function this:playPetCardShowAnim()
  local modulePetCard = self.modules.modulePetCard
  if modulePetCard then
    self.bind.go_modulePetCard = true
    modulePetCard:playShowAnim()
  end
  self.isPetBoxOpening = false
end

function this:refreshPetProperty(petGuid, doAnim)
  local isOpen = not self.isPetOpen
  if self.isPetOpen then
    doAnim = false
  end
  local isEmpty = math.isEmpty(petGuid)
  self.bind.showEmpty = isEmpty
  self.bind.showInfoRoot = not isEmpty
  self:setDetailBtnActive(not isEmpty and (not self.parent or not self.parent._isTrailMode))
  if isEmpty then
    self.petGuid = nil
    self:refreshPetTrainReddot()
    self.modules.modulePetCard:clear()
    self.bind.go_evoBtn = false
    self.bind.go_canEvo = false
    self.bind.go_cantEvo = true
    return
  end
  self.petGuid = petGuid
  self.modules.modulePetNewHomeTag:setGuid(petGuid)
  self.modules.modulePetMountInfo:setGuidSource(petGuid)
  if not doAnim then
    self.modules.modulePetCard:setGuid(petGuid)
    self:initNoAnimModule(petGuid)
  else
    self.modules.modulePetCard:setGuidWithAnim(petGuid)
    if self.parent then
      self.parent:playAnimWhenSwitch()
    end
    L_TimerManager:newOrResetTimer(self, "setPetInfo", function()
      self:initNoAnimModule(petGuid)
    end, 0.2)
  end
  local petItem = L_PetStore:getPetItem(petGuid)
  if petItem:hasMutationGene() then
    self.bind.mutationBtnActive = true
  else
    self.bind.mutationBtnActive = false
  end
  self.bind.active_skinBtn = petItem:haveSkinConfig()
  self:refreshSkinNavigation(self.bind.active_skinBtn)
  self.bind.go_evoBtn = true
  self:refreshEvoBtnState(petItem)
  local isUnlock = C_IntegrateMgr.SystemUnlockModule:Check(L_SystemConst.enum.petFeedFood)
  self.bind.commonDetailBtnActive = isUnlock
  if petItem:haveMutationNum() then
    self.bind.go_useMutationBtn = true
    self.bind.detailBtnActive = true
    self.bind.commonDetailBtnActive = false
    self.bind.txt_mutationNum = "x" .. petItem.mutation_times
  else
    self.bind.go_useMutationBtn = false
    self.bind.detailBtnActive = false
    self.bind.commonDetailBtnActive = isUnlock
  end
  self._petStarSoulReddotState = L_PetStore:canUpgradeStarSoul(petGuid)
  self:refreshPetTrainReddot()
  self:refreshMutationBtnReddot(petItem)
end

function this:initNoAnimModule(petGuid)
  self.modules.modulePetBoxRating:setGuid(petGuid)
  self.modules.modulePetBoxName:setGuid(petGuid)
  self.modules.modulePetNewSimpleTags:setGuid(petGuid, true)
  self:refreshElementNavigation(self.modules.modulePetNewSimpleTags.bind.active_two)
  self.modules.modulePetFavorability:setGuid(petGuid)
  self.modules.modulePetBoxAttrInfo:setGuid(petGuid)
  self.modules.modulePetNewSkills:setGuid(petGuid)
  self.modules.modulePetGeneSkills:setGuid(petGuid)
  self.modules.modulePetGeneSkills:setUseTipBubble(true)
  self.modules.modulePetMountInfo:refreshIfActive()
  self.modules.modulePetRaceInfo:setGuid(petGuid)
  self.modules.modulePetBoxAttrInfo:setBtnActive(true)
end

function this:setDetailBtnActive(isShow)
  local resActive = isShow and not L_PetReleaseManager:getIsReleaseMode() and not self.bind.showEmpty
  self.bind.active_btnRoot = resActive
end

function this:checkPetCanFeed()
  local serverData = L_PetStore:getPetItem(self.petGuid)
  return not serverData:getPetAbilityLimited()
end

function this:checkPetCanChangeSkin()
  if self:checkPetInBattle(self.petGuid) then
    L_FlyMsgManager:showNormalMsgByKey("notice_kibo_change_skin_fight_limit")
    return false
  end
  if self:checkPetRiding(self.petGuid) then
    L_FlyMsgManager:showNormalMsgByKey("notice_kibo_change_skin_ride_limit")
    return false
  end
  return true
end

function this:checkPetInBattle(petGuid)
  if math.isEmpty(petGuid) or not L_BattleDataManager:checkPlayerBattle() then
    return false
  end
  for posIndex = 0, 3 do
    local petCsEntity = AzurWorld.playerMgr.myPlayerData:GetPetEntity(posIndex)
    if petCsEntity and petCsEntity.data and petCsEntity.data.UUID == petGuid then
      return true
    end
  end
  return false
end

function this:checkPetRiding(petGuid)
  if math.isEmpty(petGuid) then
    return false
  end
  local playerData = AzurWorld.playerMgr.myPlayerData
  local mountData = playerData.mountData
  return playerData:GetPlayerIsInRidingFlow() and mountData and mountData.mountGuid == petGuid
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
  if L_PetReleaseManager:getIsReleaseMode() then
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
  local canStartEvo = petItem ~= nil and self:checkPetCanStartEvolution(petItem, petRankTpl:getchildren(petItem.id))
  self.bind.go_canEvo = canStartEvo
  self.bind.go_cantEvo = not canStartEvo
  local configs = getPetInfoNavigationConfigs(self)
  if configs then
    applyNavLink(configs[11], "selectOnLeft", configs[canStartEvo and 17 or 18].bindObject)
  end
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

function this:getNamedBtnGo(name)
  self._namedBtnGoMap = self._namedBtnGoMap or {}
  local cached = self._namedBtnGoMap[name]
  if L_CommonUtil.isValid(cached) then
    return cached
  end
  if not L_CommonUtil.isValid(self.gameObject) then
    return nil
  end
  local trans = L_CommonUtil.findTranByName(name, self.gameObject.transform)
  if trans then
    self._namedBtnGoMap[name] = trans.gameObject
    return trans.gameObject
  end
  return nil
end

function this:refreshMutationBtnReddot(petItem)
  local isOpen = L_PetStore:isPetReddotSystemOpen(L_SystemConst.enum.petGeneMutation)
  local hasResult = isOpen and petItem ~= nil and petItem:hasMutationGene()
  local hasTimes = isOpen and petItem ~= nil and petItem:haveMutationNum()
  local mutationGo = self:getNamedBtnGo("btnMutation")
  if mutationGo then
    L_ReddotManager:checkDynamicReddotChangeState(mutationGo, hasResult)
  end
  local useGo = self:getNamedBtnGo("btnUseMutation")
  if useGo then
    L_ReddotManager:checkDynamicReddotChangeState(useGo, hasTimes)
  end
  L_TimerManager:newOrResetTimer(self, "refreshMutationReddotSorting", function()
    for _, go in pairs({mutationGo, useGo}) do
      local sortings = go:GetComponentsInChildren(typeof(CS.Lens.Framework.UI.LSortingOrderFromCanvas), true)
      for i = 0, sortings.Length - 1 do
        sortings[i]:Refresh()
      end
    end
  end, 0, 1, false)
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
    self.isPetOpen = true
    L_UI:open("pagePetEvo", {
      guid = self.petGuid,
      prePetData = oldPetData,
      oldSkillInfo = oldSkillInfo
    })
  end)
end

function this:onClickDetail()
  self.isPetOpen = true
  L_UI:open("pagePet", {
    petId = self.petGuid,
    failure_jump = self:GetSourceLuaPageOptions("failure_jump")
  })
  C_AudioManager.Play("Play_SFX_System_UI_QiboHouse_Breed_Open")
end

function this:onClickEvo()
  local petItem, rankData = self:getPetEvoData()
  if petItem == nil or table.isEmpty(rankData) then
    return
  end
  if petItem:checkCanEvo() then
    L_PetStore:dismissPetBoxEvoReddot(self.petGuid)
  end
  if C_InputManager.IsEnableGamePad and L_PetReleaseManager:getIsReleaseMode() then
    return
  end
  if L_PetReleaseManager:getIsReleaseMode() then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_release_evolution_tips"))
    return
  end
  if self:checkPetRiding(self.petGuid) then
    L_FlyMsgManager:showNormalMsgByKey("notice_evolution_ride_limit")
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

function this:gamepadEscHandle()
  local modules = {
    self.modules.modulePetNewHomeTag,
    self.modules.modulePetMountInfo
  }
  for _, module in pairs(modules) do
    if module and module.gamepadEscHandle and module:gamepadEscHandle() then
      return true
    end
  end
  return false
end

function this:refreshBottomShortCut()
  if not self.bindComponents.UIInputActionBinding then
    return
  end
  local isReleaseMode = L_PetReleaseManager:getIsReleaseMode()
  local groupName = isReleaseMode and "GroupPetInfoReleaseMode" or "GroupPetInfo"
  if self.bind.panel_info then
    groupName = isReleaseMode and "GroupPetInfoScrollViewReleaseMode" or "GroupPetInfoScrollView"
  end
  local dispatchEvent = C_UIPageAreaStateMachine.instance:IsCurrentAreaByModule("modulePetBoxInfo", "AreaPetInfo")
  self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(groupName, "AreaPetInfo", dispatchEvent)
end

function this:setInputActionBindEnable(bEnable)
  if self.bindComponents.UIInputActionBinding then
    self.bindComponents.UIInputActionBinding.enabled = bEnable
  end
  if self.bindComponents.UINavigationBinding then
    self.bindComponents.UINavigationBinding.enabled = bEnable
  end
  if self.modules.modulePetBoxName then
    if self.modules.modulePetBoxName.bindComponents.UIInputActionBinding then
      self.modules.modulePetBoxName.bindComponents.UIInputActionBinding.enabled = bEnable
    end
    if self.modules.modulePetBoxName.bindComponents.UINavigationBinding then
      self.modules.modulePetBoxName.bindComponents.UINavigationBinding.enabled = bEnable
    end
  end
end

return this
