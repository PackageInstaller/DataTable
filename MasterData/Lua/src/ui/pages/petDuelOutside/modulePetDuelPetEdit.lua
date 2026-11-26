local cls = class("modulePetDuelPetEdit", G_UIModuleBase)
table.merge(cls, require("ui.pages.petDuelOutside.petDuelEditCore"))
local PET_RIGHT_AREA = "petRightArea"
local PET_LEFT_AREA = "petLeftArea"
local TIP_AREA = "tipArea"
local REAL_TIP_AREA = "Tip"
local FORMATION_PET_GROUP = "petRightGroup"
local FORMATION_PET_EMPTY_GROUP = "petRightEmptyGroup"
local LEFT_PET_DEPLOY_GROUP = "petLeftDeployGroup"
local LEFT_PET_REMOVE_GROUP = "petLeftRemoveGroup"
local LEFT_PET_EXCHANGE_GROUP = "petLeftExchangeGroup"
local LEFT_PET_EMPTY_GROUP = "petLeftEmptyGroup"
local TIP_GROUP_PREFIX = "tip_"

function cls.bind()
  return {
    list_playerPetFormation = {
      moduleName = "pages/petDuelOutside/cellIconPetDuelEntranceNew"
    },
    active_listPlayerPet = true,
    txt_curFormationName = "",
    leftBtnActive = true,
    rightBtnActive = true,
    leftPetGrid = {
      moduleName = "pages/petDuelOutside/cellIconPetDuelEntranceNew"
    },
    active_leftList_Tips = true,
    active_leftList_GridPet = true,
    active_leftPetEmptyTip = false,
    active_petEdit = false,
    modulePetBoxFilter = {
      moduleName = "modulePages/sortFilter/modulePetBoxFilter"
    },
    module_sortFilter = L_Const.ModuleInfo.SortFilterModule,
    toggle_isOnFilter = false,
    active_btnPetGridLeft = true,
    active_btnPetGridRight = true,
    active_btnPetGridLeft_ShortKey = false,
    active_btnPetGridRight_ShortKey = false,
    module_DragKiboCard = {
      moduleName = "pages/petDuelOutside/cellIconPetDuelEntranceNew"
    },
    active_DragKiboCard = false,
    module_kiboDuelArenaNum = {
      moduleName = "pages/petDuelOutside/moduleKiboDuelArenaNum"
    },
    active_savePetEdit = true,
    active_savePetEditGrey = false,
    txt_savePetEditTip = "",
    active_btnCancelEdit = false,
    btnModule_cancelEdit = L_Const.ModuleInfo.ModuleBtn,
    txt_savePetEdit = "",
    module_formationPetProperty = {
      type = "toggleModule",
      moduleFormationPetProperty = {
        assetName = "UI/pages/Formation/moduleFormationPetPropertyNew",
        moduleName = "pages/formation/formationModule/moduleFormationPetProperty"
      }
    },
    module_formationPetPropertyName = "",
    int_petGridFocusItemIndex = 1,
    active_blockClickWhenAnimation = false
  }
end

function cls.methods()
  return {
    onClick_savePetEdit = function(self)
      if not self:checkCanEditFormation() then
        return
      end
      if self._saveAndStay then
        self:endDrag()
        self:saveFormationInfoNew()
        self:applyFormationSlot()
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("residual_code_pagephotopreview_01"))
        return
      end
      self:onEditFormation(false)
    end,
    onClick_changeLeft_preview = function(self)
      self:onBtnChangeFormation(-1)
    end,
    onClick_changeRight_preview = function(self)
      self:onBtnChangeFormation(1)
    end,
    onClick_btnLeft = function(self)
      self:onBtnPageLeft()
    end,
    onClick_btnright = function(self)
      self:onBtnPageRight()
    end,
    OnClick_cancelFilter = function(self)
      self._petSortFilter:resetSortFiter(self.modules.module_sortFilter)
      self:initPetList()
      self:refreshLeftPetGrid()
    end,
    onClick_emptyArea = function(self)
      self:onClickEmpty()
    end
  }
end

function cls:open()
  local page = self.parent
  local ctx = page and page._petEditContext or {}
  self._exitingEdit = false
  self:_initCallbacks()
  self.modules.module_kiboDuelArenaNum:initModule()
  self:initModule({
    levelId = page and page.levelId,
    gameMode = page and page.gameMode,
    mode = page and page.mode,
    isRank = page and page.isRank,
    isSubFormation = page and page.isSubFormation,
    hideCallback = page and page.hideCallback,
    setSelectTabIdCallBack = page and page.setSelectTabIdCallBack,
    dontBack2RootWhenClose = page and page.dontBack2RootWhenClose,
    showPetEdit = ctx.isPetEdit ~= false,
    selectSlotId = ctx.selectSlotId,
    saveAndStay = ctx.saveAndStay == true,
    pureUIHost = ctx.pureUIHost == true,
    noSaveConfirm = ctx.noSaveConfirm == true
  })
  self:initPropertyModule()
  self:initSortFilterModule()
  self:initView()
  if L_DeviceTpl:getIsPc() and not C_InputManager.IsEnableGamePad then
    self.bind.active_btnPetGridLeft_ShortKey = true
    self.bind.active_btnPetGridRight_ShortKey = true
  end
  self:configTouch("+")
  self:_initGamepadNavigationDefaults()
  self._lastRightFocusPetGuid = self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].id
  self:_refreshRightBottomCutsGroup()
  self:_refreshLeftBottomCutsGroup(false)
  L_PetStore:listenCallFunc(L_PetStore.event.closePetBox, self.onClosePetBox, self)
end

function cls:initModule(options)
  local page = self.parent
  self.levelId = options.levelId
  self.kiBoDuelCfg = page and page.kiBoDuelCfg
  self.levelType = page and page.levelType
  self.gameMode = options.gameMode or L_PetConst.PetDuelGameType.Arena
  self.mode = options.mode
  self.isRank = options.isRank
  self.isSubFormation = options.isSubFormation
  self.hideCallback = options.hideCallback
  self.setSelectTabIdCallBack = options.setSelectTabIdCallBack
  self.dontBack2RootWhenClose = options.dontBack2RootWhenClose or false
  self._saveAndStay = options.saveAndStay or false
  self._pureUIHost = options.pureUIHost or false
  self._noSaveConfirm = options.noSaveConfirm or false
  self._editDataSaved = false
  self.curFormationPetData = page.curFormationPetData
  self.curFormationHeroData = page.curFormationHeroData
  self.curFormationSkillData = page.curFormationSkillData
  self.selectFormationSlotId = page.selectFormationSlotId
  self.selectSlotId = options.selectSlotId or 1
  self.selectHeroGuid = -1
  self.bind.leftBtnActive = self.selectFormationSlotId ~= L_Const.kiBoDuelBlockSlot
  self.bind.rightBtnActive = self.selectFormationSlotId ~= L_Const.kiBoDuelBlockSlot
  self.isFormationPage = true
  self._petBoxGridInited = nil
  self:initSortFilterModule()
  self:initModulePetBoxFilter()
  self:refreshCurSlotFormationInfo(options.selectSlotId)
  self:initPetList()
  local initBoxIndex = 1
  if options.selectSlotId then
    local slotInfo = self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId]
    if slotInfo and slotInfo.id > 0 and not slotInfo.is_trial then
      local petItem = L_PetStore:getPetItem(slotInfo.id)
      if petItem then
        initBoxIndex = petItem.box_id // 100
      end
    end
  end
  self.modules.modulePetBoxFilter:changeIndexOutside(initBoxIndex)
  if options.selectSlotId then
    local slotInfo = self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId]
    if slotInfo and slotInfo.id > 0 then
      local petList = self:getCurPetList()
      for index, v in ipairs(petList) do
        if v.id == slotInfo.id then
          self.bind.int_petGridFocusItemIndex = index
          break
        end
      end
    end
  end
  self._petBoxGridInited = true
  self.selectPetGuid = self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].id
  self.bind.active_petEdit = options.showPetEdit ~= false
end

function cls:show()
  if self.hideCallback then
    self.hideCallback(true)
  end
  if not self._pureUIHost then
    self:playEnterTransition()
  end
  self:regisShortCut()
end

function cls:hide()
  self:endDrag()
  if self.hideCallback then
    self.hideCallback(false)
  end
  if self._shortcutPageName then
    L_ShortCutManager:removeShortCut(self._shortcutPageName)
  end
  self:_unregisterGamepadKeyListeners()
end

function cls:regisShortCut()
  local pageName = self:getModulePageName()
  self._shortcutPageName = pageName
  L_ShortCutManager:registerShortCut(pageName, C_InputManager_KeyType.ENextPetBox, function()
    if self.isDrag or not self._isPetBoxMode then
      return
    end
    self:onBtnPageRight()
  end)
  L_ShortCutManager:registerShortCut(pageName, C_InputManager_KeyType.ELastPetBox, function()
    if self.isDrag or not self._isPetBoxMode then
      return
    end
    self:onBtnPageLeft()
  end)
  L_ShortCutManager:registerShortCut(pageName, C_InputManager_KeyType.LookPetSkillTip, function()
    if self._petPropertyModule and self._petPropertyModule.bind.go_content then
      self._petPropertyModule:ShowBattleSkillDetail()
    end
  end)
  L_ShortCutManager:registerShortCut(pageName, C_InputManager_KeyType.LookBattleDuelTagTip, function()
    if self._petPropertyModule and self._petPropertyModule.bind.go_content then
      self._petPropertyModule:showGeneSkillTip()
    end
  end)
  L_ShortCutManager:registerShortCut(pageName, C_InputManager_KeyType.LookPetBattleTagTip, function()
    if self._petPropertyModule and self._petPropertyModule.bind.go_content then
      self._petPropertyModule:onSwitchPetSkillTagInfo()
    end
  end)
  L_ShortCutManager:registerShortCut(pageName, C_InputManager_KeyType.SwitchPetSkillDetail, function()
    if self._petPropertyModule and self._petPropertyModule.bind.go_content then
      self._petPropertyModule:onSwitchPetSkillDetail()
    end
  end)
  self:_unregisterGamepadKeyListeners()
  self._onGamepadOptionHandle = handler(self, self.onGamepadOption)
  C_UIPageAreaStateMachine.instance:AddKeyListener(pageName, PET_RIGHT_AREA, C_InputManager_KeyType.EGamepadUI_Option, self._onGamepadOptionHandle)
  C_UIPageAreaStateMachine.instance:AddKeyListener(pageName, PET_LEFT_AREA, C_InputManager_KeyType.EGamepadUI_Option, self._onGamepadOptionHandle)
  self._onGamepadTouchPadHandle = handler(self, self.onGamepadTouchPad)
  C_UIPageAreaStateMachine.instance:AddKeyListener(pageName, PET_RIGHT_AREA, C_InputManager_KeyType.EGamepadUI_TouchPad, self._onGamepadTouchPadHandle)
  C_UIPageAreaStateMachine.instance:AddKeyListener(pageName, PET_LEFT_AREA, C_InputManager_KeyType.EGamepadUI_TouchPad, self._onGamepadTouchPadHandle)
end

function cls:close()
  self:configTouch("-")
  self:_unregisterGamepadKeyListeners()
  if not self._editDataSaved and self.curFormationPetData then
    self:saveFormationInfoNew()
    self:applyFormationSlot()
    self._editDataSaved = true
  end
  self:killAutoDragTimer()
  self._petSortFilter = nil
  self._petTotalDataList = nil
  L_PetStore:unListenCallFunc(L_PetStore.event.closePetBox, self.onClosePetBox, self)
  self._petPropertyModule = nil
  self.curFormationPetData = nil
  self.curFormationHeroData = nil
  self.curFormationSkillData = nil
end

function cls:onEditFormation(isEdit, noSave)
  if isEdit then
    return
  end
  if self._exitingEdit then
    return
  end
  self._exitingEdit = true
  self:endDrag()
  if not noSave then
    self:saveFormationInfoNew()
    self:applyFormationSlot()
  end
  self._editDataSaved = true
  if self._pureUIHost then
    self:_notifyExit(not noSave)
    return
  end
  L_AudioUtil.playSound("Play_SFX_System_QiboBattle_05_SetupCard_Cancel")
  local bc = self.bindComponents
  if bc.CardListRootAnim then
    bc.CardListRootAnim:Play("anim_PetDuelMain_CardListRoot_toPrep_out")
  end
  if bc.root_petEditAnim then
    bc.root_petEditAnim:Play("ainm_root_petEdit_out")
  end
  if self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false)
  end
  Timer.once(0.25, function()
    self:_popGamepadFormationAreaIfNeeded()
    self:_notifyExit(not noSave)
  end, self, self.gameObject)
end

function cls:tryHandleGamepadEsc()
  local curArea = C_UIPageAreaStateMachine.instance.CurrentState
  if C_InputManager.IsEnableGamePad and curArea and curArea.areaName == TIP_AREA then
    C_UIPageAreaStateMachine.instance:Pop()
    return true
  end
  if C_InputManager.IsEnableGamePad and self._petPropertyModule and self._petPropertyModule:isShowModuleInfo() then
    self._petPropertyModule:showModuleInfo(false)
    self:_refreshRightBottomCutsGroup()
    self:_refreshLeftBottomCutsGroup()
    return true
  end
  return false
end

function cls:cancelEdit(closeCallBack)
  if self.gameMode == L_PetConst.PetDuelGameType.Arena and L_PetDuelStore:checkCostCondition(self.curFormationPetData[self.selectFormationSlotId]) then
    self:showCostConfirmTips(function()
      self:revertArenaFormationSlotData(self.selectFormationSlotId)
      self:onEditFormation(false, true)
    end, closeCallBack)
    return true
  end
  if self._noSaveConfirm then
    self:onEditFormation(false)
    return false
  end
  return self:handleSaveConfirm(closeCallBack)
end

function cls:_notifyExit(saved)
  if self.parent and self.parent.onModuleEditExit then
    self.parent:onModuleEditExit(saved, self.selectFormationSlotId)
  end
end

function cls:playEnterTransition()
  if not self.isBind then
    return
  end
  local bc = self.bindComponents
  if bc.petEditBGAnim then
    bc.petEditBGAnim:Play("anim_commonbg_in3")
  end
  if bc.root_petEditAnim then
    bc.root_petEditAnim:Play("ainm_root_petEdit")
  end
  if bc.CardListRootAnim then
    bc.CardListRootAnim:Play("anim_PetDuelMain_CardListRoot_toPrep")
    Timer.once(0.567, function()
      if self.isBind and not self._exitingEdit and self.bindComponents.CardListRootAnim then
        self.bindComponents.CardListRootAnim:Play("anim_PetDuelMain_CardListRoot_reset")
      end
    end, self, self.gameObject)
  end
  if not self._pureUIHost then
    C_UIPageAreaStateMachine.instance:PushArea(self:getModulePageName(), PET_RIGHT_AREA, 0, 0)
  end
end

function cls:initView()
  local moduleBtn = self.modules.btnModule_cancelEdit
  moduleBtn:setData({
    txtName = L_WordsTpl:getValue("ui_kibo_duel_back"),
    callback = function()
      self:cancelEdit()
    end
  })
  self.bind.txt_savePetEdit = L_WordsTpl:getValue("ui_kibo_duel_save")
end

function cls:_initCallbacks()
  self._onGamepadOptionHandle = nil
  self._onGamepadTouchPadHandle = nil
  self._onPointEnterPetCellHandler = handler(self, self.onPointEnterPetCell)
  self._onPointExitPetCellHandler = handler(self, self.onPointExitPetCell)
  
  function self._onSelected_formationPet(cell)
    self._lastRightFocusPetGuid = cell.bind.petGuid
    self:_refreshRightBottomCutsGroup()
    if self._petPropertyModule and self._petPropertyModule:isShowModuleInfo() and not cell.bind.is_trial and cell.bind.petGuid > 0 then
      self:showPetProperty(nil, cell.bind.petGuid)
    end
  end
  
  function self._onSelected_leftPet(cell)
    self._lastLeftFocusPetGuid = cell.bind.petGuid
    self:_refreshLeftBottomCutsGroup()
    if self._petPropertyModule and self._petPropertyModule:isShowModuleInfo() and not cell.bind.is_trial and cell.bind.petGuid > 0 then
      self:showPetProperty(nil, cell.bind.petGuid)
    end
  end
  
  function self._onGamepadFormationSlotCleared()
    self._lastRightFocusPetGuid = 0
    self:_refreshRightBottomCutsGroup()
    self:_refreshLeftBottomCutsGroup()
  end
  
  function self._onGamepadFormationSwitched()
    self._lastRightFocusPetGuid = self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].id
    self:_refreshRightBottomCutsGroup()
  end
  
  function self._onClick_select(cell)
    if not self:checkCanEditFormation() then
      return
    end
    local curSelectPetGuid = self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].id
    local isTrial = self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].is_trial
    if 0 < curSelectPetGuid and curSelectPetGuid == cell.petGuid and not isTrial == not cell.isTrial then
      self:onBtnCancelFormation(self.selectSlotId)
      if self._petPropertyModule then
        self._petPropertyModule:showModuleInfo(false)
      end
      return
    else
      if self.gameMode == L_PetConst.PetDuelGameType.Arena and L_PetDuelStore:checkKiboRepeat(cell.isTrial, cell.petGuid, self.selectSlotId, self.curFormationPetData[self.selectFormationSlotId]) then
        cell:playShakeAnim()
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_11"))
        return
      end
      self:changePetFormation(cell.petGuid, cell.isTrial)
      self:refreshLeftPetGridLit()
    end
    if not cell.bind.is_trial then
      self:showPetProperty(cell:getRaycastGo(), cell.bind.petGuid)
    end
  end
  
  function self._onClick_remove(cell)
    self:onBtnCancelFormation(cell.bind.slotId)
    if self._petPropertyModule then
      self._petPropertyModule:showModuleInfo(false)
    end
  end
  
  function self._onClick_editFormation(cell)
    if self.isDrag then
      return
    end
    self.selectSlotId = cell.bind.slotId
    self.selectPetGuid = cell.bind.petGuid
    for i = 1, #self.bind.list_playerPetFormation do
      self.bind.list_playerPetFormation:change(i, {
        selectSlotId = self.selectSlotId
      })
    end
    if not cell.bind.is_trial and cell.bind.petGuid > 0 then
      if not C_InputManager.IsEnableGamePad then
        self:showPetProperty(cell:getRaycastGo(), cell.bind.petGuid)
      else
        self:removeFromFormation(cell.bind.slotId)
      end
    elseif (cell.bind.is_trial or cell.bind.petGuid <= 0) and self._petPropertyModule then
      self._petPropertyModule:showModuleInfo(false)
    end
    self:refreshLeftPetGridLit()
  end
  
  function self._onClick_removeFromFormation(cell)
    self:removeFromFormation(cell.bind.slotId)
  end
end

function cls:removeFromFormation(slotId)
  self:onBtnCancelFormation(slotId)
  if self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false)
  end
end

function cls:onClickEmpty()
  if self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false)
  end
  self:endDrag()
  local curArea = C_UIPageAreaStateMachine.instance.CurrentState
  if curArea and curArea.areaName == REAL_TIP_AREA then
    C_UIPageAreaStateMachine.instance:Pop()
  end
end

function cls:refreshHeroShow(bSwitch)
  local curHeroGuid = self.curFormationHeroData[self.selectFormationSlotId]
  if 0 < curHeroGuid and curHeroGuid == self.selectHeroGuid then
    return
  end
  if curHeroGuid <= 0 and 0 >= self.selectHeroGuid then
    self.selectHeroGuid = L_HeroStore:getDefaultHeroGuid()
  end
  if 0 >= self.selectHeroGuid then
    self.selectHeroGuid = self.curFormationHeroData[self.selectFormationSlotId]
  end
  self.curFormationHeroData[self.selectFormationSlotId] = self.selectHeroGuid
end

function cls:_initGamepadNavigationDefaults()
  if not self.bindComponents then
    return
  end
  if self.bindComponents.UIInputActionBinding then
    self.bindComponents.UIInputActionBinding.m_DefaultAreaName = PET_RIGHT_AREA
  end
  if self.bindComponents.UINavigationBinding then
    self.bindComponents.UINavigationBinding.m_DefaultSelectedName = PET_RIGHT_AREA
  end
end

function cls:_popGamepadFormationAreaIfNeeded()
  local curArea = C_UIPageAreaStateMachine.instance.CurrentState
  if curArea and curArea.areaName == REAL_TIP_AREA then
    C_UIPageAreaStateMachine.instance:Pop()
    curArea = C_UIPageAreaStateMachine.instance.CurrentState
  end
  if curArea and (curArea.areaName == PET_RIGHT_AREA or curArea.areaName == PET_LEFT_AREA) then
    C_UIPageAreaStateMachine.instance:Pop()
  end
end

function cls:_unregisterGamepadKeyListeners()
  local pageName = self:getModulePageName()
  if not pageName then
    return
  end
  if self._onGamepadOptionHandle then
    C_UIPageAreaStateMachine.instance:RemoveKeyListener(pageName, PET_RIGHT_AREA, C_InputManager_KeyType.EGamepadUI_Option, self._onGamepadOptionHandle)
    C_UIPageAreaStateMachine.instance:RemoveKeyListener(pageName, PET_LEFT_AREA, C_InputManager_KeyType.EGamepadUI_Option, self._onGamepadOptionHandle)
    self._onGamepadOptionHandle = nil
  end
  if self._onGamepadTouchPadHandle then
    C_UIPageAreaStateMachine.instance:RemoveKeyListener(pageName, PET_RIGHT_AREA, C_InputManager_KeyType.EGamepadUI_TouchPad, self._onGamepadTouchPadHandle)
    C_UIPageAreaStateMachine.instance:RemoveKeyListener(pageName, PET_LEFT_AREA, C_InputManager_KeyType.EGamepadUI_TouchPad, self._onGamepadTouchPadHandle)
    self._onGamepadTouchPadHandle = nil
  end
end

function cls:_refreshRightBottomCutsGroup()
  if not self.bindComponents or not self.bindComponents.UIInputActionBinding then
    return
  end
  local isTipShow = self._petPropertyModule and self._petPropertyModule:isShowModuleInfo()
  local groupPrefix = isTipShow and TIP_GROUP_PREFIX or ""
  if self._lastRightFocusPetGuid and self._lastRightFocusPetGuid > 0 then
    self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(groupPrefix .. FORMATION_PET_GROUP, PET_RIGHT_AREA, true)
  else
    self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(FORMATION_PET_EMPTY_GROUP, PET_RIGHT_AREA, true)
  end
end

function cls:_refreshLeftBottomCutsGroup(isLight)
  if not self.bindComponents or not self.bindComponents.UIInputActionBinding then
    return
  end
  if isLight == nil then
    isLight = true
  end
  if not isLight then
    local petList = self:getCurPetList()
    if #petList <= 0 then
      self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(LEFT_PET_EMPTY_GROUP, PET_LEFT_AREA, true)
      return
    end
  end
  local isTipShow = self._petPropertyModule and self._petPropertyModule:isShowModuleInfo()
  local groupPrefix = isTipShow and TIP_GROUP_PREFIX or ""
  local rightPetGuid = self.curFormationPetData[self.selectFormationSlotId][self.selectSlotId].id
  if rightPetGuid <= 0 then
    self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(groupPrefix .. LEFT_PET_DEPLOY_GROUP, PET_LEFT_AREA, true)
  elseif self._lastLeftFocusPetGuid and self._lastLeftFocusPetGuid == rightPetGuid then
    self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(groupPrefix .. LEFT_PET_REMOVE_GROUP, PET_LEFT_AREA, true)
  else
    self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(groupPrefix .. LEFT_PET_EXCHANGE_GROUP, PET_LEFT_AREA, true)
  end
end

local function findPetCellByGuid(cellModules, petGuid)
  if not petGuid or petGuid <= 0 or not cellModules then
    return nil
  end
  for _, cell in ipairs(cellModules) do
    if cell.isBind and cell.bind.petGuid == petGuid then
      return cell
    end
  end
  return nil
end

function cls:onGamepadOption(isPress)
  if self._petPropertyModule and self._petPropertyModule:isShowModuleInfo() then
    return
  end
end

function cls:onGamepadTouchPad(isPress)
  local curArea = C_UIPageAreaStateMachine.instance.CurrentState
  if curArea then
    if curArea.areaName == PET_RIGHT_AREA and self._lastRightFocusPetGuid and self._lastRightFocusPetGuid > 0 then
      local cell = findPetCellByGuid(self.modules.list_playerPetFormation, self._lastRightFocusPetGuid)
      if cell and not cell.bind.is_trial and 0 < cell.bind.petGuid then
        if not self._petPropertyModule or not self._petPropertyModule:isShowModuleInfo() then
          self:showPetProperty(cell:getRaycastGo(), cell.bind.petGuid)
        end
        C_UIPageAreaStateMachine.instance:PushArea(self:getModulePageName(), REAL_TIP_AREA, 0, 0)
        self:_refreshRightBottomCutsGroup()
      end
    elseif curArea.areaName == PET_LEFT_AREA and self._lastLeftFocusPetGuid and 0 < self._lastLeftFocusPetGuid then
      local cell = findPetCellByGuid(self.modules.leftPetGrid, self._lastLeftFocusPetGuid)
      if cell and not cell.bind.is_trial and 0 < cell.bind.petGuid then
        if not self._petPropertyModule or not self._petPropertyModule:isShowModuleInfo() then
          self:showPetProperty(cell:getRaycastGo(), cell.bind.petGuid)
        end
        C_UIPageAreaStateMachine.instance:PushArea(self:getModulePageName(), REAL_TIP_AREA, 0, 0)
        self:_refreshLeftBottomCutsGroup()
      end
    end
  end
end

return cls
