local this = class("pageHero", G_UIPageBase)
local C_MemoryCachePolicy = CS.Azur.Perf.MemoryCachePolicy
local _heroTpl = L_GameTpl:getHeroTpl()
local _systemUnlockTpl = L_GameTpl:getSystemUnlockTpl()
local _fightProhibitTbl = L_GameTpl:getFightProhibitTpl()
local C_HERO_TIMELINE_MODULE = CS.Azur.Gameplay.Timeline.HeroTimelineModule
local MODULE_SYSTEM = {
  [L_Const.heroModuleType.Talent] = L_SystemConst.enum.heroTalent,
  [L_Const.heroModuleType.SoulEssence] = L_SystemConst.enum.soulEssence,
  [L_Const.heroModuleType.Accessory] = L_SystemConst.enum.accessory,
  [L_Const.heroModuleType.Data] = L_SystemConst.enum.heroData,
  [L_Const.heroModuleType.Grade] = L_SystemConst.enum.heroGrade
}
local PageHeroMap = {
  [L_Const.heroModuleType.Property] = {
    name = "moduleProperty",
    ToggleName = "togglePropertyActive",
    moduleShowRing = true
  },
  [L_Const.heroModuleType.Talent] = {
    name = "talentModule",
    ToggleName = "toggleTalentActive",
    moduleShowRing = false
  },
  [L_Const.heroModuleType.Accessory] = {
    name = "moduleAccessory",
    ToggleName = "toggleAccessoryActive",
    moduleShowRing = false
  },
  [L_Const.heroModuleType.Data] = {
    name = "dataModule",
    ToggleName = "toggleDataActive",
    moduleShowRing = true
  },
  [L_Const.heroModuleType.Grade] = {
    name = "moduleGrade",
    ToggleName = "toggleGradeActive",
    moduleShowRing = false
  }
}
local heroModuleTypeList = {
  L_Const.heroModuleType.Property,
  L_Const.heroModuleType.Talent,
  L_Const.heroModuleType.Star,
  L_Const.heroModuleType.SoulEssence,
  L_Const.heroModuleType.Accessory,
  L_Const.heroModuleType.FormationPet,
  L_Const.heroModuleType.Grade,
  L_Const.heroModuleType.Data,
  L_Const.heroModuleType.Present
}
local gamepadTabAreas = {
  L_Const.heroPageGamepadAreaName.head,
  L_Const.heroPageGamepadAreaName.detail,
  L_Const.heroPageGamepadAreaName.dataToggle,
  L_Const.heroPageGamepadAreaName.dataPanelStory,
  L_Const.heroPageGamepadAreaName.dataPanelVoice,
  L_Const.heroPageGamepadAreaName.dataPanelDrama,
  L_Const.heroPageGamepadAreaName.rightHeroGrade
}
local gamepadR3LongAreas = {
  L_Const.heroPageGamepadAreaName.head,
  L_Const.heroPageGamepadAreaName.detail
}

function this.bind()
  return {
    goAniRoot = true,
    go_board = true,
    toggleInfo = 0,
    downBg = true,
    mask = false,
    togglePropertyActive = true,
    toggleSkillActive = false,
    toggleStarActivee = true,
    toggleTalentActive = true,
    toggleAccessoryActive = true,
    toggleDataActive = true,
    toggleGradeActive = true,
    togglePetActive = false,
    previewLevelToggles = false,
    toggleModuleBar = {
      type = "toggleModule",
      moduleProperty = {
        assetName = "UI/Pages/heroPanel/moduleProperty",
        moduleName = "pages/heroPanel/moduleProperty"
      },
      skillModule = {
        assetName = "UI/Pages/heroPanel/moduleHeroSkill",
        moduleName = "pages/heroPanel/skill/moduleSkill"
      },
      talentModule = {
        assetName = "UI/Pages/heroPanel/moduleHeroTalent",
        moduleName = "pages/heroPanel/talent/moduleHeroTalent"
      },
      moduleAccessory = {
        assetName = "UI/Pages/heroPanel/moduleHeroAccessory",
        moduleName = "pages/heroPanel/accessory/moduleAccessory"
      },
      dataModule = {
        assetName = "UI/Pages/heroPanel/moduleHeroData",
        moduleName = "pages/heroPanel/moduleHeroData"
      },
      moduleGrade = {
        assetName = "UI/Pages/heroPanel/moduleHeroGrade",
        moduleName = "pages/heroPanel/moduleHeroGrade"
      }
    },
    toggleModuleName = "",
    listHeroHeads = {
      moduleName = "modulePages/cellHeroHeadItemCircle"
    },
    lastAndNext = true,
    ringActive = true,
    lockActive = false,
    modulesActive = true,
    txt_Property = "",
    txt_Talent = "",
    txt_Star = "",
    txt_Jewelry = "",
    txt_Data = "",
    txt_UnProperty = "",
    txt_UnTalent = "",
    txt_UnStar = "",
    txt_UnJewelry = "",
    txt_UnData = "",
    txt_CheckProperty = "",
    txt_CheckTalent = "",
    txt_CheckStar = "",
    txt_CheckJewelry = "",
    txt_CheckData = "",
    img_Property = "UI/Page/BSCommon/tex_herodetail_icon_sp.png",
    img_Talent = "UI/Page/BSCommon/tex_herodetail_icon_gift.png",
    img_Accessory = "UI/Page/BSCommon/tex_herodetail_icon_accessory.png",
    img_Data = "UI/Page/BSCommon/tex_herodetail_icon_data.png",
    img_Grade = "UI/Page/BSCommon/tex_herodetail_icon_detail.png",
    active_heroPropertyPageToggle = false,
    go_gamepad_L1 = false,
    go_gamepad_R1 = false
  }
end

function this.methods()
  return {
    btnProperty = function(self)
      self:on_BottomFuncSelChange(L_Const.heroModuleType.Property)
    end,
    btnAccessory = function(self)
      self:on_BottomFuncSelChange(L_Const.heroModuleType.Accessory)
    end,
    btnData = function(self)
      self:on_BottomFuncSelChange(L_Const.heroModuleType.Data)
    end,
    btnGrade = function(self)
      self:on_BottomFuncSelChange(L_Const.heroModuleType.Grade)
    end,
    btnSkill = function(self)
      self:on_BottomFuncSelChange(L_Const.heroModuleType.Skill)
    end,
    btnTalent = function(self)
      self:on_BottomFuncSelChange(L_Const.heroModuleType.Talent)
    end,
    btnFormationPet = function(self)
      self:on_BottomFuncSelChange(L_Const.heroModuleType.FormationPet)
    end,
    togglePreviewOrigin = function(self)
      self:onTogglePreviewChange(false)
    end,
    togglePreviewMax = function(self)
      self:onTogglePreviewChange(true)
    end,
    listHeroHeads = {
      onClick = function(self, bind)
        if self.modeController:getSelectGuid() == bind.id or self:isHeroTimelineLoading() then
          return
        end
        if not self:canChangeHero() then
          return
        end
        self.modeController:setSelectGuid(bind.id)
        local bShow, dataModule = self:getModuleAndcheckShow(L_Const.heroModuleType.Data)
        if bShow then
          dataModule:clearToggleAreaSelect()
          C_UIPageAreaStateMachine.instance:ClearPrevSelectable(self.pageName, L_Const.heroPageGamepadAreaName.dataToggle)
        end
        if not C_InputManager.IsEnableGamePad and self:matchArea(L_Const.heroPageGamepadAreaName.head) then
          local uiNavBinding = self.bindComponents.UINavigationBinding
          if uiNavBinding then
            uiNavBinding:TrySetCurrentSelectableObj(bind.selectedBtn)
          end
        end
      end,
      onClick_scale = function(self, bind)
        self.methods.listHeroHeads.onClick(self, bind)
      end,
      onSelect_scale = function(self, bind)
        self:refreshGamepadBottomIcon()
      end
    },
    btn_heroPropertyPageToggle = function(self)
      if L_UI:checkPageShown("pageHeroProperty") then
        L_UI:close("pageHeroProperty")
      end
    end
  }
end

function this:check(options, callback)
  if (not options or not options.ignoreProxyType) and AzurWorld.DungeonMgr:CheckIsDungeonScene() then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_cannot_goscene"))
    callback(false)
    return
  end
  local result = C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.hero)
  if not result then
    callback(false)
    return
  end
  if AzurWorld.FunctionModuleForbidMgr:CheckIsFunctionModuleForbid(C_EForbidModuleType.OpenHeroPage, true) then
    callback(false)
    return
  end
  if L_PlayerManager:inKiBoTransformMainControl() then
    callback(false)
    return
  end
  callback(true)
end

function this:created(...)
  this.super.created(self, ...)
  self.modeController = nil
  self.heroGuidList = {}
  local options = self.options or {}
  if options.jumpParams then
    options.selectModuleType = options.jumpParams[1]
  end
  self.options = options
  self.currentModuleType = options.selectModuleType == nil and "Property" or options.selectModuleType
  self:initModeController(options)
  self.heroGuidList = options.heroIdList or self:getAllHeroList()
  self._heroId2FormationData = self:getFormationData()
  self:sortHeroGuidList()
  local selectHeroGuid = options.heroId or L_FormationStore:getControl(L_FormationConst.FormationType.world)
  local hero = L_HeroStore:getHero(selectHeroGuid)
  if L_HeroStore:getIsTrail(hero) then
    selectHeroGuid = nil
    local posData = L_FormationStore:getFormationPosData(L_FormationManager:getCurFormationType())
    for i, v in ipairs(posData) do
      if not math.isEmpty(v) then
        local hero_temp = L_HeroStore:getHero(v)
        if not L_HeroStore:getIsTrail(hero_temp) then
          selectHeroGuid = v
          break
        end
      end
    end
  end
  selectHeroGuid = selectHeroGuid or self.heroGuidList[1]
  if options and options.heroIdList then
    selectHeroGuid = options.heroIdList[1]
  end
  if options.callBack then
    self.callBack = options.callBack
  end
  self.modeController:setSelectGuid(selectHeroGuid, true)
  self.heroIndex = self:getHeroIndex()
  self._ESyncHeroServerDataHandler = handler(self, self.onEvent_refreshHero)
  AzurWorld.heroMgr:RegisterEvent(C_EHeroEvent.ESyncHeroServerData, self._ESyncHeroServerDataHandler)
  L_HeroStore:listenCallFunc(L_HeroStore.event.setCurHeroGuid, self.onEvent_setCurHeroID, self)
  L_PlayerStore:listenCallFunc(L_PlayerStore.event.refreshModAvatar, self.onEvent_refreshAvatar, self)
  L_PlayerStore:listenCallFunc(L_PlayerStore.event.refreshHeroListAndToggleModuleShowState, self.setBgToggles, self)
  L_HeroManager:addListener(L_HeroManager.event.showHeroSelection, self.onShowHeroSelection, self)
  L_UI:addListener(L_UI.pageEvent.closed, self.onEvent_closePage, self)
  L_UI:addListener(L_UI.pageEvent.opened, self.onEvent_showPage, self)
  self.skipHeroVoiceOnShow = false
  self._ERefreshHeroHandler = handler(self, self.RefreshHero)
  AzurWorld.heroMgr:RegisterEvent(C_EHeroEvent.ERefreshMainPlayer, self._ERefreshHeroHandler)
  self.onEvent_HeroClothChangeHandle = self.onEvent_HeroClothChangeHandle or L_CommonUtil.handle(self.onEvent_HeroClothChange, self)
  C_WorldEvent.instance:Listen(C_EWorldEvent.HeroClothChange, self.onEvent_HeroClothChangeHandle)
  self.onEvent_HeroNumChangeHandle = self.onEvent_HeroNumChangeHandle or L_CommonUtil.handle(self.refreshOwnedHeroList, self)
  C_WorldEvent.instance:Listen(C_EWorldEvent.HeroNumChange, self.onEvent_HeroNumChangeHandle)
end

function this:preOpen(options)
  options = options or {}
  self.options = options
  self:applyCameraCut()
  self.bind.goAniRoot = true
  self.preOpenInit = true
  self.coverCleanLv = C_MemoryCachePolicy.sceneCoverCleanLv
  if self.coverCleanLv == nil or self.coverCleanLv < 1 then
    self.coverCleanLv = 1
  end
  self.lastTimelineState = L_Const.heroTimelineState.None
  self:setDownBg(true)
  self:refreshModuleTypeArea()
  self:initSystem()
  self:initTogglesRed()
  self:initHeroLock()
  if L_DeviceTpl:getIsPc() then
    self:setShortcutGuidePCActive(true)
  end
  self.bind.txt_Property = L_WordsTpl:getValue("ui_hero_dec_01")
  self.bind.txt_Talent = L_WordsTpl:getValue("ui_hero_dec_02")
  self.bind.txt_Star = L_WordsTpl:getValue("ui_hero_dec_03")
  self.bind.txt_Jewelry = L_WordsTpl:getValue("ui_hero_dec_04")
  self.bind.txt_Data = L_WordsTpl:getValue("ui_hero_dec_05")
  self.bind.txt_UnProperty = L_WordsTpl:getValue("ui_hero_dec_01")
  self.bind.txt_UnTalent = L_WordsTpl:getValue("ui_hero_dec_02")
  self.bind.txt_UnStar = L_WordsTpl:getValue("ui_hero_dec_03")
  self.bind.txt_UnJewelry = L_WordsTpl:getValue("ui_hero_dec_04")
  self.bind.txt_UnData = L_WordsTpl:getValue("ui_hero_dec_05")
  self.bind.txt_CheckProperty = L_WordsTpl:getValue("ui_hero_dec_01")
  self.bind.txt_CheckTalent = L_WordsTpl:getValue("ui_hero_dec_02")
  self.bind.txt_CheckStar = L_WordsTpl:getValue("ui_hero_dec_03")
  self.bind.txt_CheckJewelry = L_WordsTpl:getValue("ui_hero_dec_04")
  self.bind.txt_CheckData = L_WordsTpl:getValue("ui_hero_dec_05")
  if options.jumpParams then
    options.selectModuleType = options.jumpParams[1]
  end
  if options.clearStackOnGoToNextStack then
    self.hide_pet = true
  else
    self.hide_pet = false
  end
  self.curSelectButton = nil
  if not self.modeController:isPreviewMode() then
    self:populateHeroList()
  end
  self:initRightModule(options)
  if self.csharpPage ~= nil then
    C_UISceneManager.SetSceneVisible()
    C_UISceneManager.SetUISceneEntryType(C_EUISceneType.Hero)
    self:initHeroTimeline(function()
      local inputBinding = self.bindComponents.UIInputActionBinding
      if L_CommonUtil.isValid(inputBinding) then
        if not self.onUIIABindingInitHandler then
          self.isInit = false
          self.onUIIABindingInitHandler = handler(self, self.onUIIABindingInitFinished)
          inputBinding:OnInitFinished("+", self.onUIIABindingInitHandler)
        end
        inputBinding:ResetData()
      end
      C_UIMgr.CloseCutin()
    end)
  end
  self.bind.modulesActive = false
  self.bind.lastAndNext = false
  local curModule = self.modules.toggleModuleBar[self.bind.toggleModuleName]
  if curModule ~= nil and curModule.setNeedHide then
    curModule:setNeedHide()
  end
end

function this:open(options)
  self:refreshCanChangeHero(true)
  self.bind.modulesActive = true
  if self.bind.toggleModuleName == PageHeroMap[L_Const.heroModuleType.Talent].name then
    local curModule = self.modules.toggleModuleBar[self.bind.toggleModuleName]
    if curModule ~= nil then
      curModule:refreshTalentReward()
      curModule:playEnterAni()
    end
  end
  self:onOpenForGamepad()
end

function this:show()
  self:applyCameraCut()
  local wasHidden = self.heroTimelineHidden == true
  self.heroTimelineHidden = false
  if self.heroTimeline then
    self.heroTimeline:SetVisible(true, false)
    if wasHidden and self.heroTimeline:IsTimelineReady() and self.pendingHeroTimeline == nil then
      self.heroTimeline:ClearPlayback()
      self.heroTimeline:PlayState(self:getTimelineStateAndShowHero(), false)
    end
  end
  C_UISceneManager.SetSceneVisible()
  C_UISceneManager.SetUISceneEntryType(C_EUISceneType.Hero)
  self.bind.goAniRoot = true
  self.preOpenInit = false
  self:onShowForGamepad()
  if self.skipHeroVoiceOnShow then
    self.skipHeroVoiceOnShow = false
    return
  end
  self:playHeroVoice(self.modeController:getSelectConfigId(), self.currentModuleType)
end

function this:hide()
  self.heroTimelineHidden = true
  if self.heroTimeline then
    self.heroTimeline:SetVisible(false, false)
  end
  if self.pendingHeroTimeline then
    self.pendingHeroTimeline:SetVisible(false, false)
  end
  self:removeCameraCut()
  C_UISceneManager.SetSceneVisible()
end

function this:applyCameraCut()
  if not self.cameraCutBrain then
    self.cameraCutBrain = C_CameraManager.GetMainCameraBrain()
    self.cameraCutHandler = handler(self, self.cutActiveCameraBlend)
    self.cameraCutBrain.m_CameraActivatedEvent:AddListener(self.cameraCutHandler)
  end
  self:cutActiveCameraBlend()
end

function this:cutActiveCameraBlend()
  local blend = self.cameraCutBrain.ActiveBlend
  if blend then
    blend.Duration = 0
    self.cameraCutBrain.ActiveBlend = nil
  end
end

function this:removeCameraCut()
  if not self.cameraCutBrain then
    return
  end
  self.cameraCutBrain.m_CameraActivatedEvent:RemoveListener(self.cameraCutHandler)
  self.cameraCutBrain = nil
  self.cameraCutHandler = nil
end

function this:close(options)
  self.skipHeroVoiceOnShow = false
  self:removeCameraCut()
  this.super.close(self, options)
  if self.callBack then
    self.callBack()
  end
  if L_DeviceTpl:getIsPc() then
    self:setShortcutGuidePCActive(false)
  end
  self:destroyHeroTimeline()
  L_HeroVoiceManager:stopHeroVoice()
  self:destroyAllLocker()
  AzurWorld.heroMgr:UnregisterEvent(C_EHeroEvent.ESyncHeroServerData, self._ESyncHeroServerDataHandler)
  AzurWorld.heroMgr:UnregisterEvent(C_EHeroEvent.ERefreshMainPlayer, self._ERefreshHeroHandler)
  L_HeroStore:unListenCallFunc(L_HeroStore.event.setCurHeroGuid, self.onEvent_setCurHeroID)
  L_PlayerStore:unListenCallFunc(L_PlayerStore.event.refreshModAvatar, self.onEvent_refreshAvatar)
  L_PlayerStore:unListenCallFunc(L_PlayerStore.event.refreshHeroListAndToggleModuleShowState, self.setBgToggles)
  L_HeroManager:removeListener(L_HeroManager.event.showHeroSelection, self.onShowHeroSelection, self)
  C_WorldEvent.instance:Cancel(C_EWorldEvent.HeroClothChange, self.onEvent_HeroClothChangeHandle)
  C_WorldEvent.instance:Cancel(C_EWorldEvent.HeroNumChange, self.onEvent_HeroNumChangeHandle)
  C_MultiEvent.instance:Dispatch(C_EMultiEvent.MultiFormationClose)
  L_UI:removeListener(L_UI.pageEvent.opened, self.onEvent_showPage)
  self:onCloseForGamepad()
  L_UI:removeListener(L_UI.pageEvent.closed, self.onEvent_closePage)
  if L_UI:checkPageShown("pageHeroProperty") then
    L_UI:close("pageHeroProperty")
  end
end

function this:onEvent_showPage(pageName)
  if pageName == "pageHeroProperty" then
    self.bind.active_heroPropertyPageToggle = true
  end
  if pageName == "pageAccessorySoulEssenceEquipment" then
    self.skipHeroVoiceOnShow = true
  end
end

function this:onEvent_closePage(pageName)
  if pageName == "pageHeroProperty" then
    self.bind.active_heroPropertyPageToggle = false
  elseif pageName == "pageAccessorySoulEssenceEquipment" and self.status == "shown" then
    local isShow, md = self:getModuleAndcheckShow(L_Const.heroModuleType.Accessory)
    if md and not isShow and md.isBind and md.isOpen and md.uiBinding.gameObject.activeSelf then
      md.isShow = true
      md:showModules()
    end
  end
end

function this:onTopChange(options)
  if self.isOnTop and L_Const.heroModuleType.Accessory == self.currentModuleType then
    local isShow = L_UI:arePagesClosed({
      "pageSoulEssenceUpgrade",
      "pageHeroSoulEssenceSwitch",
      "pageAccessoryStrength",
      "pageSoulEssenceInfo"
    })
    if self.bind.modulesActive ~= isShow then
      self:setDownBg(isShow)
      self.bind.modulesActive = isShow
    end
  end
  if options.topLv == 0 and 0 < options.lastTopLv then
    if self.topStateDirty then
      if not self.preOpenInit then
        self:initHeroTimeline(C_UIMgr.CloseCutin)
      end
      self.preOpenInit = false
      self.topStateDirty = false
    elseif self.needRefresh or self.heroTimeline == nil then
      self:initHeroTimeline(C_UIMgr.CloseCutin)
      self.needRefresh = false
    else
      C_UIMgr.CloseCutin()
    end
  elseif options.topLv ~= 0 and not self.topStateDirty and self.coverCleanLv and options.topLv >= self.coverCleanLv then
    self:destroyHeroTimeline()
    self.topStateDirty = true
    if self.csharpPage then
      self.csharpPage.needCutback = true
    end
  end
end

function this:initRightModule(options)
  local selectModuleType = L_Const.heroModuleType.Property
  local selectModuleParam = {}
  for i = 1, #heroModuleTypeList do
    if self.modeController:checkModuleIsShow(heroModuleTypeList[i]) then
      selectModuleType = heroModuleTypeList[i]
      break
    end
  end
  if options and options.selectModuleType and self.modeController:checkModuleIsShow(options.selectModuleType) then
    selectModuleType = options.selectModuleType
    selectModuleParam = options.selectModuleParam or {}
  end
  local moduleName = PageHeroMap[selectModuleType].name
  if moduleName ~= nil and self.bind.toggleModuleName == moduleName then
    return
  end
  self:refreshUI(selectModuleType, selectModuleParam)
end

function this:onTopBarRefresh()
  self:setTopBarCloseCallback()
  local propertyModule = self.modules.toggleModuleBar.moduleProperty
  if propertyModule and propertyModule.isShow and propertyModule.onTopBarRefresh then
    propertyModule:onTopBarRefresh()
  end
  if self.modeController:isPreviewMode() then
    C_IntegrateMgr.TopBarModule:SetTopBarBackName(self.modeController:getHomeName())
  end
end

function this:setTopBarCloseCallback()
  C_IntegrateMgr.TopBarModule:SetTopBarCloseFunc(function()
    self:dealBack()
  end)
end

function this:dealBack()
  if not L_HeroStore:getIsPlayLevelAnim() then
    if self.closeCurPageFunc then
      self.closeCurPageFunc()
      self.closeCurPageFunc = nil
      C_IntegrateMgr.TopBarModule:SetTopBarBackName(self.modeController:getHomeName())
      return
    end
    L_UI:close(self.pageName)
  end
end

function this:getAllHeroList()
  local list = {}
  for i, v in pairs(L_HeroStore:getAllHero()) do
    table.insert(list, L_HeroStore:getHeroGuid(v))
  end
  return list
end

function this:refreshOwnedHeroList()
  if self.modeController:isPreviewMode() or self.options.heroIdList then
    return
  end
  local heroGuidList = self:getAllHeroList()
  local listChanged = #heroGuidList ~= #self.heroGuidList
  if not listChanged then
    local oldHeroGuids = {}
    for _, guid in ipairs(self.heroGuidList) do
      oldHeroGuids[guid] = true
    end
    for _, guid in ipairs(heroGuidList) do
      if not oldHeroGuids[guid] then
        listChanged = true
        break
      end
    end
  end
  if not listChanged then
    return
  end
  self.heroGuidList = heroGuidList
  self._heroId2FormationData = self:getFormationData()
  self:sortHeroGuidList()
  self.heroIndex = self:getHeroIndex()
  self:populateHeroList()
  self:refreshCanChangeHero(self.bind.downBg)
end

function this:getFormationData()
  local formationType = L_FormationConst.FormationType.world
  local posData = L_FormationStore:getFormationPosData(formationType)
  local data = {}
  for i, guid in pairs(posData) do
    if not math.isEmpty(guid) then
      data[guid] = i
    end
  end
  return data
end

function this:getHeroIndex()
  local selectedGuid = self.modeController:getSelectGuid()
  for i, v in ipairs(self.heroGuidList) do
    if selectedGuid == v then
      return i
    end
  end
  return 1
end

function this:setCommonTopData(func, name)
  self.closeCurPageFunc = func
  if string.isEmpty(name) then
    C_IntegrateMgr.TopBarModule:SetTopBarBackName(self.modeController:getHomeName())
  else
    C_IntegrateMgr.TopBarModule:SetTopBarBackName(name)
  end
end

function this:sortHeroGuidList()
  local list = self.heroGuidList
  if not list or #list <= 1 then
    return
  end
  local modeController = self.modeController
  local getHero = modeController.getHero
  local heroStore = L_HeroStore
  local itemMgr = L_ItemTplManager
  local getHeroConfigId = heroStore.getHeroConfigId
  local getHeroItem = itemMgr.getHeroItem
  local getHeroLevel = heroStore.getHeroLevel
  local getHeroStar = heroStore.getHeroStar
  local formationMap = self._heroId2FormationData
  local records = {}
  for i = 1, #list do
    local guid = list[i]
    local rec = {guid = guid}
    local heroData
    heroData = getHero(modeController, guid)
    if heroData then
      local configId = getHeroConfigId(heroStore, heroData)
      local config = getHeroItem(itemMgr, configId)
      rec.isOut = formationMap[guid] or math.huge
      rec.level = getHeroLevel(heroStore, heroData)
      rec.quality = config.quality
      rec.star = getHeroStar(heroStore, heroData)
      rec.configId = heroData.configId
      records[i] = rec
    else
      rec.isOut = math.huge
      rec.level = 0
      rec.quality = 0
      rec.star = 0
      rec.heroMissing = true
      rec.configId = math.huge
    end
  end
  table.sort(records, function(a, b)
    if a.heroMissing or b.heroMissing then
      return a.configId < b.configId
    end
    if a.isOut ~= b.isOut then
      return a.isOut < b.isOut
    end
    if a.level ~= b.level then
      return a.level > b.level
    end
    if a.quality ~= b.quality then
      return a.quality > b.quality
    end
    if a.star ~= b.star then
      return a.star > b.star
    end
    return a.configId < b.configId
  end)
  for i = 1, #records do
    list[i] = records[i].guid
  end
end

function this:populateHeroList()
  local modeController = self.modeController
  local L_HeroStore = _ENV.L_HeroStore
  local _heroTpl = _heroTpl
  local L_GameTpl = _ENV.L_GameTpl
  local L_RarityTpl = _ENV.L_RarityTpl
  local C_ColorUtility = _ENV.C_ColorUtility
  local getHero = self.modeController.getHero
  local getHeroConfigId = L_HeroStore.getHeroConfigId
  local getHeroLevel = L_HeroStore.getHeroLevel
  local getTplById = _heroTpl.getTplById
  local getElement = _heroTpl.getElement
  local getPosition = _heroTpl.getPosition
  local getRarity = _heroTpl.getRarity
  local elementTypeTpl = L_GameTpl:getElementTypeTpl()
  local professionTpl = L_GameTpl:getProfessionTpl()
  local getProfessionColor = elementTypeTpl.getProfessionColor
  local getProfessionTplById = elementTypeTpl.getTplById
  local getRarityTplById = L_RarityTpl.getTplById
  local getColorCircle = L_RarityTpl.getColorCircle
  local TryParseHtmlString = C_ColorUtility.TryParseHtmlString
  local formationData = self:getFormationData()
  local formationLookup = {}
  for id in pairs(formationData) do
    formationLookup[id] = true
  end
  local heroGuidList = self.heroGuidList
  self.heroHeadUIData = {}
  local selectedIndex = self.heroIndex or 0
  local circle = L_Const.professionColorType.circle
  local colorCfg = "#eaffaa"
  for k, v in ipairs(heroGuidList) do
    local heroId = v
    local hero = getHero(modeController, heroId)
    local heroConfigId = getHeroConfigId(L_HeroStore, hero)
    local tpl = getTplById(_heroTpl, heroConfigId)
    local elementId = getElement(_heroTpl, tpl)
    local bgIconPath = getProfessionColor(elementTypeTpl, getProfessionTplById(elementTypeTpl, elementId), circle)
    local professionIcon = professionTpl:getIcon(professionTpl:getTplById(getPosition(_heroTpl, tpl)))
    local teamPosIndex = formationData[heroId] ~= nil and formationData[heroId] or 0
    local rarity = getRarity(_heroTpl, tpl)
    local rarityTpl = getRarityTplById(L_RarityTpl, rarity)
    colorCfg = getColorCircle(L_RarityTpl, rarityTpl)
    local _, color = TryParseHtmlString(colorCfg)
    table.insert(self.heroHeadUIData, {
      id = heroId,
      txtLevel = string.format("%02d", getHeroLevel(L_HeroStore, hero)),
      selected = k == selectedIndex,
      qualityColor = color,
      heroConfigId = heroConfigId,
      teamPosIndex = teamPosIndex,
      gamepadNoUseMaskBtn = true
    })
  end
  local bind = self.bind
  bind.listHeroHeads:clear(false)
  bind.listHeroHeads:insert_array(self.heroHeadUIData)
  self.bindComponents.panelHeroHeads:ReloadData(0, true, true)
  local navIndex = (self.heroIndex or 1) - 1
  if navIndex < 0 then
    navIndex = 0
  end
  self.bindComponents.UINavigationBinding:TrySetConfigDefaultSelectedIndex(L_Const.heroPageGamepadAreaName.head, 0, navIndex)
end

function this:refreshPageView(options)
  local lastModule = self.modules.toggleModuleBar[PageHeroMap[self.currentModuleType].name]
  if lastModule and lastModule.closePage then
    lastModule:closePage()
  end
  self:preOpen(options)
  self:initRightModule(options)
end

function this:playHeroVoice(configId, moduleType)
  if self.options ~= nil then
    L_HeroVoiceManager:playHeroVoiceByConfigId(configId, moduleType)
  end
end

function this:isHeroTimelineLoading()
  return (not self.heroTimeline or not self.heroTimeline:IsTimelineLoading()) and self.pendingHeroTimeline and self.pendingHeroTimeline:IsTimelineLoading()
end

function this:createPendingHeroTimeline()
  if self.pendingHeroTimeline then
    self.pendingHeroTimeline:Release()
  end
  self.pendingHeroTimeline = C_HERO_TIMELINE_MODULE()
  return self.pendingHeroTimeline
end

function this:destroyHeroTimeline()
  if self.pendingHeroTimeline then
    self.pendingHeroTimeline:Release()
    self.pendingHeroTimeline = nil
  end
  if self.heroTimeline then
    self.heroTimeline:Release()
    self.heroTimeline = nil
  end
end

function this:finishHeroTimelineSwap(timeline, waitCallback)
  if self.pendingHeroTimeline ~= timeline then
    return
  end
  self.pendingHeroTimeline = nil
  if not timeline:IsTimelineReady() then
    timeline:Release()
    if waitCallback then
      waitCallback()
    end
    return
  end
  local previousTimeline = self.heroTimeline
  self.heroTimeline = timeline
  if previousTimeline then
    previousTimeline:Release()
  end
  timeline:SetVisible(self.heroTimelineHidden ~= true, false)
  if waitCallback then
    waitCallback()
  end
end

function this:initHeroTimeline(waitCallback)
  self:playHeroGamepadLight()
  local heroGuid = self.modeController:getSelectGuid()
  local heroId = self.modeController:getSelectConfigId()
  if heroGuid ~= nil and heroId ~= nil and heroId == heroGuid then
    local hero = AzurWorld.heroMgr:GetHero(heroGuid)
    if hero then
      heroId = AzurWorld.heroMgr:GetHero(heroGuid).configId
    end
  end
  if not self.modeController:showTimeline() then
    self:destroyHeroTimeline()
    if waitCallback then
      waitCallback()
    end
    return
  end
  local clothingId = AzurWorld.heroMgr:GetUsingClothingId(heroGuid, heroId)
  local _heroClothingTpl = L_GameTpl:getHeroClothingTpl()
  local heroClothing = _heroClothingTpl:getTplById(clothingId)
  local path = heroClothing.uiperform
  local scenePath = heroClothing.uibackground
  scenePath = L_CommonUtil.getMultiPlatformScenePath(scenePath)
  local state = self:getTimelineStateAndShowHero()
  local excludeState = {
    L_Const.heroTimelineState.Select
  }
  local excludeArr = CS.System.Array.CreateInstance(typeof(CS.System.String), #excludeState)
  for i = 1, #excludeState do
    excludeArr[i - 1] = excludeState[i]
  end
  local timeline = self:createPendingHeroTimeline()
  local actorLoadSpec = CS.Azur.Gameplay.Timeline.ActorLoadSpec()
  actorLoadSpec.AssetType = CS.Azur.Gameplay.Timeline.EAssetType.Actor
  actorLoadSpec.HeroConfigId = heroId
  actorLoadSpec.HeroGuid = self.modeController:getSelectGuid()
  actorLoadSpec.Sex = L_PlayerStore:getSex()
  timeline:InitHeroTimeline(path, scenePath, state, excludeArr, actorLoadSpec, 0, false, function()
    self:finishHeroTimelineSwap(timeline, waitCallback)
  end)
end

function this:getTimelineStateAndShowHero()
  local state = L_Const.heroTimelineState.Detail
  if self.bind.toggleModuleName then
    local module = self.modules.toggleModuleBar[self.bind.toggleModuleName]
    if module then
      local moduleState = module:getTimelineState()
      if moduleState ~= L_Const.heroTimelineState.None then
        state = moduleState
      elseif self.lastTimelineState ~= L_Const.heroTimelineState.None then
        state = self.lastTimelineState
      else
        state = L_Const.heroTimelineState.Detail
      end
    end
  end
  return state
end

function this:playTimelineAndRefreshInteractable(toggleName)
  if not self.modeController:showTimeline() then
    return true
  end
  local nextState = L_Const.heroTimelineState.Detail
  if toggleName then
    local module = self.modules.toggleModuleBar[toggleName]
    if module then
      local moduleState = module:getTimelineState()
      if moduleState == L_Const.heroTimelineState.None then
        return true
      end
      nextState = moduleState
    end
  end
  if self.heroTimeline == nil then
    return false
  end
  self.heroTimeline:SetVisible(true, false)
  self.heroTimeline:PlayState(nextState, false)
  self.lastTimelineState = nextState
  return true
end

function this:initModeController(options)
  if options.pageType then
    if options.pageType == L_Const.heroPageType.DetailMode then
      self.modeController = require("ui.pages.heroPanel.controller.heroDetailModeController").new()
    elseif options.pageType == L_Const.heroPageType.ListMode then
      self.modeController = require("ui.pages.heroPanel.controller.heroListModeController").new()
    elseif options.pageType == L_Const.heroPageType.PreviewMode then
      self.modeController = require("ui.pages.heroPanel.controller.heroPreviewModeController").new()
    elseif options.pageType == L_Const.heroPageType.HandBookMode then
      self.modeController = require("ui.pages.heroPanel.controller.heroHandBookPreviewModeController").new()
    end
  end
  if self.modeController == nil then
    self.modeController = require("ui.pages.HeroPanel.controller.heroListModeController").new()
  end
  self.modeController.parent = self
  if options.showCurrentProperty then
    self.modeController:setCurrentProperty(options.showCurrentProperty)
  end
end

function this:refreshModuleTypeArea()
  local checkModuleIsShow = self.modeController.checkModuleIsShow
  for i, value in pairs(PageHeroMap) do
    local isShow = checkModuleIsShow(self.modeController, i)
    self.bind[value.ToggleName] = isShow
  end
end

function this:onEvent_refreshAvatar()
  for k, v in ipairs(self.heroGuidList) do
    if v == L_HeroStore:getDefaultHeroGuid() then
      self.bind.listHeroHeads:change(k, {})
      return
    end
  end
end

function this:onEvent_refreshHero(enum, varList)
  local hero = varList:GetObject(0)
  if L_HeroStore:getHeroGuid(hero) ~= self.modeController:getSelectGuid() then
    return
  end
  if self.bind.toggleModuleName == "petModule" then
    self.modules.toggleModuleBar.petModule:refresh()
  end
  self:refreshHeroHead(L_HeroStore:getHeroGuid(hero), nil)
end

function this:onEvent_setCurHeroID(newHeroID, oldHeroID)
  if self._deferHeroChangeRefresh then
    self.heroIndex = self:getHeroIndex()
    self:setupGamepadNav(false)
    self:refreshHeroHead(newHeroID, oldHeroID, true)
    self._deferHeroChangeRefresh = false
    self._pendingFocusHeroTimeline = true
    self._chgHeroTimerDone = true
    self._chgHeroLoadDone = false
    return
  end
  self.heroIndex = self:getHeroIndex()
  local curModule = self.modules.toggleModuleBar[self.bind.toggleModuleName]
  self:setupGamepadNav(false)
  if self.bind.toggleModuleName == "moduleProperty" then
    curModule:setAnimationState(false)
    self.bDelay = true
    self._changingHero = true
    self._chgHeroTimerDone = false
    self._chgHeroLoadDone = false
    self:newOrResetTimer("propertyTimer", function()
      if L_DeviceTpl:getIsMobile() then
        if self.bDelay == false then
          self:initData()
          curModule:setAnimationState(true)
        end
      else
        self:initData()
        curModule:setAnimationState(true)
      end
      self.bDelay = false
      self._chgHeroTimerDone = true
      self:tryFinishChangeHero()
    end, 0.231)
  else
    self._changingHero = false
    self._chgHeroTimerDone = true
    self._chgHeroLoadDone = false
    self:initData()
  end
  self:refreshHeroHead(newHeroID, oldHeroID, true)
  self:initHeroTimeline(function()
    if self.bind.toggleModuleName == "moduleProperty" and L_DeviceTpl:getIsMobile() then
      if self.bDelay == false then
        self:initData()
        curModule:setAnimationState(true)
      end
      self.bDelay = false
    end
    self._chgHeroLoadDone = true
    self:tryFinishChangeHero()
    C_UIMgr.CloseCutin()
    self:playHeroVoice(self.modeController:getSelectConfigId(), self.currentModuleType)
  end)
end

function this:playHeroGamepadLight()
  local heroGuid = self.modeController:getSelectGuid()
  local heroId = self.modeController:getSelectConfigId()
  if heroGuid ~= nil and heroId ~= nil and heroId == heroGuid then
    local hero = AzurWorld.heroMgr:GetHero(heroGuid)
    if hero then
      heroId = hero.configId
    end
  end
  if heroGuid == nil or heroId == nil then
    return
  end
  CS.Lens.Gameplay.Manager.GamepadLight.GamepadLightController.Play(heroGuid, heroId)
end

function this:tryFinishChangeHero()
  if self._chgHeroTimerDone and self._chgHeroLoadDone then
    self._changingHero = false
    self:setupGamepadNav(true)
  end
end

function this:getSelHeroData()
  return self.modeController:getHero(self.heroGuidList[self.heroIndex])
end

function this:refreshHeroHead(newHeroID, oldHeroID, bSelChange)
  if self.modeController:isPreviewMode() then
    return
  end
  for k, v in ipairs(self.heroGuidList) do
    local heroId = v
    if heroId == newHeroID or heroId == oldHeroID then
      local heroData = self.modeController:getHero(heroId)
      local heroItem = L_ItemTplManager:getHeroItem(L_HeroStore:getHeroConfigId(heroData))
      local heroConfigId = L_HeroStore:getHeroConfigId(heroData)
      local clothingId = AzurWorld.heroMgr:GetUsingClothingId(heroId, heroConfigId)
      local heroHeadAvatarTexture = L_GameUtil.getAvatarTexturePath(clothingId, L_Const.resourceIndexOfAvatarTextureInHeroTpl.small)
      if bSelChange then
        self.heroHeadUIData[k].selected = heroId == newHeroID
        self.modules.listHeroHeads[k]:refreshSelState(heroId == newHeroID)
      else
        self.bind.listHeroHeads:change(k, {
          id = heroId,
          imgHead = heroHeadAvatarTexture,
          txtLevel = string.format("%02d", L_HeroStore:getHeroLevel(heroData)),
          colorCircle = heroItem.qualityColor,
          selected = heroId == newHeroID
        })
      end
    end
  end
end

function this:initSystem()
  self.systemToTrans = {
    [L_SystemConst.enum.heroTalent] = {
      self.bindComponents.transTalent
    },
    [L_SystemConst.enum.heroGrade] = {
      self.bindComponents.transGrade
    },
    [L_SystemConst.enum.accessory] = {
      self.bindComponents.transAccessory
    },
    [L_SystemConst.enum.heroData] = {
      self.bindComponents.transData
    }
  }
  local systemUnlockStore = C_IntegrateMgr.SystemUnlockModule
  local isUnlocked, tpl, shouldShow
  for systemId, v in pairs(self.systemToTrans) do
    isUnlocked = systemUnlockStore.getSystemIsOpen(systemUnlockStore, systemId)
    if not isUnlocked then
      tpl = _systemUnlockTpl:getTplById(systemId)
      shouldShow = tpl and _systemUnlockTpl:getButtonShow(tpl)
      if shouldShow then
        v.locker = C_IntegrateMgr.SystemUnlockModule:TryGenerateLocker(systemId)
        if v.locker then
          self:refreshSystem(systemId, false)
          v.locker:setCallback(self.refreshSystem, self, self.gameObject)
        end
      end
    end
  end
end

function this:destroyAllLocker()
  for _, v in pairs(self.systemToTrans) do
    local locker = v.locker
    if locker then
      C_IntegrateMgr.SystemUnlockModule:RemoveLocker(locker)
    end
  end
end

function this:refreshSystem(systemId, isUnlock)
  local node = self.systemToTrans[systemId]
  local locker = node.locker
  for _, v in ipairs(node) do
    local isNeedShow = locker:tryShowOrHide(v, isUnlock)
    if isNeedShow then
      local lock = v:Find("Background/lock")
      local unlock = v:Find("Background/unlock")
      if lock then
        lock.gameObject:ActiveTrans(not isUnlock)
      end
      if unlock then
        unlock.gameObject:ActiveTrans(isUnlock)
      end
    end
  end
end

function this:initHeroLock()
  if self.modeController:showCurrentProperty() then
    self.bind.lockActive = false
  elseif self.modeController:isPreviewMode() then
    local currHeroConfigId = self.modeController:getSelectConfigId()
    if L_HeroStore:getHasHero(currHeroConfigId) then
      self.bind.lockActive = false
    else
      self.bind.lockActive = true
    end
  else
    self.bind.lockActive = false
  end
end

function this:initTogglesRed()
  if self.modeController:isPreviewMode() then
    self.bindComponents.redotJewel.gameObject:SetActive(false)
    self.bindComponents.redotHeroInfo.gameObject:SetActive(false)
    self.bindComponents.redotGrade.gameObject:SetActive(false)
  else
    local selectGuid = self.modeController:getSelectGuid()
    AzurWorld.heroMgr:MarkHeroNewRead(selectGuid)
    AzurWorld.RedDotMgr:BindRedDotRenderer(string.format("HeroWeapon_%s", selectGuid), self.bindComponents.redotJewel.gameObject)
    AzurWorld.RedDotMgr:BindRedDotRenderer(string.format("HeroData_%s", selectGuid), self.bindComponents.redotHeroInfo.gameObject)
    AzurWorld.RedDotMgr:BindRedDotRenderer(string.format("HeroTalent_%s", selectGuid), self.bindComponents.redotTalent.gameObject)
    AzurWorld.RedDotMgr:BindRedDotRenderer(string.format("HeroProperty_%s", selectGuid), self.bindComponents.redotProperty.gameObject)
    AzurWorld.RedDotMgr:BindRedDotRenderer(string.format("HeroGradeTab_%s", selectGuid), self.bindComponents.redotGrade.gameObject)
  end
end

function this:initData()
  self:initTogglesRed()
  local curModule = self.modules.toggleModuleBar[self.bind.toggleModuleName]
  if curModule ~= nil then
    curModule:initPage(nil, self.preOpenInit)
  end
  self:refreshGamepadBottomIcon()
end

function this:onTogglePreviewChange(isMaxLevel)
  if not self.modeController:isPreviewMode() then
    return
  end
  local lastIsMax = self.modeController:getIsMaxLevel()
  self.modeController:setisMaxLevel(isMaxLevel)
  if self.bind.toggleModuleName == PageHeroMap[L_Const.heroModuleType.Property].name and isMaxLevel ~= lastIsMax then
    self.modules.toggleModuleBar[self.bind.toggleModuleName]:playTotalPreviewAnimation(isMaxLevel)
    FrameScheduler.add(function()
      self.modules.toggleModuleBar[self.bind.toggleModuleName]:initPage()
    end, 1)
  else
    self.modules.toggleModuleBar[self.bind.toggleModuleName]:initPage()
  end
end

function this:checkCanShowGrade(noTips)
  if L_GameUtil.isInDungeon() then
    if not noTips then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_cannot_goscene"))
    end
    return false
  end
  local systemId = L_SystemConst.enum.heroGrade
  local isSystemBan = C_IntegrateMgr.SystemUnlockModule:getSystemIsBan(systemId)
  if isSystemBan then
    if not noTips then
      L_SystemBreakManager:checkBanSystemAndTip(systemId)
    end
    return false
  end
  local result = C_IntegrateMgr.SystemUnlockModule:Check(systemId)
  if not result then
    if not noTips then
      C_IntegrateMgr.SystemUnlockModule:CheckAndTip(systemId)
    end
    return false
  end
  if C_BattleManager.IsInBattle(C_EntityManager.MainPlayer) then
    if not noTips then
      local cfg = _fightProhibitTbl:getTplById(1028)
      L_FlyMsgManager:showNormalMsg(_fightProhibitTbl:getBlockTips(cfg))
    end
    return false
  end
  return true
end

function this:focusOpenedHeroModule(heroGuid, moduleType)
  if self.modeController == nil or heroGuid == nil or PageHeroMap[moduleType] == nil then
    return
  end
  local selectedGuid = self.modeController:getSelectGuid()
  local canSwitchHero = selectedGuid ~= heroGuid and not self:isHeroTimelineLoading() and self:canChangeHero()
  if self.currentModuleType == moduleType then
    if canSwitchHero then
      self.modeController:setSelectGuid(heroGuid)
    end
    return
  end
  if canSwitchHero then
    self._deferHeroChangeRefresh = true
    self.modeController:setSelectGuid(heroGuid)
  end
  self:on_BottomFuncSelChange(moduleType)
  if not self._pendingFocusHeroTimeline then
    return
  end
  self._pendingFocusHeroTimeline = false
  if self.currentModuleType == moduleType then
    self:initHeroTimeline(function()
      self._chgHeroLoadDone = true
      self:tryFinishChangeHero()
      C_UIMgr.CloseCutin()
      self:playHeroVoice(self.modeController:getSelectConfigId(), self.currentModuleType)
    end)
  else
    self:onEvent_setCurHeroID(heroGuid, selectedGuid)
  end
end

function this:on_BottomFuncSelChange(moduleType, params)
  if moduleType == L_Const.heroModuleType.Grade and not self:checkCanShowGrade() then
    return
  end
  local systemId = MODULE_SYSTEM[moduleType]
  if systemId then
    local result = not L_SystemBreakManager:checkBanSystemAndTip(systemId) and C_IntegrateMgr.SystemUnlockModule:CheckAndTip(systemId)
    if not result then
      return
    end
  end
  if self:isHeroTimelineLoading() or self._changingHero then
    return
  end
  local canSwitch = self:playTimelineAndRefreshInteractable(PageHeroMap[moduleType].name)
  if not canSwitch then
    return
  end
  if L_UI:checkPageShown("pageHeroProperty") then
    L_UI:close("pageHeroProperty")
  end
  if moduleType == L_Const.heroModuleType.Grade then
    if self.heroTimeline then
      self.heroTimeline:StopPlayback()
    end
    self.isPlaying = false
  else
    if self.heroTimeline and not self.isPlaying then
      self.heroTimeline:RestartPlayback()
      self.isPlaying = true
    end
    self:playHeroVoice(self.modeController:getSelectConfigId(), moduleType)
  end
  self:refreshUI(moduleType, params)
end

function this:refreshUI(moduleType, params)
  self.bind.ringActive = PageHeroMap[moduleType].moduleShowRing == true
  params = params or {}
  params.hide_pet = self.hide_pet
  local moduleName = PageHeroMap[moduleType].name
  local systemId = MODULE_SYSTEM[moduleType]
  if systemId then
    local result = not L_SystemBreakManager:checkBanSystemAndTip(systemId) and C_IntegrateMgr.SystemUnlockModule:CheckAndTip(systemId)
    if not result then
      return
    end
  end
  local lastModule
  if self.currentModuleType then
    lastModule = self.modules.toggleModuleBar[PageHeroMap[self.currentModuleType].name]
  end
  if self.currentModuleType == "Property" and moduleType == L_Const.heroModuleType.Talent then
    self.modules.toggleModuleBar.moduleProperty:playSwitchAnimator("LevelToBreak")
    self.bind.ringActive = true
    self.bindComponents.ringAnim:Play("Switch")
    Timer.once(0.67, function()
      self.bind.ringActive = false
    end, self)
    self:initPage(lastModule, moduleName, params)
    self.currentModuleType = moduleType
    self:triggerSelection(moduleType)
    self:refreshCanChangeHero(true)
    self.bind.previewLevelToggles = false
  else
    self.currentModuleType = moduleType
    self:triggerSelection(moduleType)
    self:refreshCanChangeHero(true)
    self:initPage(lastModule, moduleName, params)
    self.bind.previewLevelToggles = false
  end
end

function this:initPage(lastModule, moduleName, params)
  if lastModule and lastModule.closePage then
    lastModule:closePage()
  end
  self.bind.toggleModuleName = moduleName
  self.modules.toggleModuleBar[moduleName]:initPage(params, self.preOpenInit)
  if self.modules.toggleModuleBar[moduleName].playChangeEffect ~= nil then
    self.modules.toggleModuleBar[moduleName]:playChangeEffect()
  end
  self:refreshGamepadBottomIcon()
end

function this:triggerSelection(moduleType)
  for i, _ in pairs(PageHeroMap) do
    local t = self.bindComponents["trans" .. i]
    if t then
      self:selectButtonIsOn(t, false)
    end
  end
  local trans = self.bindComponents["trans" .. moduleType]
  self:selectButtonIsOn(trans, true)
  self.curSelectButton = trans
end

function this:selectButtonIsOn(trans, isOn)
  if trans then
    trans:Find("Checkmark").gameObject:ActiveTrans(isOn)
    trans:Find("Background").gameObject:ActiveTrans(not isOn)
  end
end

function this:canChangeHero()
  if self._changingHero then
    return false
  end
  local curModule = self.modules.toggleModuleBar[self.bind.toggleModuleName]
  if curModule and curModule.checkIsLevelUp and curModule:checkIsLevelUp() then
    return false
  end
  return true
end

function this:refreshCanChangeHero(canShow)
  local canChangeHero = canShow
  canChangeHero = canChangeHero and #self.heroGuidList > 1
  canChangeHero = canChangeHero and self.modeController:checkCanChangeHero()
  self.bind.lastAndNext = canChangeHero
end

function this:setDownBg(bool)
  bool = bool and self.modeController:checkCanShowDownBG()
  self.bind.downBg = bool
  self:refreshCanChangeHero(bool)
end

function this:setCommonTop(bool)
  self.bind.go_commonTop = bool
end

function this:setMaskActive(active)
  self.bind.mask = active
end

function this:escHandle()
  if self.modules.toggleModuleBar and self.modules.toggleModuleBar[self.bind.toggleModuleName] and self.modules.toggleModuleBar[self.bind.toggleModuleName].getCanClose then
    local canClose = self.modules.toggleModuleBar[self.bind.toggleModuleName]:getCanClose()
    if not canClose then
      return
    end
  end
  self:dealBack()
end

function this:onShowHeroSelection(data)
  if data.selectionType == L_Const.heroModuleType.Talent then
    self:setDownBg(true)
    self:refreshCanChangeHero(true)
    self:setCommonTopData()
  end
  self:on_BottomFuncSelChange(data.selectionType, data.jumpData)
end

function this:setBlurActive(isBlur)
  self.bindComponents.blur.enabled = isBlur
end

function this:setBgToggles(isActiveBg)
  self.bind.downBg = isActiveBg
  C_IntegrateMgr.TopBarModule:SetTopBarVisible(isActiveBg)
end

function this:setShortcutGuidePCActive(isShow)
  local args = CS.Lens.Gameplay.UI.ModuleShortcutGuidePcUiPanelEventArgs()
  args.isLuaEvent = true
  args.luaTable = {shortcutGuidePcUiPanel = 64}
  if isShow then
    C_ExternalManager.DispatchEvent(C_EExternalEventType.ShortcutGuidePcShowUiPanel, args)
  else
    C_ExternalManager.DispatchEvent(C_EExternalEventType.ShortcutGuidePcHideUiPanel, args)
  end
end

function this:RefreshHero()
  self.needRefresh = true
end

function this:onEvent_HeroClothChange(_, varList)
  local playerId = varList and varList:GetUlong(0)
  if playerId ~= self.modeController:getSelectGuid() then
    return
  end
  self.needRefresh = true
  if self.csharpPage then
    self.csharpPage.needCutback = true
  end
end

function this:onOpenForGamepad()
  self.navigateAction = C_InputManager.GetAction("UI/Navigate")
  local uiIABinding = self.bindComponents.UIInputActionBinding
  if L_CommonUtil.isValid(uiIABinding) and not self.onUIIABindingInitHandler then
    self.onUIIABindingInitHandler = handler(self, self.onUIIABindingInitFinished)
    uiIABinding:OnInitFinished("+", self.onUIIABindingInitHandler)
  end
  self.tabModuleList = {}
  for _, type in ipairs(heroModuleTypeList) do
    if PageHeroMap[type] and self.modeController:checkModuleIsShow(type) then
      table.insert(self.tabModuleList, type)
    end
  end
  if #self.tabModuleList <= 1 then
    self.bind.go_gamepad_L1 = false
    self.bind.go_gamepad_R1 = false
    return
  end
  self.bind.go_gamepad_L1 = true
  self.bind.go_gamepad_R1 = true
  self.onGamepadL1Handler = handler(self, self.onGamepadL1)
  self.onGamepadR1Handler = handler(self, self.onGamepadR1)
  self.onGamepadR3LogHandler = handler(self, self.onGamepadR3_Long)
  for _, areaName in pairs(gamepadTabAreas) do
    C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, areaName, C_InputManager_KeyType.EGamepadUI_L1, self.onGamepadL1Handler)
    C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, areaName, C_InputManager_KeyType.EGamepadUI_R1, self.onGamepadR1Handler)
  end
  for _, areaName in pairs(gamepadR3LongAreas) do
    C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, areaName, C_InputManager_KeyType.EGamepadUI_R3_Long, self.onGamepadR3LogHandler)
  end
  self.onGamepadSubmitHandler = handler(self, self.onGamepadSubmit)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, L_Const.heroPageGamepadAreaName.head, C_InputManager_KeyType.ESubmit, self.onGamepadSubmitHandler)
end

function this:onShowForGamepad()
  local state = C_UIPageAreaStateMachine.instance.CurrentState
  if not state or state.pageName ~= self.pageName then
    self.bShow = true
    self:onUIIABindingInitFinished()
  end
end

function this:onCloseForGamepad()
  self:setupGamepadNav(true)
  local uiIABinding = self.bindComponents.UIInputActionBinding
  if L_CommonUtil.isValid(uiIABinding) and self.onUIIABindingInitHandler then
    uiIABinding:OnInitFinished("-", self.onUIIABindingInitHandler)
    self.onUIIABindingInitHandler = nil
  end
  local noTab = #self.tabModuleList <= 1
  table.clear(self.tabModuleList)
  self.tabModuleList = nil
  if noTab then
    return
  end
  for _, areaName in pairs(gamepadTabAreas) do
    if self.onGamepadL1Handler then
      C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, areaName, C_InputManager_KeyType.EGamepadUI_L1, self.onGamepadL1Handler)
    end
    if self.onGamepadR1Handler then
      C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, areaName, C_InputManager_KeyType.EGamepadUI_R1, self.onGamepadR1Handler)
    end
  end
  for _, areaName in pairs(gamepadR3LongAreas) do
    if self.onGamepadR3LogHandler then
      C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, areaName, C_InputManager_KeyType.EGamepadUI_R3_Long, self.onGamepadR3LogHandler)
    end
  end
  self.onGamepadL1Handler = nil
  self.onGamepadR1Handler = nil
  self.onGamepadR3LogHandler = nil
  if self.onGamepadSubmitHandler then
    C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, L_Const.heroPageGamepadAreaName.head, C_InputManager_KeyType.ESubmit, self.onGamepadSubmitHandler)
    self.onGamepadSubmitHandler = nil
  end
end

function this:onGamepadL1()
  if not self:checkTabCanMove() then
    return
  end
  for i, moduleType in ipairs(self.tabModuleList) do
    if moduleType == self.currentModuleType then
      local prevIndex = (i - 2 + #self.tabModuleList) % #self.tabModuleList + 1
      self:moveTab(self.tabModuleList[prevIndex])
      return
    end
  end
end

function this:onGamepadR1()
  if not self:checkTabCanMove() then
    return
  end
  for i, moduleType in ipairs(self.tabModuleList) do
    if moduleType == self.currentModuleType then
      local nextIndex = i % #self.tabModuleList + 1
      self:moveTab(self.tabModuleList[nextIndex])
      return
    end
  end
end

function this:moveTab(moduleType)
  local trans = self.bindComponents["trans" .. moduleType]
  if not L_CommonUtil.isValid(trans) then
    return
  end
  local button = trans:GetComponent(typeof(C_LButton))
  if not (L_CommonUtil.isValid(button) and button:IsActive()) or not button:IsInteractable() then
    return
  end
  if self.bind.lastAndNext and not self:matchArea(L_Const.heroPageGamepadAreaName.head) then
    C_UIPageAreaStateMachine.instance:Pop()
  end
  button:PerformClick()
  self:refreshGamepadBottomIcon()
end

function this:checkTabCanMove()
  local bShow, currentModule = self:getModuleAndcheckShow(self.currentModuleType)
  if not bShow then
    return false
  end
  if currentModule.canMoveTab then
    return currentModule:canMoveTab()
  end
  return true
end

function this:onGamepadR3_Long()
  local isShowProperty, propertyModule = self:getModuleAndcheckShow(L_Const.heroModuleType.Property)
  if not isShowProperty or not propertyModule:hasPetEquip() then
    return
  end
  propertyModule:switchAreaToKibo()
end

function this:onGamepadSubmit()
  local area = L_Const.heroPageGamepadAreaName.detail
  local index = 0
  local bShowData, dataModule = self:getModuleAndcheckShow(L_Const.heroModuleType.Data)
  if bShowData then
    area = L_Const.heroPageGamepadAreaName.dataToggle
    index = -1
  end
  C_UIPageAreaStateMachine.instance:RequireSwitchArea(self.pageName, area, false, index)
end

function this:onUIIABindingInitFinished()
  if not self.bShow or self.isInit then
    return
  end
  local areaName
  if self.bind.lastAndNext then
    areaName = L_Const.heroPageGamepadAreaName.head
  else
    areaName = L_Const.heroPageGamepadAreaName.detail
  end
  C_UIPageAreaStateMachine.instance:PushArea(self.pageName, areaName)
  self.isInit = true
  self:refreshGamepadBottomIcon()
end

function this:setupGamepadNav(enabled)
  if not self.navigateAction then
    return
  end
  if enabled then
    self.navigateAction:Enable()
  else
    self.navigateAction:Disable()
  end
end

function this:matchArea(areaName)
  return C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, areaName)
end

function this:getModuleAndcheckShow(moduleType)
  if not self.modules or not self.modules.toggleModuleBar then
    return false, nil
  end
  local moduleName = PageHeroMap[moduleType] and PageHeroMap[moduleType].name
  if not moduleName then
    return false, nil
  end
  local module = self.modules.toggleModuleBar[moduleName]
  if not module then
    return false, nil
  end
  return module.isShow, module
end

function this:refreshGamepadBottomIcon()
  local state = C_UIPageAreaStateMachine.instance.CurrentState
  if not state or state.pageName ~= self.pageName then
    return
  end
  local groupName
  local uiIABinding = self.bindComponents.UIInputActionBinding
  local isShowProperty, propertyModule = self:getModuleAndcheckShow(L_Const.heroModuleType.Property)
  if not isShowProperty then
    groupName = L_Const.heroPageGamepadGroupName.kiboDetailNoAll
  elseif propertyModule:hasPetEquip() then
    groupName = L_Const.heroPageGamepadGroupName.kiboDetail
  else
    groupName = L_Const.heroPageGamepadGroupName.kiboDetailNoAll
  end
  if self.currentModuleType == L_Const.heroModuleType.Grade and uiIABinding then
    local heroStar
    local gradeModule = self.modules and self.modules.toggleModuleBar and self.modules.toggleModuleBar[PageHeroMap[L_Const.heroModuleType.Grade].name]
    if gradeModule and gradeModule.heroStar ~= nil then
      heroStar = gradeModule.heroStar
    elseif self.modeController then
      local hero = self.modeController:getHero(self.modeController:getSelectGuid())
      heroStar = L_HeroStore:getHeroStar(hero)
    end
    groupName = heroStar and 6 <= heroStar and L_Const.heroPageGamepadGroupName.heroGradeWithL or L_Const.heroPageGamepadGroupName.heroGrade
  end
  if uiIABinding and not string.isEmpty(groupName) then
    local areaNames = {
      L_Const.heroPageGamepadAreaName.head,
      L_Const.heroPageGamepadAreaName.detail,
      L_Const.heroPageGamepadAreaName.rightHeroGrade
    }
    for _, v in ipairs(areaNames) do
      uiIABinding:SetBottomCutsGroupInitName(groupName, v, true)
    end
  end
end

function this:gamepadEsc()
  local bShow, currentModule = self:getModuleAndcheckShow(self.currentModuleType)
  if bShow and currentModule.gamepadEsc then
    currentModule:gamepadEsc()
  end
  return false
end

return this
