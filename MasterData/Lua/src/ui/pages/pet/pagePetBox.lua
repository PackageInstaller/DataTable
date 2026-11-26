local this = class("pagePetBox", G_UIPageBase)
local _petTpl = L_GameTpl:getPetTpl()
local _systemUnlockTpl = L_GameTpl:getSystemUnlockTpl()
local _systemFilterTpl = L_GameTpl:getSystemFilterTpl()
local _systemFiltertypeTpl = L_GameTpl:getSystemFiltertypeTpl()
local PetBoxScrollSpeed = 3000
local PetBoxScrollUnlockDelay = 1.1
local FilterScope = {CurrentBox = 1, AllBox = 2}
local TrailModeHideBindKeys = {
  "transformLast",
  "transformNext",
  "offset_boxInfo",
  "offset_downBg",
  "offset_rating",
  "offset_evoBtn",
  "offset_favorability",
  "offset_skinBtn",
  "btnRoot",
  "renameBtn",
  "btn_lock"
}
local CrownedPetTalentIds = {
  [3] = true,
  [4] = true,
  [5] = true,
  [6] = true
}
local GamepadNavigationAreas = {
  PetList = "AreaPetList",
  FilterPanel = "AreaFilterPanel",
  PetFilter = "AreaPetFilter",
  PetInfo = "AreaPetInfo",
  PetInfoHomePanel = "AreaPetInfoHomePanel",
  PetInfoMountPanel = "AreaPetInfoMountPanel",
  QuickPetBox = "AreaQuickPetBox"
}
local GamepadBottomShortCutGroups = {
  PetList = {
    "GroupPetList",
    "GroupPetListScrollView"
  },
  PetListReleaseMode = {
    "GroupPetListReleaseMode",
    "GroupPetListScrollViewReleaseMode"
  },
  PetListMoveMode = {
    "GroupPetListMoveMode",
    "GroupPetListMoveModeScrollView"
  },
  FilterPanel = "GroupFilterPanel",
  FilterPanelReleaseMode = "GroupFilterPanelReleaseMode",
  QuickPetBox = "GroupQuickPetBox"
}

function this:ctor(...)
  this.super.ctor(self, ...)
  self.data = {curIndex = 1}
  self.filterType = {
    [L_PetConst.filterPetBox.level] = "ui_pageHomeCenterPetStationedManage_01",
    [L_PetConst.filterPetBox.grade] = "ui_pageHomeCenterPetStationedManage_02",
    [L_PetConst.filterPetBox.labor] = "ui_pageHomeCenterPetStationedManage_04"
  }
  self.filterTypeOrder = {
    L_PetConst.filterPetBox.grade,
    L_PetConst.filterPetBox.level,
    L_PetConst.filterPetBox.labor
  }
  self._filterKeyDic = nil
  self._filteredPetList = {}
  self._filteredPetMap = {}
  self._filterPrevBoxIndex = nil
  self._filterResultLocked = false
  self._isTrailMode = false
end

function this.bind()
  return {
    loopListBox = {
      moduleName = "pages/pet/cellPetBox"
    },
    modulePetBoxProperty = {
      moduleName = "pages/pet/new/modulePetBoxInfo"
    },
    show_petBoxProperty = false,
    show_btnRoot = false,
    show_empty = false,
    list_dropdown = {
      moduleName = "modulePages/sortFilter/cellSortFilterDropdown"
    },
    txt_dropDown = "",
    toggleArrow = false,
    dropDownContent = false,
    go_curBoxIndex = true,
    curBoxIndex = "",
    curBoxName = "",
    go_changeBoxName = true,
    img_drag = "",
    img_outline_drag = "",
    edgeLeft_enable = false,
    edgeRight_enable = false,
    modulesPetRelease = {
      type = "toggleModule",
      isAsync = true,
      modulePetRelease = {
        assetName = "UI/Pages/Pet/modulePetRelease",
        moduleName = "pages/pet/modulePetRelease"
      }
    },
    togglePetRelease = "",
    modulePetReleaseActive = false,
    btnPetFreeActive = true,
    btnSortBoxActive = true,
    btnSortBoxListActive = true,
    module_pageTabSlider = {
      moduleName = "modulePages/modulePageTabSlider"
    },
    downBgActive = true,
    boxInfoActive = true,
    activeUnlockState = false,
    activelockState = false,
    show_filter_icon_on = true,
    modulesPetBoxEntrance = {
      type = "toggleModule",
      isAsync = true,
      modulePetBoxEntrance = {
        assetName = "UI/Pages/Pet/modulePetBoxQuick",
        moduleName = "pages/pet/moduleQuickPetBox"
      }
    },
    togglePetBoxEntrance = "",
    go_listPetBoxEntrance = false,
    activeNextHitArea = true,
    activelastHitArea = true,
    img_Enable = false,
    offset_boxfilter = false,
    module_pet = true,
    module_pageFilter = {
      moduleName = "pages/pet/new/modulePetFilter"
    },
    show_filterTitle = false,
    txt_filterTitle = "",
    go_commonPetList = true,
    go_filterPetList = false,
    petbox_Filter = {
      moduleName = "pages/pet/cellPetBox",
      pageType = L_PetConst.PageType.House
    },
    go_commonBoxInfo = true
  }
end

function this.methods()
  return {
    onSnapFinished = function(self, index)
      self.realIndex = index
      self.bindComponents.list_petBox:ScrollToCell(index, 3000, nil, function(idx)
        self:onPetBoxListScrollToIndex(idx)
      end)
      local snapIndex = index + 1
      local realBoxIndex = self:realSnapToItemIndex(snapIndex)
      self:setPointListActive(realBoxIndex)
      self:refreshCurBox()
    end,
    loopListBox = {
      onClick_Choose = function(self, id)
      end
    },
    onClick_orderPetBoxInfo = function(self)
      if self.isInFilter then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_petdna_type_isfilter"))
        return
      end
      L_UI:open("pagePetSortFilter", {
        boxIndex = self.data.curIndex,
        callback = function()
          self:refreshCurBox(true)
        end
      })
    end,
    onClick_changePetBoxName = function(self)
      if not self.isTop then
        return
      end
      if self.isInFilter then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_petdna_type_isfilter"))
        return
      end
      local unlock = C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.renameKiboBox)
      if not unlock then
        return
      end
      local boxIndex = self.data.curIndex
      self._isRenamingPetBox = true
      local data = {
        txtTitle = L_WordsTpl:getValue("ui_kibo_box_change_name_text1"),
        placeHolder = L_WordsTpl:getValue("ui_modulePetBoxName_03"),
        limit = 7,
        keepPageOpen = true,
        notNewLine = true,
        textBoxType = L_Const.CommonTextBoxType.Rename,
        pageClosedCallback = function()
          self._isRenamingPetBox = false
        end,
        confirmCallback = function(txt)
          if string.isEmpty(string.trim(txt)) then
            L_FlyMsgManager:showNormalMsgByKey("notice_pageFormationMain_03")
            return
          end
          if string.gsub(txt, " ", "") ~= txt then
            L_FlyMsgManager:showNormalMsgByKey("notice_pageFormationMain_02")
            return
          end
          L_PetStore:req_changePetBoxName(txt, boxIndex, function(name)
            if name == nil then
              L_UI:close("pageCommonTextBox")
              L_FlyMsgManager:showNormalMsgByKey("notice_kibo_box_name_change_success")
            end
          end)
        end
      }
      L_GameUtil.showNormalTextBox(data)
    end,
    onClick_showDropDownContent = function(self)
      self:refreshFilterActive()
      self.bind.dropDownContent = not self.bind.dropDownContent
      L_AudioUtil.playSound(self.bind.dropDownContent and "Play_SFX_System_UI_General_Drop_Open" or "Play_SFX_System_UI_General_Drop_Close")
      self.bind.toggleArrow = not self.bind.toggleArrow
      Unity.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(self.bindComponents.img_frame)
      if self.bindComponents.rect_dropDownContent then
        C_UIPageAreaStateMachine.instance:NotifyDropdownContentActive(self.bindComponents.rect_dropDownContent.gameObject, self.bind.dropDownContent)
      end
    end,
    onClick_nextBox = function(self)
      if self.isInFilter then
        return
      end
      self:scrollPetBoxToIndex(self.realIndex + 1, true, true, function(index)
        self:onPetBoxListScrollToIndex(index)
      end)
    end,
    onClick_lastBox = function(self)
      if self.isInFilter then
        return
      end
      self:scrollPetBoxToIndex(self.realIndex - 1, true, true, function(index)
        self:onPetBoxListScrollToIndex(index)
      end)
    end,
    onClick_PetFree = function(self)
      if not C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.petRelease) then
        return
      end
      L_PetStore:resetSelectGuids()
      L_PetReleaseManager:setIsReleaseMode(true, true)
      if #L_PetStore:getSelectGuids() == 0 then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_pet_release_pet_empty"))
      end
    end,
    onClick_Filter = function(self)
      if self.bind.offset_boxfilter then
        self:onCloseFilter()
        self:resetGamepadFocusToPetList()
        return
      end
      self:_onClickFilter()
    end,
    list_dropdown = {
      onClick_select = function(self, bind)
        self.filter = bind.index
        if self.bind.dropDownContent then
          L_AudioUtil.playSound("Play_SFX_System_UI_General_Drop_Close")
        end
        self.bind.dropDownContent = false
        self.bind.toggleArrow = false
        self:refreshFilterActive()
        if self.bindComponents.rect_dropDownContent then
          C_UIPageAreaStateMachine.instance:NotifyDropdownContentActive(self.bindComponents.rect_dropDownContent.gameObject, false)
        end
        self:refreshOnDropdownClick(bind.type)
      end
    },
    onPointEnter_right = function(self)
      if self.bindComponents.rect_drag.gameObject.activeSelf == true then
        self:createAutoDragTimer(1)
      end
    end,
    onPointExit_right = function(self)
      if self.bindComponents.rect_drag.gameObject.activeSelf == true then
        self:killAutoDragTimer()
      end
    end,
    onPointEnter_left = function(self)
      if self.bindComponents.rect_drag.gameObject.activeSelf == true then
        self:createAutoDragTimer(0)
      end
    end,
    onPointExit_left = function(self)
      if self.bindComponents.rect_drag.gameObject.activeSelf == true then
        self:killAutoDragTimer()
      end
    end,
    dropDownContentBgOnClick = function(self)
      if self.bind.dropDownContent then
        L_AudioUtil.playSound("Play_SFX_System_UI_General_Drop_Close")
      end
      self.bind.dropDownContent = false
      self.bind.toggleArrow = false
      if self.bindComponents.rect_dropDownContent then
        C_UIPageAreaStateMachine.instance:NotifyDropdownContentActive(self.bindComponents.rect_dropDownContent.gameObject, false)
      end
    end,
    onClick_lock = function(self)
      local nowTime = L_TimeUtil:getServerTime()
      if self.lockCDTime and nowTime <= self.lockCDTime then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_pageMultiDungeonMatching_13"))
        return
      end
      self:switchLockPetBox(not self.islockPetBox)
    end,
    onClick_closeFilter = function(self)
      self:onCloseFilter()
      self:clearFilter()
      self:resetGamepadFocusToPetList()
    end,
    onClick_exitPetFilter = function(self)
      self:onCloseFilter()
      self:clearFilter()
      self:resetGamepadFocusToPetList()
    end
  }
end

function this:checkCanlockBox(echo)
  local lockBoxIds = L_PetStore:getLockBoxIds()
  local boxNum = L_PetStore:getPetBoxNum()
  if #lockBoxIds >= math.max(0, boxNum - 1) then
    if echo then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_can_not_lock_all_kibo_box"))
    end
    return false
  end
  return true
end

function this:switchLockPetBox(isLock)
  if isLock then
    if not self:checkCanlockBox(true) then
      return
    end
    L_GameUtil.showCommonTip({
      txtTitle = L_WordsTpl:getValue("notice_kibo_box_lock_confirm_title"),
      txtContent = L_WordsTpl:getValue("notice_kibo_box_lock_confirm"),
      confirmCallback = function()
        self:setPetBoxLockState(true)
      end
    })
    return
  end
  self.lockCDTime = L_TimeUtil:getServerTime() + 2
  self:setPetBoxLockState(isLock)
end

function this:setPetBoxLockState(isLock)
  local operation = isLock and 1 or 0
  L_PetStore:req_lockPetBox(self.data.curIndex, operation, function()
    self:refreshBoxLockState(self.data.curIndex)
    self:playPetBoxLockAudio(isLock)
  end)
end

function this:playPetBoxLockAudio(isLock)
  local audioEvent = isLock and "Play_SFX_System_UI_General_Lock" or "Play_SFX_System_UI_General_Unlock"
  L_AudioUtil.playSound(audioEvent)
end

function this:refreshLockPetBoxState()
  self.bind.activelockState = not self.islockPetBox
  self.bind.activeUnlockState = self.islockPetBox
end

function this:onEvent_refreshBoxLock()
  self:refreshBoxLockState(self.data.curIndex)
end

function this:onTopBarRefresh()
  C_IntegrateMgr.TopBarModule:SetTopBarCloseFunc(handler(self, self.escHandle))
  C_IntegrateMgr.TopBarModule:SetTopBarMainBtnFunc(handler(self, self.escHandle))
  self:refreshTopBarButtons()
end

function this:refreshTopBarButtons()
  if L_UI:currentPage(L_UI.groupKeys.stack) ~= self.pageName then
    return
  end
  local filterPanelOpen = self.bind.offset_boxfilter
  local showBack = self.isInFilter and not filterPanelOpen
  C_IntegrateMgr.TopBarModule:SetTopBarCloseBtnVisible(not showBack and not filterPanelOpen)
  C_IntegrateMgr.TopBarModule:SetTopBarMainBtnVisible(showBack)
end

function this:preOpen(options)
  options = options or {}
  self:clearInitialPetNavigationRestore()
  self.targetSelectPetId = nil
  self._defaultBoxIndex = nil
  if C_InputManager.IsEnableGamePad and not math.isEmpty(options.defaultPetGuid) then
    self:beginInitialPetNavigationRestore(options.defaultPetGuid)
  end
  self.islockPetBox = false
  self.filter = L_PetConst.filterPetBox.grade
  self.realIndex = 0
  self.fingerId = nil
  self.bindComponents.scroll_box.enabled = true
  self.bindComponents.list_petBox.scrollSensitivity = 0
  self.bindComponents.rect_drag.gameObject:ActiveTrans(false)
  self.bindComponents.rect_outline_drag.gameObject:ActiveTrans(false)
  self.itemIsFirstTimeToHoverBox = true
  self.isInputKeyChangeBox = false
  self.isMousePressed = false
  self._isDragOverReleaseArea = false
  self._mutationBoxReddotMap = nil
  self._petBoxScrollTargetIndex = nil
  self._isTrailMode = options.isTrail or false
  self._trailOnlyGuid = nil
  if not L_DeviceTpl:getIsPc() then
    self.bind.img_Enable = true
    self.bindComponents.viewportMask.padding = C_Vector4(-20, 0, 20, 0)
  end
  self:initSystem()
  self:setReleaseMode()
  self._filterKeyDic = nil
  self._filterResultLocked = false
  self.isInFilter = false
  self.isManualSwitch = false
  self.canReInitModule = false
  self._visitedMutationBoxes = self:_loadVisitedMutationBoxes()
  local petGuid = 0
  if self._isTrailMode then
    self._defaultBoxIndex = 1
    if not math.isEmpty(options.defaultPetGuid) then
      local petItem = L_PetStore:getPetItem(options.defaultPetGuid)
      if petItem and petItem:getIsTrial() then
        petGuid = options.defaultPetGuid
        self._trailOnlyGuid = options.defaultPetGuid
      end
    end
    if math.isEmpty(petGuid) then
      for _, guid in ipairs(L_PetStore:getTrialPetList()) do
        if not math.isEmpty(guid) then
          petGuid = guid
          break
        end
      end
    end
  elseif not math.isEmpty(options.defaultPetGuid) then
    local petItem = L_PetStore:getPetItem(options.defaultPetGuid)
    if petItem then
      self._defaultBoxIndex = petItem.box_id // 100
      petGuid = options.defaultPetGuid
    end
  else
    self._defaultBoxIndex = options.defaultBoxIndex
    if self._defaultBoxIndex then
      petGuid = L_PetStore:getPetBoxFirstPet(self._defaultBoxIndex)
    else
      petGuid = L_PetStore:getPetBoxFirstPet(1)
    end
  end
  self._initJumpBoxIndex = self._defaultBoxIndex
  if self._initialNavigationPetId ~= petGuid then
    self:clearInitialPetNavigationRestore()
  end
  L_PetStore:setCurSelectPetId(petGuid)
  self:initModule()
  if L_DeviceTpl:getIsPc() then
    self:setShortcutGuidePCActive(true)
    self:bindPCKey()
  end
  self:registerShortCut()
  local defaultIndex = self._defaultBoxIndex or 1
  self:refreshBoxLockState(defaultIndex)
  L_PetStore:clearFlyMsg()
end

function this:open(options)
  this.super.open(self, options)
  self.isOpen = true
  self.isTop = true
  C_AudioManager.Play("Play_SFX_System_UI_QiboHouse_Interface_Open")
end

function this:show(options)
  if C_InputManager.IsEnableGamePad and not math.isEmpty(self.targetSelectPetId) and not self:isRestoringInitialPetNavigation() then
    self:beginInitialPetNavigationRestore(self.targetSelectPetId, true)
  end
  self.bindComponents.list_petBox.gameObject:ActiveTrans(true)
  L_PetStore:listenCallFunc(L_PetStore.event.setCurPetId, self.onEvent_setCurPetId, self)
  L_PetStore:listenCallFunc(L_PetStore.event.removePet, self.onEvent_removePet, self)
  L_PetStore:listenCallFunc(L_PetStore.event.setSelectReleasePet, self.onEvent_setSelectReleasePet, self)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshBoxLock, self.onEvent_refreshBoxLock, self)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPetBox, self.onEvent_refreshPetBox, self)
  L_PetStore:listenCallFunc(L_PetStore.event.clickBoxFilter, self.onEvent_clickBoxFilter, self)
  L_PetStore:listenCallFunc(L_PetStore.event.setPetReleaseMode, self.onEvent_setPetReleaseMode, self)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPetGeneMutation, self.onEvent_refreshPetGeneMutationForPage, self)
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.ENextBox, function()
    if self._isRenamingPetBox or self.isInFilter then
      return
    end
    if self:scrollPetBoxToIndex(self.realIndex + 1, true, true, function(index)
      self:onPetBoxListScrollToIndex(index)
    end) then
      self.isInputKeyChangeBox = true
    end
  end)
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.ELastBox, function()
    if self._isRenamingPetBox or self.isInFilter then
      return
    end
    if self:scrollPetBoxToIndex(self.realIndex - 1, true, true, function(index)
      self:onPetBoxListScrollToIndex(index)
    end) then
      self.isInputKeyChangeBox = true
    end
  end)
  if self:CanRefresh() and self.canReInitModule then
    self._defaultBoxIndex = self.data.curIndex
    self:initModule()
  end
  self.bindComponents.list_petBox.gameObject:ActiveTrans(true)
  self:rebuildMutationBoxReddotMap()
  self.updateTimer = Timer.repeated(0.33, self.onScrollBox, self)
  self.canReInitModule = true
  self:configTouch("+")
  self:setPetBoxAppFocusListener(true)
  local jumpBoxIndex = self._initJumpBoxIndex or self._defaultBoxIndex
  local targetCellIndex = 0
  if not math.isEmpty(jumpBoxIndex) then
    targetCellIndex = jumpBoxIndex - 1
  end
  local snapIndex = self.bindComponents.list_petBox:GetSnapIndex()
  local alreadyAtTarget = snapIndex == targetCellIndex
  if not math.isEmpty(jumpBoxIndex) then
    self.isManualSwitch = true
    self:setPointListActive(jumpBoxIndex)
    if not alreadyAtTarget then
      self.bindComponents.list_petBox:FocusItemIndex(jumpBoxIndex - 1)
      self.bindComponents.list_petBox:ScrollToCellImmediate(jumpBoxIndex - 1)
    end
    self:onPetBoxListScrollToIndex(jumpBoxIndex - 1)
  else
    if not alreadyAtTarget then
      self.bindComponents.list_petBox:ScrollToCellImmediate(0)
    end
    self:onPetBoxListScrollToIndex(0)
  end
  self._initJumpBoxIndex = nil
  L_PetManager:checkPetBoxCanMutationGuide()
  if self.isInFilter and self:CanRefresh() then
    self:refreshFilter()
  end
  if self.modules.modulePetBoxProperty then
    self.modules.modulePetBoxProperty:playPetCardShowAnim()
  end
  self:hookPetBoxPageScrolls()
end

function this:CanRefresh()
  if L_PetReleaseManager:getIsReleaseMode() then
    return false
  end
  local status = L_UI:getPageStatus("pagePetReleaseConfirm")
  if status and status ~= "closed" then
    return false
  end
  return true
end

function this:hide()
  self:clearInitialPetNavigationRestore(true)
  self:setPetBoxAppFocusListener(false)
  self:configTouch("-")
  self:endDrag()
  self:clearPetBoxExtraTouch()
  self.bind.go_listPetBoxEntrance = false
  self.bind.togglePetBoxEntrance = ""
  if self.updateTimer then
    Timer.remove(self.updateTimer)
    self.updateTimer = nil
  end
  self:clearPetBoxScrollLock()
  self:killFilterJumpTimer()
  L_PetStore:unListenCallFunc(L_PetStore.event.setCurPetId, self.onEvent_setCurPetId)
  L_PetStore:unListenCallFunc(L_PetStore.event.removePet, self.onEvent_removePet)
  L_PetStore:unListenCallFunc(L_PetStore.event.setSelectReleasePet, self.onEvent_setSelectReleasePet)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshBoxLock, self.onEvent_refreshBoxLock, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetBox, self.onEvent_refreshPetBox, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.clickBoxFilter, self.onEvent_clickBoxFilter, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.setPetReleaseMode, self.onEvent_setPetReleaseMode, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetGeneMutation, self.onEvent_refreshPetGeneMutationForPage, self)
  L_ShortCutManager:removeShortCut(self.pageName)
end

function this:close(options)
  self:clearPetBoxExtraTouch()
  self:setPetBoxAppFocusListener(false)
  self:clearInitialPetNavigationRestore()
  self:clearLastReddot()
  self:clearPetBoxScrollLock()
  self:killAutoDragTimer()
  self:killBoxHoverTimer()
  self:killInitBoxListTimer()
  self:killFilterJumpTimer()
  L_ShortCutManager:removeShortCut(self.pageName)
  L_PetReleaseManager:setIsReleaseMode(false)
  this.super.close(self, options)
  if L_DeviceTpl:getIsPc() then
    self:setShortcutGuidePCActive(false)
    L_ShortCutManager:clearShortKeyFlag(self)
  end
  self:unregisterShortCut()
  L_PetStore:call(L_PetStore.event.closePetBox)
  if self._firstTaskCondNode then
    L_ConditionManager:unRegist(self._firstTaskCondNode, "pagePetBox_firstTask")
    self._firstTaskCondNode = nil
    self._isInFirstTaskState = nil
  end
  L_PetStore:setCurSelectPetId(0)
  self:releaseSystem()
  self._filterKeyDic = nil
  self._filterResultLocked = false
  self.isInFilter = false
  self._isRenamingPetBox = false
  if self.frameSchedulerId then
    FrameScheduler.remove(self.frameSchedulerId)
  end
  self.frameSchedulerId = nil
  self.isOpen = false
  self.isTop = false
end

function this:_isInFirstTask()
  if self._isInFirstTaskState ~= nil then
    return self._isInFirstTaskState
  end
  local unlockMoreCondition = L_GameConstTpl:getValue("CONDITION_FIRST_TASKID", true)
  if not unlockMoreCondition or type(unlockMoreCondition) ~= "table" then
    self._isInFirstTaskState = true
    return true
  end
  self._isInFirstTaskState = L_ConditionManager:isComplete(unlockMoreCondition)
  self._firstTaskCondNode = L_ConditionManager:registGroup("pagePetBox_firstTask", unlockMoreCondition, self.onFirstTaskCondChanged, self)
  return self._isInFirstTaskState
end

function this:onFirstTaskCondChanged(state)
  self._isInFirstTaskState = state
end

function this:initModule()
  self:initDropDown()
  self:initBoxList()
  self:initPointList()
  self.petGuid = L_PetStore:getCurSelectPetId()
  self:refreshPetProperty(self.petGuid, true)
  if self.modules.modulePetBoxProperty then
    self.modules.modulePetBoxProperty:resetBoxInfo()
  end
  self:onCloseFilter()
  self:refreshFilterTitle()
  self:applyTrailModeNodes()
end

function this:applyTrailModeNodes()
  local visible = not self._isTrailMode
  self.bind.go_commonBoxInfo = visible
  for _, bindKey in ipairs(TrailModeHideBindKeys) do
    if bindKey ~= "" then
      local comp = self.bindComponents and self.bindComponents[bindKey]
      if comp == nil then
        warnf("[pagePetBox]", "试用模式隐藏节点：bindComponents 中找不到", bindKey)
      else
        local trans = comp.transform or comp
        trans:ActiveTrans(visible)
      end
    end
  end
end

function this:initDropDown()
  local tmp = {}
  for index, filterType in ipairs(self.filterTypeOrder) do
    local typeKey = self.filterType[filterType]
    local isActiveLine = index ~= #self.filterTypeOrder
    table.insert(tmp, {
      index = filterType,
      type = L_WordsTpl:getValue(typeKey),
      txt_name = L_WordsTpl:getValue(typeKey),
      go_icon = false,
      txt_name_h = L_WordsTpl:getValue(typeKey),
      go_line = isActiveLine
    })
  end
  local curTypeKey = self.filterType[self.filter]
  self.bind.txt_dropDown = curTypeKey and L_WordsTpl:getValue(curTypeKey) or ""
  self.bind.list_dropdown:clear()
  self.bind.list_dropdown:insert_array(tmp)
end

function this:getPagePetBoxDisplayName(index)
  if L_PetStore:hasPetBoxCustomName(index) then
    return L_PetStore:getPetBoxName(index)
  end
  return L_WordsTpl:getValue("notice_pagePetBox_07")
end

function this:initBoxList()
  local tmp = {}
  local petBoxList
  if self._isTrailMode then
    if not math.isEmpty(self._trailOnlyGuid) then
      local trialList = L_PetStore:getTrialPetList()
      local onlyList = {}
      for i = 1, #trialList do
        onlyList[i] = 0
      end
      onlyList[1] = self._trailOnlyGuid
      petBoxList = {onlyList}
    else
      petBoxList = {
        L_PetStore:getTrialPetList()
      }
    end
  else
    petBoxList = L_PetStore:getPetBoxList()
  end
  for i, v in ipairs(petBoxList) do
    table.insert(tmp, {
      index = i,
      petList = v,
      boxIndex = i,
      boxName = self:getPagePetBoxDisplayName(i),
      pageType = L_PetConst.PageType.House,
      isTrail = self._isTrailMode
    })
  end
  self.bind.loopListBox:clear()
  self.bind.loopListBox:insert_array(tmp)
end

function this:onScrollBox()
  self:checkPetBoxScrollBlock()
  if not self.isBind or self._isTrailMode then
    return
  end
  local loopListViewRoot = self.bindComponents.list_petBox
  if loopListViewRoot == nil then
    return
  end
  local index = loopListViewRoot:GetSnapIndex()
  if index == nil then
    return
  end
  self.realIndex = index
  if self._petBoxScrollTargetIndex == index then
    self:clearPetBoxScrollLock()
  end
  local snapIndex = index + 1
  local realBoxIndex = self:realSnapToItemIndex(snapIndex)
  self._defaultBoxIndex = realBoxIndex
  self:setPointListActive(realBoxIndex)
end

function this:scrollPetBoxToIndex(targetIndex, playSound, manualSwitch, callback)
  local listPetBox = self.bindComponents and self.bindComponents.list_petBox
  if listPetBox == nil then
    return false
  end
  local currentIndex = listPetBox:GetSnapIndex() or self.realIndex or 0
  if targetIndex == currentIndex then
    return false
  end
  self:clearInitialPetNavigationRestore()
  self._petBoxScrollTargetIndex = targetIndex
  if manualSwitch then
    self.isManualSwitch = true
  end
  listPetBox:ScrollToCell(targetIndex, PetBoxScrollSpeed, nil, callback)
  if playSound then
    L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Switch")
  end
  self:restartPetBoxScrollUnlockTimer()
  return true
end

function this:restartPetBoxScrollUnlockTimer()
  if self.petBoxScrollUnlockTimer then
    Timer.remove(self.petBoxScrollUnlockTimer)
  end
  self.petBoxScrollUnlockTimer = Timer.once(PetBoxScrollUnlockDelay, self.onPetBoxScrollUnlockTimer, self)
end

function this:onPetBoxScrollUnlockTimer()
  self.petBoxScrollUnlockTimer = nil
  self._petBoxScrollTargetIndex = nil
end

function this:clearPetBoxScrollLock()
  if self.petBoxScrollUnlockTimer then
    Timer.remove(self.petBoxScrollUnlockTimer)
    self.petBoxScrollUnlockTimer = nil
  end
  self._petBoxScrollTargetIndex = nil
end

function this:realSnapToItemIndex(snapIndex)
  local count = #self.bind.loopListBox
  if count <= 0 then
    return 1
  end
  local index = snapIndex
  if index == 0 then
    index = count
  else
    index = index % count
    index = index == 0 and count or index
  end
  return index
end

function this:onEvent_setCurPetId(guid)
  self.petGuid = guid
  self:refreshPetProperty(guid)
end

function this:onEvent_setSelectReleasePet(guid)
  if guid ~= nil then
    self.petGuid = guid
    self:refreshPetProperty(guid, nil, true)
  end
end

function this:refreshPetProperty(guid, noAnim, skipShowBtnRoot)
  if math.isEmpty(guid) then
    self.bind.show_petBoxProperty = false
    self.bind.show_btnRoot = false
    self.bind.show_empty = true
  else
    self.bind.show_petBoxProperty = true
    if not skipShowBtnRoot then
      self.bind.show_btnRoot = true
    end
    self.bind.show_empty = false
  end
  local modulePetBoxProperty = self.modules.modulePetBoxProperty
  if modulePetBoxProperty then
    modulePetBoxProperty:refreshPetProperty(guid, noAnim ~= true)
  end
end

function this:onEvent_removePet(guids)
  L_PetReleaseManager:setIsReleaseMode(false)
  if math.isEmpty(self.petGuid) then
    self:refreshPetProperty(self.petGuid)
  else
    for _, v in ipairs(guids) do
      if v == self.petGuid then
        self.petGuid = nil
        local countList = L_PetStore:getPetBoxList(self.data.curIndex)
        for _, id in pairs(countList) do
          if not math.isEmpty(id) then
            self.petGuid = L_PetStore:getPetBoxFirstPet(self.data.curIndex)
            break
          end
        end
        if math.isEmpty(self.petGuid) then
          self:refreshPetProperty(self.petGuid)
        else
          L_PetStore:setCurSelectPetId(self.petGuid)
        end
      end
    end
  end
  self:refreshCurBox()
  self:setReleaseMode(true)
  self:rebuildMutationBoxReddotMap()
  self:refreshGenePageReddot()
end

function this:onEvent_refreshPetBox(boxMap)
  if self._isTrailMode then
    return
  end
  if not self.isBind or table.isEmpty(boxMap) then
    return
  end
  for boxIndex, _ in pairs(boxMap) do
    if 0 < boxIndex and self.bind.loopListBox[boxIndex] then
      local boxName = self:getPagePetBoxDisplayName(boxIndex)
      self.bind.loopListBox:change(boxIndex, {boxName = boxName})
      if boxIndex == self.data.curIndex and not self.isInFilter then
        self.bind.curBoxName = boxName
        self:refreshBoxModule(boxIndex)
      end
    end
  end
  self:rebuildMutationBoxReddotMap()
  self:refreshGenePageReddot()
  if self.isInFilter then
    self:refreshFilter()
  end
end

function this:onEvent_clickBoxFilter()
  if self.bind.offset_boxfilter then
    self:onCloseFilter()
    self:resetGamepadFocusToPetList()
  else
    self:_onClickFilter()
  end
end

function this:onEvent_closeBoxFilter()
  self:onCloseFilter()
  self:resetGamepadFocusToPetList()
end

function this:onEvent_changePetBox(box)
  self:scrollPetBoxToIndex(box - 1, false, false, function(index)
    self:onPetBoxListScrollToIndex(index)
  end)
end

function this:onEvent_setPetReleaseMode()
  self:setReleaseMode(true)
end

function this:getVisibleBoxModule(boxIndex)
  boxIndex = boxIndex or self.data.curIndex
  for _, module in ipairs(self.modules.loopListBox or {}) do
    if module.bind and module.bind.boxIndex == boxIndex and module.isBind then
      return module
    end
  end
  return self.bind.loopListBox:getItemCls(boxIndex)
end

function this:refreshBoxModule(boxIndex, selectGuid)
  boxIndex = boxIndex or self.data.curIndex
  local boxModule = self:getVisibleBoxModule(boxIndex)
  if not boxModule or not boxModule.isBind then
    return
  end
  if not boxModule._isFilterListMode and not self._isTrailMode then
    boxModule.bind.petList = L_PetStore:getPetBoxList(boxIndex) or {}
  end
  if boxModule.refreshInfo then
    boxModule:refreshInfo()
  end
  if boxModule.refreshBoxList then
    boxModule:refreshBoxList(selectGuid or L_PetStore:getCurSelectPetId())
  end
end

function this:refreshCurBox(isPlaySortAudio)
  local boxModule = self:getVisibleBoxModule(self.data.curIndex)
  if boxModule and boxModule.refresh then
    boxModule:refresh()
  end
  if isPlaySortAudio then
    L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Sort")
  end
  if self.isInFilter then
    self:refreshFilterListView()
  end
end

function this:refreshOnDropdownClick(typeName)
  if self.isInFilter then
    local module = self.modules.petbox_Filter
    if module and module.modules and module.modules.list_pet then
      for _, petCell in pairs(module.modules.list_pet) do
        if petCell and petCell.refreshFilterType and petCell.bind and (not math.isEmpty(petCell.bind.guid) or petCell.bind.filterEmpty) then
          petCell:refreshFilterType(self.filter)
        end
      end
    end
    local scrollView = module and module.bindComponents and module.bindComponents.scrollView
    if scrollView then
      scrollView.verticalNormalizedPosition = 1
    end
  else
    for i = 1, #self.bind.loopListBox do
      local boxModule = self.bind.loopListBox:getItemCls(i)
      if boxModule and boxModule.modules and boxModule.modules.list_pet then
        for j = 1, #boxModule.modules.list_pet do
          local petCell = boxModule.modules.list_pet[j]
          if petCell and petCell.refreshFilterType then
            petCell:refreshFilterType(self.filter)
          end
        end
      end
    end
  end
  if typeName ~= nil then
    self.bind.txt_dropDown = typeName
  end
end

function this:getFilterType()
  if math.isEmpty(self.filter) then
    self.filter = 1
  end
  return self.filter
end

function this:refreshFilterActive()
  for i = 1, #self.bind.list_dropdown do
    local index = self.bind.list_dropdown:getValue(i, "index")
    local itemCls = self.bind.list_dropdown:getItemCls(i)
    if itemCls and itemCls.setActive then
      itemCls:setActive(index == self.filter)
    end
  end
end

function this:initPointList()
  if self._defaultBoxIndex then
    self.isManualSwitch = true
    self:setPointListActive(self._defaultBoxIndex)
    self.bindComponents.list_petBox:FocusItemIndex(self._defaultBoxIndex - 1)
    self.bindComponents.list_petBox:ScrollToCellImmediate(self._defaultBoxIndex - 1)
    self:onPetBoxListScrollToIndex(self._defaultBoxIndex - 1)
  else
    self.bindComponents.list_petBox:ScrollToCellImmediate(0)
    self:onPetBoxListScrollToIndex(0)
  end
end

function this:setPointListActive(itemIndex, forceRefresh)
  itemIndex = itemIndex or 1
  if self.data.curIndex ~= itemIndex then
    if self.isManualSwitch then
      self.isManualSwitch = false
    else
      L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Switch")
    end
    if not self.isInFilter then
      self:clearFilter()
    end
    self:refreshBoxLockState(itemIndex)
  end
  self.data.curIndex = itemIndex
  if not self._isTrailMode and not self._visitedMutationBoxes[itemIndex] then
    self._visitedMutationBoxes[itemIndex] = true
    self:_saveVisitedMutationBox(itemIndex)
  end
  local modulePageTabSlider = self.modules.module_pageTabSlider
  if modulePageTabSlider then
    modulePageTabSlider:setPageIndex(self.data.curIndex, #self.bind.loopListBox)
  end
  local boxData = self.bind.loopListBox[self.data.curIndex]
  if not boxData then
    return
  end
  local boxIndexStr = self:indexChange(boxData.boxIndex)
  local boxName = boxData.boxName
  local modulePetRelease = self.modules.modulesPetRelease[self.bind.togglePetRelease]
  if modulePetRelease then
    modulePetRelease:setCurBox(self.data.curIndex, boxIndexStr, boxName)
    modulePetRelease:setTabSlider(self.data.curIndex, #self.bind.loopListBox)
  end
  self.bind.curBoxIndex = boxIndexStr
  if not self.isInFilter then
    self.bind.curBoxName = boxName
  end
  self:refreshFilterTitle()
  self:refreshGenePageReddot()
end

function this:refreshGenePageReddot()
  local reddotGeneNext = self.bindComponents.reddotGeneNext
  local reddotGeneLast = self.bindComponents.reddotGeneLast
  if not L_CommonUtil.isValid(reddotGeneNext) or not L_CommonUtil.isValid(reddotGeneLast) then
    return
  end
  reddotGeneNext.gameObject:SetActive(false)
  reddotGeneLast.gameObject:SetActive(false)
  if not L_PetStore:isPetReddotSystemOpen(L_SystemConst.enum.petGeneMutation) then
    return
  end
  local curIndex = self.data.curIndex
  local totalBox = #self.bind.loopListBox
  if totalBox <= 1 then
    return
  end
  local mutationBoxReddotMap = self._mutationBoxReddotMap or self:rebuildMutationBoxReddotMap()
  local halfTotal = math.ceil(totalBox / 2)
  local showNext = false
  local showLast = false
  for boxIndex = 1, totalBox do
    if boxIndex ~= curIndex and not self._visitedMutationBoxes[boxIndex] and mutationBoxReddotMap[boxIndex] then
      local rightDist = (boxIndex - curIndex + totalBox) % totalBox
      if halfTotal >= rightDist then
        showNext = true
      else
        showLast = true
      end
      if showNext and showLast then
        break
      end
    end
  end
  reddotGeneNext.gameObject:SetActive(showNext)
  reddotGeneLast.gameObject:SetActive(showLast)
end

function this:rebuildMutationBoxReddotMap()
  local mutationBoxReddotMap = self._mutationBoxReddotMap or {}
  for boxIndex in pairs(mutationBoxReddotMap) do
    mutationBoxReddotMap[boxIndex] = nil
  end
  local totalBox = L_PetStore:getPetBoxNum() or #self.bind.loopListBox
  local reddotManager = L_ReddotManager
  local petStore = L_PetStore
  local formationType = L_FormationManager:getCurFormationType()
  for boxIndex = 1, totalBox do
    local boxPetList = petStore:getPetBoxList(boxIndex)
    if boxPetList then
      for _, guid in ipairs(boxPetList) do
        local isInFormation = not math.isEmpty(guid) and L_FormationStore:getPetPlaceInTeam(formationType, nil, guid) > 0
        if isInFormation and reddotManager:haveNew(reddotManager.DotDef.PetGeneMutation, guid) then
          mutationBoxReddotMap[boxIndex] = true
          break
        end
      end
    end
  end
  self._mutationBoxReddotMap = mutationBoxReddotMap
  return mutationBoxReddotMap
end

function this:onEvent_refreshPetGeneMutationForPage()
  self:rebuildMutationBoxReddotMap()
  self:refreshGenePageReddot()
end

function this:_getVisitedMutationBoxKey(boxIndex)
  return string.format("%s_petGeneBoxVisited_%s", L_PlayerStore:getPlayerId(), boxIndex)
end

function this:_loadVisitedMutationBoxes()
  local visited = {}
  local totalBox = L_PetStore:getPetBoxNum() or 0
  for i = 1, totalBox do
    local key = self:_getVisitedMutationBoxKey(i)
    if C_PlayerPrefsUtility.GetInt(key, 0) == 1 then
      visited[i] = true
    end
  end
  return visited
end

function this:_saveVisitedMutationBox(boxIndex)
  local key = self:_getVisitedMutationBoxKey(boxIndex)
  C_PlayerPrefsUtility.SetInt(key, 1)
end

function this:refreshBoxLockState(boxId)
  self.islockPetBox = L_PetStore:getBoxIsLock(boxId)
  self:refreshLockPetBoxState()
end

function this:indexChange(index)
  if index < 10 then
    return string.format("0%d", index)
  end
  return tostring(index)
end

function this:check(options, callback)
  if (not options or not options.ignoreProxyType) and AzurWorld.DungeonMgr:CheckIsDungeonScene() then
    callback(false)
    return
  end
  local result = C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.pet)
  if not result then
    callback(false)
    return
  end
  local isInFirstTask = self:_isInFirstTask()
  if not isInFirstTask and L_FormationManager:getIsTrailFormation(L_FormationManager:getCurFormationType()) then
    L_FlyMsgManager:showNormalMsgByKey("notice_pagePetBox_06")
    callback(false)
    return
  end
  callback(true)
end

function this:configTouch(operator)
  self.onUITouchHandle = self.onUITouchHandle or L_CommonUtil.handle(self.onUI_touchHandle, self)
  self.onUIDragHandle = self.onUIDragHandle or L_CommonUtil.handle(self.onUI_dragHandle, self)
  self.onUIDragEndHandle = self.onUIDragEndHandle or L_CommonUtil.handle(self.onUI_dragEndHandle, self)
  self.onUIClickHandle = self.onUIClickHandle or L_CommonUtil.handle(self.onUI_clickHandle, self)
  C_ScreenTouch.OnUI_LongTapStart(operator, self.onUITouchHandle)
  C_ScreenTouch.OnUI_LongTapEnd(operator, self.onUIClickHandle)
  C_ScreenTouch.OnUI_Drag(operator, self.onUIDragHandle)
  C_ScreenTouch.OnUI_DragEnd(operator, self.onUIDragEndHandle)
end

function this:hookPetBoxPageScrolls()
  self._petBoxScrollHooks = self._petBoxScrollHooks or {}
  
  local function onBegin()
    self:setPetBoxPageRaycastBlocked(true)
    if AzurWorld and AzurWorld.FlymsgManager then
      AzurWorld.FlymsgManager:StopLongPress()
    end
    self.isMousePressed = false
    self.fingerId = nil
  end
  
  local function onEnd()
    self:setPetBoxPageRaycastBlocked(false)
  end
  
  local scrolls = {
    self.bindComponents and self.bindComponents.list_petBox
  }
  local filter = self.modules and self.modules.petbox_Filter
  if filter and filter.bindComponents then
    scrolls[2] = filter.bindComponents.scrollView
  end
  for _, scroll in pairs(scrolls) do
    if L_CommonUtil.isValid(scroll) and not self._petBoxScrollHooks[scroll] then
      scroll.rectOnBeginDrag = onBegin
      scroll.rectOnEndDrag = onEnd
      self._petBoxScrollHooks[scroll] = true
    end
  end
end

function this:checkPetBoxScrollBlock()
  if not self._petBoxPageRaycastBlocked then
    return
  end
  local input = CS.UnityEngine.Input
  if input.touchCount == 0 and not input.GetMouseButton(0) then
    self:setPetBoxPageRaycastBlocked(false)
  end
end

function this:unhookPetBoxPageScrolls()
  if self._petBoxScrollHooks then
    for scroll in pairs(self._petBoxScrollHooks) do
      if L_CommonUtil.isValid(scroll) then
        scroll.rectOnBeginDrag = nil
        scroll.rectOnEndDrag = nil
      end
    end
    self._petBoxScrollHooks = nil
  end
  self:setPetBoxPageRaycastBlocked(false)
end

function this:setPetBoxPageRaycastBlocked(blocked)
  if (self._petBoxPageRaycastBlocked or false) == blocked or self.gameObject == nil then
    return
  end
  local group = self.gameObject:GetComponent(typeof(C_CanvasGroup))
  if group == nil then
    return
  end
  self._petBoxPageRaycastBlocked = blocked
  group.blocksRaycasts = not blocked
end

function this:blockPetBoxDragClicks()
  if self._petBoxClickBlockRecords or self.gameObject == nil or C_InputManager.IsEnableGamePad then
    return
  end
  local selectables = self.gameObject:GetComponentsInChildren(typeof(CS.UnityEngine.UI.Selectable), true)
  local records = {}
  self._petBoxClickBlockRecords = records
  for i = 0, selectables.Length - 1 do
    local selectable = selectables[i]
    if L_CommonUtil.isValid(selectable) and selectable.interactable then
      local go = selectable.gameObject
      local goName = go ~= nil and go.name or ""
      if goName ~= "edge_left" and goName ~= "edge_right" then
        records[#records + 1] = {
          selectable = selectable,
          transition = selectable.transition
        }
        selectable.transition = 0
        selectable.interactable = false
      end
    end
  end
end

function this:restorePetBoxDragClicks()
  local records = self._petBoxClickBlockRecords
  if records == nil then
    return
  end
  self._petBoxClickBlockRecords = nil
  for i = 1, #records do
    local record = records[i]
    if L_CommonUtil.isValid(record.selectable) then
      record.selectable.interactable = true
      record.selectable.transition = record.transition
    end
  end
end

function this:clearPetBoxExtraTouch()
  self:unhookPetBoxPageScrolls()
  self:restorePetBoxDragClicks()
end

function this:setPetBoxAppFocusListener(enabled)
  local application = CS.UnityEngine.Application
  if enabled then
    if self._petBoxAppFocusHandle then
      return
    end
    
    function self._petBoxAppFocusHandle(hasFocus)
      self:onPetBoxAppFocusChanged(hasFocus)
    end
    
    application.focusChanged("+", self._petBoxAppFocusHandle)
  elseif self._petBoxAppFocusHandle then
    application.focusChanged("-", self._petBoxAppFocusHandle)
    self._petBoxAppFocusHandle = nil
  end
end

function this:onPetBoxAppFocusChanged(hasFocus)
  if not self.isBind or not self.bindComponents then
    return
  end
  local scrollBox = self.bindComponents.scroll_box
  local scrollDisabled = scrollBox ~= nil and scrollBox.enabled == false
  local petGesture = self:isDraggingPet() or self.isMousePressed or scrollDisabled
  if hasFocus and not petGesture then
    return
  end
  if AzurWorld and AzurWorld.FlymsgManager then
    AzurWorld.FlymsgManager:StopLongPress()
  end
  if self:isDraggingPet() or scrollDisabled then
    self:endDrag()
  else
    self.isMousePressed = false
    self.fingerId = nil
  end
  self:snapPetBoxPageToNearest()
end

function this:snapPetBoxPageToNearest()
  local listPetBox = self.bindComponents and self.bindComponents.list_petBox
  if listPetBox == nil or listPetBox.enabled ~= true or not listPetBox.gameObject.activeInHierarchy then
    return
  end
  local index = listPetBox:GetSnapIndex()
  if index == nil then
    return
  end
  local speed = listPetBox.snapLerp
  if speed == nil or speed <= 0 then
    speed = PetBoxScrollSpeed
  end
  self:clearPetBoxScrollLock()
  listPetBox:ScrollToCell(index, speed)
end

function this:getHoldInfo(go)
  if go == nil then
    return nil, nil
  end
  if self.isInFilter then
    local module = self.modules.petbox_Filter
    if module and module.modules and module.modules.list_pet then
      for n, item in ipairs(module.modules.list_pet) do
        if item and item.getRaycastGo and item:checkRaycastEqualsGo(go) then
          local filteredPet = self._filteredPetList[n]
          if filteredPet then
            return item.bind.guid, filteredPet.boxIndex * 100 + filteredPet.slot
          end
        end
      end
    end
    for _, moduleBox in ipairs(self.modules.loopListBox) do
      if moduleBox.bind.boxIndex == self.data.curIndex and moduleBox.modules and moduleBox.modules.list_pet then
        for n, item in ipairs(moduleBox.modules.list_pet) do
          if item and item.getRaycastGo and item:checkRaycastEqualsGo(go) then
            local filteredPet = self._filteredPetList[n]
            if filteredPet then
              return item.bind.guid, filteredPet.boxIndex * 100 + filteredPet.slot
            end
          end
        end
      end
    end
    return nil, nil
  end
  for _, module in ipairs(self.modules.loopListBox) do
    if module.bind.boxIndex == self.data.curIndex and module.modules and module.modules.list_pet then
      for n, item in ipairs(module.modules.list_pet) do
        if item and item.getRaycastGo and item:checkRaycastEqualsGo(go) then
          return item.bind.guid, self.data.curIndex * 100 + n
        end
      end
    end
  end
  return nil, nil
end

function this:setSelectAlpha(boxId, alpha)
  if math.isEmpty(boxId) then
    return
  end
  local index = boxId // 100
  local slot = boxId % 100
  for _, module in ipairs(self.modules.loopListBox) do
    if module.bind.boxIndex == index then
      local listPet = module.bind.list_pet
      if listPet then
        local itemCls = listPet.getItemCls and listPet:getItemCls(slot) or nil
        if itemCls and itemCls.isBind then
          itemCls:setIconAlpha(alpha)
          listPet:change(slot, {
            isLongTap = alpha < 1 and true or false
          })
        end
      end
      break
    end
  end
end

function this:onUI_clickHandle(gesture)
  if self._isTrailMode then
    self.isMousePressed = false
    return
  end
  if self._petBoxPageRaycastBlocked then
    self.isMousePressed = false
    return
  end
  if self:isOtherPetDragFinger(gesture) then
    return
  end
  self.isMousePressed = false
  self:inputKeyChangeBox(gesture)
  self:endDrag()
end

function this:onUI_touchHandle(gesture)
  if not self.isBind or not self.bindComponents then
    return
  end
  if self._petBoxPageRaycastBlocked then
    return
  end
  if self.bindComponents.rect_drag.gameObject.activeSelf == true then
    return
  end
  if self._isTrailMode then
    return
  end
  if L_PetReleaseManager:getIsReleaseMode() or L_UI:checkPageOpen("pagePetReleaseConfirm") then
    return
  end
  local go = gesture.go
  self.fingerId = gesture.fingerId
  local holdGuid, holdBoxId = self:getHoldInfo(go)
  if math.isEmpty(holdGuid) then
    return
  end
  if not self.isBind then
    return
  end
  local touchPos = L_Vector3.screenToLocalInRectangle(self.bindComponents.rect_content, gesture.position)
  L_AudioUtil.playSound("Play_SFX_System_UI_General_Click_Hold")
  
  local function startLongPressFunc()
    if not (self.isMousePressed and self.isBind) or not self.bindComponents then
      return
    end
    self._holdGuid, self._holdBoxId = holdGuid, holdBoxId
    L_Vector3.setAnchored(self.bindComponents.rect_drag, touchPos)
    L_Vector3.setAnchored(self.bindComponents.rect_outline_drag, touchPos)
    self:showDragImg(true, holdGuid, holdBoxId)
    self:showQuickPetBox(true)
    self.bind.go_listPetBoxEntrance = true
    self.bind.togglePetBoxEntrance = "modulePetBoxEntrance"
    local quickBox = self.modules.modulesPetBoxEntrance.modulePetBoxEntrance
    if quickBox and quickBox.fadeIn then
      quickBox:fadeIn()
    end
    self:blockPetBoxDragClicks()
    self:gamepadOnPetMoveStarted()
  end
  
  if not C_InputManager.IsEnableGamePad then
    L_FlyMsgManager:startLongPress(gesture, 0.5, startLongPressFunc)
  end
  self.isMousePressed = true
  if C_InputManager.IsEnableGamePad then
    startLongPressFunc()
  end
end

function this:onUI_dragHandle(gesture)
  if not self.isBind or not self.bindComponents then
    return
  end
  if self._isTrailMode then
    return
  end
  if L_PetReleaseManager:getIsReleaseMode() or L_UI:checkPageOpen("pagePetReleaseConfirm") then
    return
  end
  if self.bindComponents.rect_drag.gameObject.activeSelf == true then
  end
  if self.fingerId == nil or gesture.fingerId ~= self.fingerId then
    return
  end
  local touchPos = L_Vector3.screenToLocalInRectangle(self.bindComponents.rect_content, gesture.position)
  L_Vector3.setAnchored(self.bindComponents.rect_drag, touchPos)
  L_Vector3.setAnchored(self.bindComponents.rect_outline_drag, touchPos)
  if self.bind.go_listPetBoxEntrance then
    self:checkDragOverBox(gesture)
  end
  self:checkDragOverReleaseArea(gesture)
end

function this:onUi_dragEnd(gesture)
  self.itemIsFirstTimeToHoverBox = true
  if L_UI:checkPageOpen("pagePetReleaseConfirm") then
    return
  end
  if gesture.fingerId ~= self.fingerId then
    return
  end
  if self._isDragOverReleaseArea or self:isGestureOverReleaseArea(gesture) then
    self:handleDragToRelease(self._holdGuid)
    return
  end
  if self._selectedBoxIndex then
    self:handleDragToBox(self._holdGuid, self._selectedBoxIndex)
    return
  end
  local go = gesture:GetCurrentFirstPickedUIElement()
  if not math.isEmpty(self._holdGuid) then
    local holdGuid, holdBoxId = self:getHoldInfo(go)
    if holdGuid == self._holdGuid or holdBoxId == self._holdBoxId then
      self:endDrag()
      return
    end
    if math.isEmpty(holdBoxId) then
      self:endDrag()
      return
    end
    self:handleDragEffect(self._holdGuid, self._holdBoxId, holdGuid, holdBoxId)
  else
    self:endDrag()
  end
  self.isInputKeyChangeBox = false
end

function this:onUI_dragEndHandle(gesture)
  if self._isTrailMode then
    self.isMousePressed = false
    return
  end
  if self:isOtherPetDragFinger(gesture) then
    return
  end
  self:onUi_dragEnd(gesture)
  self.isMousePressed = false
end

function this:inputKeyChangeBox(gesture)
  if self.isInputKeyChangeBox and not self.isMousePressed then
    self:onUi_dragEnd(gesture)
    self.isInputKeyChangeBox = false
  end
end

function this:showDragImg(isShow, holdGuid, holdBoxId)
  if L_PetReleaseManager:getIsReleaseMode() then
    return
  end
  if isShow then
    self:setSelectAlpha(holdBoxId, 0.5)
    local pet = L_PetStore:getPetItem(holdGuid)
    if not pet then
      return
    end
    local tpl = _petTpl:getTplById(pet.id)
    local icon = _petTpl:getPetPixelIcon(tpl, pet:isSpecialPet())
    self.bind.img_drag = icon
    local outlinePath = string.gsub(icon, "UI/Icon/PetPixelIcon/", "UI/Texture/PetPixelIcon/", 1)
    if outlinePath ~= icon then
      local outlineRect = self.bindComponents.rect_outline_drag
      L_Vector3.setScale(outlineRect, L_Vector3.new(1.1, 1.1, 1))
      outlineRect:GetComponent(typeof(C_LImage)):LoadSprite(outlinePath, false)
    end
    self.bindComponents.scroll_box.enabled = false
    self:setFilterListScrollEnabled(false)
    self.bindComponents.rect_drag.gameObject:ActiveTrans(true)
    self.bindComponents.rect_outline_drag.gameObject:ActiveTrans(true)
    self.bind.activeNextHitArea = false
    self.bind.activelastHitArea = false
    self.bind.edgeLeft_enable = true
    self.bind.edgeRight_enable = true
    L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_PickUp")
    for _, module in ipairs(self.modules.loopListBox) do
      if module.setIsDragging then
        module:setIsDragging(true)
      end
    end
    self:setFilterBottomHiddenForDrag(true)
  else
    self:endDrag()
  end
end

function this:onDragExchangeComplete(fromGuid)
  self:endDrag()
  L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Drop")
  local fromPet = L_PetStore:getPetItem(fromGuid)
  local boxIndex = self.data.curIndex
  if fromPet and not math.isEmpty(fromPet.box_id) then
    boxIndex = fromPet.box_id // 100
  end
  if self.isInFilter then
    self:refreshFilter()
  end
  L_PetStore:setCurSelectPetId(fromGuid)
  self:refreshBoxModule(boxIndex, fromGuid)
end

function this:handleDragEffect(fromGuid, fromBoxId, toGuid, toBoxId)
  if math.isEmpty(toBoxId) then
    self:endDrag()
    L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Drop")
    return
  end
  if self.isInFilter then
    self:handleFilterListSwap(fromGuid, toGuid, toBoxId)
    return
  end
  if math.isEmpty(toGuid) then
    L_PetStore:req_CSSetPetBox(fromGuid, toBoxId, function()
      self:onDragExchangeComplete(fromGuid)
    end)
  else
    L_PetStore:req_CSExchangePetBoxId(fromGuid, toGuid, function()
      self:onDragExchangeComplete(fromGuid)
    end)
  end
end

function this:handleFilterListSwap(fromGuid, toGuid, toBoxId)
  if not self._filteredPetList then
    self:endDrag()
    return
  end
  local fromIndex, toIndex
  for i, petData in ipairs(self._filteredPetList) do
    if petData.guid == fromGuid then
      fromIndex = i
    end
    if petData.guid == toGuid then
      toIndex = i
    end
  end
  if fromIndex and toIndex then
    self._filteredPetList[fromIndex], self._filteredPetList[toIndex] = self._filteredPetList[toIndex], self._filteredPetList[fromIndex]
    self:refreshFilterListView()
    L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Drop")
  end
  self:endDrag()
end

function this:isDraggingPet()
  if not math.isEmpty(self._holdGuid) then
    return true
  end
  local rectDrag = self.bindComponents and self.bindComponents.rect_drag
  if rectDrag and L_CommonUtil.isValid(rectDrag) and rectDrag.gameObject.activeSelf then
    return true
  end
  return false
end

function this:endDrag()
  self:restorePetBoxDragClicks()
  self:setFilterBottomHiddenForDrag(false)
  self:setFilterListScrollEnabled(true)
  if L_PetReleaseManager:getIsReleaseMode() or L_UI:checkPageOpen("pagePetReleaseConfirm") then
    return
  end
  if not self.isBind or not self.bindComponents then
    self._holdGuid, self._holdBoxId, self.fingerId = nil, nil, nil
    self.isMousePressed = false
    return
  end
  local quickBoxFadeOutDuration = 0
  if not math.isEmpty(self._holdBoxId) then
    self:setSelectAlpha(self._holdBoxId, 1)
  end
  if not math.isEmpty(self._holdGuid) then
    local modulePetBoxEntrance = self.modules.modulesPetBoxEntrance.modulePetBoxEntrance
    if modulePetBoxEntrance then
      if modulePetBoxEntrance.clearSelection then
        modulePetBoxEntrance:clearSelection()
      end
      if modulePetBoxEntrance.fadeOut then
        quickBoxFadeOutDuration = modulePetBoxEntrance:fadeOut()
      end
    end
  end
  self._holdGuid, self._holdBoxId, self.fingerId = nil, nil, nil
  self.bindComponents.rect_drag.gameObject:ActiveTrans(false)
  self.bindComponents.rect_outline_drag.gameObject:ActiveTrans(false)
  self.bindComponents.scroll_box.enabled = true
  self.bind.activeNextHitArea = true
  self.bind.activelastHitArea = true
  self.bind.edgeLeft_enable = false
  self.bind.edgeRight_enable = false
  self.isInputKeyChangeBox = false
  self.isMousePressed = false
  for _, module in ipairs(self.modules.loopListBox) do
    if module.setIsDragging then
      module:setIsDragging(false)
    end
  end
  self:killAutoDragTimer()
  self:showQuickPetBox(false)
  self._selectedBoxIndex = nil
  self:killBoxHoverTimer()
  self:newOrResetTimer("playModulePetBoxQuick_out", function()
    if self._holdGuid == nil then
      self.bind.go_listPetBoxEntrance = false
      self.bind.togglePetBoxEntrance = ""
    end
    self.itemIsFirstTimeToHoverBox = true
  end, quickBoxFadeOutDuration)
  self._isDragOverReleaseArea = false
  if self.isInFilter then
    self:refreshFilterListView()
  end
  self:gamepadOnPetMoveEnded()
end

function this:setFilterBottomHiddenForDrag(isHidden)
  isHidden = isHidden == true
  local alreadyHidden = self._filterBottomHiddenForDrag == true
  if alreadyHidden == isHidden then
    return
  end
  if isHidden and not self.bind.offset_boxfilter then
    return
  end
  local filterModule = self.modules and self.modules.module_pageFilter
  if not (filterModule and filterModule.isBind) or not filterModule.bind then
    return
  end
  self._filterBottomHiddenForDrag = isHidden
  filterModule.bind.go_bottom = not isHidden
end

function this:isOtherPetDragFinger(gesture)
  if not gesture or self.fingerId == nil then
    return false
  end
  return gesture.fingerId ~= self.fingerId
end

function this:setFilterListScrollEnabled(isEnabled)
  if not self.isInFilter then
    return
  end
  local module = self.modules and self.modules.petbox_Filter
  if not (module and module.isBind and module.bindComponents) or not module.bindComponents.scrollView then
    return
  end
  module.bindComponents.scrollView.enabled = isEnabled == true
end

function this:showQuickPetBox(isShow)
  self.bind.boxInfoActive = not isShow
  self.bind.downBgActive = not isShow
  if self.modules.modulePetBoxProperty then
    self.modules.modulePetBoxProperty:setDetailBtnActive(not isShow)
  end
  local modulePetBoxEntrance = self.modules.modulesPetBoxEntrance.modulePetBoxEntrance
  if modulePetBoxEntrance and modulePetBoxEntrance.setFilterMode then
    modulePetBoxEntrance:setFilterMode(self.isInFilter)
  end
  self:setLockStateAnim(not isShow)
  if self.bindComponents.activeCellShortcutGuideD then
    if C_AppConfigManager.IsMobilePlatformForUI then
      self.bindComponents.activeCellShortcutGuideD.gameObject:SetActive(false)
    else
      local resGuideActive = not isShow and not L_PetReleaseManager:getIsReleaseMode() and not C_InputManager.IsEnableGamePad
      self.bindComponents.activeCellShortcutGuideD.gameObject:SetActive(resGuideActive)
    end
  end
end

function this:createAutoDragTimer(index)
  self:killAutoDragTimer()
  local value = index == 1 and 1 or -1
  self.autoDragTimer = Timer.repeated(1.1, function()
    if not self.isInFilter then
      self:clearFilter()
    end
    self:scrollPetBoxToIndex(self.realIndex + value, true, true, function(idx)
      self:onPetBoxListScrollToIndex(idx)
    end)
  end, self)
end

function this:killAutoDragTimer()
  if self.autoDragTimer then
    Timer.remove(self.autoDragTimer)
    self.autoDragTimer = nil
  end
end

function this:checkDragOverBox(gesture, gamepadCreateTimer)
  local go = gesture:GetCurrentFirstPickedUIElement()
  if not go then
    self:clearBoxSelection()
    return
  end
  local holdGuid, holdBoxId = self:getHoldInfo(go)
  if not math.isEmpty(holdBoxId) then
    self:clearBoxSelection()
    return
  end
  local modulePetBoxEntrance = self.modules.modulesPetBoxEntrance.modulePetBoxEntrance
  if modulePetBoxEntrance and modulePetBoxEntrance.getHover then
    local i = modulePetBoxEntrance:getHover(go)
    if i then
      if self._selectedBoxIndex ~= i or C_InputManager.IsEnableGamePad and gamepadCreateTimer then
        if not C_InputManager.IsEnableGamePad then
          self:clearBoxSelection()
        end
        self._selectedBoxIndex = i
        if not C_InputManager.IsEnableGamePad or gamepadCreateTimer then
          self:createBoxHoverTimer(i, C_InputManager.IsEnableGamePad)
        end
      end
    else
      self:clearBoxSelection()
    end
  end
end

function this:clearBoxSelection()
  if self._selectedBoxIndex then
    local modulePetBoxEntrance = self.modules.modulesPetBoxEntrance.modulePetBoxEntrance
    if modulePetBoxEntrance and modulePetBoxEntrance.clearSelection then
      modulePetBoxEntrance:clearSelection()
    end
    self._selectedBoxIndex = nil
    self:killBoxHoverTimer()
  end
end

function this:setDragOverReleaseArea(isOver)
  self._isDragOverReleaseArea = isOver == true
  if self._isDragOverReleaseArea then
    self:clearBoxSelection()
  end
end

function this:checkDragOverReleaseArea(gesture)
  if self:isGestureOverReleaseArea(gesture) then
    self:setDragOverReleaseArea(true)
  end
end

function this:isGestureOverReleaseArea(gesture)
  if not gesture then
    return false
  end
  local go = gesture:GetCurrentFirstPickedUIElement()
  if not go then
    return false
  end
  local currentGo = go
  while currentGo do
    if currentGo.name == "filterReleaseArea" or currentGo.name == "releaseArea" then
      return true
    end
    currentGo = currentGo.transform.parent and currentGo.transform.parent.gameObject or nil
  end
  return false
end

function this:handleDragToRelease(petGuid)
  if not C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.petRelease) then
    self:endDrag()
    return
  end
  if math.isEmpty(petGuid) then
    self:endDrag()
    return
  end
  local pet = L_PetStore:getPetItem(petGuid)
  if not pet then
    self:endDrag()
    return
  end
  
  local function onReleaseCallback()
    L_UI:open("pagePetReleaseConfirm", {
      pets = {petGuid},
      quickRelease = true
    })
  end
  
  L_PetReleaseManager:dealSelectPet(petGuid, onReleaseCallback)
  self:endDrag()
  self._isDragOverReleaseArea = false
end

function this:createBoxHoverTimer(boxIndex, immediate)
  self:killBoxHoverTimer()
  
  local function hoverTimerFunc()
    if boxIndex == nil then
      return
    end
    local targetBoxIndex = boxIndex - 1
    if boxIndex == self.data.curIndex then
      return
    end
    self.itemIsFirstTimeToHoverBox = false
    self.isManualSwitch = true
    self:setPointListActive(boxIndex)
    self.realIndex = targetBoxIndex
    self._defaultBoxIndex = boxIndex
    local listPetBox = self.bindComponents and self.bindComponents.list_petBox
    if listPetBox then
      listPetBox:FocusItemIndex(targetBoxIndex)
      listPetBox:ScrollToCellImmediate(targetBoxIndex)
      self:onPetBoxListScrollToIndex(targetBoxIndex)
    end
    if not self.isInFilter then
      self:clearFilter()
    end
    L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Switch")
    if not C_InputManager.IsEnableGamePad then
      self:clearBoxSelection()
    end
  end
  
  if immediate then
    hoverTimerFunc()
  else
    self.boxHoverTimer = Timer.once(2, hoverTimerFunc, self)
  end
end

function this:killBoxHoverTimer()
  if self.boxHoverTimer then
    Timer.remove(self.boxHoverTimer)
    self.boxHoverTimer = nil
  end
end

function this:killInitBoxListTimer()
  if self.initBoxListTimer then
    Timer.remove(self.initBoxListTimer)
    self.initBoxListTimer = nil
  end
end

function this:killFilterJumpTimer()
  if self.filterJumpTimer then
    Timer.remove(self.filterJumpTimer)
    self.filterJumpTimer = nil
  end
end

function this:getFilterSelectedPetBoxIndex()
  local curPetGuid = L_PetStore:getCurSelectPetId()
  if math.isEmpty(curPetGuid) then
    return
  end
  for _, petData in ipairs(self._filteredPetList or {}) do
    if petData.guid == curPetGuid then
      return petData.boxIndex
    end
  end
  local petItem = L_PetStore:getPetItem(curPetGuid)
  if petItem then
    return petItem.box_id // 100
  end
end

function this:jumpToPetBoxIndex(boxIndex, needDelay)
  if math.isEmpty(boxIndex) or boxIndex <= 0 then
    return
  end
  
  local function scrollToTarget()
    if not (self.isBind and self.bindComponents) or not self.bindComponents.list_petBox then
      return
    end
    self.bindComponents.list_petBox:ScrollToCellImmediate(boxIndex - 1)
    self:onPetBoxListScrollToIndex(boxIndex - 1)
  end
  
  scrollToTarget()
  if needDelay then
    self:killFilterJumpTimer()
    self.filterJumpTimer = Timer.once(0.05, function()
      self.filterJumpTimer = nil
      scrollToTarget()
    end, self)
  end
end

function this:handleDragToBox(petGuid, boxIndex)
  if math.isEmpty(petGuid) or math.isEmpty(boxIndex) then
    self:endDrag()
    return
  end
  local isFull, emptySlot = L_PetStore:getPetBoxIsFull(boxIndex)
  if isFull then
    self:showBoxExchangeDialog(petGuid, boxIndex)
    self:endDrag()
    return
  end
  local newBoxId = boxIndex * 100 + emptySlot
  L_PetStore:req_CSSetPetBox(petGuid, newBoxId, function()
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("kibo_box_move_success"))
    self:endDrag()
    L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Drop")
    if self.isInFilter then
      self:refreshFilter()
    else
      self:refreshCurBox()
    end
  end)
end

function this:showBoxExchangeDialog(petGuid, targetBoxIndex)
  local dragPet = L_PetStore:getPetItem(petGuid)
  if not dragPet then
    return
  end
  local targetBoxName = self:getPagePetBoxDisplayName(targetBoxIndex)
  local targetBoxPets = L_PetStore:getPetBoxList(targetBoxIndex)
  local exchangeList = {}
  for slot, guid in ipairs(targetBoxPets) do
    if not math.isEmpty(guid) then
      local pet = L_PetStore:getPetItem(guid)
      if pet then
        table.insert(exchangeList, {
          guid = guid,
          name = pet.getPetName and pet:getPetName() or pet.pet_name or pet.name or "",
          slot = slot,
          boxIndex = targetBoxIndex,
          configId = pet.id,
          isSelected = #exchangeList == 0
        })
      end
    end
  end
  if #exchangeList == 0 then
    self:endDrag()
    return
  end
  self._exchangeTargetGuid = exchangeList[1].guid
  C_IntegrateMgr.TopBarModule:SetTopBarVisible(false)
  local openOptions = {
    dragPetGuid = petGuid,
    targetBoxIndex = targetBoxIndex,
    targetBoxName = targetBoxName,
    exchangeList = exchangeList,
    defaultSelectGuid = self._exchangeTargetGuid,
    confirmCallback = function(targetGuid)
      if not math.isEmpty(targetGuid) then
        L_PetStore:req_CSExchangePetBoxId(petGuid, targetGuid, function()
          L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("kibo_box_move_success"))
          L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Drop")
          self:refreshCurBox()
          if self.isInFilter then
            self:refreshFilter()
          end
        end)
      end
      self._exchangeTargetGuid = nil
    end,
    cancelCallback = function()
      self._exchangeTargetGuid = nil
    end
  }
  FrameScheduler.add(function()
    if not self.isBind then
      C_IntegrateMgr.TopBarModule:SetTopBarVisible(true)
      return
    end
    L_UI:open("pagePetChangeBoxTip", openOptions)
  end, 1)
end

function this:initSystem()
  self.systemToTrans = {
    [L_SystemConst.enum.petRelease] = {
      self.bindComponents.btnPetFreeTrans
    }
  }
  for systemId, v in pairs(self.systemToTrans) do
    v.locker = C_IntegrateMgr.SystemUnlockModule:TryGenerateLocker(systemId)
    if v.locker then
      self:refreshSystem(systemId, false)
      v.locker:setCallback(self.refreshSystem, self, self.gameObject)
    end
  end
end

function this:refreshSystem(systemId, isUnlock)
  local node = self.systemToTrans[systemId]
  local locker = node.locker
  for _, v in ipairs(node) do
    locker:tryShowOrHide(v, isUnlock)
  end
end

function this:releaseSystem()
  for _, v in pairs(self.systemToTrans) do
    if v.locker then
      C_IntegrateMgr.SystemUnlockModule:RemoveLocker(v.locker)
    end
    v.locker = nil
  end
  self.systemToTrans = nil
end

function this:refreshPetBoxActionActive()
  local isFilterEmpty = self.isInFilter and #self._filteredPetList <= 0
  self.bind.btnPetFreeActive = not L_PetReleaseManager:getIsReleaseMode() and not isFilterEmpty
  self.bind.btnSortBoxActive = not isFilterEmpty
  self.bind.btnSortBoxListActive = not isFilterEmpty
end

function this:setReleaseMode(fromEvent)
  local isFreeMode = L_PetReleaseManager:getIsReleaseMode()
  if fromEvent == true then
    local firstPet = not isFreeMode and L_PetStore:getPetBoxFirstPet(self.data.curIndex) or 0
    L_PetStore:setCurSelectPetId(firstPet)
  end
  self:refreshPetBoxActionActive()
  self.bind.boxInfoActive = not isFreeMode
  self.bind.downBgActive = not isFreeMode
  self.bind.modulePetReleaseActive = isFreeMode
  if self.modules.modulePetBoxProperty then
    self.modules.modulePetBoxProperty:setDetailBtnActive(not isFreeMode)
  end
  local modulePetRelease = self.modules.modulesPetRelease[self.bind.togglePetRelease]
  if isFreeMode then
    self.bind.togglePetRelease = "modulePetRelease"
    if modulePetRelease then
      modulePetRelease:SetActive(true)
      modulePetRelease:setOnFilterDisplay()
    end
  elseif self.bind.togglePetRelease == "modulePetRelease" and modulePetRelease then
    modulePetRelease:SetActive(false)
  end
  self:setLockStateAnim(not isFreeMode)
  if self.bindComponents.activeCellShortcutGuideD then
    local resGuideActive = not isFreeMode and L_DeviceTpl:getIsPc() and not C_InputManager.IsEnableGamePad
    self.bindComponents.activeCellShortcutGuideD.gameObject:SetActive(resGuideActive)
  end
  if self.isInFilter then
    self:refreshFilterSelectedPet(true)
  end
  self:resetGamepadFocusToPetList()
end

function this:escHandle()
  if self._isRenamingPetBox then
    return
  end
  if self:isDraggingPet() then
    self:endDrag()
    return
  end
  if C_InputManager.IsEnableGamePad and self:gamepadEscHandle() then
    return
  end
  if self.isInFilter then
    self:clearFilter()
    self:resetGamepadFocusToPetList()
    return
  end
  self:closePageFunc()
end

function this:closePageFunc()
  if L_PetReleaseManager:getIsReleaseMode() then
    L_PetReleaseManager:setIsReleaseMode(false, false, L_PetReleaseManager:getSelectedIdWhenExit(self.data.curIndex))
  else
    L_UI:close(self.pageName)
  end
end

function this:getPetBoxFilterGroups()
  local tplSys = _systemUnlockTpl:getTplById(L_SystemConst.enum.pet)
  local sortFilterId = _systemUnlockTpl:getFilterConfig(tplSys)
  local tplSortFilter = _systemFilterTpl:getTplById(sortFilterId)
  local filterConfig = _systemFilterTpl:getFilterConfig(tplSortFilter)
  local groups = {}
  local scopeFilterType
  for _, typeAndLimit in ipairs(filterConfig or {}) do
    local typeId, limit = table.unpack(typeAndLimit)
    if typeId == L_SortFilterConst.FilterType.QiBoBoxMode then
      scopeFilterType = typeId
      break
    elseif typeId == L_SortFilterConst.FilterType.Gene and not scopeFilterType then
      scopeFilterType = typeId
    end
  end
  for _, typeAndLimit in ipairs(filterConfig or {}) do
    local typeId, limit = table.unpack(typeAndLimit)
    local group = {type = typeId, selectLimit = limit}
    if typeId == scopeFilterType then
      local defaultScopeValue = self:getPetBoxCurrentScopeDefaultValue(typeId)
      group.selectLimit = 1
      group.keepOneSelected = true
      group.defaultList = defaultScopeValue and {defaultScopeValue} or nil
    end
    table.insert(groups, group)
  end
  return groups
end

function this:isPetBoxScopeFilterType(typeId)
  return typeId == L_SortFilterConst.FilterType.QiBoBoxMode or typeId == L_SortFilterConst.FilterType.Gene
end

function this:getPetBoxScopeFilterType()
  local fallbackType
  for _, group in ipairs(self:getPetBoxFilterGroups()) do
    if group.type == L_SortFilterConst.FilterType.QiBoBoxMode then
      return group.type
    elseif group.type == L_SortFilterConst.FilterType.Gene then
      fallbackType = group.type
    end
  end
  return fallbackType
end

function this:getPetBoxFilterTypeByTable(filterTable)
  for _, group in ipairs(self:getPetBoxFilterGroups()) do
    local tplFilterType = _systemFiltertypeTpl:getTplById(group.type)
    if tplFilterType and _systemFiltertypeTpl:getFilterTable(tplFilterType) == filterTable then
      return group.type
    end
  end
end

function this:checkPetBoxFilterConfirm(filterKeyDic)
  if not self:hasRealFilterCondition(filterKeyDic) then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_need_filter_select"))
    return false
  end
  local scopeFilterType = self:getPetBoxScopeFilterType()
  if not scopeFilterType then
    return false
  end
  local scopeList = filterKeyDic and filterKeyDic[scopeFilterType]
  if table.isEmpty(scopeList) then
    return false
  end
  return true
end

function this:onCloseFilter()
  if self.bind.offset_boxfilter then
    L_AudioUtil.playSound("Play_SFX_System_UI_General_RightPanel_Close")
  end
  self.bind.offset_boxfilter = false
  self.bind.module_pet = true
  if self.bindComponents and self.bindComponents.anim then
    self.bindComponents.anim:Stop()
    self.bindComponents.anim:Play("anim_petbox_switch_Fast")
  end
  self.bindComponents.ani_btn_filter:SetBool("On", self.isInFilter == true)
  local modulePetRelease = self.modules.modulesPetRelease[self.bind.togglePetRelease]
  if modulePetRelease then
    modulePetRelease:setOnFilterDisplay()
  end
  self:refreshTopBarButtons()
end

function this:playAnimWhenSwitch()
  local anim = self.bindComponents and self.bindComponents.anim
  if not anim then
    return
  end
  if anim:IsPlaying("anim_petbox_in") then
    return
  end
  local switchState = anim.get_Item and anim:get_Item("anim_petbox_switch")
  if anim:IsPlaying("anim_petbox_switch") and switchState and switchState.time <= 0 then
    return
  end
  anim:Stop()
  anim:Play("anim_petbox_switch")
end

function this:_onClickFilter()
  C_UIPageAreaStateMachine.instance:PushArea(self.pageName, GamepadNavigationAreas.PetFilter)
  self.bind.module_pet = false
  if not self.bind.offset_boxfilter then
    L_AudioUtil.playSound("Play_SFX_System_UI_General_RightPanel_Open")
  end
  self.bind.offset_boxfilter = true
  self.bindComponents.ani_btn_filter:SetBool("On", true)
  
  local function callback(filterKeyDic)
    if not self:hasRealFilterCondition(filterKeyDic) then
      self:onCloseFilter()
      self._filterKeyDic = nil
      self._filterResultLocked = false
      self:clearFilter()
      return
    end
    self._filterKeyDic = filterKeyDic
    self._filterResultLocked = false
    self:_filterCallback()
  end
  
  local function onCancel()
    self:onCloseFilter()
    self:clearFilter()
    self:resetGamepadFocusToPetList()
  end
  
  local function onClose()
    self:onCloseFilter()
    self:clearFilter()
    self:resetGamepadFocusToPetList()
  end
  
  local function onConfirmClose()
    self:onCloseFilter()
    self:resetGamepadFocusToPetList()
  end
  
  local function onListComplete()
    self:resetPetFilterNavigation()
  end
  
  self.modules.module_pageFilter:initFilterModule({
    systemId = L_SystemConst.enum.pet,
    selectValue = self._filterKeyDic,
    customFilterGroups = self:getPetBoxFilterGroups(),
    confirmCheck = function(filterKeyDic)
      return self:checkPetBoxFilterConfirm(filterKeyDic)
    end,
    callback = callback,
    onCancel = onCancel,
    onClose = onClose,
    onConfirmClose = onConfirmClose,
    onOptionListLoadComplete = onListComplete
  })
  local modulePetRelease = self.modules.modulesPetRelease[self.bind.togglePetRelease]
  if modulePetRelease then
    modulePetRelease:setOnFilterDisplay()
  end
  self:refreshTopBarButtons()
end

function this:_filterCallback()
  self.isInFilter = true
  self:refreshFilterTitle()
  self:refreshFilter(true)
  self:refreshTopBarButtons()
end

function this:clearFilter()
  if not self.isInFilter then
    return
  end
  local wasFilterEmpty = #self._filteredPetList <= 0
  local targetBoxIndex = self:getFilterSelectedPetBoxIndex()
  self._filterKeyDic = nil
  self._filterResultLocked = false
  self.isInFilter = false
  self._filteredPetList = {}
  self._filteredPetMap = {}
  self.bindComponents.ani_btn_filter:SetBool("On", self.bind.offset_boxfilter == true)
  local modulePetRelease = self.modules.modulesPetRelease[self.bind.togglePetRelease]
  if modulePetRelease then
    modulePetRelease:setOnFilterDisplay()
  end
  local needJump = targetBoxIndex and 0 < targetBoxIndex and targetBoxIndex ~= self.data.curIndex
  if needJump then
    self:setPointListActive(targetBoxIndex)
  end
  if wasFilterEmpty then
    local firstPet = L_PetStore:getPetBoxFirstPet(self.data.curIndex)
    if not math.isEmpty(firstPet) then
      L_PetStore:setCurSelectPetId(firstPet)
    end
  end
  self:refreshCurBox()
  self:refreshFilterTitle()
  self:refreshTopBarButtons()
  self:refreshOnDropdownClick()
  if needJump then
    self:jumpToPetBoxIndex(targetBoxIndex, true)
  end
end

function this:getFilterScope(filterKeyDic)
  local scopeFilterType = self:getPetBoxScopeFilterType()
  local scopeList = scopeFilterType and filterKeyDic and filterKeyDic[scopeFilterType]
  local scopeValue = scopeList and scopeList[1]
  if scopeValue == nil then
    return
  end
  local scopeIndex = self:getFilterOptionIndexByValue(scopeFilterType, scopeValue)
  local scopeEnum = self:getFilterOptionEnumByValue(scopeFilterType, scopeValue) or scopeValue
  if scopeEnum == FilterScope.AllBox or math.isEmpty(scopeEnum) and scopeIndex == FilterScope.AllBox then
    return FilterScope.AllBox
  end
  return FilterScope.CurrentBox
end

function this:getFilterOptionList(typeId)
  local tplFilterType = _systemFiltertypeTpl:getTplById(typeId)
  if not tplFilterType then
    return {}
  end
  local filterContent = _systemFiltertypeTpl:getFilterContent(tplFilterType)
  local filterTable = _systemFiltertypeTpl:getFilterTable(tplFilterType)
  local filterKey = _systemFiltertypeTpl:getFilterKey(tplFilterType)
  local optionList = {}
  if not table.isEmpty(filterContent) then
    for _, contentId in ipairs(filterContent) do
      table.insert(optionList, L_Config:getConfigDirectly(filterTable, contentId))
    end
  else
    optionList = L_Config:getConfigDirectly(filterTable) or {}
  end
  return optionList, filterKey
end

function this:getFilterOptionIndexByValue(typeId, value)
  local optionList, filterKey = self:getFilterOptionList(typeId)
  for index, config in ipairs(optionList) do
    if config and config[filterKey] == value then
      return index
    end
  end
end

function this:getFilterOptionEnumByValue(typeId, value)
  local optionList, filterKey = self:getFilterOptionList(typeId)
  for _, config in ipairs(optionList) do
    if config and config[filterKey] == value then
      return config.EnumId
    end
  end
end

function this:getPetBoxCurrentScopeDefaultValue(typeId)
  local optionList, filterKey = self:getFilterOptionList(typeId)
  if table.isEmpty(optionList) or string.isEmpty(filterKey) then
    return
  end
  for _, config in ipairs(optionList) do
    if config and config.EnumId == FilterScope.CurrentBox then
      return config[filterKey]
    end
  end
  local config = optionList[FilterScope.CurrentBox]
  return config and config[filterKey]
end

function this:collectPetListByFilterScope(scope)
  local petList = {}
  local petBoxList = L_PetStore:getPetBoxList() or {}
  
  local function collectBox(boxIndex, boxPets)
    if not boxPets then
      return
    end
    for slot, petGuid in ipairs(boxPets) do
      if not math.isEmpty(petGuid) then
        local pet = L_PetStore:getPetItem(petGuid)
        if pet then
          local petName = pet.getPetName and pet:getPetName() or pet.pet_name or ""
          table.insert(petList, {
            itemType = L_Const.resType.pet,
            itemId = pet.id,
            guid = petGuid,
            _boxIndex = boxIndex,
            _slot = slot,
            _petName = petName
          })
        end
      end
    end
  end
  
  if scope == FilterScope.CurrentBox then
    collectBox(self.data.curIndex, petBoxList[self.data.curIndex])
  else
    for boxIndex, boxPets in ipairs(petBoxList) do
      collectBox(boxIndex, boxPets)
    end
  end
  return petList
end

function this:filterPetListByMainElement(petList, elementIdList)
  if table.isEmpty(elementIdList) then
    return
  end
  for i = #petList, 1, -1 do
    local item = petList[i]
    local tpl = _petTpl:getTplById(item.itemId)
    local firstElement = tpl and _petTpl:getFirstElement(tpl)
    local _, index = table.ipairsFind(elementIdList, function(value)
      return value == firstElement
    end)
    if index == nil then
      table.remove(petList, i)
    end
  end
end

function this:getFilterPetPositionMap()
  local posMap = {}
  local petBoxList = L_PetStore:getPetBoxList() or {}
  for boxIndex, boxPets in ipairs(petBoxList) do
    if boxPets then
      for slot, petGuid in ipairs(boxPets) do
        if not math.isEmpty(petGuid) then
          posMap[petGuid] = {boxIndex = boxIndex, slot = slot}
        end
      end
    end
  end
  return posMap
end

function this:updateLockedFilterResult()
  local posMap = self:getFilterPetPositionMap()
  self._filteredPetMap = {}
  for i = #self._filteredPetList, 1, -1 do
    local petData = self._filteredPetList[i]
    local guid = petData and petData.guid
    local pet = guid and L_PetStore:getPetItem(guid)
    local posData = guid and posMap[guid]
    if pet and posData then
      petData.boxIndex = posData.boxIndex
      petData.slot = posData.slot
      petData.petName = pet.getPetName and pet:getPetName() or pet.pet_name or ""
      self._filteredPetMap[guid] = true
    else
      table.remove(self._filteredPetList, i)
    end
  end
end

function this:refreshFilterSelectedPet(forceFirst)
  if #self._filteredPetList <= 0 then
    L_PetStore:setCurSelectPetId(0)
    return
  end
  local curGuid = L_PetStore:getCurSelectPetId()
  if not forceFirst and not math.isEmpty(curGuid) then
    for _, petData in ipairs(self._filteredPetList) do
      if petData.guid == curGuid then
        return
      end
    end
  end
  local isFreeMode = L_PetReleaseManager:getIsReleaseMode()
  if isFreeMode then
    L_PetStore:setCurSelectPetId(0)
    return
  end
  local firstPet = self._filteredPetList[1]
  if firstPet and curGuid ~= firstPet.guid then
    L_PetStore:setCurSelectPetId(firstPet.guid)
  end
end

function this:refreshFilter(rebuildResult)
  if not self._filterKeyDic then
    self.isInFilter = false
    self._filteredPetList = {}
    self._filteredPetMap = {}
    self._filterResultLocked = false
    self:refreshCurBox()
    self:refreshTopBarButtons()
    return
  end
  local hasFilter = false
  for key, value in pairs(self._filterKeyDic) do
    if key ~= L_SortFilterConst.FilterType.All and not table.isEmpty(value) then
      hasFilter = true
      break
    end
  end
  if not hasFilter then
    self.isInFilter = false
    self._filteredPetList = {}
    self._filteredPetMap = {}
    self._filterResultLocked = false
    self:refreshCurBox()
    self:refreshTopBarButtons()
    return
  end
  self.isInFilter = true
  if self._filterResultLocked and not rebuildResult then
    self:updateLockedFilterResult()
    self:refreshFilterSelectedPet(false)
    self:refreshFilterListView()
    return
  end
  local filterScope = self:getFilterScope(self._filterKeyDic)
  local scopeFilterType = self:getPetBoxScopeFilterType()
  local mainElementFilterType = self:getPetBoxFilterTypeByTable("element_type") or L_SortFilterConst.FilterType.Element
  local geneFilterIdList = scopeFilterType ~= L_SortFilterConst.FilterType.Gene and self._filterKeyDic[L_SortFilterConst.FilterType.Gene] or nil
  local hasGeneFilter = geneFilterIdList and not table.isEmpty(geneFilterIdList)
  local mainElementIdList = self._filterKeyDic[mainElementFilterType]
  local actualDnaTypes = {}
  if hasGeneFilter then
    local _systemFiltercontentTpl = L_GameTpl:getSystemFiltercontentTpl()
    local _systemFiltertypeTpl = L_GameTpl:getSystemFiltertypeTpl()
    local tpl_filterType = _systemFiltertypeTpl:getTplById(L_SortFilterConst.FilterType.Gene)
    local filterKey = tpl_filterType and _systemFiltertypeTpl:getFilterKey(tpl_filterType) or nil
    local needConvert = filterKey == "id"
    for _, contentId in ipairs(geneFilterIdList or {}) do
      if needConvert then
        local tpl = _systemFiltercontentTpl:getTplById(contentId)
        if tpl then
          local enumId = _systemFiltercontentTpl:getEnumId(tpl)
          if enumId and 0 < enumId then
            table.insert(actualDnaTypes, enumId)
          end
        end
      else
        table.insert(actualDnaTypes, contentId)
      end
    end
  end
  local nonGeneFilterKeyDic = {}
  for typeId, idList in pairs(self._filterKeyDic) do
    if typeId ~= L_SortFilterConst.FilterType.Gene and typeId ~= L_SortFilterConst.FilterType.All and typeId ~= L_SortFilterConst.FilterType.QiBoBoxMode and typeId ~= scopeFilterType and typeId ~= L_SortFilterConst.FilterType.Element and typeId ~= mainElementFilterType and not table.isEmpty(idList) then
      nonGeneFilterKeyDic[typeId] = idList
    end
  end
  local hasNonGeneFilter = not table.isEmpty(nonGeneFilterKeyDic)
  local petList = self:collectPetListByFilterScope(filterScope)
  if hasNonGeneFilter then
    local tempSortFilter = L_SortFilterManager:createSortFilter(L_SystemConst.enum.pet, function()
    end, function()
    end)
    tempSortFilter.filterKeyDic = nonGeneFilterKeyDic
    tempSortFilter:filterList(petList)
  end
  self:filterPetListByMainElement(petList, mainElementIdList)
  if hasGeneFilter then
    local i = #petList
    while 1 <= i do
      local item = petList[i]
      local pet = L_PetStore:getPetItem(item.guid)
      local passGeneFilter = false
      local petGenes = L_PetStore:getPetSkills(pet, true, true, false)
      for _, dna in pairs(petGenes) do
        for _, dnaType in ipairs(actualDnaTypes) do
          if dna.dnaType == dnaType then
            passGeneFilter = true
            break
          end
        end
        if passGeneFilter then
          break
        end
      end
      if not passGeneFilter then
        table.remove(petList, i)
      end
      i = i - 1
    end
  end
  local allPets = {}
  for _, item in ipairs(petList) do
    local rarities = {}
    if hasGeneFilter then
      local pet = L_PetStore:getPetItem(item.guid)
      local petGenes = L_PetStore:getPetSkills(pet, true, true, false)
      for _, dna in pairs(petGenes) do
        for _, dnaType in ipairs(actualDnaTypes) do
          if dna.dnaType == dnaType then
            table.insert(rarities, dna.rarity)
            break
          end
        end
      end
      table.sort(rarities, function(a, b)
        return b < a
      end)
    else
      local _, gradeRank = L_PetStore:getPetGradeNew(item.guid)
      rarities = {
        gradeRank or 0
      }
    end
    table.insert(allPets, {
      guid = item.guid,
      boxIndex = item._boxIndex,
      slot = item._slot,
      rarities = rarities,
      petName = item._petName
    })
  end
  table.sort(allPets, function(a, b)
    if a.boxIndex ~= b.boxIndex then
      return a.boxIndex < b.boxIndex
    end
    if a.slot ~= b.slot then
      return a.slot < b.slot
    end
    for i = 1, math.max(#a.rarities, #b.rarities) do
      local aRarity = a.rarities[i] or 0
      local bRarity = b.rarities[i] or 0
      if aRarity ~= bRarity then
        return aRarity > bRarity
      end
    end
    return false
  end)
  self._filteredPetList = allPets
  self._filteredPetMap = {}
  for _, petData in ipairs(self._filteredPetList) do
    self._filteredPetMap[petData.guid] = true
  end
  self._filterResultLocked = true
  self:refreshFilterSelectedPet(true)
  self:refreshFilterListView(true)
end

function this:clearLastReddot()
  if not math.isEmpty(L_PetStore:getCurSelectPetId()) then
    local petItem = L_PetStore:getPetItem(L_PetStore:getCurSelectPetId())
    if petItem and petItem.gene_infos and #petItem.gene_infos > 0 then
      for _, v in ipairs(petItem.gene_infos) do
        local keyString = L_PetStore:getPetGeneMutationNewSaveKeyByPos(L_PetStore:getCurSelectPetId(), v.pos)
        C_PlayerPrefsUtility.SetInt(keyString, 0)
      end
    end
  end
end

function this:setShortcutGuidePCActive(isShow)
  local args = CS.Lens.Gameplay.UI.ModuleShortcutGuidePcUiPanelEventArgs()
  args.isLuaEvent = true
  args.luaTable = {shortcutGuidePcUiPanel = 32}
  if isShow then
    C_ExternalManager.DispatchEvent(C_EExternalEventType.ShortcutGuidePcShowUiPanel, args)
  else
    C_ExternalManager.DispatchEvent(C_EExternalEventType.ShortcutGuidePcHideUiPanel, args)
  end
end

function this:bindPCKey()
  L_ShortCutManager:addShortKeyFlag(self, "D", L_Const.AnchorType.Bottom, self.bindComponents.transformNext, L_Vector3.new(3.7, 6.4, 0), 0.85)
  L_ShortCutManager:addShortKeyFlag(self, "A", L_Const.AnchorType.Bottom, self.bindComponents.transformLast, L_Vector3.new(2.3, 6.4, 0), 0.85)
end

function this:setLockStateAnim(isShow)
  if isShow then
    if self.bindComponents.animUnlockState then
      self:stopAnimToLastFrame(self.bindComponents.animUnlockState, "anim_commonbtn_unlock_press")
    end
    if self.bindComponents.animLockState then
      self:stopAnimToLastFrame(self.bindComponents.animLockState, "anim_commonbtn_lock_press")
    end
  end
end

function this:stopAnimToLastFrame(anim, clipName)
  if anim.isPlaying then
    local aniState
    for _, state in pairs(anim) do
      if state and state.name == clipName then
        aniState = state
        break
      end
    end
    if aniState then
      aniState.normalizedTime = 1
      anim:Sample()
    end
  end
  anim:Stop()
end

function this:refreshFilterTitle()
  if self.isInFilter then
    self.bind.show_filterTitle = true
    self.bind.txt_filterTitle = L_WordsTpl:getValue("ui_kibo_box_filter_status")
    self.bind.curBoxName = L_WordsTpl:getValue("ui_kibo_box_filter_status")
    self.bind.go_curBoxIndex = false
    self.bind.go_changeBoxName = false
    self.bind.go_commonPetList = false
    self.bind.go_filterPetList = true
    self.bind.go_commonBoxInfo = false
  else
    self.bind.show_filterTitle = false
    self.bind.txt_filterTitle = ""
    local boxData = self.bind.loopListBox[self.data.curIndex]
    self.bind.go_curBoxIndex = true
    if boxData then
      self.bind.curBoxName = boxData.boxName
    end
    self.bind.go_changeBoxName = true
    self.bind.activeNextHitArea = true
    self.bind.activelastHitArea = true
    self.bind.go_commonPetList = true
    self.bind.go_filterPetList = false
    if not self._isTrailMode then
      self.bind.go_commonBoxInfo = true
    end
  end
  self:refreshPetBoxActionActive()
end

function this:refreshFilterPetCells()
  local module = self.modules.petbox_Filter
  if not (module and module.modules) or not module.modules.list_pet then
    return
  end
  for _, cell in pairs(module.modules.list_pet) do
    if cell and cell.refreshView then
      cell:refreshView()
    end
  end
end

function this:refreshFilterListView(resetScroll)
  self:refreshPetBoxActionActive()
  local petList = {}
  for i, petData in ipairs(self._filteredPetList) do
    petList[i] = {
      guid = petData.guid,
      originBoxIndex = petData.boxIndex,
      originSlot = petData.slot,
      petName = petData.petName,
      rarities = petData.rarities
    }
  end
  local module = self.modules.petbox_Filter
  if module then
    module.bind.boxIndex = self.data.curIndex
    module.bind.petList = petList
    if module.refreshFilterList then
      module:refreshFilterList(petList, self.filter, resetScroll)
    end
    if self.isInFilter and self.bind.go_filterPetList then
      self:refreshFilterPetCells()
      L_PetReleaseManager:ensureSelectInList(petList)
    end
    return
  end
  if #self.bind.loopListBox <= 0 then
    return
  end
  local boxModule = self.bind.loopListBox:getItemCls(self.data.curIndex)
  if boxModule and boxModule.refreshFilterList then
    boxModule:refreshFilterList(petList, self.filter, resetScroll)
  end
  if self.isInFilter and self.bind.go_filterPetList then
    self:refreshFilterPetCells()
  end
end

function this:getFilteredPetList()
  return self._filteredPetList or {}
end

function this:hasRealFilterCondition(filterKeyDic)
  filterKeyDic = filterKeyDic or self._filterKeyDic
  if table.isEmpty(filterKeyDic) then
    return false
  end
  local scopeFilterType = self:getPetBoxScopeFilterType()
  for key, value in pairs(filterKeyDic) do
    if key ~= scopeFilterType and key ~= L_SortFilterConst.FilterType.All and not table.isEmpty(value) then
      return true
    end
  end
  return false
end

function this:findCanMutationPetInBox(boxIndex)
  return L_PetManager:getCanMutationPetInBox(boxIndex)
end

function this:findNearestCanMutationPet()
  local petBoxList = L_PetStore:getPetBoxList() or {}
  local totalBox = #petBoxList
  if totalBox <= 0 then
    return nil, nil, nil
  end
  local curIndex = self.data.curIndex or 1
  local guid, slot = self:findCanMutationPetInBox(curIndex)
  if guid then
    return curIndex, slot, guid
  end
  for offset = 1, totalBox - 1 do
    local nextBoxIndex = (curIndex + offset - 1) % totalBox + 1
    guid, slot = self:findCanMutationPetInBox(nextBoxIndex)
    if guid then
      return nextBoxIndex, slot, guid
    end
    local lastBoxIndex = (curIndex - offset - 1) % totalBox + 1
    if lastBoxIndex ~= nextBoxIndex then
      guid, slot = self:findCanMutationPetInBox(lastBoxIndex)
      if guid then
        return lastBoxIndex, slot, guid
      end
    end
  end
  return nil, nil, nil
end

function this:findCrownedPetInBox(boxIndex)
  if math.isEmpty(boxIndex) then
    return nil, nil
  end
  local petList = L_PetStore:getPetBoxList(boxIndex) or {}
  if table.isEmpty(petList) then
    return nil, nil
  end
  for slot, guid in ipairs(petList) do
    if not math.isEmpty(guid) then
      local pet = L_PetStore:getPetItem(guid)
      if pet and CrownedPetTalentIds[pet.petTalentId] then
        return guid, slot
      end
    end
  end
  return nil, nil
end

function this:findNearestCrownedPet()
  local petBoxList = L_PetStore:getPetBoxList() or {}
  local totalBox = #petBoxList
  if totalBox <= 0 then
    return nil, nil, nil
  end
  local curIndex = self.data.curIndex or 1
  local guid, slot = self:findCrownedPetInBox(curIndex)
  if guid then
    return curIndex, slot, guid
  end
  for offset = 1, totalBox - 1 do
    local nextBoxIndex = (curIndex + offset - 1) % totalBox + 1
    guid, slot = self:findCrownedPetInBox(nextBoxIndex)
    if guid then
      return nextBoxIndex, slot, guid
    end
    local lastBoxIndex = (curIndex - offset - 1) % totalBox + 1
    if lastBoxIndex ~= nextBoxIndex then
      guid, slot = self:findCrownedPetInBox(lastBoxIndex)
      if guid then
        return lastBoxIndex, slot, guid
      end
    end
  end
  return nil, nil, nil
end

function this:getPetCellGameObject(boxIndex, slot, guid)
  if math.isEmpty(boxIndex) or math.isEmpty(slot) then
    return nil
  end
  local boxModule = self.bind.loopListBox:getItemCls(boxIndex)
  if boxModule and boxModule.refresh then
    boxModule:refresh()
  end
  local petCell
  if boxModule and boxModule.modules and boxModule.modules.list_pet then
    petCell = boxModule.modules.list_pet[slot]
  end
  if not petCell and boxModule and boxModule.bind and boxModule.bind.list_pet and boxModule.bind.list_pet.getItemCls then
    petCell = boxModule.bind.list_pet:getItemCls(slot)
  end
  if petCell and petCell.bind and petCell.bind.guid == guid then
    return petCell.gameObject
  end
  return nil
end

function this:jumpToGuidePetBox(boxIndex)
  if math.isEmpty(boxIndex) then
    return
  end
  self.isManualSwitch = true
  self:setPointListActive(boxIndex)
  local listPetBox = self.bindComponents and self.bindComponents.list_petBox
  if listPetBox then
    listPetBox:FocusItemIndex(boxIndex - 1)
    listPetBox:ScrollToCellImmediate(boxIndex - 1)
  end
end

function this:CheckCanFindTargetCellItem(guideSerializeId, guideParam)
  return true
end

function this:FindTargetCellItem(guideSerializeId, guideParam)
  if guideSerializeId == L_Const.GuideSerializeId.PetBoxFindCanMutationPet then
    local boxIndex, slot, guid = self:findNearestCanMutationPet()
    if not boxIndex then
      return nil
    end
    if boxIndex ~= self.data.curIndex then
      self:jumpToGuidePetBox(boxIndex)
    end
    local go = self:getPetCellGameObject(boxIndex, slot, guid)
    return go
  elseif guideSerializeId == L_Const.GuideSerializeId.PetBoxFindCrownedPet then
    local boxIndex, slot, guid = self:findNearestCrownedPet()
    if not boxIndex then
      return nil
    end
    if boxIndex ~= self.data.curIndex then
      self:jumpToGuidePetBox(boxIndex)
    end
    return self:getPetCellGameObject(boxIndex, slot, guid)
  end
  return nil
end

function this:getPetBoxByIndex(index)
  local totalCount = #self.bind.loopListBox
  if 0 < totalCount then
    local idx = (index + totalCount) % totalCount
    local box = self.bind.loopListBox:getItemCls(idx + 1)
    return box
  end
  return nil
end

function this:getCurrentPetBox()
  if self.isInFilter and self.bind.go_filterPetList then
    return self.modules.petbox_Filter
  end
  local idx = 0
  if self.bindComponents and self.bindComponents.list_petBox then
    idx = self.bindComponents.list_petBox:GetSnapIndex()
  elseif self.realIndex ~= nil then
    idx = self.realIndex
  end
  return self:getPetBoxByIndex(idx)
end

function this:onPetBoxListScrollToIndex(newIndex)
  self:resetPetListNavigation()
end

function this:selectPetById(petId)
  if self:isRestoringInitialPetNavigation() then
    return
  end
  local box = self:getCurrentPetBox()
  if box then
    local navBinding
    if self.bindComponents then
      navBinding = self.bindComponents.UINavigationBinding
    end
    local _petId = self.targetSelectPetId or petId or L_PetStore:getCurSelectPetId()
    box:selectPetById(_petId, navBinding)
    self.targetSelectPetId = nil
  end
end

function this:onTopChange(options)
  if not self.isOpen then
    return
  end
  local preIsTop = self.isTop
  local curPageName = L_UI:currentPage(L_UI.groupKeys.stack)
  self.isTop = self.pageName == curPageName
  if self.isTop and not preIsTop and self.modules and self.modules.modulePetBoxProperty and self.modules.modulePetBoxProperty.isPetOpen and C_InputManager.IsEnableGamePad then
    self.targetSelectPetId = L_PetStore:getCurSelectPetId()
    if not math.isEmpty(self.targetSelectPetId) then
      self:beginInitialPetNavigationRestore(self.targetSelectPetId, true)
    end
  end
end

function this:gamepadEscHandle()
  if self.bind.offset_boxfilter and self.modules.module_pageFilter.methods.onClick_close then
    self.modules.module_pageFilter.methods.onClick_close(self.modules.module_pageFilter)
    return true
  end
  if self.modules.modulePetBoxProperty and self.modules.modulePetBoxProperty.gamepadEscHandle and self.modules.modulePetBoxProperty:gamepadEscHandle() then
    return true
  end
  return false
end

function this:isRestoringInitialPetNavigation()
  return self._initialNavigationPetId ~= nil
end

function this:beginInitialPetNavigationRestore(petId, restorePetListArea)
  self:clearInitialPetNavigationRestore(restorePetListArea)
  self._initialNavigationPetId = petId
  self._initialNavigationRestorePetListArea = restorePetListArea
  local nav = self.bindComponents.UINavigationBinding
  self._initialNavigationBinding = nav
  if nav then
    function self._onInitialNavigationReady()
      self:queueInitialPetNavigationRestore()
    end
    
    function self._onInitialNavigationAreaChanged()
      self:queueInitialPetNavigationRestore()
    end
    
    nav:OnInitCompleted("+", self._onInitialNavigationReady)
    nav:OnNavAreaChangeDelegate("+", self._onInitialNavigationAreaChanged)
  end
  local boxList = self.bindComponents.list_petBox
  self._initialNavigationBoxList = boxList
  if boxList then
    self._onInitialBoxListLoaded = CS.Lens.Framework.UI.RefreshCellsFinish(function()
      self:queueInitialPetNavigationRestore()
    end)
    if boxList.refreshCellsFinish then
      boxList.refreshCellsFinish = boxList.refreshCellsFinish + self._onInitialBoxListLoaded
    else
      boxList.refreshCellsFinish = self._onInitialBoxListLoaded
    end
  end
  self:queueInitialPetNavigationRestore()
end

function this:clearInitialPetNavigationRestore(preserveReturnTarget)
  if self._initialNavigationRestoreTaskId then
    FrameScheduler.remove(self._initialNavigationRestoreTaskId)
    self._initialNavigationRestoreTaskId = nil
  end
  local nav = self._initialNavigationBinding
  if L_CommonUtil.isValid(nav) then
    if self._onInitialNavigationReady then
      nav:OnInitCompleted("-", self._onInitialNavigationReady)
    end
    if self._onInitialNavigationAreaChanged then
      nav:OnNavAreaChangeDelegate("-", self._onInitialNavigationAreaChanged)
    end
  end
  local boxList = self._initialNavigationBoxList
  if L_CommonUtil.isValid(boxList) and self._onInitialBoxListLoaded and boxList.refreshCellsFinish then
    boxList.refreshCellsFinish = boxList.refreshCellsFinish - self._onInitialBoxListLoaded
  end
  if not preserveReturnTarget and self.targetSelectPetId == self._initialNavigationPetId then
    self.targetSelectPetId = nil
  end
  self._initialNavigationPetId = nil
  self._initialNavigationRestorePetListArea = nil
  self._initialNavigationBinding = nil
  self._initialNavigationBoxList = nil
  self._onInitialNavigationReady = nil
  self._onInitialNavigationAreaChanged = nil
  self._onInitialBoxListLoaded = nil
end

function this:queueInitialPetNavigationRestore()
  if not self:isRestoringInitialPetNavigation() or self._initialNavigationRestoreTaskId then
    return
  end
  self._initialNavigationRestoreTaskId = FrameScheduler.add(function()
    self._initialNavigationRestoreTaskId = nil
    self:tryRestoreInitialPetNavigation()
  end, 1)
end

function this:tryRestoreInitialPetNavigation()
  local petId = self._initialNavigationPetId
  if petId == nil then
    return
  end
  if not (self.isBind and C_InputManager.IsEnableGamePad) or self.isInFilter or L_PetReleaseManager:getIsReleaseMode() or not L_PetStore:getPetItem(petId) then
    self:clearInitialPetNavigationRestore()
    return
  end
  local nav = self._initialNavigationBinding
  if not (nav and nav.IsInitialized) or not nav.navigationEnabled then
    return
  end
  if string.isEmpty(nav.currentAreaName) then
    return
  end
  if not C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, GamepadNavigationAreas.PetList) then
    if self._initialNavigationRestorePetListArea then
      local state = C_UIPageAreaStateMachine.instance.CurrentState
      if not state or state.pageName ~= self.pageName then
        return
      end
      self._initialNavigationRestorePetListArea = nil
      self:resetGamepadFocusToPetList()
      self:queueInitialPetNavigationRestore()
      return
    end
    self:clearInitialPetNavigationRestore()
    return
  end
  self._initialNavigationRestorePetListArea = nil
  local boxList = self._initialNavigationBoxList
  local box = self:getCurrentPetBox()
  local petList = box and box.bindComponents and box.bindComponents.boxList
  if not (boxList and not boxList:IsReloadingOrRefreshing() and box and box.isBind and petList) or petList:IsReloadingOrRefreshing() then
    return
  end
  local cell = box:getPetCellByGuid(petId)
  if not (cell and cell.isBind) or not cell.bindComponents then
    return
  end
  self:refreshPetListNavigatable()
  cell:setNavigationSelection(nav)
  if cell:isNavigationSelected() then
    if L_PetStore:getCurSelectPetId() ~= petId then
      L_PetStore:setCurSelectPetId(petId)
    end
    self:clearInitialPetNavigationRestore()
  end
end

function this:resetGamepadFocusToPetList()
  local petId = L_PetStore:getCurSelectPetId()
  C_UIPageAreaStateMachine.instance:PopAllPageAreas(self.pageName, false)
  C_UIPageAreaStateMachine.instance:PushArea(self.pageName, GamepadNavigationAreas.PetList)
  self:refreshPetListNavigatable()
  self.bindComponents.UINavigationBinding:ResetCurrentArea()
  self:refreshBottomShortCut()
  if self.modules.modulePetBoxProperty and self.modules.modulePetBoxProperty.refreshBottomShortCut then
    self.modules.modulePetBoxProperty:refreshBottomShortCut()
  end
end

function this:resetPetListNavigation(keepSelectedPet)
  if self.bindComponents and self.bindComponents.UINavigationBinding then
    local isPetList = C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, GamepadNavigationAreas.PetList)
    if isPetList then
      local petId = L_PetStore:getCurSelectPetId()
      self:refreshPetListNavigatable()
      self.bindComponents.UINavigationBinding:ResetCurrentArea()
      if keepSelectedPet then
        self:selectPetById(petId)
      end
    else
      self:refreshPetListNavigatable()
      self.bindComponents.UINavigationBinding:ResetArea(self.pageName, GamepadNavigationAreas.PetList)
    end
  end
  self:queueInitialPetNavigationRestore()
end

function this:refreshPetListNavigatable()
  local curBox = self:getCurrentPetBox()
  for i = 1, #self.bind.loopListBox do
    local box = self.bind.loopListBox:getItemCls(i)
    box:setNavigatable(box == curBox)
  end
end

function this:resetPetFilterNavigation()
  if self.modules and self.modules.module_pageFilter and self.modules.module_pageFilter.bindComponents and self.modules.module_pageFilter.bindComponents.UINavigationBinding then
    local isPetFilter = C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, GamepadNavigationAreas.PetFilter)
    if isPetFilter then
      self.modules.module_pageFilter.bindComponents.UINavigationBinding:ResetCurrentArea()
    end
  end
end

function this:onControlSchemeChange()
  if not C_InputManager.IsEnableGamePad then
    self:clearInitialPetNavigationRestore()
  end
  local isFreeMode = L_PetReleaseManager:getIsReleaseMode()
  if self.bindComponents.activeCellShortcutGuideD then
    local resGuideActive = not isFreeMode and L_DeviceTpl:getIsPc() and not C_InputManager.IsEnableGamePad
    self.bindComponents.activeCellShortcutGuideD.gameObject:SetActive(resGuideActive)
  end
  if self:isDraggingPet() then
    self:endDrag()
  end
end

function this:onGamepadSubmit(isPress)
  if not self.isTop then
    return
  end
  if self:isDraggingPet() then
    self:gamepadEndPetMove()
  elseif not L_PetReleaseManager:getIsReleaseMode() and C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, GamepadNavigationAreas.PetList) then
    C_UIPageAreaStateMachine.instance:RequireSwitchArea(self.pageName, GamepadNavigationAreas.PetInfo)
  end
end

function this:onGamepadSquare(isPress)
  if not self.isTop then
    return
  end
  if self:isDraggingPet() and C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, GamepadNavigationAreas.QuickPetBox) then
    self:gamepadPetMoveClickQuickBox()
  end
end

function this:onGamepadTriangle(isPress)
  if not self.isTop then
    return
  end
  if not self:isDraggingPet() then
    self:gamepadStartPetMove()
  end
end

function this:onGamepadNavigate(v2)
  if not self.isTop then
    return
  end
  if self:isDraggingPet() then
    self:gamepadPetMoveNavigation()
  end
end

function this:registerShortCut()
  self._onControlSchemeChangeHandle = self._onControlSchemeChangeHandle or L_CommonUtil.handle(self.onControlSchemeChange, self)
  C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self._onControlSchemeChangeHandle)
  self._onGamepadSubmitHandle = self._onGamepadSubmitHandle or L_CommonUtil.handle(self.onGamepadSubmit, self)
  C_InputManager.AddKeyListener(C_InputManager_KeyType.ESubmit, self._onGamepadSubmitHandle)
  self._onGamepadSquareHandle = self._onGamepadSquareHandle or L_CommonUtil.handle(self.onGamepadSquare, self)
  C_InputManager.AddKeyListener(C_InputManager_KeyType.EGamepadUI_Square, self._onGamepadSquareHandle)
  self._onGamepadTriangleHandle = self._onGamepadTriangleHandle or L_CommonUtil.handle(self.onGamepadTriangle, self)
  C_InputManager.AddKeyListener(C_InputManager_KeyType.EGamepadUI_Triangle, self._onGamepadTriangleHandle)
  self._onGamepadNavigateHandle = self.onGamepadNavigateHandle or L_CommonUtil.handle(self.onGamepadNavigate, self)
  C_InputManager.AddAxisListener(L_Const.axisType.eNavigate, self._onGamepadNavigateHandle)
end

function this:unregisterShortCut()
  C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self._onControlSchemeChangeHandle)
  C_InputManager.RemoveKeyListener(C_InputManager_KeyType.ESubmit, self._onGamepadSubmitHandle)
  C_InputManager.RemoveKeyListener(C_InputManager_KeyType.EGamepadUI_Square, self._onGamepadSquareHandle)
  C_InputManager.RemoveKeyListener(C_InputManager_KeyType.EGamepadUI_Triangle, self._onGamepadTriangleHandle)
  C_InputManager.RemoveAxisListener(L_Const.axisType.eNavigate, self._onGamepadNavigateHandle)
end

function this:refreshBottomShortCut()
  if not self.bindComponents.UIInputActionBinding then
    return
  end
  local isReleaseMode = L_PetReleaseManager:getIsReleaseMode()
  local isMoveMode = self:isDraggingPet()
  local isScrollView = self.modules.modulePetBoxProperty and self.modules.modulePetBoxProperty.bind.panel_info
  local petListGroup = GamepadBottomShortCutGroups.PetList
  if isReleaseMode then
    petListGroup = GamepadBottomShortCutGroups.PetListReleaseMode
  elseif isMoveMode then
    petListGroup = GamepadBottomShortCutGroups.PetListMoveMode
  end
  local petListGroupName = isScrollView and petListGroup[2] or petListGroup[1]
  local petListDispatchEvent = C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, GamepadNavigationAreas.PetList)
  self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(petListGroupName, GamepadNavigationAreas.PetList, petListDispatchEvent)
  local filterPanelGroupName = isReleaseMode and GamepadBottomShortCutGroups.FilterPanelReleaseMode or GamepadBottomShortCutGroups.FilterPanel
  local filterPanelDispatchEvent = C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, GamepadNavigationAreas.FilterPanel)
  self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(filterPanelGroupName, GamepadNavigationAreas.FilterPanel, filterPanelDispatchEvent)
end

function this:gamepadFakeGesture(go)
  local _go = go or CS.UnityEngine.EventSystems.EventSystem.current and CS.UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject or nil
  return {
    go = _go,
    fingerId = 1000,
    position = _go and L_Vector3.toScreenPosition(_go.transform.position) or L_Vector3.new(0, 0, 0),
    GetCurrentFirstPickedUIElement = function(self)
      return self.go
    end
  }
end

function this:gamepadStartPetMove()
  local gesture = self:gamepadFakeGesture()
  self:onUI_touchHandle(gesture)
end

function this:gamepadOnPetMoveStarted()
  self:refreshBottomShortCut()
  if self.modules.modulePetBoxProperty and self.modules.modulePetBoxProperty.setInputActionBindEnable then
    self.modules.modulePetBoxProperty:setInputActionBindEnable(false)
  end
end

function this:gamepadEndPetMove()
  local gesture = self:gamepadFakeGesture()
  self:onUI_dragEndHandle(gesture)
end

function this:gamepadOnPetMoveEnded()
  self:refreshBottomShortCut()
  if self.modules.modulePetBoxProperty and self.modules.modulePetBoxProperty.setInputActionBindEnable then
    self.modules.modulePetBoxProperty:setInputActionBindEnable(true)
  end
  C_UIPageAreaStateMachine.instance:PopArea(self.pageName, GamepadNavigationAreas.QuickPetBox)
  self:selectPetById()
end

function this:gamepadPetMoveNavigation()
  local gesture = self:gamepadFakeGesture()
  self:onUI_dragHandle(gesture)
end

function this:gamepadPetMoveClickQuickBox()
  if self.bind.go_listPetBoxEntrance then
    local gesture = self:gamepadFakeGesture()
    self:checkDragOverBox(gesture, true)
  end
end

return this
