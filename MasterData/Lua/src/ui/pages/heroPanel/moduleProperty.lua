local this = class("moduleProperty", require("ui.pages.HeroPanel.moduleHeroBase"))
local PetPropertyHoverController = require("ui.modulePages.unit.petPropertyHoverController")
local uiTopBarTpl = L_GameTpl:getUiTopBarTpl()
local _fightProhibitTbl = L_GameTpl:getFightProhibitTpl()
local PetLongPressTime = 0.4

function this.bind()
  return {
    go_pet = false,
    isOn_hasPet = false,
    module_pixelIcon = {
      moduleName = "pages/pet/modulePetPixelIcon"
    },
    txt_petLevel = nil,
    txt_petName = nil,
    toggleModuleBar = {
      type = "toggleModule",
      heroTotalProperty = {
        assetName = "UI/Pages/HeroPanel/Prop/heroTotalProperty",
        moduleName = "pages/heroPanel/property/heroTotalProperty",
        autoHideOthers = false
      },
      heroModuleLevelUp = {
        assetName = "UI/Pages/HeroPanel/Prop/heroModuleLevelUp",
        moduleName = "pages/heroPanel/property/heroModuleLevelUp",
        autoHideOthers = false
      }
    },
    toggleModuleName = "",
    txt_petFavorLv = "",
    txt_heroGrade = "",
    txt_curHeroGrade = "",
    go_petFavor = false,
    module_formationPetProperty = {
      type = "toggleModule",
      moduleFormationPetProperty = {
        assetName = "UI/pages/Formation/moduleFormationPetPropertyNew",
        moduleName = "pages/formation/formationModule/moduleFormationPetProperty"
      }
    },
    module_formationPetPropertyName = ""
  }
end

function this.methods()
  return {
    onPointEnter_pet = function(self)
      if self._petPropertyHoverController then
        self._petPropertyHoverController:onSourceEnter()
      end
    end,
    onPointExit_pet = function(self)
      if self._petPropertyHoverController then
        self._petPropertyHoverController:onSourceExit()
      end
    end,
    onDown_pet = function(self)
      if not L_DeviceTpl:getIsMobile() then
        return
      end
      if math.isEmpty(self._petGuid) then
        return
      end
      self._skipPetClick = false
      if self._petLongPressTimer then
        Timer.remove(self._petLongPressTimer)
      end
      self._petLongPressTimer = Timer.once(PetLongPressTime, function()
        self._petLongPressTimer = nil
        if not self.isBind then
          return
        end
        self._skipPetClick = true
        self:showPetPropertyModule()
      end, self)
    end,
    onUp_pet = function(self)
      if not L_DeviceTpl:getIsMobile() then
        return
      end
      if self._petLongPressTimer then
        Timer.remove(self._petLongPressTimer)
        self._petLongPressTimer = nil
      end
    end,
    onClick_pet = function(self)
      self:onClickPet()
    end,
    onClick_name = function(self)
      self:onClickPet()
    end,
    onClick_petFavor = function(self)
      self:onClickPetFavor()
    end,
    onClick_petLevel = function(self)
      self:onClickPetFavor()
    end,
    onClick_heroGrade = function(self)
      if not self:checkCanShowGrade() then
        return
      end
      self.parent:on_BottomFuncSelChange(L_Const.heroModuleType.Grade)
    end
  }
end

function this:onClickPet()
  if self._skipPetClick then
    self._skipPetClick = false
    return
  end
  if L_BattleDataManager:checkPlayerBattle() then
    L_FlyMsgManager:showNormalMsg(L_BattleDataManager:getBattleBlockTips(L_Const.BattleBlockType.FormationSetting))
    return
  end
  if L_FormationManager:getIsTrailFormation(L_FormationManager:getCurFormationType()) and not L_WorldManager:getCurModule() == C_EWorldType.Prologue or AzurWorld.DungeonMgr:CheckIsDungeonScene() then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_pageFormationMain_01"))
    return
  end
  if not math.isEmpty(self.heroGuid) then
    local hasSync, syncBlock = AzurWorld.service.entity:TryGetEntitySyncBlock(self.heroGuid)
    if hasSync then
      local hasHp, hp = syncBlock:GetHp()
      if hasHp and hp <= 0 then
        L_FlyMsgManager:showNormalMsgByKey("common_jump_failure_tips")
        return
      end
    end
  end
  L_UI:open("pageWearPet", {
    heroGuid = self.heroGuid,
    failure_jump = self:GetSourceLuaPageOptions("failure_jump")
  })
end

function this:onClickPetFavor()
  if not math.isEmpty(self._petGuid) then
    L_PetStore:setCurSelectPetId(self._petGuid)
  end
  L_UI:open("pagePetBox", {
    defaultPetGuid = self._petGuid
  })
end

function this:checkCanShowGrade()
  if AzurWorld.DungeonMgr:CheckIsDungeonScene() then
    return false
  end
  local systemId = L_SystemConst.enum.heroGrade
  local result = not L_SystemBreakManager:checkBanSystemAndTip(systemId) and C_IntegrateMgr.SystemUnlockModule:CheckAndTip(systemId)
  if not result then
    return false
  end
  if self.parent:isHeroTimelineLoading() then
    return false
  end
  if C_BattleManager.IsInBattle(C_EntityManager.MainPlayer) then
    local cfg = _fightProhibitTbl:getTplById(1028)
    L_FlyMsgManager:showNormalMsg(_fightProhibitTbl:getBlockTips(cfg))
    return false
  end
  return true
end

function this:created(...)
  this.super.created(self, ...)
end

function this:open()
  self.bindComponents.switchAnimator.keepAnimatorStateOnDisable = true
  self.bind.txt_heroGrade = L_WordsTpl:getValue("ui_hero_dec_03")
  self.isLevelUp = false
  L_AudioUtil.playSound("Play_SFX_System_UI_General_Frame_Open")
  self:refreshHeroProperty()
  self._ESyncHeroServerDataHandler = handler(self, self.onEvent_refreshHero)
  AzurWorld.heroMgr:RegisterEvent(C_EHeroEvent.ESyncHeroServerData, self._ESyncHeroServerDataHandler)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPet, self.onRefreshPet, self, nil, 0)
  self:onOpenForGamepad()
  self:initPetPropertyHover()
end

function this:close()
  self:onCloseForGamepad()
  AzurWorld.heroMgr:UnregisterEvent(C_EHeroEvent.ESyncHeroServerData, self._ESyncHeroServerDataHandler)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPet, self.onRefreshPet)
  self:disposePetPropertyHover()
  if self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false)
    self._petPropertyModule = nil
  end
end

function this:onEvent_refreshHero(enum, varList)
  local hero = varList:GetObject(0)
  if L_HeroStore:getIsPlayLevelAnim() then
    return
  end
  if L_HeroStore:getHeroGuid(hero) ~= self.heroGuid then
    return
  end
  self:refreshHeroProperty()
end

function this:setCommonTop(bool)
  self.parent:setCommonTop(bool)
end

function this:onClickLevelUp()
  if self:isPreviewMode() then
    return
  end
  if self.isLevelUp or self.parent:isHeroTimelineLoading() or self.parent.canChangeHero and not self.parent:canChangeHero() then
    return
  end
  L_ProfilerUtil.BeginSample("lua perfHeroLvUp onClickLevelUp")
  self.parent:setDownBg(false)
  self.parent:refreshCanChangeHero(false)
  self.isLevelUp = true
  
  local function cb()
    self.modules.toggleModuleBar[self.bind.toggleModuleName]:onOpenExp()
    local tpl_uiTopBar = uiTopBarTpl:getTplByPageName(self.parent.pageName)
    local name = uiTopBarTpl:getBackTxt(tpl_uiTopBar, 2)
    local resource = uiTopBarTpl:getResourceBar(tpl_uiTopBar, 2)
    local tb = L_LuaToCSharpUtil.parseLuaCfgList(resource)
    C_IntegrateMgr.TopBarModule:Lua_SetResourcesByResList(tb)
    self.parent:setCommonTopData(handler(self, self.onExitLevelUp), name)
  end
  
  self:refreshHeroProperty(cb)
  L_ProfilerUtil.EndSample()
end

function this:onExitLevelUp()
  L_ProfilerUtil.BeginSample("lua perfHeroLvUp onExitLevelUp")
  self.parent:setDownBg(true)
  self.parent:refreshCanChangeHero(true)
  self.isLevelUp = false
  
  local function cb()
    local tpl_uiTopBar = uiTopBarTpl:getTplByPageName(self.parent.pageName)
    local resource = uiTopBarTpl:getResourceBar(tpl_uiTopBar)
    local tb = L_LuaToCSharpUtil.parseLuaCfgList(resource)
    C_IntegrateMgr.TopBarModule:Lua_SetResourcesByResList(tb)
  end
  
  local levelUpModule = self.modules.toggleModuleBar[self.bind.toggleModuleName]
  if levelUpModule and levelUpModule.onCloseExpBtn then
    levelUpModule:onCloseExpBtn()
  end
  self:refreshHeroProperty(cb)
  L_ProfilerUtil.EndSample()
end

function this:refreshHeroProperty(cb)
  L_ProfilerUtil.BeginSample("lua perfHeroLvUp moduleProperty.refreshHeroProperty")
  local modeController = self:getModeController()
  self.heroGuid = modeController:getSelectGuid()
  self.heroConfigId = modeController:getSelectConfigId()
  local isLevelUp = self:checkIsLevelUp()
  local toggleModuleName = self.bind.toggleModuleName
  local playAnim = false
  local animName = ""
  if toggleModuleName == "heroTotalProperty" and isLevelUp then
    playAnim = true
    animName = "ToLevelUp"
  end
  if toggleModuleName == "heroModuleLevelUp" and not isLevelUp then
    playAnim = true
    animName = "ToTotal"
  end
  
  local function animFinish()
    local curModule = self.modules.toggleModuleBar[self.bind.toggleModuleName]
    if isLevelUp then
      curModule:refreshHeroProperty()
    else
      curModule:skillListSet()
      curModule:refreshHeroProperty()
    end
  end
  
  if playAnim then
    if isLevelUp then
      self.bind.toggleModuleName = "heroModuleLevelUp"
    else
      self.bind.toggleModuleName = "heroTotalProperty"
    end
    self.bindComponents.switchAnimator:SetTrigger(animName)
    if cb then
      cb()
    end
    Timer.once(0.24, function()
      L_ProfilerUtil.BeginSample("lua perfHeroLvUp HideNonCurrentModules")
      self.bindComponents.toggleModule:HideNonCurrentModules(false)
      L_ProfilerUtil.EndSample()
    end, self)
  elseif isLevelUp then
    self.bind.toggleModuleName = "heroModuleLevelUp"
  else
    self.bind.toggleModuleName = "heroTotalProperty"
  end
  animFinish()
  self:initPetInfo()
  if not playAnim and cb then
    cb()
  end
  L_ProfilerUtil.EndSample()
end

function this:checkIsLevelUp()
  return self.isLevelUp
end

function this:onTopBarRefresh()
  if not self:checkIsLevelUp() then
    return
  end
  local tpl_uiTopBar = uiTopBarTpl:getTplByPageName(self.parent.pageName)
  local resource = uiTopBarTpl:getResourceBar(tpl_uiTopBar, 2)
  local tb = L_LuaToCSharpUtil.parseLuaCfgList(resource)
  C_IntegrateMgr.TopBarModule:Lua_SetResourcesByResList(tb)
end

function this:initPage(params)
  this.super.initPage(self)
  self.isLevelUp = false
  if params == nil then
    params = {hide_pet = false}
  end
  self.hide_pet = params.hide_pet
  self:refreshHeroProperty()
  if params.openLevelUp then
    self:onClickLevelUp()
  end
  self:show()
end

function this:setAnimationState(bShow)
  self.bindComponents.switchAnimator:SetBool("Show", bShow)
end

function this:playTotalPreviewAnimation(isMax)
  if self:isPreviewMode() then
    self.modules.toggleModuleBar[self.bind.toggleModuleName]:playTotalPreviewAnimation(isMax)
  end
end

function this:getTimelineState()
  return L_Const.heroTimelineState.Detail
end

function this:lvUpBtnAndAdvanceBtnObj(bool1)
  local isPreview = self:isPreviewMode()
  self.bind.lvUpBtn = bool1 and not isPreview
end

function this:initPetInfo()
  self.bind.go_pet = not self:checkIsLevelUp() and not self:isPreviewMode() and not self.hide_pet
  if self.bind.go_pet then
    local hero = L_HeroStore:getHero(self.heroGuid)
    self._petGuid = L_HeroStore:getHeroPetGuid(hero)
    local isEquipped = not math.isEmpty(self._petGuid)
    self.bind.isOn_hasPet = isEquipped
    if isEquipped then
      local pet = L_PetStore:getPetItem(self._petGuid)
      self.modules.module_pixelIcon:setGuid(self._petGuid, true)
      self.modules.module_pixelIcon:_DoPlayGift()
      self.bind.txt_petLevel = tostring(pet.lv)
      self.bind.txt_petName = pet.pet_name
      local result = C_IntegrateMgr.SystemUnlockModule:getSystemIsOpen(L_SystemConst.enum.petFavor)
      self.bind.go_petFavor = result
      if result then
        self.bind.txt_petFavorLv = tostring(pet:petFavorLv())
      end
    end
  end
  self.parent:refreshGamepadBottomIcon()
end

function this:onRefreshPet()
  self:initPetInfo()
end

function this:playSwitchAnimator(name)
  if self.bindComponents and self.bindComponents.switchAnimator then
    self.bindComponents.switchAnimator:SetTrigger(name)
  end
end

function this:show(options)
  L_HeroManager:curModuleChanged(L_Const.heroModuleType.Property, true)
end

function this:hide(options)
  if self._petLongPressTimer then
    Timer.remove(self._petLongPressTimer)
    self._petLongPressTimer = nil
  end
  self._skipPetClick = false
  self:hidePetPropertyModule()
  L_HeroManager:curModuleChanged(L_Const.heroModuleType.Property, false)
end

function this:showPetPropertyModule()
  if not self._petPropertyModule then
    self.bind.module_formationPetPropertyName = "moduleFormationPetProperty"
    local petPropertyModule = self.modules.module_formationPetProperty.moduleFormationPetProperty
    self._petPropertyModule = petPropertyModule
    local isMobile = L_DeviceTpl:getIsMobile()
    petPropertyModule:setInteractionMode(isMobile and petPropertyModule.InteractionMode.Click or petPropertyModule.InteractionMode.Hover)
    petPropertyModule:setClickBlankCloseEnabled(isMobile)
    petPropertyModule:openDetailBtn()
    petPropertyModule.forceDetailExpandRight = true
    petPropertyModule.bind.arrowActive = false
    petPropertyModule.bind.icon_arrowLeft = true
    petPropertyModule.bind.go_currentTab = false
    local pos = L_DeviceTpl:getIsPc() and L_Vector3.new(61.4, -44.2, 0) or L_Vector3.new(9.6, -116.3, 0)
    petPropertyModule.bind.localPosition_propertyModule = pos
    petPropertyModule:setCallbacks({
      hideInfoCallback = handler(self, self.onHidePetProperty),
      showBattleSkillDetailCallback = handler(self, self.onShowPetPropertyDetail),
      switchPetSkillTagInfoCallback = handler(self, self.onSwitchPetSkillTagInfo),
      hoverAreaChangedCallback = handler(self, self.onPetPropertyHoverAreaChanged)
    })
  end
  self._petPropertyModule:showModuleInfo(true, self._petGuid, false, nil, true)
  if self._petPropertyHoverController then
    self._petPropertyHoverController:refreshOpenTipBubble()
  end
  if not C_InputManager.IsEnableGamePad then
    self:switchAreaToKibo()
  end
end

function this:onPetPropertyHoverAreaChanged()
  if self._petPropertyHoverController then
    self._petPropertyHoverController:onHoverAreaChanged()
  end
end

function this:hidePetPropertyModule()
  if self._petPropertyHoverController then
    self._petPropertyHoverController:stop()
  end
  if self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false)
  end
  if not C_InputManager.IsEnableGamePad and not L_UI:checkPageOpen("pageProperty") and self.isShow then
    C_UIPageAreaStateMachine.instance:RequireSwitchArea(self.parent.pageName, L_Const.heroPageGamepadAreaName.kibo, false, -1, -1, true)
  end
end

function this:initPetPropertyHover()
  self._petPropertyHoverController = PetPropertyHoverController.new(self, {
    getSourceRects = function()
      return {
        self.bindComponents.rect_pet
      }
    end,
    getPropertyModules = function()
      return self._petPropertyModule and {
        self._petPropertyModule
      } or {}
    end,
    canShow = function()
      return not math.isEmpty(self._petGuid)
    end,
    showProperty = function()
      self:showPetPropertyModule()
    end,
    hideProperty = function()
      self:hidePetPropertyModule()
    end
  })
end

function this:disposePetPropertyHover()
  if self._petPropertyHoverController then
    self._petPropertyHoverController:dispose()
    self._petPropertyHoverController = nil
  end
end

function this:onOpenForGamepad()
  self.onGamepadAreaToFormatHandler = handler(self, self.onGamepadAreaToFormat)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.parent.pageName, L_Const.heroPageGamepadAreaName.kibo, C_InputManager_KeyType.EGamepadUI_TouchPad, self.onGamepadAreaToFormatHandler)
end

function this:onCloseForGamepad()
  if self.onGamepadAreaToFormatHandler then
    C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.parent.pageName, L_Const.heroPageGamepadAreaName.kibo, C_InputManager_KeyType.EGamepadUI_TouchPad, self.onGamepadAreaToFormatHandler)
    self.onGamepadAreaToFormatHandler = nil
  end
  if self._petPropertyModule then
    self._petPropertyModule:clearCallbacks()
  end
end

function this:onGamepadAreaToFormat()
  if not self.isShow then
    return
  end
  C_UIPageAreaStateMachine.instance:RequireSwitchArea(self.parent.pageName, L_Const.heroPageGamepadAreaName.format, self.parent:matchArea(L_Const.heroPageGamepadAreaName.kibo), 0)
  self:refreshGamepadBottom(L_Const.heroPageGamepadGroupName.selectOffset, L_Const.heroPageGamepadAreaName.format)
end

function this:switchAreaToKibo()
  if C_InputManager.IsEnableGamePad then
    if not self._petPropertyModule or not self._petPropertyModule:isShowModuleInfo() then
      self:showPetPropertyModule()
    end
    self:onGamepadAreaToFormat()
    return
  end
  C_UIPageAreaStateMachine.instance:RequireSwitchArea(self.parent.pageName, L_Const.heroPageGamepadAreaName.kibo)
  self:refreshGamepadBottom(L_Const.heroPageGamepadGroupName.detailOffset, L_Const.heroPageGamepadAreaName.kibo)
end

function this:replaceGamepadArea(isPush)
  if isPush then
    C_UIPageAreaStateMachine.instance:RequireSwitchArea(self.parent.pageName, L_Const.heroPageGamepadAreaName.formatTip)
    self:refreshGamepadBottom(L_Const.heroPageGamepadGroupName.selectOffset, L_Const.heroPageGamepadAreaName.formatTip)
  elseif not C_InputManager.IsEnableGamePad then
    C_UIPageAreaStateMachine.instance:Pop()
  end
end

function this:hasPetEquip()
  return self.bind.go_pet and self.bind.isOn_hasPet
end

function this:onHidePetProperty()
  self:replaceGamepadArea(false)
end

function this:onShowPetPropertyDetail()
  self:replaceGamepadArea(true)
end

function this:onSwitchPetSkillTagInfo()
  self:replaceGamepadArea(true)
end

function this:gamepadEsc()
  if self.parent:matchArea(L_Const.heroPageGamepadAreaName.kibo) or self.parent:matchArea(L_Const.heroPageGamepadAreaName.format) then
    self:hidePetPropertyModule()
  elseif self.parent:matchArea(L_Const.heroPageGamepadAreaName.formatTip) then
    local petPropertyModule = self._petPropertyModule
    if petPropertyModule then
      petPropertyModule:HideBattleSkillDetail()
      petPropertyModule:closeGeneSkillTip()
      petPropertyModule:HidePetSkillTagInfo()
    end
  end
  return false
end

function this:refreshGamepadBottom(group, area)
  local uiIABinding = self.bindComponents.UIInputActionBinding
  if uiIABinding then
    uiIABinding:SetBottomCutsGroupInitName(group, area, true)
  end
end

return this
