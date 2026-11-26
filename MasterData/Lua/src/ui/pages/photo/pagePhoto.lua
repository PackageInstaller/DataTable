local this = class("pagePhoto", G_UIPageBase)
local _heroTpl = L_GameTpl:getHeroTpl()
local _MovieTimeLimit = L_GameTpl:getGameConstTpl():getData("PHOTO_MOVIE_TIME", L_Const.GameTplType.int)
local _PhotographParamTpl = L_GameTpl:getPhotographParamTpl()
local _gameClientTpl = L_GameTpl:getGameClientTpl()
local cameraPreset = _gameClientTpl:getData("PHOTO_CAMERA_SNAPSHOT", L_Const.GameTplType.list_float)
local _heroTpl = L_GameTpl:getHeroTpl()
local cameraPresetName = {
  [1] = "notice_pagePhoto_07",
  [2] = "notice_pagePhoto_08",
  [3] = "notice_pagePhoto_09"
}
local CAMERA_PRESET_TYPE = {
  FAR = 1,
  MIDDLE = 2,
  NEAR = 3
}
local CONTROL_MODE = {CHARACTER = 1, CAMERA = 2}
local LEFT_TOP_COLOR = {LIGHT = "#1c170719", DARK = "#1c170780"}
local AREA_HERO_HEADS = "HeroHeads"
local INPUT_AREA_DEFAULT = C_UIInputActionBinding.DEFAULT_AREA_NAME
local INPUT_AREA_DETAIL = "Detail"
local INPUT_AREA_TOP_RIGHT = "TopRight"
local AUTO_CURSOR_GROUP = {
  L_Const.photoGroup.time,
  L_Const.photoGroup.lightArrange,
  L_Const.photoGroup.lightSetting,
  L_Const.photoGroup.wind
}

function this.bind()
  return {
    goCloseHide = false,
    goFuncPanel = true,
    goBasePanel = true,
    goCommonBg = true,
    goGrid = false,
    goCaptureArea = false,
    goWhiteCut = false,
    goMenu = true,
    goRecorder = false,
    goRetarget = false,
    txtRecord = "",
    imgRecordIcon = false,
    bgLeft = true,
    active_moveJoyStick = false,
    active_mobileNode = false,
    menu = {
      moduleName = "pages/photo/modulePhotoMenu"
    },
    bev = {
      moduleName = "pages/photo/modulePhotoBev"
    },
    listHeroHeads = {
      moduleName = "modulePages/cellHeroHeadItemCircle"
    },
    activeListHeroHeads = false,
    activeBtnChangeHero = true,
    changeHeroBtnImg = "",
    changeHeroBtnImgIn = {
      moduleName = "modulePages/cellHeroHeadItemCircle"
    },
    activeTogList = true,
    activeTogTakeMode = false,
    activeBgR1 = nil,
    activeBgR2 = nil,
    activeBev = nil,
    activeReset = nil,
    color_leftTop = C_Vector4(1, 1, 1, 1),
    goGamepadRoot = false,
    goGamepadTextSettings = false,
    goGamepadCloseAnchor = false
  }
end

function this.methods()
  return {
    onValueChanged_ui = function(self, isOn)
      self.mediator.isUI = false
    end,
    onValueChanged_viewLine = function(self, isOn)
      local mediator = L_PhotoManager:getMediator()
      local isActive = mediator:getSettingOrDefault(L_Const.photoParam.player)
      if isActive then
        self.mediator.isViewLine = not self.mediator.isViewLine
        if not self.isGamepadCursorEnabled and C_InputManager.IsEnableGamePad then
          self:toggleCursorMode()
        end
      else
        L_FlyMsgManager:showNormalMsgByKey("notice_pagePhoto_06")
      end
    end,
    onValueChanged_grid = function(self, isOn)
      self.mediator.isGrid = not self.mediator.isGrid
    end,
    onClick_closeHide = function(self)
      self.mediator.isUI = true
    end,
    onValueChanged_takeMode = function(self, isOn)
      self.mediator.takeMode = isOn and L_Const.photoTakeMode.normal or L_Const.photoTakeMode.street
    end,
    onClick_retarget = function(self)
    end,
    onClick_reset = function(self)
      self.modules.bev:resetScreen()
    end,
    bev = {
      onClick_capture = this.capture,
      onClick_recording = this.recording
    },
    onClick_changeHero = function(self)
      self:onClickChangeHeroBtn()
    end,
    onClick_quit = function(self)
      self:escHandle()
    end,
    listHeroHeads = {
      onClick = function(self, bind)
        self:showListHeroHeads(false)
        self:onClickHeroHead(bind)
      end,
      onClick_scale = function(self, bind)
        self:showListHeroHeads(false)
        self:onClickHeroHead(bind)
      end
    }
  }
end

function this:created(options)
  this.super.created(self, options)
  self.isGamepadCursorEnabled = false
  self.gamepadControlMode = CONTROL_MODE.CHARACTER
  self._onControlSchemeChangeHandle = nil
  self._isUIVisible = true
  self._isWhiteCutActive = false
  self._isGamepadGridShown = false
  self._gamepadCameraAxis = C_Vector2(0, 0)
  self.isMenuOn = false
  self.menuOnPendingTaskId = nil
  self.menuStateChangeTriggered = false
  self.menuHideTriggered = false
  self.isOpenMenuEnabled = false
  self.isCloseMenuEnabled = false
  self.lastGroupId = -1
  self._isR1Pressed = false
  self._rStick = C_Vector2(0, 0)
  self._triggerZoomIn = 0
  self._triggerZoomOut = 0
  self._onRStickHandle = nil
  self._onR1DownHandle = nil
  self._onR1UpHandle = nil
  self._onTriggerZoomInHandle = nil
  self._onTriggerZoomOutHandle = nil
  self._onTriangleTabSwitchHandle = nil
  self._onHeroHeadsBackHandle = nil
  self._isCoveredByCommonTip = false
  self._lastVirtualCursorBtnState = false
  self._isDraggingViewHoldByCursor = false
  self._lastViewHoldDragBtnState = false
  self.jumpAction = C_InputManager.GetAction("PagePhoto/MainJump")
end

function this:check(options, callback)
  if L_BattleDataManager:checkPlayerBattle() then
    L_FlyMsgManager:showNormalMsg(L_BattleDataManager:getBattleBlockTips(L_Const.BattleBlockType.PhotographEntrance))
    callback(false)
    return
  end
  if AzurWorld.FunctionModuleForbidMgr:CheckIsFunctionModuleForbid(C_EForbidModuleType.Photo, true) then
    callback(false)
    return
  end
  if L_PlayerManager:inKiBoTransformMainControl() then
    L_FlyMsgManager:showNormalMsgByKey("notice_pagePhoto_05")
    callback(false)
    return
  end
  if AzurWorld.photoMgr.isBattleRelation then
    L_FlyMsgManager:showNormalMsg(L_BattleDataManager:getBattleBlockTips(L_Const.BattleBlockType.PhotographEntrance))
    callback(false)
    return
  end
  local isPhotoTask = options and options.isPhotoTask
  local result = isPhotoTask or C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.photo)
  if result then
    result = not L_BattleStore:getIsInBattle() and L_PhotoManager:getMainControlIsFree() and not L_PlayerStore:getIsNewPlayer()
    result = result and CS.Lens.Gameplay.UI.Util.PhotoPlayUtil.CanPlayerSkillInputPhoto() and CS.Lens.Gameplay.UI.Util.PhotoPlayUtil.CanPlayerSkillCameraPhoto()
    local multi = AzurWorld.MultiPlayerCityMgr:IsInMultiPlayerCity()
    local mount = AzurWorld.playerMgr.myPlayerData:GetPlayerIsRidingMount()
    if multi and mount then
      result = false
    end
    if not result then
      L_FlyMsgManager:showNormalMsgByKey("notice_pagePhoto_04")
    end
  end
  if result then
    self:fadeIn()
  end
  callback(result)
end

function this:exit()
  local quitTxt
  if L_PhotoManager.sceneId ~= nil then
    quitTxt = "notice_photo_sceneQuit"
  else
    quitTxt = "notice_pagePhoto_03"
  end
  self._isCoveredByCommonTip = true
  self:updateGamepadCursor()
  L_GameUtil.showCommonTip({
    txtContent = L_WordsTpl:getValue(quitTxt),
    confirmCallback = function()
      if L_PhotoManager.sceneId ~= nil then
        L_PhotoManager:backToNormalScene()
        L_PhotoManager.isGoScene = false
      else
        L_UI:close(self.pageName)
        if self.isBackToMain then
          L_UI:open("pageMainMenu")
        end
      end
    end,
    pageClosedCallback = function()
      if not self.isBind then
        return
      end
      self._isCoveredByCommonTip = false
      self:updateGamepadCursor()
    end
  })
end

function this:gamepadEsc()
  if not self.isGamepadCursorEnabled then
    return false
  end
  self:toggleCursorMode()
  return true
end

function this:escHandle()
  if C_InputManager.IsEnableGamePad then
    return
  end
  self:exit()
end

function this:StartAlpha()
  self.bindComponents.photoCanvasGroup.alpha = 0.1
end

function this:EndAlpha()
  self.bindComponents.photoCanvasGroup.alpha = 1
end

function this:OpenBg()
  self.bind.bgLeft = true
  if L_DeviceTpl:getIsPc() then
    local _, color = C_ColorUtility.TryParseHtmlString("#1c170780")
    self.bind.color_leftTop = color
  else
    local _, color = C_ColorUtility.TryParseHtmlString("#1c170780")
    self.bind.color_leftTop = color
  end
end

function this:HideBg()
  self.bind.bgLeft = false
  if L_DeviceTpl:getIsPc() then
    local _, color = C_ColorUtility.TryParseHtmlString("#1c170780")
    self.bind.color_leftTop = color
  else
    local _, color = C_ColorUtility.TryParseHtmlString("#1c170780")
    self.bind.color_leftTop = color
  end
end

function this:preOpen(options)
  local photoEntryMinute = C_GameTime.GetVirMinute()
  AzurWorld.photoMgr.pagePhotoOpened = true
  AzurWorld.photoMgr:EnterPagePhoto()
  AzurWorld.HUDMgr:SetAllVisible(true, "esc")
  CS.Lens.Gameplay.Modules.BigWorld.UI.UIManager.GMSetUIShowState(true)
  self.bind.activeBtnChangeHero = not C_PhotoPlayUtil.IsMainControlInPLatform()
  AzurWorld.InteractMgr:AddWhiteListConfigId(114)
  self.isPhotoTask = options and options.isPhotoTask or false
  local addModuleGeneric = xlua.get_generic_method(self.csharpPage:GetType(), "AddModule", 1)
  if not L_DeviceTpl:getIsPc() then
    local addModule = addModuleGeneric(CS.Lens.Gameplay.UI.ModuleMovementBlockMobile, CS.UnityEngine.GameObject)
    self.mobileMoveBlock = addModule(self.csharpPage, self.csharpPage, self.bindComponents.moblieMoveBlockTran.gameObject)
    self.bind.active_moveJoyStick = not self.isPhotoTask
    self.bind.active_mobileNode = not self.isPhotoTask
  end
  if self.isPhotoTask then
    self.gamepadControlMode = CONTROL_MODE.CAMERA
  end
  L_PhotoManager:sendEvent(L_PhotoManager.event.pagePhotoOpen)
  self.mediator = L_PhotoManager:enterPhoto()
  self.mediator.photoEntryMinute = photoEntryMinute
  local entity = options and options.entity or AzurWorld.playerMgr.myPlayerData:GetPlayerMainControl(true)
  self.isBackToMain = options and options.isBackToMain or false
  AzurWorld.photoMgr.isPhotoTask = self.isPhotoTask
  if L_DeviceTpl:getIsPc() then
    self:setShortcutGuidePCActive(true)
  end
  self._wasVirtualCursorToggleEnabled = C_InputManager.Instance.VirtualMouseInput.IsToggleVirtualCursorEnabled
  C_InputManager.Instance.VirtualMouseInput.IsToggleVirtualCursorEnabled = false
  self.modules.bev:setGamepadActionArea(INPUT_AREA_DETAIL)
  self._onControlSchemeChangeHandle = handler(self, self.onControlSchemeChange)
  C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self._onControlSchemeChangeHandle)
  self._onToggleCursorHandle = handler(self, self.onToggleCursorKey)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.ECommonToggleShowVirtualMouse, self._onToggleCursorHandle)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, INPUT_AREA_DETAIL, C_InputManager_KeyType.ECommonToggleShowVirtualMouse, self._onToggleCursorHandle)
  self._onToggleControlHandle = handler(self, self.onToggleControlKey)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.EGamepadUI_L3, self._onToggleControlHandle)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, INPUT_AREA_DETAIL, C_InputManager_KeyType.EGamepadUI_L3, self._onToggleControlHandle)
  self._onCameraAxisHandle = handler(self, self.onMainMovementForCamera)
  C_InputManager.AddAxisListener(L_Const.axisType.emainMoveMent, self._onCameraAxisHandle)
  self._onGamepadTouchPadHandle = handler(self, self.onGamepadTouchPad)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.EGamepadUI_TouchPad, self._onGamepadTouchPadHandle)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, INPUT_AREA_DETAIL, C_InputManager_KeyType.EGamepadUI_TouchPad, self._onGamepadTouchPadHandle)
  self._onGamepadOptionHandle = handler(self, self.onGamepadOption)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.EGamepadUI_Option, self._onGamepadOptionHandle)
  self._onRStickHandle = handler(self, self.onRStick)
  C_InputManager.AddAxisListener(L_Const.axisType.eCommonRStickMove, self._onRStickHandle)
  self._triggerZoomIn = 0
  self._triggerZoomOut = 0
  self._onTriggerZoomInHandle = handler(self, self.onTriggerZoomIn)
  self._onTriggerZoomOutHandle = handler(self, self.onTriggerZoomOut)
  C_InputManager.AddSingleAxisListener(C_InputManager.EInputSingleAxisType.EGamepadUI_R2_Axis, self._onTriggerZoomInHandle)
  C_InputManager.AddSingleAxisListener(C_InputManager.EInputSingleAxisType.EGamepadUI_L2_Axis, self._onTriggerZoomOutHandle)
  self._onR1DownHandle = handler(self, self.onR1Down)
  self._onR1UpHandle = handler(self, self.onR1Up)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.EGamepadUI_R1_Down, self._onR1DownHandle)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.EGamepadUI_R1_Up, self._onR1UpHandle)
  self._onTriangleTabSwitchHandle = handler(self, self.onTriangleTabSwitch)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.EPagePhotoSwitchMode, self._onTriangleTabSwitchHandle)
  self._onHeroHeadsBackHandle = handler(self, self.onHeroHeadsBack)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, AREA_HERO_HEADS, C_InputManager_KeyType.EBack, self._onHeroHeadsBackHandle)
  L_PhotoManager:addListener(L_PhotoManager.event.photoMenuStateChange, self.onPhotoMenuStateChange, self)
  L_PhotoManager:addListener(L_PhotoManager.event.hideGroup, self.onHideGroup, self)
  L_PhotoManager:addListener(L_PhotoManager.event.showGamepadCursor, self.onShowGamepadCursor, self)
  C_InputManager.SetVirtualMouseAutoAttach(false)
  local uiNavBinding = self.bindComponents.UINavigationBinding
  if uiNavBinding then
    self._onNavAreaChangeHandler = self._onNavAreaChangeHandler or L_CommonUtil.handle(self.onNavAreaChange, self)
    uiNavBinding:OnNavAreaChangeDelegate("+", self._onNavAreaChangeHandler)
  end
  L_PhotoManager:addListener(L_PhotoManager.event.pagePhotoWhiteCut, self.onEvent_whiteCut, self)
  
  local function endDo()
    if not self.isBind then
      return
    end
    L_PhotoManager.util:translatePet(false)
    C_GameTime.ActiveUITimeAgent()
    C_GameTime.SetTimeOfDayTickFactor(0)
    C_CameraManager.ActivateTactics(C_ECameraType.Photo, C_CinemachineBlendType.Cut, 0)
    printf("", "pagePhoto SwitchToPhoto ")
    L_PlayerManager:stopIdleAnim()
    L_PhotoManager:addListener(L_PhotoManager.event.selectPhotoHeroChange, self.onEvent_selectPhotoHeroChange, self)
    L_ShortCutManager:addListener(L_ShortCutConst.event.Mount, self.onEvent_ShortCutMount, self)
    L_ShortCutManager:addListener(L_ShortCutConst.event.MountFly, self.onEvent_ShortCutMountFly, self)
    L_PhotoManager:addListener(L_PhotoManager.event.changeStartAlpha, self.StartAlpha, self)
    L_PhotoManager:addListener(L_PhotoManager.event.changeEndAlpha, self.EndAlpha, self)
    L_PhotoManager:addListener(L_PhotoManager.event.isActiveBg, self.OpenBg, self)
    L_PhotoManager:addListener(L_PhotoManager.event.isActiveBgFalse, self.HideBg, self)
    L_PhotoManager:registerCreateHeroFunc(handler(self, self.switchPhotoHero))
    local isMount = AzurWorld.playerMgr.myPlayerData:GetPlayerIsRidingMount()
    L_PhotoManager:setMediatorTarget(entity)
    if not self.isPhotoTask then
      C_CameraManager.GetTactics(C_ECameraType.Photo):RefreshFixedFollow()
    elseif isMount then
      local mountId = C_EntityManager.ControllingEntity.entity.data.entityId
      AzurWorld.visbleMgr:SetEntityVisible(false, mountId, CS.Lens.Gameplay.Modules.BigWorld.EEntityHideSource.PlayerUnit)
    end
    self.mediator.photoFilter = self.bindComponents.photoFilter
    self.mediator.volume = self.bindComponents.volume
    self.updateHeadBoardHandle = L_CommonUtil.handle(self.updateHeadBoard, self)
    self.modules.bev:InitChangeCamTabList()
    self:injectMediator()
    self:initZoom()
    self:initHeroList(entity)
    local wind = C_RealWeather.GetWeatherWind()
    if wind then
      wind:SetMagicaWindZone(self.bindComponents.magicWind)
    end
    AzurWorld.HomeMgr:LockAllEffect(true)
    if not self.isPhotoTask and not isMount then
      local uuid = options and options.heroUUID or entity.data.UUID
      self:switchPhotoHeroWithPreview(uuid, function(e)
        if not self.isBind then
          return
        end
        local mainHeroEntity = AzurWorld.playerMgr.myPlayerData:GetPlayerMainControl(false)
        L_PhotoManager:setMediatorTarget(mainHeroEntity)
        if C_CameraManager.GetTactics(C_ECameraType.Photo) then
          C_CameraManager.GetTactics(C_ECameraType.Photo):RefreshFixedFollow()
        end
        if options and options.targetPos and mainHeroEntity ~= nil then
          mainHeroEntity.entity:SafeSetPosition(C_Vector3(options.targetPos.x, options.targetPos.y, options.targetPos.z))
        end
      end)
    end
    if self.isPhotoTask then
      self:onPhotoTask()
      local page = C_UIMgr.GetPage(self.pageName)
      if page then
        page.overrideInputMap = C_InputManager_MapType.PagePhotoTask
      end
      C_CameraManager.uiCanScaleView = true
    end
    L_PhotoManager.useHighResolution = self.mediator:getSettingOrDefault(L_Const.photoParam.highResolution)
    self:sceneFunc(options)
  end
  
  self.isMount = AzurWorld.playerMgr.myPlayerData:GetPlayerIsRidingMount()
  if self.isMount then
    endDo()
  else
    AzurWorld.photoMgr:CreatePlayerUnitAdapter(endDo)
    AzurWorld.playerMgr.myPlayerUnitAdapter.pause = true
  end
  L_AudioUtil.playSound("Play_SFX_System_UI_Situation_Menu_Open")
  if L_DeviceTpl:getIsMobile() then
    C_UniversalRenderPipeline.SetMobilePunctualLight(true)
  end
  local _, color = C_ColorUtility.TryParseHtmlString(LEFT_TOP_COLOR.DARK)
  self.bind.color_leftTop = color
end

function this:close()
  AzurWorld.photoMgr.pagePhotoOpened = false
  L_PhotoManager.util:translatePet(true)
  AzurWorld.InteractMgr:RemoveWhiteListConfigId(114)
  C_GameTime.SetTimeOfDayTickFactor(1)
  C_GameTime.InactiveUITimeAgent()
  AzurWorld.HomeMgr:LockAllEffect(false)
  self:shutdownHeadBoard()
  self:cleanupHeadBoardCallback()
  if L_DeviceTpl:getIsPc() then
    self:setShortcutGuidePCActive(false)
  end
  C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self._onControlSchemeChangeHandle)
  self._onControlSchemeChangeHandle = nil
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.ECommonToggleShowVirtualMouse, self._onToggleCursorHandle)
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, INPUT_AREA_DETAIL, C_InputManager_KeyType.ECommonToggleShowVirtualMouse, self._onToggleCursorHandle)
  self._onToggleCursorHandle = nil
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.EGamepadUI_L3, self._onToggleControlHandle)
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, INPUT_AREA_DETAIL, C_InputManager_KeyType.EGamepadUI_L3, self._onToggleControlHandle)
  self._onToggleControlHandle = nil
  C_InputManager.RemoveAxisListener(L_Const.axisType.emainMoveMent, self._onCameraAxisHandle)
  self._onCameraAxisHandle = nil
  self._gamepadCameraAxis = nil
  C_InputManager.ForbidPlayerActions(false)
  C_InputManager.Instance.VirtualMouseInput.IsToggleVirtualCursorEnabled = self._wasVirtualCursorToggleEnabled
  self._wasVirtualCursorToggleEnabled = nil
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.EGamepadUI_TouchPad, self._onGamepadTouchPadHandle)
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, INPUT_AREA_DETAIL, C_InputManager_KeyType.EGamepadUI_TouchPad, self._onGamepadTouchPadHandle)
  self._onGamepadTouchPadHandle = nil
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.EGamepadUI_Option, self._onGamepadOptionHandle)
  self._onGamepadOptionHandle = nil
  C_InputManager.RemoveAxisListener(L_Const.axisType.eCommonRStickMove, self._onRStickHandle)
  self._onRStickHandle = nil
  if self._onTriggerZoomInHandle then
    C_InputManager.RemoveSingleAxisListener(C_InputManager.EInputSingleAxisType.EGamepadUI_R2_Axis, self._onTriggerZoomInHandle)
    self._onTriggerZoomInHandle = nil
  end
  if self._onTriggerZoomOutHandle then
    C_InputManager.RemoveSingleAxisListener(C_InputManager.EInputSingleAxisType.EGamepadUI_L2_Axis, self._onTriggerZoomOutHandle)
    self._onTriggerZoomOutHandle = nil
  end
  self._triggerZoomIn = 0
  self._triggerZoomOut = 0
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.EGamepadUI_R1_Down, self._onR1DownHandle)
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.EGamepadUI_R1_Up, self._onR1UpHandle)
  self._onR1DownHandle = nil
  self._onR1UpHandle = nil
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, C_UIInputActionBinding.DEFAULT_AREA_NAME, C_InputManager_KeyType.EPagePhotoSwitchMode, self._onTriangleTabSwitchHandle)
  self._onTriangleTabSwitchHandle = nil
  C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, AREA_HERO_HEADS, C_InputManager_KeyType.EBack, self._onHeroHeadsBackHandle)
  self._onHeroHeadsBackHandle = nil
  L_PhotoManager:removeListener(L_PhotoManager.event.photoMenuStateChange, self.onPhotoMenuStateChange, self)
  L_PhotoManager:removeListener(L_PhotoManager.event.hideGroup, self.onHideGroup, self)
  L_PhotoManager:removeListener(L_PhotoManager.event.showGamepadCursor, self.onShowGamepadCursor, self)
  C_InputManager.SetVirtualMouseAutoAttach(true)
  local uiNavBinding = self.bindComponents.UINavigationBinding
  if uiNavBinding and self._onNavAreaChangeHandler then
    uiNavBinding:OnNavAreaChangeDelegate("-", self._onNavAreaChangeHandler)
    self._onNavAreaChangeHandler = nil
  end
  if self.jumpAction then
    self.jumpAction:Disable()
  end
  self:cancelMenuOnPending()
  self.mediator:revertSetting()
  if AzurWorld.playerMgr.myPlayerUnitAdapter ~= nil then
    AzurWorld.playerMgr.myPlayerUnitAdapter.pause = false
  end
  C_CameraManager.DeactivateTactics(C_ECameraType.Photo)
  printf("", "pagePhoto RevertCam ")
  local isMount = AzurWorld.playerMgr.myPlayerData:GetPlayerIsRidingMount()
  if not isMount then
    L_PhotoManager:destroyAllStateMachine()
    AzurWorld.photoMgr:ExitPhotoAndResumeMainControl()
  end
  if isMount then
    local controllingEntity = C_EntityManager.ControllingEntity.entity
    local data = controllingEntity.data
    local target = self.mediator.target
    if target and target == data.rider then
      target.entity.transform.localRotation = C_Quaternion.identity
    end
    if self.isPhotoTask then
      local mountId = data.entityId
      AzurWorld.visbleMgr:SetEntityVisible(true, mountId, CS.Lens.Gameplay.Modules.BigWorld.EEntityHideSource.PlayerUnit)
    end
  end
  L_PhotoManager:setMediatorTarget()
  L_PhotoManager:exitPhoto()
  L_PlayerManager:initIdleAnim()
  L_PhotoManager:removeListener(L_PhotoManager.event.selectPhotoHeroChange, self.onEvent_selectPhotoHeroChange, self)
  L_ShortCutManager:removeListener(L_ShortCutConst.event.Mount, self.onEvent_ShortCutMount, self)
  L_ShortCutManager:removeListener(L_ShortCutConst.event.MountFly, self.onEvent_ShortCutMountFly, self)
  L_PhotoManager:removeListener(L_PhotoManager.event.changeStartAlpha, self.StartAlpha, self)
  L_PhotoManager:removeListener(L_PhotoManager.event.changeEndAlpha, self.EndAlpha, self)
  L_PhotoManager:removeListener(L_PhotoManager.event.isActiveBg, self.OpenBg, self)
  L_PhotoManager:removeListener(L_PhotoManager.event.isActiveBgFalse, self.HideBg, self)
  L_PhotoManager:removeListener(L_PhotoManager.event.pagePhotoWhiteCut, self.onEvent_whiteCut, self)
  if self.isRecording or self.recordStartAudio then
    self:cancelRecord()
  end
  local wind = C_RealWeather.GetWeatherWind()
  if wind then
    wind:SetMagicaWindZone(nil)
  end
  if self.expressionCtrl then
    self.expressionCtrl:destroy()
  end
  L_PhotoManager:releaseHead(self)
  if self.isPhotoTask then
  end
  if L_DeviceTpl:getIsMobile() then
    C_UniversalRenderPipeline.SetMobilePunctualLight(false)
  end
  C_RealWeather.MarkWeatherDirty()
  AzurWorld.photoMgr:ExitPagePhoto()
end

function this:show()
  self.bind.goWhiteCut = false
  self._isWhiteCutActive = false
  self.isWaitingCapture = false
  self:bindScreenTouch("+")
  self.batlleStartHandler = handler(self, self.onBattleStart)
  L_BattleManager:addListener(L_BattleManager.event.battleStart, self.batlleStartHandler)
  C_InputManager.ignoreLock = true
  C_InputManager.SetGamepadUIInputMap("PagePhoto", true)
  self:updateGamepadCursor()
  C_InputManager.SetLStickNavigationEnable(false)
end

function this:hide()
  self:bindScreenTouch("-")
  if self.isRecording or self.recordStartAudio then
    self:cancelRecord()
  end
  if self.batlleStartHandler then
    L_BattleManager:removeListener(L_BattleManager.event.battleStart, self.batlleStartHandler)
    self.batlleStartHandler = nil
  end
  C_InputManager.ignoreLock = false
  C_InputManager.SetGamepadUIInputMap("PagePhoto", false)
  C_InputManager.SetLStickNavigationEnable(true)
end

function this:onTopChange(options)
  if options.topLv == 0 then
    self:updateGamepadCursor()
  end
end

function this:onBattleStart()
  L_FlyMsgManager:showNormalMsg(L_BattleDataManager:getBattleBlockTips(L_Const.BattleBlockType.PhotographEntrance))
  L_UI:close(self.pageName)
end

function this:fadeIn()
  local data = {
    coverdTime = 0.9,
    fadeOut = true,
    fadeIn = false,
    isCompleteClose = true
  }
end

function this:initTop()
  C_IntegrateMgr.TopBarModule:setTopBarCloseFunc(function()
    if L_PhotoManager.sceneId ~= nil then
      L_GameUtil.showCommonTip({
        txtContent = L_WordsTpl:getValue("notice_photo_sceneQuit"),
        confirmCallback = function()
          L_PhotoManager:backToNormalScene()
          L_PhotoManager.isGoScene = false
        end
      })
    else
      L_UI:close(self.pageName)
    end
  end)
end

function this:initZoom()
  local fixFollow = C_CameraManager.GetFixedFollow()
  if fixFollow then
    local function fix(isVolume)
      local target = self.mediator.target
      
      self.faceIn = isVolume
      if target then
        self:translateIK(self.mediator.isViewLine, false, self.mediator.target)
      end
      local cameraController = C_CameraManager.GetTactics(C_ECameraType.Photo)
      if not isVolume and cameraController and cameraController.ResetDistanceLimit ~= nil then
        cameraController:ResetDistanceLimit()
      end
    end
    
    function fixFollow.zoomInAction()
      fix(true)
    end
    
    function fixFollow.zoomOutAction()
      fix(false)
    end
  end
end

function this:bindScreenTouch(sign)
  self.onDragStartHandle = self.onDragStartHandle or L_CommonUtil.handle(self.onTouch_dragStart, self)
  self.onDragHandle = self.onDragHandle or L_CommonUtil.handle(self.onTouch_drag, self)
  self.onDragEndHandle = self.onDragEndHandle or L_CommonUtil.handle(self.onTouch_dragEnd, self)
  self.onClickEmptyHandle = self.onClickEmptyHandle or L_CommonUtil.handle(self.onClickEmpty, self)
  C_ScreenTouch.OnUI_DragStart(sign, self.onDragStartHandle)
  C_ScreenTouch.OnUI_Drag(sign, self.onDragHandle)
  C_ScreenTouch.OnUI_DragEnd(sign, self.onDragEndHandle)
  C_ScreenTouch.On_Click(sign, self.onClickEmptyHandle)
end

function this:onTouch_dragStart(gesture)
  self.touchViewHold = gesture.go == self.bindComponents.viewHold.gameObject
  if self.touchViewHold then
    self:startHeadBoard()
  end
end

function this:onTouch_drag(gesture)
  if not self.touchViewHold then
    return
  end
  local parent = self.bindComponents.viewHold.parent
  local width = parent.rect.width * 0.48
  local height = parent.rect.height * 0.48
  local temp = L_GameUtil.spToLpInRectangle(parent, gesture.position)
  temp.x = math.clamp(temp.x, -width, width)
  temp.y = math.clamp(temp.y, -height, height)
  L_Vector3.setAnchored(self.bindComponents.viewHold, temp)
  self:ikReadViewHold(self.mediator.target)
end

function this:onTouch_dragEnd()
  if self.touchViewHold then
    self:startHideHeadBoard()
  end
  self.touchViewHold = nil
end

function this:startHeadBoard()
  self:shutdownHeadBoard()
  self.bindComponents.headBoard.gameObject:ActiveTrans(true)
  self:refreshHeadBoard()
end

function this:startHideHeadBoard()
  if self.headTimer then
    return
  end
  self.headTimer = Timer.once(3, function()
    self.bindComponents.headBoard.gameObject:ActiveTrans(false)
    self.headTimer = nil
  end, nil, self.gameObject)
end

function this:updateHeadBoard()
  local target = self.mediator.target
  if target and target.entity.transform.gameObject.activeSelf then
    local headBoard = self.bindComponents.headBoard
    if headBoard.gameObject.activeSelf then
      self:refreshHeadBoard()
    end
  else
    self:shutdownHeadBoard()
  end
end

function this:shutdownHeadBoard()
  if self.headTimer == nil then
    return
  end
  self.bindComponents.headBoard.gameObject:ActiveTrans(false)
  Timer.remove(self.headTimer)
  self.headTimer = nil
end

function this:cleanupHeadBoardCallback()
  if not self.mediator then
    return
  end
  local target = self.mediator.target
  if target and target.model then
    local grounderIK = target.model:GetComponentByType(typeof(C_GrounderIK))
    if grounderIK then
      grounderIK.OnPostIK = nil
    else
      local characterControlProperty = target.data.characterControlProperty
      characterControlProperty:RemovePostUpdate(target)
    end
  end
end

function this:refreshHeadBoard()
  local headBoard = self.bindComponents.headBoard
  local target = self.mediator.target
  if target then
    local headCenter = L_Vector3.getTransformPoint(target.entity.data.characterControlProperty.headTran, -0.06, 0, 0)
    local camera = C_CameraManager.mainCamera
    local view = camera:WorldToScreenPoint(headCenter)
    local pos = L_Vector3.screenToLocalInRectangle(headBoard.parent, view)
    L_Vector3.setAnchored(headBoard, pos)
    local dis = C_CameraManager.GetTactics(C_ECameraType.Photo):GetCameraDis()
    local fov = 60 / C_CameraManager.GetTactics(C_ECameraType.Photo):GetCameraFov()
    dis = dis / fov
    local size = 0
    if 1 <= dis then
      size = 50 + 300 / (dis * dis)
    else
      size = 50 + 300 / dis
    end
    L_Vector3.setUISize(headBoard, L_Vector3.getTemp(size, size))
  end
end

function this:injectMediator()
  local calls = {
    target = handler(self, self.translateTarget),
    isUI = handler(self, self.translateUI),
    isViewLine = handler(self, self.translateIK),
    bevMode = handler(self, self.translateBevMode),
    takeMode = handler(self, self.translateTakeMode),
    playFaceActionId = handler(self, self.translateFaceActionId)
  }
  local bevMediator = self.modules.bev:getMediators()
  self.mediator:addHandlers(calls)
  self.mediator:addHandlers(bevMediator)
  L_PhotoManager.util:injectMediator_setting()
  self.mediator:invokeAll()
  L_PhotoManager:createOriWorldData()
  local paramTpl = L_GameTpl:getPhotographParamTpl()
  local windTpl = paramTpl:getTplById(L_Const.photoParam.windForce)
  C_RealWeather.SetPower(paramTpl:getParam(windTpl) / 50)
end

function this:translateMenu(isShow, old)
  self.modules.menu.gameObject:ActiveTrans(isShow)
end

function this:translateGrid(isShow)
  self.bind.goGrid = isShow
end

function this:translateTarget(entity, oldEntity, isQuick)
  if oldEntity and oldEntity.entity then
    self:translateIK(false, false, oldEntity)
    if oldEntity.model then
      local grounderIK = oldEntity.model:GetComponentByType(typeof(C_GrounderIK))
      if grounderIK then
        grounderIK.OnPostIK = nil
      else
        local characterControlProperty = oldEntity.data.characterControlProperty
        characterControlProperty:RemovePostUpdate(oldEntity)
      end
    end
    if oldEntity.entity and not oldEntity.data.active then
      local stateMachine = L_PhotoManager:getStateMachine(oldEntity.data.entityId)
      if stateMachine then
        stateMachine:reset()
      end
    end
  end
  if entity then
    local isMount = AzurWorld.playerMgr.myPlayerData:GetPlayerIsRidingMount()
    if not isMount then
      C_CameraManager.PlayBindTarget(entity.transform:GetRawTransform(), isQuick == true)
    else
      local mountEntity = AzurWorld.playerMgr.myPlayerData:GetPlayerMainControl(false)
      C_CameraManager.PlayBindTarget(mountEntity.transform:GetRawTransform(), isQuick == true)
    end
    L_PhotoManager:sendEvent(L_PhotoManager.event.selectPhotoHeroChange, entity.data.UUID)
    self:translateIK(self.mediator.isViewLine, false, entity)
    if self.expressionCtrl then
      self.expressionCtrl:setTarget(entity)
    end
    self:populateHeroList()
  end
end

function this:translateUI(isShow, old)
  self.bind.goCloseHide = not isShow
  self.bind.goFuncPanel = isShow
  self.bind.goCommonBg = isShow
  self._isUIVisible = isShow
  if not isShow then
    self.isGamepadCursorEnabled = false
  end
  if isShow then
    self.modules.menu:refreshMaskableList()
  end
  self:updateGamepadCursor()
end

function this:translateIK(isIK, old, entity)
  self.bindComponents.viewHold.gameObject:ActiveTrans(isIK)
  entity = entity or self.mediator.target
  if entity and entity.entity then
    local characterControlProperty = entity.entity.data.characterControlProperty
    if isIK then
      local point = self:ikReadViewHold(entity)
      characterControlProperty:EnableIK(entity, point)
    elseif self.faceIn then
      characterControlProperty:EnableIK(entity, C_CameraManager.mainCamera.transform)
    else
      characterControlProperty:DisableIK(entity)
    end
  end
end

function this:ikReadViewHold(csEntity)
  local characterControlProperty = csEntity.entity.data.characterControlProperty
  local point = characterControlProperty:GetForwardIKPoint(csEntity)
  local pos = L_Vector3.getAnchored(self.bindComponents.viewHold)
  local camera = C_CameraManager.mainCamera
  local transTarget = self.mediator.target.entity.transform:GetRawTransform()
  local dis = camera.transform:Distance(transTarget)
  pos = pos / 250
  local transHead = characterControlProperty.headTran
  local height = transHead:Distance(transTarget)
  local forwardCam = camera.transform.forward
  local forwardPlayer = transTarget.forward
  forwardCam.y = 0
  forwardPlayer.y = 0
  local angle = C_Vector3.Angle(forwardCam, forwardPlayer)
  local sign = angle < 90 and 1 or -1
  L_Vector3.setLocalPos(point, L_Vector3.getTemp(sign * pos.x, height + pos.y, dis))
  return point
end

function this:translateBevMode(mode)
  local isRecord = mode == L_Const.photoBevMode.recording
  if not isRecord and (self.isRecording or self.recordStartAudio) then
    self:cancelRecord()
  end
end

function this:translateTakeMode(mode)
  self.bind.goRetarget = mode == L_Const.photoTakeMode.street
end

function this:capture()
  self.bind.goWhiteCut = true
  self._isWhiteCutActive = true
  self.bind.goCaptureArea = true
  L_PhotoManager:capture(function(t2d)
    if C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, INPUT_AREA_DETAIL) then
      C_UIPageAreaStateMachine.instance:Pop()
    end
    L_UI:open("pagePhotoPreview", {
      rt = t2d,
      isPhotoTask = self.isPhotoTask,
      openCallback = function()
        if self.isBind then
          self.bind.goWhiteCut = false
        end
      end
    }, function()
      if not L_CommonUtil.isValid(self.gameObject) then
        return
      end
      self.bind.captureArea = false
    end)
    local sceneId = AzurWorldInstance.CurWorldId
    local worldAreaId = AzurWorld.areaManager:GetMapAreaId()
    L_AchievementUtil.req_clientBehaviourRecord(L_Const.commonCondition.RegionPhotoTimes, {
      sceneId,
      worldAreaId,
      1
    }, function()
      L_AudioUtil.playSound("Play_SFX_System_UI_Photograph_Take")
      printf("req_clientBehaviourRecord", sceneId, worldAreaId)
    end)
  end, nil, nil)
  xpcall(function()
    L_PhotoManager:pointLogCapture(1)
  end, function(str)
    errorf(str)
  end)
  C_PhotoPlayManager:RecordInShotHeros()
  self:updateGamepadCursor()
end

function this:recording(anim_bevNode, bevBind)
  if not self.isRecording then
    if self.isWaitingCapture then
      return
    end
    self.isWaitingCapture = true
    self.bindComponents.movieCapture.gameObject:SetActive(true)
    
    local function startCapture()
      self.recordStartTask = nil
      self.recordStartAudio = nil
      local res = self.bindComponents.movieCapture:StartCapture(handler(self, self.onRecordCompleted))
      if not res then
        self.isWaitingCapture = false
        return
      end
      self.isRecording = true
      self.bind.goRecorder = true
      self.recordSecond = 0
      self:refreshRecording()
      bevBind.filled_imgBev = 0
      self.recordTimer = Timer.repeated(0, function()
        self.recordSecond = self.recordSecond + Unity.Time.deltaTime
        if self.recordSecond >= _MovieTimeLimit then
          Timer.remove(self.recordTimer)
          self.recordTimer = nil
          if self.isRecording then
            self:recording()
          end
        else
          self:refreshRecording()
        end
        local percent = math.clamp(math.floor(self.recordSecond % 60) / _MovieTimeLimit, 0, 1)
        bevBind.filled_imgBev = math.lerp(0, 1, percent)
      end)
      anim_bevNode = anim_bevNode or self.bindComponents.anim_bevNode
      if anim_bevNode then
        anim_bevNode:Play("anim_pagephoto_bottom_press")
      end
    end
    
    self.recordStartAudio = L_AudioUtil.playSound("Play_SFX_System_UI_General_Record_Start", nil, function()
      self.recordStartTask = FrameScheduler.add(startCapture, 1)
    end)
    xpcall(function()
      L_PhotoManager:pointLogCapture(2)
    end, function(str)
      errorf(str)
    end)
  else
    if self.recordSecond < 0.5 then
      return
    end
    if self.recordTimer then
      Timer.remove(self.recordTimer)
      self.recordTimer = nil
    end
    self.isRecording = false
    self.bind.goRecorder = false
    self.bindComponents.movieCapture:StopCapture()
    L_AudioUtil.playSound("Play_SFX_System_UI_General_Record_Stop")
    anim_bevNode = anim_bevNode or self.bindComponents.anim_bevNode
    if anim_bevNode then
      anim_bevNode:Play("anim_pagephoto_bottom_release")
    end
  end
end

function this:refreshRecording()
  self.bind.imgRecordIcon = not math.isEmpty(self.recordSecond)
  self.bind.txtRecord = string.format("%02d:%02d", math.floor(self.recordSecond / 60), math.floor(self.recordSecond % 60))
end

function this:cancelRecord()
  if self.recordStartTask then
    FrameScheduler.remove(self.recordStartTask)
    self.recordStartTask = nil
  end
  L_AudioUtil.stopSound(self.recordStartAudio)
  self.recordStartAudio = nil
  self.isWaitingCapture = false
  if self.recordTimer then
    Timer.remove(self.recordTimer)
    self.recordTimer = nil
  end
  self.isRecording = false
  self.bind.goRecorder = false
  self.bindComponents.movieCapture:CancelCapture()
end

function this:onRecordCompleted(res, path)
  if res then
    if C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, INPUT_AREA_DETAIL) then
      C_UIPageAreaStateMachine.instance:Pop()
    end
    if self._isCoveredByCommonTip then
      L_UI:close("pageCommonTip")
    end
    L_UI:open("pagePhotoPreview", {moviePath = path})
    self:refreshRecordingProgress()
  else
    self.isWaitingCapture = false
  end
end

function this:translateFaceActionId(actionId)
  if not self.mediator.target or not actionId then
    return
  end
  if not self.expressionCtrl then
    self.expressionCtrl = require("ui.pages.photo.photoExpressionController").new()
    self.expressionCtrl:setTarget(self.mediator.target)
  end
  if actionId == L_Const.photoParam.defaultFace then
    self.expressionCtrl:stop()
  else
    local tpl = _PhotographParamTpl:getTplById(actionId)
    local param = _PhotographParamTpl:getParam(tpl)
    local animNames = string.split(param, "|")
    local index = 0
    
    local function nextAnim()
      if index < #animNames then
        index = index + 1
        self.expressionCtrl:play(animNames[index], false, nextAnim)
      end
    end
    
    nextAnim()
  end
end

function this:onEvent_ShortCutMount()
  if not C_IntegrateMgr.SystemUnlockModule:getSystemIsOpen(L_SystemConst.enum.mount) then
    return
  end
  local mountId = L_MountStore:getEquipMountId()
  if not mountId or mountId < 1 then
  end
  if AzurWorld.playerMgr.myPlayerData.isMountMainControl then
    AzurWorld.photoMgr.unitAdapter:SwitchOutMountMainControl()
  else
    if not C_MountUtil.CheckSceneCanMount() then
      return
    end
    AzurWorld.photoMgr.unitAdapter:SwitchToMountMainControl()
  end
end

function this:onEvent_ShortCutMountFly()
  local status = L_Const.WorldMapPlayerMountStatusType.WMPMST_FLY
  if status == L_PlayerStore:getMountStatus() then
    return
  end
  if not AzurWorld.playerMgr.myPlayerData:GetPlayerIsRidingMount() then
    return
  end
  if not AzurWorld.mountMgr:CheckCanChangeMountStatus(C_WorldMapPlayerMountStatusType.WmpmstFly) then
    return
  end
  if not C_MountUtil.CheckCanMountSwitchToStatus(mountGuid, C_WorldMapPlayerMountStatusType.WmpmstFly) then
    return
  end
  AzurWorld.photoMgr.mountStatus = C_WorldMapPlayerMountStatusType.WmpmstFly
  AzurWorld.photoMgr.unitAdapter:SwitchMountMainControlStatus()
end

function this:initHeroList(mainHeroEntity)
  if self.modeController == nil then
    self.modeController = require("ui.pages.HeroPanel.controller.heroListModeController").new()
  end
  self.heroGuidList = self:getAllHeroList()
  self._heroId2FormationData = self:getFormationData()
  self:sortHeroGuidList()
  if not self.isMount then
    if AzurWorld.HomeMgr.isInHome then
      self.modeController:setSelectGuid(mainHeroEntity.data.UUID, true)
    elseif AzurWorld.playerMgr.myPlayerData.isFormationMainControl then
      self.modeController:setSelectGuid(L_FormationManager:getControl(L_FormationConst.FormationType.world), true)
    else
      self.modeController:setSelectGuid(L_HeroStore:getDefaultHeroGuid(), true)
    end
  else
    self.modeController:setSelectGuid(L_FormationManager:getControl(L_FormationConst.FormationType.world), true)
  end
  self.heroIndex = self:getHeroIndex()
  self.initHeroId = self:getHeroId()
  self:refreshChangeHeroBtn(self.initHeroId)
  self:populateHeroList()
  self.bind.activeListHeroHeads = false
  self.bind.goBasePanel = true
end

function this:switchPhotoHero(heroId, callback)
  if self.isMount then
    L_FlyMsgManager:showNormalMsgByKey("notice_photo_noswitchhero")
    return
  end
  if not AzurWorld.playerMgr.myPlayerData.isSandTableMainControl then
    return
  end
  if not L_PhotoManager:checkCanSwitchHero(heroId) then
    L_FlyMsgManager:showNormalMsgByKey("notice_pagePhoto_01")
    return
  end
  if L_PhotoManager:isHeroCaressing(self.mediator.target) then
    L_PhotoManager:showMsgCaressing()
    return
  end
  if self.mediator.target and self.mediator.target.data then
    local machine = L_PhotoManager:getStateMachine(self.mediator.target.data.entityId)
    if machine then
      machine:reset()
    end
  end
  self:switchPhotoHeroWithPreview(heroId, function(entity)
    local mainHeroEntity = AzurWorld.playerMgr.myPlayerData:GetPlayerMainControl(false)
    L_PhotoManager:setMediatorTarget(mainHeroEntity)
    if callback then
      callback(mainHeroEntity)
    end
    L_PhotoManager:sendEvent(L_PhotoManager.event.photoSwitchHero)
  end)
end

function this:switchPhotoHeroWithPreview(heroId, callback)
  if not self.isBind or not self.modeController then
    return
  end
  if AzurWorld.photoMgr.isSwitching then
    AzurWorld.photoMgr:SwitchHero(heroId)
    return
  end
  local mainHero = AzurWorld.playerMgr.myPlayerData:GetPlayerMainControl(false)
  if not L_CommonUtil.isValid(mainHero) then
    return
  end
  local previousHeroId = self._displayHeroGuid or self.modeController:getSelectGuid()
  local mediator = self.mediator
  self:onEvent_selectPhotoHeroChange(heroId)
  AzurWorld.photoMgr:SwitchHero(heroId, function(entity)
    if not self.isBind or self.mediator ~= mediator or L_PhotoManager:getMediator() ~= mediator then
      return
    end
    if not L_CommonUtil.isValid(entity) then
      self:onEvent_selectPhotoHeroChange(previousHeroId)
      return
    end
    if callback then
      callback(entity)
    end
  end)
end

function this:getHeroIndex()
  for i, v in ipairs(self.heroGuidList or table.empty) do
    if self.modeController:getSelectGuid() == v then
      return i
    end
  end
  return 1
end

function this:getHeroId()
  local heroId = L_PhotoManager.cacheTempHeroId
  return heroId or self.heroGuidList[self.heroIndex]
end

function this:getFormationData()
  local formationType = L_FormationConst.FormationType.world
  local posData = L_FormationManager:getFormationPosData(formationType)
  local data = {}
  for i, guid in pairs(posData) do
    if not math.isEmpty(guid) then
      data[guid] = i
    end
  end
  return data
end

function this:getAllHeroList()
  local list = {}
  for i, v in pairs(L_HeroStore:getAllHero()) do
    table.insert(list, L_HeroStore:getHeroGuid(v))
  end
  return list
end

function this:sortHeroGuidList()
  table.sort(self.heroGuidList, function(a, b)
    local heroDataA = self.modeController:getHero(a)
    local heroDataB = self.modeController:getHero(b)
    if heroDataA == nil or heroDataB == nil then
      return a < b
    end
    local configA = L_ItemTplManager:getHeroItem(L_HeroStore:getHeroConfigId(heroDataA))
    local configB = L_ItemTplManager:getHeroItem(L_HeroStore:getHeroConfigId(heroDataB))
    local isOutA = self._heroId2FormationData[a] or math.huge
    local isOutB = self._heroId2FormationData[b] or math.huge
    if isOutA ~= isOutB then
      return isOutA < isOutB
    end
    local priorityOrder = {
      function()
        return L_HeroStore:getHeroLevel(heroDataA), L_HeroStore:getHeroLevel(heroDataB)
      end,
      function()
        return configA.quality, configB.quality
      end,
      function()
        return L_HeroStore:getHeroStar(heroDataA), L_HeroStore:getHeroStar(heroDataB)
      end
    }
    for _, getPriorityValue in ipairs(priorityOrder) do
      local valueA, valueB = getPriorityValue()
      if valueA ~= valueB then
        return valueB < valueA
      end
    end
    return a < b
  end)
end

function this:populateHeroList()
  if not self.heroGuidList then
    return
  end
  local tempData = {}
  local formationData = self:getFormationData()
  for k, v in ipairs(self.heroGuidList) do
    local heroId = v
    local hero = self.modeController:getHero(heroId)
    local heroConfigId = L_HeroStore:getHeroConfigId(hero)
    local tpl = _heroTpl:getTplById(heroConfigId)
    local elementId = _heroTpl:getElement(tpl)
    local elementTypeTpl = L_GameTpl:getElementTypeTpl()
    local bgIconPath = elementTypeTpl:getProfessionColor(elementTypeTpl:getTplById(elementId), L_Const.professionColorType.circle)
    self.bind.professionBg = bgIconPath
    local professionTpl = L_GameTpl:getProfessionTpl()
    local professionIcon = professionTpl:getIcon(professionTpl:getTplById(_heroTpl:getPosition(tpl)))
    local rarity = _heroTpl:getRarity(tpl)
    local rarityTpl = L_RarityTpl:getTplById(rarity)
    local colorCfg = L_RarityTpl:getColorCircle(rarityTpl)
    for id, _ in pairs(formationData) do
      if id == heroId then
        colorCfg = "#eaffaa"
      end
    end
    local _, color = C_ColorUtility.TryParseHtmlString(colorCfg)
    if k ~= self.heroIndex then
      table.insert(tempData, {
        id = heroId,
        txtLevel = string.format("%02d", L_HeroStore:getHeroLevel(hero)),
        imgCarrer = professionIcon,
        carrerBg = bgIconPath,
        selected = k == self.heroIndex,
        qualityColor = color,
        isPhotoHead = true,
        gamepadNoUseMaskBtn = true
      })
    end
  end
  self.bind.listHeroHeads:clear()
  self.bind.listHeroHeads:insert_array(tempData)
end

function this:onClickHeroHead(bind)
  L_PhotoManager.cacheTempHeroId = nil
  self:switchPhotoHero(bind.id, function()
    if not self.isBind then
      return
    end
    if self.modeController:getSelectGuid() == bind.id then
      return
    end
    self.modeController:setSelectGuid(bind.id)
  end)
end

function this:onClickChangeHeroBtn()
  local isShow = not self.bind.activeListHeroHeads
  self.bind.activeListHeroHeads = isShow
  self.bind.goBasePanel = not isShow
  self:showListHeroHeads(true)
end

function this:onClickEmpty()
  if self.bind.activeListHeroHeads == true then
    self:showListHeroHeads(false)
  end
end

function this:showListHeroHeads(isShow)
  self.bind.activeListHeroHeads = isShow
  self.bind.goBasePanel = not isShow
  if isShow then
    local animName = "anim_photogroup_heroheads_in"
    if L_DeviceTpl:getIsPc() then
      self.bindComponents.anim_heroHeads:Play(animName)
    else
      self.bindComponents.anim_heroHeads:Play(animName .. "_photo")
    end
  else
    self.bindComponents.anim_heroHeads:Stop()
  end
  self.bind.activeBgR1 = not isShow
  self.bind.activeBgR2 = not isShow
  self.bind.activeBev = not isShow
  self.bind.activeReset = not isShow
  if isShow then
    self:populateHeroList()
  end
  self:updateGamepadCursor()
end

function this:refreshHeroHead(newHeroID, oldHeroID)
  if not self.modeController then
    return
  end
  for k, v in ipairs(self.heroGuidList) do
    local heroId = v
    local heroData = self.modeController:getHero(heroId)
    local heroItem = L_ItemManager:parseHeroItem(L_HeroStore:getHeroConfigId(heroData))
    local configId = L_HeroStore:getHeroConfigId(heroData)
    local clothingId = AzurWorld.heroMgr:GetUsingClothingId(heroId, configId)
    local heroHeadAvatarTexture = L_GameUtil.getAvatarTexturePath(clothingId, L_Const.resourceIndexOfAvatarTextureInHeroTpl.small)
    if heroId == L_HeroStore:getDefaultHeroGuid() then
      heroHeadAvatarTexture = ""
    end
    local tpl = _heroTpl:getTplById(heroData.configId)
    local elementId = _heroTpl:getElement(tpl)
    local elementTypeTpl = L_GameTpl:getElementTypeTpl()
    local bgIconPath = elementTypeTpl:getProfessionColor(elementTypeTpl:getTplById(elementId), L_Const.professionColorType.circle)
    local professionTpl = L_GameTpl:getProfessionTpl()
    local professionIcon = professionTpl:getIcon(professionTpl:getTplById(_heroTpl:getPosition(tpl)))
    self.bind.listHeroHeads:change(k, {
      id = heroId,
      imgHead = heroHeadAvatarTexture,
      txtLevel = string.format("%02d", L_HeroStore:getHeroLevel(heroData)),
      colorCircle = heroItem.qualityColor,
      selected = heroId == newHeroID,
      imgCarrer = professionIcon,
      carrerBg = bgIconPath
    })
  end
end

function this:refreshChangeHeroBtn(heroID)
  heroID = heroID or self:getHeroId()
  self._displayHeroGuid = heroID
  self.modules.changeHeroBtnImgIn.bind.selected = true
  self.modules.changeHeroBtnImgIn.bind.isPhotoHead = true
  if heroID == L_HeroStore:getDefaultHeroGuid() then
    self.bind.changeHeroBtnImg = ""
    L_PhotoManager:fillMainHead(self, self.bindComponents.changeHeroBtnTrs.gameObject, nil, L_Const.avatarTextureIndex.head)
    self.pBind = self.pBind or {}
    self.modules.changeHeroBtnImgIn:setHeroGUID(heroID)
  else
    L_PhotoManager:releaseHead(self)
    if self.pBind then
      L_PhotoManager:releaseHead(self.pBind)
    end
    local heroData = self.modeController:getHero(heroID)
    local configId = L_HeroStore:getHeroConfigId(heroData)
    local heroItem = L_ItemManager:parseHeroItem(configId)
    if heroItem then
      local clothingId = AzurWorld.heroMgr:GetUsingClothingId(heroID, configId)
      local heroHeadAvatarTexture = L_GameUtil.getAvatarTexturePath(clothingId, L_Const.resourceIndexOfAvatarTextureInHeroTpl.small)
      self.bind.changeHeroBtnImg = ""
      self.bind.changeHeroBtnImg = heroHeadAvatarTexture
    end
    self.modules.changeHeroBtnImgIn:setHeroGUID(heroID)
  end
end

function this:onEvent_selectPhotoHeroChange(heroID)
  if not self.isBind or not self.modeController then
    return
  end
  self.modeController:setSelectGuid(heroID, true)
  self.heroIndex = self:getHeroIndex()
  self:refreshHeroHead(heroID)
  self:refreshChangeHeroBtn(heroID)
end

function this:update()
  if self.mediator.isViewLine then
    self:updateHeadBoard()
  end
  self:UpdateCameraTrans()
  self:updateGamepadCamera()
  self:updateVirtualCursorClickForHeroList()
  self:updateVirtualCursorDragViewHold()
end

function this:UpdateCameraTrans()
  local axis = self._gamepadCameraAxis
  if not axis then
    return
  end
  local stickActive = axis.x * axis.x + axis.y * axis.y > 1.0E-4
  if stickActive then
    local num = 0.011
    self.modules.bev:setScreen(-axis.x * num, axis.y * num)
    local joystick = self.modules.bev.bindComponents.cameraJoystick
    if joystick then
      C_JoystickManager.SetJoystickHandlePosition(joystick, axis)
    end
    if not self._isGamepadGridShown then
      self:translateGrid(true)
      self._isGamepadGridShown = true
    end
  else
    if self._isGamepadGridShown then
      self:translateGrid(false)
      self._isGamepadGridShown = false
    end
    local joystick = self.modules.bev.bindComponents.cameraJoystick
    if joystick and C_InputManager.IsEnableGamePad then
      C_JoystickManager.SetJoystickHandlePosition(joystick, C_Vector2(0, 0))
    end
  end
end

function this:InitChangeCamTabList()
  local tabList = {
    CAMERA_PRESET_TYPE.FAR,
    CAMERA_PRESET_TYPE.MIDDLE,
    CAMERA_PRESET_TYPE.NEAR
  }
  self.modules.camTabList:setData(tabList, handler(self, self.onSelectCamTabId), CAMERA_PRESET_TYPE.MIDDLE)
end

function this:onSelectCamTabId(tabId)
  if self.comTabId == tabId then
    return
  end
  self.comTabId = tabId
  self:switchCameraPreset(tabId)
end

function this:switchCameraPreset(index)
  if index <= 0 or index > #cameraPreset then
    return
  end
  local dis = cameraPreset[index]
  local fixFollow = C_CameraManager.GetFixedFollow()
  local cameraController = C_CameraManager.GetTactics(C_ECameraType.Photo)
  if fixFollow then
    if index == 3 then
      C_CameraManager.GetTactics(C_ECameraType.Photo):SetCameraDis(dis)
      if C_CameraManager.isNeedShowFace then
        fixFollow:ZoomInWithTarget()
      end
    else
      fixFollow:ZoomOutWithTarget()
      cameraController:StopBehavior(CS.Lens.Gameplay.Modules.BigWorld.CameraBehaviorComponent.BehaviorEnum.EDis)
      cameraController:ResetDistanceLimit()
      cameraController:SetCameraDis(dis)
    end
  end
end

function this:onPhotoTask()
  self.bind.goMenu = false
  self.bind.activeTogList = false
  self.bind.activeTogTakeMode = false
end

function this:sceneFunc(options)
  if AzurWorldInstance.CurWorldId == 851 then
    FrameScheduler.add(function()
      local mediator = L_PhotoManager:getMediator()
      if mediator then
        mediator:setPhotoParmVal(804, 0.6)
      end
    end, 1, self.uiBinding)
  end
end

function this:setShortcutGuidePCActive(isShow)
  local args = CS.Lens.Gameplay.UI.ModuleShortcutGuidePcUiPanelEventArgs()
  args.isLuaEvent = true
  args.luaTable = {shortcutGuidePcUiPanel = 8}
  if isShow then
    C_ExternalManager.DispatchEvent(C_EExternalEventType.ShortcutGuidePcShowUiPanel, args)
  else
    C_ExternalManager.DispatchEvent(C_EExternalEventType.ShortcutGuidePcHideUiPanel, args)
  end
end

function this:refreshGamepadUI()
  self.bind.goGamepadRoot = C_InputManager.IsEnableGamePad
  if self:isUIVisible() then
    if self.menuStateChangeTriggered then
      if self.isMenuOn then
        self.isMenuOn = false
      end
      self:cancelMenuOnPending()
      self.menuOnPendingTaskId = FrameScheduler.add(function()
        self.menuOnPendingTaskId = nil
        self.isMenuOn = true
        self:refreshGamepadUI()
      end, 24)
      self.menuStateChangeTriggered = false
    elseif self.menuHideTriggered then
      self:cancelMenuOnPending()
      self.isMenuOn = false
      self.menuHideTriggered = false
    end
    self.isOpenMenuEnabled = not self.isMenuOn and self.menuOnPendingTaskId == nil
    self.isCloseMenuEnabled = self.isMenuOn
    self.bind.goGamepadTextSettings = self.isOpenMenuEnabled
    self.bind.goGamepadCloseAnchor = self.isCloseMenuEnabled
  else
    self.isOpenMenuEnabled = false
    self.isCloseMenuEnabled = false
    self.bind.goGamepadTextSettings = false
    self.bind.goGamepadCloseAnchor = false
  end
  if self.isPhotoTask then
    self.bind.goGamepadTextSettings = false
  end
end

function this:cancelMenuOnPending()
  if self.menuOnPendingTaskId then
    FrameScheduler.remove(self.menuOnPendingTaskId)
    self.menuOnPendingTaskId = nil
  end
end

function this:refreshBottomGamepadCuts()
  if not C_InputManager.IsEnableGamePad then
    return
  end
  if self.isPhotoTask then
    self:_switchBottomGamepadCutsGroup("cursor_off_char_only_trans")
    return
  end
  local groupName
  if not self:isUIVisible() or self:isWhiteCutActive() or self:isCoveredByCommonTip() or self:isHeroListVisible() then
    groupName = "ui_off"
  elseif self:isGamepadCursorVisible() then
    groupName = "cursor_on"
  elseif self.gamepadControlMode == CONTROL_MODE.CAMERA then
    groupName = "cursor_off_camera_trans"
  else
    groupName = "cursor_off_char_move"
  end
  self:_switchBottomGamepadCutsGroup(groupName)
end

function this:_switchBottomGamepadCutsGroup(groupName)
  local args = CS.Lens.Gameplay.UI.BottomGamepadCutsEventArgs()
  args.isLuaEvent = true
  args.luaTable = {
    moduleOrPageName = self.pageName,
    changeGroupName = groupName
  }
  C_ExternalManager.DispatchEvent(C_EExternalEventType.BottomGamepadCutsGroupChange, args)
end

function this:isUIVisible()
  return self._isUIVisible
end

function this:isWhiteCutActive()
  return self._isWhiteCutActive
end

function this:isCoveredByCommonTip()
  return self._isCoveredByCommonTip
end

function this:isHeroListVisible()
  return self.bind.activeListHeroHeads == true
end

function this:isGamepadCursorVisible()
  return C_InputManager.IsEnableGamePad and self:isUIVisible() and not self:isWhiteCutActive() and self.isGamepadCursorEnabled
end

function this:updateGamepadCursor()
  local visible = self:isGamepadCursorVisible()
  L_PhotoManager:setPhotoCursorEnabled(visible)
  self:refreshGamepadUI()
  self:refreshBottomGamepadCuts()
  self:updateCharacterFreeze()
end

function this:toggleCursorMode()
  self.isGamepadCursorEnabled = not self.isGamepadCursorEnabled
  self:updateGamepadCursor()
end

function this:toggleControlMode()
  if self.isPhotoTask then
    return
  end
  if self.isGamepadCursorEnabled then
    return
  end
  if not self:isUIVisible() or self:isWhiteCutActive() then
    return
  end
  if self.gamepadControlMode == CONTROL_MODE.CHARACTER then
    self.gamepadControlMode = CONTROL_MODE.CAMERA
  else
    self.gamepadControlMode = CONTROL_MODE.CHARACTER
  end
  self:refreshBottomGamepadCuts()
  self:updateCharacterFreeze()
end

function this:onMainMovementForCamera(axis)
  self._gamepadCameraAxis = C_Vector2(0, 0)
  if not C_InputManager.IsEnableGamePad then
    return
  end
  if self.isGamepadCursorEnabled then
    return
  end
  if self.gamepadControlMode ~= CONTROL_MODE.CAMERA then
    return
  end
  if not self:isUIVisible() or self:isWhiteCutActive() then
    return
  end
  self._gamepadCameraAxis = axis
end

function this:updateCharacterFreeze()
  if self.isPhotoTask then
    return
  end
  local cursorVisible = self:isGamepadCursorVisible()
  local freeze = cursorVisible or not cursorVisible and self.gamepadControlMode == CONTROL_MODE.CAMERA
  C_InputManager.ForbidPlayerActions(freeze)
end

function this:onRStick(v2)
  self._rStick = v2
end

function this:onTriggerZoomIn(value)
  self._triggerZoomIn = value or 0
end

function this:onTriggerZoomOut(value)
  self._triggerZoomOut = value or 0
end

function this:onR1Down(isPress)
  self._isR1Pressed = true
end

function this:onR1Up(isPress)
  self._isR1Pressed = false
end

function this:updateGamepadCamera()
  if not C_InputManager.IsEnableGamePad then
    self._triggerZoomIn = 0
    self._triggerZoomOut = 0
    return
  end
  if self:isWhiteCutActive() then
    return
  end
  local fixFollow = C_CameraManager.GetFixedFollow()
  if not fixFollow then
    return
  end
  if self._isR1Pressed then
    fixFollow:ApplyGamepadPinch(self._rStick.y)
  else
    fixFollow:ApplyGamepadRotate(self._rStick.x, self._rStick.y)
  end
  local triggerDelta = (self._triggerZoomIn or 0) - (self._triggerZoomOut or 0)
  if math.abs(triggerDelta) > 1.0E-4 then
    fixFollow:ApplyGamepadPinch(triggerDelta)
  end
end

function this:updateVirtualCursorClickForHeroList()
  if not self:isHeroListVisible() then
    self._lastVirtualCursorBtnState = false
    return
  end
  if not C_InputManager.IsEnableGamePad or not L_PhotoManager:isPhotoCursorEnabled() then
    self._lastVirtualCursorBtnState = false
    return
  end
  local btnDown = C_InputManager.GetVirtualMouseButton(0)
  if btnDown and not self._lastVirtualCursorBtnState and not Unity.EventSystems.EventSystem.current:IsPointerOverGameObject() then
    self:showListHeroHeads(false)
  end
  self._lastVirtualCursorBtnState = btnDown
end

function this:updateVirtualCursorDragViewHold()
  if not C_InputManager.IsEnableGamePad or not L_PhotoManager:isPhotoCursorEnabled() then
    if self._isDraggingViewHoldByCursor then
      self._isDraggingViewHoldByCursor = false
      self:startHideHeadBoard()
    end
    self._lastViewHoldDragBtnState = false
    return
  end
  local btnDown = C_InputManager.GetVirtualMouseButton(0)
  if not self._isDraggingViewHoldByCursor then
    if btnDown and not self._lastViewHoldDragBtnState then
      local cursorPos = C_InputManager.GetVirtualMousePosition()
      local cursorPos2D = C_Vector2(cursorPos.x, cursorPos.y)
      local viewHold = self.bindComponents.viewHold
      if viewHold and viewHold.gameObject.activeSelf and Unity.RectTransformUtility.RectangleContainsScreenPoint(viewHold, cursorPos2D, C_CameraManager.uiCamera) then
        self._isDraggingViewHoldByCursor = true
        self:startHeadBoard()
      end
    end
  elseif btnDown then
    local cursorPos = C_InputManager.GetVirtualMousePosition()
    local parent = self.bindComponents.viewHold.parent
    local width = parent.rect.width * 0.48
    local height = parent.rect.height * 0.48
    local temp = L_GameUtil.spToLpInRectangle(parent, C_Vector2(cursorPos.x, cursorPos.y))
    temp.x = math.clamp(temp.x, -width, width)
    temp.y = math.clamp(temp.y, -height, height)
    L_Vector3.setAnchored(self.bindComponents.viewHold, temp)
    self:ikReadViewHold(self.mediator.target)
  else
    self._isDraggingViewHoldByCursor = false
    self:startHideHeadBoard()
  end
  self._lastViewHoldDragBtnState = btnDown
end

function this:onControlSchemeChange()
  if self.isPhotoTask then
    self.gamepadControlMode = CONTROL_MODE.CAMERA
  else
    self.gamepadControlMode = CONTROL_MODE.CHARACTER
  end
  self.isGamepadCursorEnabled = false
  if L_UI:checkPageOpen(self.pageName) then
    self:updateGamepadCursor()
  end
  if self.jumpAction then
    if C_InputManager.IsEnableGamePad then
      local state = CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance.CurrentState
      if state and state.pageName == self.pageName and (state.areaName == INPUT_AREA_DETAIL or state.areaName == INPUT_AREA_TOP_RIGHT) then
        self.jumpAction:Disable()
      end
    else
      self.jumpAction:Enable()
    end
  end
  if not L_DeviceTpl:getIsPc() then
    self.bind.active_mobileNode = not C_InputManager.IsEnableGamePad and not self.isPhotoTask
  end
end

function this:onToggleCursorKey(isPress)
  if not self:isUIVisible() or self:isWhiteCutActive() then
    return
  end
  self:toggleCursorMode()
end

function this:onToggleControlKey(isPress)
  self:toggleControlMode()
end

function this:onHeroHeadsBack(isPress)
  self:onClickEmpty()
end

function this:onTriangleTabSwitch(isPress)
  if not C_InputManager.IsEnableGamePad then
    return
  end
  if not self:isUIVisible() or self:isWhiteCutActive() then
    return
  end
  if self.isPhotoTask then
    return
  end
  local menu = self.modules.menu
  if not menu then
    return
  end
  local targetTabId
  if menu.currentMenuTabId == L_Const.photoTabType.PROFESSIONAL then
    targetTabId = L_Const.photoTabType.SIMPLE
  else
    targetTabId = L_Const.photoTabType.PROFESSIONAL
  end
  menu:onSelectMenuTabId(targetTabId)
  L_AudioUtil.playSound("Play_SFX_System_UI_Photograph_Switch")
end

function this:onGamepadOption(isPress)
  self:exit()
end

function this:onGamepadTouchPad(isPress)
  if self.isPhotoTask then
    return
  end
  if not self.modules.menu:isMenuOn() then
    local groupId = self.lastGroupId
    if groupId == -1 then
      local arr = self.modules.menu.bind.mainList
      if arr:getLength() > 0 then
        local item = arr[1]
        if item then
          groupId = item.id
        end
      end
    end
    if 0 < groupId then
      self.modules.menu:refreshGroup(groupId)
    end
  elseif self.modules.menu:isMenuOn() then
    L_PhotoManager:sendEvent(L_PhotoManager.event.hideGroup)
    if C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, INPUT_AREA_DETAIL) then
      C_UIPageAreaStateMachine.instance:Pop()
    end
  end
end

function this:onPhotoMenuStateChange(_, newGroupId)
  if self.isOpenMenuEnabled or self.lastGroupId ~= newGroupId then
    self.lastGroupId = newGroupId
    self.menuStateChangeTriggered = true
  end
  if not self.isGamepadCursorEnabled then
    for _, v in ipairs(AUTO_CURSOR_GROUP) do
      if newGroupId == v then
        self.isGamepadCursorEnabled = true
        break
      end
    end
    if self.isGamepadCursorEnabled then
      self:updateGamepadCursor()
    end
  end
end

function this:onHideGroup()
  self.menuHideTriggered = true
  self.isGamepadCursorEnabled = false
  self:updateGamepadCursor()
end

function this:onShowGamepadCursor()
  if self.isGamepadCursorEnabled or not C_InputManager.IsEnableGamePad then
    return
  end
  self:toggleCursorMode()
end

function this:onNavAreaChange(areaName)
  if areaName == INPUT_AREA_TOP_RIGHT or areaName == INPUT_AREA_DETAIL then
    self._isR1Pressed = false
    if self.jumpAction and C_InputManager.IsEnableGamePad then
      self.jumpAction:Disable()
    end
  elseif areaName == INPUT_AREA_DEFAULT and self.jumpAction and C_InputManager.IsEnableGamePad then
    self.jumpAction:Enable()
  end
end

function this:refreshMoveBlockPos(groupId)
  if not self.isBind then
    return
  end
  if groupId < 0 then
    self.bindComponents.moblieMoveBlockTran.anchoredPosition = C_Vector2(-43, 11)
  else
    self.bindComponents.moblieMoveBlockTran.anchoredPosition = C_Vector2(380, 11)
  end
end

function this:refreshRecordingProgress()
  if not self.isBind then
    return
  end
  self.modules.bev.bind.filled_imgBev = 0
end

function this:onEvent_whiteCut(isShow)
  self.bind.goWhiteCut = isShow
  self._isWhiteCutActive = isShow
  self:updateGamepadCursor()
end

return this
