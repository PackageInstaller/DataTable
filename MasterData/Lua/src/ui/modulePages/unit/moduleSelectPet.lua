local this = class("moduleSelectPet", G_UIModuleBase)
local PetPropertyHoverController = require("ui.modulePages.unit.petPropertyHoverController")
local _heroTpl = L_GameTpl:getHeroTpl()
local PageCount = 30
local shrinkInterval = 140
local GroupHeadPadding = 1
local GroupTotalCount = PageCount + GroupHeadPadding
local PCVisibleCellCount = 9
local MobileVisibleCellCount = 8
local UseCompareMode = false
local ComparePanelGap = -25

local function isCompareModeEnabled()
  return UseCompareMode and not L_DeviceTpl:getIsMobile()
end

local GamepadAreaName = {
  SelectPet = "SelectPet",
  SelectPetDetail = "SelectPetDetail",
  SelectPetDetailTip = "SelectPetDetailTip",
  SelectPetBox = "SelectPetBox",
  SelectPetExpand = "SelectPetExpand",
  SelectPetRecommendPet = "SelectPetRecommendPet",
  SelectPetRecommendPetFilter = "SelectPetRecommendPetFilter"
}
local BottomGamepadCutsGroupName = {
  SelectPetWithdraw = "SelectPetWithdraw",
  SelectPetReplace = "SelectPetReplace",
  SelectPetDeploy = "SelectPetDeploy",
  SelectPetWithdrawProperty = "SelectPetWithdrawProperty",
  SelectPetReplaceProperty = "SelectPetReplaceProperty",
  SelectPetDeployProperty = "SelectPetDeployProperty",
  SelectPetWithdrawCompare = "SelectPetWithdrawCompare",
  SelectPetReplaceCompare = "SelectPetReplaceCompare",
  SelectPetDeployCompare = "SelectPetDeployCompare"
}
local GamepadModuleName = this.__cname
local CompareModeOffColor = C_Color(0.33725490196078434, 0.3411764705882353, 0.33725490196078434, 1)
local CompareModeOnColor = C_Color(0.8588235294117647, 0.5568627450980392, 0.1607843137254902, 1)

function this.bind()
  return {
    go_shrink = nil,
    list_pet_snap_start_index = 0,
    list_pet_snap_end_index = 0,
    isOn_listEmpty_shrink = false,
    list_pet_shrink = {
      moduleName = "pages/formation/formationModule/cellPixelPetFormation"
    },
    module_sortFilter_shrink = L_Const.ModuleInfo.SortFilterModule,
    go_boxInfo_shrink = false,
    module_petBoxSortFilter = {
      moduleName = "modulePages/unit/modulePetBoxDropdown"
    },
    module_formationPetProperty = {
      type = "toggleModule",
      moduleFormationPetProperty = {
        assetName = "UI/pages/Formation/moduleFormationPetPropertyNew",
        moduleName = "pages/formation/formationModule/moduleFormationPetProperty"
      }
    },
    module_formationPetPropertyName = "",
    module_comparePetProperty = {
      type = "toggleModule",
      moduleComparePetProperty = {
        assetName = "UI/pages/Formation/moduleFormationPetPropertyNew",
        moduleName = "pages/formation/formationModule/moduleFormationPetProperty"
      }
    },
    module_comparePetPropertyName = "",
    module_extend = {
      type = "toggleModule",
      moduleExtend = {
        assetName = "UI/CommonModules/Unit/moduleCommonBottomSelectExpand",
        moduleName = "modulePages/unit/moduleCommonBottomSelectExpand"
      }
    },
    module_extendName = "",
    go_btnRecommend = false,
    go_btnUnrecommend = false,
    module_recommendName = "",
    module_recommend = {
      type = "toggleModule",
      moduleRecommend = {
        assetName = "UI/CommonModules/Unit/modulePetRecommend",
        moduleName = "modulePages/unit/modulePetRecommend"
      }
    },
    go_compareMode = not L_DeviceTpl:getIsMobile(),
    go_compareOn = isCompareModeEnabled(),
    go_compareOff = not isCompareModeEnabled(),
    color_compare_txt = isCompareModeEnabled() and CompareModeOnColor or CompareModeOffColor
  }
end

function this.methods()
  return {
    onClick_expand = function(self)
      if self._isPlayingVFX then
        return
      end
      C_AudioManager.Play("Play_SFX_System_UI_General_Halfscreen_Open")
      self:playExpandVFX()
    end,
    onClick_cameraSwitch = function(self)
      self:petCameraSwitch()
    end,
    onClick_petRecommend = function(self)
      self:petRecommend()
    end,
    onClick_petUnrecommend = function(self)
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_recommend_pet_lock"))
    end,
    onClick_compareMode = function(self)
      if L_DeviceTpl:getIsMobile() then
        return
      end
      UseCompareMode = not UseCompareMode
      self:refreshCompareMode()
    end
  }
end

function this:open()
  self._selectPetHandler = handler(self, self.selectPet)
  self._onPetCellSelectedHandler = handler(self, self.onPetCellSelected)
  self._onPetCellDeselectedHandler = handler(self, self.onPetCellDeselected)
  self._afterLateUpdateHandle = handler(self, self.onLateUpdate)
  C_UpdateSource.AddAfterLateUpdateEventHandler(self._afterLateUpdateHandle, "FormationMain_moduleSelectPet.afterLateUpdateHandle")
  self.rectShrinkListMid = self.bindComponents.rect_pet_shrinkMid
  self.rectShrinkContentMid = self.bindComponents.content_pet_shrinkMid
  self.bindShrinkListMid = self.bind.list_pet_shrink
  self.scrollMid = self.bindComponents.scrollRect_shrink
  self:initPetPropertyHover()
  L_HomeStore:listenCallFunc(L_HomeStore.event.refreshHomePetInfo, self.refreshPetStatus, self)
  self._gamepadCutsArgs = CS.Lens.Gameplay.UI.BottomGamepadCutsEventArgs()
  self._gamepadCutsArgs.isLuaEvent = true
  self._gamepadCutsArgs.luaTable = {}
  local startSnapIndex = 1
  local endSnapIndex = startSnapIndex + PageCount - 1
  self.bind.list_pet_snap_start_index = startSnapIndex
  self.bind.list_pet_snap_end_index = endSnapIndex
  C_InputManager.SetGamepadUIInputMap("moduleSelectPet", true)
  L_ShortCutManager:registerShortCut("moduleSelectPet", C_InputManager_KeyType.EGamepadUI_L3, function()
    if self:isCurrentGamepadArea(GamepadAreaName.SelectPet) then
      self:onGamepadShowProperty()
    end
  end)
  L_ShortCutManager:registerShortCut("moduleSelectPet", C_InputManager_KeyType.EGamepadUI_TouchPad, function()
    if self:isCurrentGamepadArea(GamepadAreaName.SelectPet) then
      self:onGamepadFocusPropertyDetail()
    end
  end)
  self._focusedId = nil
  self._currentPageName = self:getModulePageName()
end

function this:close(options)
  self:configTouch("-")
  self:disposePetPropertyHover()
  L_TimerManager:clearTimer(self)
  if self._afterLateUpdateHandle then
    C_UpdateSource.RemoveAfterLateUpdateEventHandler(self._afterLateUpdateHandle)
  end
  self._afterLateUpdateHandle = nil
  if self.scrollTween1 then
    self.scrollTween1:Kill()
    self.scrollTween1 = nil
  end
  if self.scrollTween2 then
    self.scrollTween2:Kill()
    self.scrollTween2 = nil
  end
  L_HomeStore:unListenCallFunc(L_HomeStore.event.refreshHomePetInfo, self.refreshPetStatus, self)
  C_InputManager.SetGamepadUIInputMap("moduleSelectPet", false)
  L_ShortCutManager:unregisterShortCut("moduleSelectPet", C_InputManager_KeyType.EGamepadUI_L3)
  L_ShortCutManager:unregisterShortCut("moduleSelectPet", C_InputManager_KeyType.EGamepadUI_TouchPad)
end

function this:initModule(param)
  self._param = param or {}
  if not self.hasInit then
    self._petBoxIndex = param.defaultSelectBoxIndex
  end
  self.cellType = param.cellType
  self.editMode = param.editMode or false
  self.bind.pageType = param.pageType
  self.heroConfigId = self._param.heroConfigId
  self:refreshCompareMode()
  self:initSortFilterModule()
  local isFirstInit = not self.hasInit
  self.hasInit = true
  self.bindComponents.shrinkGroup.alpha = 0
  self:playShrinkVFX()
  self:initPetList()
  self:refreshContent()
  self:refreshPetRecommend()
  if isFirstInit and self._isPetBoxMode and not self:getEquippedPetGuid() then
    self.scrollMid:FocusItemIndex(1, true)
  end
  self:pushGamepadArea(GamepadAreaName.SelectPet)
end

function this:refreshCompareMode()
  local enabled = isCompareModeEnabled()
  self.bind.go_compareOn = enabled
  self.bind.go_compareOff = not enabled
  self.bind.color_compare_txt = enabled and CompareModeOnColor or CompareModeOffColor
  self:refreshPropertyDetailTipEnabled()
  if not enabled and self._comparePropertyModule then
    self._comparePropertyModule:showModuleInfo(false)
  end
  if C_InputManager.IsEnableGamePad and self:isShowPetProperty() then
    if enabled then
      local cell = self:getSelectedPetCell()
      if cell then
        self:showPetProperty(cell:getRaycastGo(), cell.bind.guid)
      end
    elseif self._comparePropertyModule then
      self._comparePropertyModule:showModuleInfo(false)
    end
  end
end

function this:initSortFilterModule()
  if L_FormationManager:getRuntimeFormationIndex() ~= nil and self._lastEditFormationIndex == L_FormationManager:getRuntimeFormationIndex() then
    return
  end
  self._lastEditFormationIndex = L_FormationManager:getRuntimeFormationIndex()
  self._petSortFilter = L_SortFilterManager:createSortFilter(self._param.systemId, function()
    self._petPageIndex = 1
    self:initPetList()
    self:refreshContent(true)
  end, function()
    self._petPageIndex = 1
    self:initPetList()
    self:refreshContent(true)
  end)
end

function this:getExpandModule()
  if not self._expandModule then
    self.bind.module_extendName = "moduleExtend"
    self._expandModule = self.modules.module_extend.moduleExtend
    if self._expandModule then
      self._expandModule:initModule({
        systemId = self._param.systemId,
        defaultSelectBoxIndex = self._petBoxIndex,
        cellType = self.cellType,
        editMode = self.editMode,
        petSortFilter = self._petSortFilter,
        onSelectPetCallback = handler(self, self.onExpandSelectPetCallback),
        onShrinkCallback = handler(self, self.onExpandShrinkCallback),
        pageType = self.bind.pageType,
        heroGuid = self._param.heroGuid,
        getEquippedPetGuid = handler(self, self.getEquippedPetGuid)
      })
      self._expandModule:setListSelect(self.selectDic)
      self._expandModule:setOnBoxIndexChangeCallback(handler(self, self.onExpandBoxIndexChange))
    end
  end
  return self._expandModule
end

function this:onExpandSelectPetCallback(guid, onPetAdded)
  self:emit("onClick_selectPet", guid)
  local isDeferred = false
  if self.bind.onClickSelectPet then
    isDeferred = self.bind:onClickSelectPet(guid, onPetAdded)
  end
  self.selPetID = guid
  return isDeferred
end

function this:onExpandShrinkCallback()
  self._isExpand = false
  self:onSelectPetExpandModuleShrink()
  self.bindComponents.shrinkGroup.alpha = 1
  if self.bindComponents.ani_moduleSelectPet then
    self.bindComponents.ani_moduleSelectPet:SetBool("Expand", false)
  end
  self:refreshContent()
end

function this:onExpandBoxIndexChange(newBoxIndex)
  self._petBoxIndex = newBoxIndex
end

function this:refreshContent(isFilter)
  if self._isExpand then
    local expandModule = self:getExpandModule()
    if expandModule then
      expandModule:setPetSortFilter(self._petSortFilter)
      expandModule:setPetBoxMode(self._isPetBoxMode)
      expandModule:setPetTotalDataList(self._petTotalDataList)
      expandModule:setPetBoxIndex(self._petBoxIndex)
      expandModule:refreshContent()
    end
  else
    self._petSortFilter:bindModule(self.modules.module_sortFilter_shrink)
    self:refreshThreePagePet_shrink(isFilter)
    self.bind.go_boxInfo_shrink = self._isPetBoxMode
    if self._isPetBoxMode then
      self:initPetBoxFilterModule()
    end
  end
  self:configTouch(self._isExpand and "-" or "+")
  self:refreshBottomGamepadCuts()
end

function this:initPetList()
  self._isPetBoxMode = self._petSortFilter.filterKeyDic[L_SortFilterConst.FilterType.QiBoBoxMode] == nil
  if not self._isPetBoxMode then
    local allPet = L_PetStore:getPetList()
    self._petTotalDataList = {}
    for i, pet in pairs(allPet) do
      table.insert(self._petTotalDataList, {
        itemType = L_Const.resType.pet,
        itemId = pet.id,
        guid = pet.guid,
        groupId = 0
      })
    end
    self._petSortFilter:sortFilterList(self._petTotalDataList)
  end
end

function this:refreshThreePagePet_shrink(isFilter)
  if self.editMode then
    self:checkHasPet()
  end
  if self._isPetBoxMode then
    self:moveToPage()
  end
  local PAGE_COUNT = 30
  local GROUP_HEAD_PADDING = 1
  local GROUP_TOTAL_COUNT = PAGE_COUNT + GROUP_HEAD_PADDING
  
  local function buildEmptyCell()
    return {
      itemType = 0,
      itemId = 0,
      guid = 0,
      callback = nil,
      groupId = 0
    }
  end
  
  local function buildGroupHeadPaddingCell(groupId)
    return {
      itemType = 0,
      itemId = 0,
      guid = 0,
      callback = nil,
      groupId = groupId
    }
  end
  
  local function buildAllPetDataWithSlot()
    local groupMap = {}
    local guidMap = {}
    local petList = {}
    
    local function addPetByGuid(guid)
      if not guid or math.isEmpty(guid) or guidMap[guid] then
        return
      end
      guidMap[guid] = true
      local petData = L_PetStore:getPetItem(guid)
      if not petData or not petData.box_id then
        return
      end
      local boxId = petData.box_id
      local groupId = math.floor(boxId / 100)
      local posId = boxId % 100
      if groupId <= 0 then
        return
      end
      if posId < 1 or posId > PAGE_COUNT then
        return
      end
      local cell = {
        itemType = L_Const.resType.pet,
        itemId = petData.id,
        type = self.cellType or L_Const.cellIconUnitType.selectPet,
        guid = guid,
        callback = self._selectPetHandler,
        pointEnterCallback = self._onPointEnterPetCellHandler,
        pointExitCallback = self._onPointExitPetCellHandler,
        selectedCallback = self._onPetCellSelectedHandler,
        deselectedCallback = self._onPetCellDeselectedHandler,
        groupId = 0,
        pageType = self.bind.pageType,
        boxId = boxId
      }
      table.insert(petList, cell)
    end
    
    local totalGroupNum = L_PetStore:getPetBoxNum() or 0
    for boxIndex = 1, totalGroupNum do
      local boxData = L_PetStore:getPetBoxList(boxIndex) or {}
      for _, guid in pairs(boxData) do
        addPetByGuid(guid)
      end
    end
    self._petSortFilter:filterList(petList)
    for _, cell in ipairs(petList) do
      local boxId = cell.boxId
      local groupId = math.floor(boxId / 100)
      local posId = boxId % 100
      cell.boxId = nil
      groupMap[groupId] = groupMap[groupId] or {}
      groupMap[groupId][posId] = cell
    end
    local curPageData = {}
    for groupId = 1, totalGroupNum do
      local groupData = groupMap[groupId] or {}
      for pos = 1, GROUP_TOTAL_COUNT do
        if pos == 1 then
          table.insert(curPageData, buildGroupHeadPaddingCell(groupId))
        else
          local realPos = pos - GROUP_HEAD_PADDING
          if groupData[realPos] then
            table.insert(curPageData, groupData[realPos])
          else
            table.insert(curPageData, buildEmptyCell())
          end
        end
      end
    end
    local localVal = L_CommonUtil.getLocalValue("SWITCH_NAME" .. "moduleCommonBottomSelectExpand")
    if localVal == nil then
      self.showNameReplaceLevel = false
    else
      self.showNameReplaceLevel = tostring(localVal) == "1"
    end
    for i, v in pairs(curPageData) do
      if v ~= nil then
        v.showNameReplaceLevel = self.showNameReplaceLevel
      end
    end
    return curPageData
  end
  
  if self._isPetBoxMode then
    local curPageData = buildAllPetDataWithSlot()
    self.rectShrinkListMid.gameObject:SetActive(true)
    if #self.bindShrinkListMid == #curPageData then
      for i, v in pairs(curPageData) do
        self.bindShrinkListMid:change(i, v)
      end
    else
      self.bindShrinkListMid:clear()
      self.bindShrinkListMid:insert_array(curPageData)
    end
    self.bind.isOn_listEmpty_shrink = table.isEmpty(curPageData)
    self.scrollMid:StopMovement()
    local equippedGuid = self:getEquippedPetGuid()
    local needLocate = false
    if equippedGuid ~= nil and equippedGuid ~= 0 then
      for i, v in pairs(curPageData) do
        if v.guid == equippedGuid then
          needLocate = true
          break
        end
      end
    end
    if not isFilter and needLocate then
      self:autoLocateEquippedPet()
    end
  else
    local curPageData = {}
    for _, v in ipairs(self._petTotalDataList or {}) do
      table.insert(curPageData, {
        guid = v.guid,
        callback = self._selectPetHandler,
        pointEnterCallback = self._onPointEnterPetCellHandler,
        pointExitCallback = self._onPointExitPetCellHandler,
        selectedCallback = self._onPetCellSelectedHandler,
        deselectedCallback = self._onPetCellDeselectedHandler,
        pageType = self.bind.pageType
      })
    end
    self.bind.isOn_listEmpty_shrink = table.isEmpty(curPageData)
    if #self.bindShrinkListMid == #curPageData then
      for i, v in pairs(curPageData) do
        self.bindShrinkListMid:change(i, v)
      end
    else
      self.bindShrinkListMid:clear()
      self.bindShrinkListMid:insert_array(curPageData)
    end
    self.scrollMid:StopMovement()
    if not isFilter then
      self:autoLocateEquippedPet()
    end
  end
  if self.selectDic ~= nil then
    self:setListSelect(self.selectDic)
  end
end

local function getBoxStartIndex(boxIndex)
  return (boxIndex - 1) * GroupTotalCount + 1
end

local function getPetGlobalIndex(boxIndex, position)
  return getBoxStartIndex(boxIndex) + position
end

function this:autoLocateEquippedPet()
  local equippedGuid = self:getEquippedPetGuid()
  if not self._isPetBoxMode then
    local targetIndex = 0
    for index, pet in ipairs(self._petTotalDataList or {}) do
      if pet.guid == equippedGuid then
        targetIndex = index - 1
        break
      end
    end
    self.scrollMid:FocusItemIndex(targetIndex, true)
    return
  end
  if not equippedGuid then
    self.scrollMid:FocusItemIndex(1, true)
    return
  end
  local petItem = L_PetStore:getPetItem(equippedGuid)
  if not petItem or not petItem.box_id then
    return
  end
  local boxIndex = math.floor(petItem.box_id / 100)
  local position = petItem.box_id % 100
  local boxStartIndex = getBoxStartIndex(boxIndex)
  local equippedIndex = getPetGlobalIndex(boxIndex, position)
  local totalCount = #self.modules.list_pet_shrink
  if equippedIndex > totalCount then
    return
  end
  if boxIndex ~= self._petBoxIndex then
    self._petBoxIndex = boxIndex
    self.bind.list_pet_snap_start_index = boxStartIndex
    self.bind.list_pet_snap_end_index = boxStartIndex + PageCount - 1
    self.modules.module_petBoxSortFilter:refreshInfoWithoutCallback(boxIndex)
  end
  local boxData = L_PetStore:getPetBoxList(boxIndex) or {}
  local petCount = 0
  for _, guid in pairs(boxData) do
    if guid and 0 < guid then
      petCount = petCount + 1
    end
  end
  local boxCellCount = GroupHeadPadding + petCount
  local N = L_DeviceTpl:getIsPc() and PCVisibleCellCount or MobileVisibleCellCount
  local boxEndIndex = boxStartIndex + boxCellCount - 1
  local bottomThreshold = boxEndIndex - N + 1
  local targetIndex
  if equippedIndex >= bottomThreshold then
    targetIndex = boxEndIndex - N + 1
  else
    targetIndex = equippedIndex
  end
  self.scrollMid:FocusItemIndex(targetIndex - 1, true)
end

function this:initPetBoxFilterModule()
  local module_petBoxSortFilter = self.modules.module_petBoxSortFilter
  local isInit = false
  module_petBoxSortFilter:initModuleByDefaultIndex(self._petBoxIndex, function(selectIndex)
    self._petBoxIndex = selectIndex
    local realCount = PageCount + 1
    local startIndex = (self._petBoxIndex - 1) * realCount + 1
    self.bind.list_pet_snap_start_index = startIndex
    self.bind.list_pet_snap_end_index = startIndex + PageCount - 1
    if isInit then
      self.scrollMid:FocusItemIndex(startIndex, true)
      self.scrollMid:FocusItemIndex(startIndex)
    else
      isInit = true
    end
  end)
  
  function module_petBoxSortFilter.bind.onFoldCallback(isExpand)
    if isExpand then
      self:onSelectPetBoxModuleExpand()
    else
      self:onSelectPetBoxModuleFold()
    end
  end
end

function this:selectPet(cell)
  self:emit("onClick_selectPet", cell.bind.guid)
  if self.bind.onClickSelectPet then
    self.bind:onClickSelectPet(cell.bind.guid)
  end
  self.selPetID = cell.bind.guid
  if not self.editMode then
    return
  end
  local petPosIdx = L_FormationManager:getPetPlaceInTeam(L_FormationManager:getRuntimeFormationType(), L_FormationManager:getRuntimeFormationIndex(), cell.bind.guid)
  if petPosIdx == L_FormationManager:getFocusIndex() and self.parent and self.parent.resetPetCamera then
    self.parent:resetPetCamera()
  else
  end
  if L_DeviceTpl:getIsPc() then
    return
  end
  self:showPetProperty(cell:getRaycastGo(), cell.bind.guid)
end

function this:moveToPage()
  if math.isEmpty(self._moveToId) then
    return
  end
  if self._isPetBoxMode then
    self._petBoxIndex = math.floor(L_PetStore:getPetItem(self._moveToId).box_id / 100)
  else
    for i, v in ipairs(self._petTotalDataList) do
      if v.guid == self._moveToId then
        self._petPageIndex = math.ceil(i / PageCount)
        break
      end
    end
  end
  self._moveToId = nil
end

function this:escHandle()
  if self._isPlayingVFX then
    return true
  end
  if self._isExpand or self:isSelectPetExpandModuleExpand() then
    local expandModule = self:getExpandModule()
    if expandModule then
      expandModule:playShrinkVFX()
    end
    return true
  end
  if C_InputManager.IsEnableGamePad then
    if self:isShowPetProperty() then
      if self:isShowPetPropertyDetail() then
        self:hidePetPropertyDetail()
      else
        self:hidePetProperty()
      end
      return true
    end
    if self:isSelectPetBoxModuleExpand() then
      self:closeSelectPetBoxModule()
      return true
    end
    if self:isSelectPetRecommendPetModuleOpen() then
      if self:isSelectPetRecommendPetFilterModuleOpen() then
        self:closeSelectPetRecommendPetFilterModule()
      else
        self:closeSelectPetRecommendPetModule()
      end
      return true
    end
  end
  self:closeSelectPetRecommendPetModule()
  self:popGamepadArea(GamepadAreaName.SelectPetDetailTip)
  self:popGamepadArea(GamepadAreaName.SelectPetDetail)
  self:setInputActionEnabled(true)
  self:notifyPetPropertyVisibility(false)
  self:popGamepadArea(GamepadAreaName.SelectPet)
end

function this:setListSelect(selectDic)
  self.selectDic = selectDic or {}
  for i, v in pairs(self.modules.list_pet_shrink) do
    local cell = v
    local petParams = self.selectDic[cell.bind.guid]
    cell:setSelect((petParams and petParams.isSelect) == true)
    cell:setPosIndex(petParams and petParams.index)
  end
  if self._expandModule then
    self._expandModule:setListSelect(self.selectDic)
  end
end

function this:petCameraSwitch()
  if self.parent and self.parent.switchPetCamera then
    self.parent:switchPetCamera()
  end
end

function this:checkHasPet()
  local guid = L_FormationManager:getFormationPosPetGuid(L_FormationManager:getRuntimeFormationType(), L_FormationManager:getRuntimeFormationIndex(), L_FormationManager:getFocusIndex())
  if not guid or 0 < guid then
  else
  end
end

function this:hideAllPropertyPanels(gesture)
  if self._petPropertyHoverController then
    self._petPropertyHoverController:stop()
  end
  if L_UI:checkPageOpen("pageTipBubble") then
    L_UI:close("pageTipBubble")
  end
  if self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false, nil, false, gesture)
  end
  if self._comparePropertyModule then
    self._comparePropertyModule:showModuleInfo(false, nil, false, gesture)
  end
end

function this:configTouch(operator)
  if not L_DeviceTpl:getIsMobile() then
    return
  end
  self.onUITouchHandle = self.onUITouchHandle or L_CommonUtil.handle(self.onUI_touchHandle, self)
  self.onUIClickHandle = self.onUIClickHandle or L_CommonUtil.handle(self.onUI_clickHandle, self)
  self.onUIDragEndHandle = self.onUIDragEndHandle or L_CommonUtil.handle(self.onUI_clickHandle, self)
  C_ScreenTouch.OnUI_LongTapEnd(operator, self.onUIClickHandle)
  C_ScreenTouch.OnUI_Click(operator, self.onUIClickHandle)
  C_ScreenTouch.OnUI_DragEnd(operator, self.onUIDragEndHandle)
end

function this:onUI_touchHandle(gesture)
  if not self.isBind then
    return
  end
  local go = gesture.go
  local holdId = self:getHoldInfo(go)
  if math.isEmpty(holdId) then
    return
  end
  L_FlyMsgManager:startLongPress(gesture, 0.5, function()
    self:showPetProperty(go, holdId)
  end)
end

function this:onUI_clickHandle(gesture)
  if not self.isBind or self._isExpand then
    return
  end
  if self._petPropertyHoverController and self._petPropertyHoverController:isInHoverArea(gesture.position) then
    return
  end
  self:hideAllPropertyPanels(gesture)
end

function this:getHoldInfo(go)
  for i, v in ipairs(self.modules.list_pet_shrink) do
    local module = v
    if module:getRaycastGo() == go then
      return module.bind.guid
    end
  end
end

function this:pushGamepadArea(areaName)
  CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance:PushArea(self._currentPageName, areaName)
end

function this:changeGamepadArea(areaName)
  CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance:ReplaceArea(self._currentPageName, areaName)
  if areaName == GamepadAreaName.SelectPet or areaName == GamepadAreaName.SelectPetDetail then
    self:refreshBottomGamepadCuts()
  end
end

function this:popGamepadArea(areaName)
  if areaName then
    local state = CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance.CurrentState
    if not state or state.pageName ~= self._currentPageName or state.areaName ~= areaName then
      return
    end
  end
  CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance:Pop()
end

function this:isCurrentGamepadArea(areaName)
  local state = CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance.CurrentState
  if not (state and state.pageName and state.areaName) or state.pageName ~= self._currentPageName or state.areaName ~= areaName then
    return false
  end
  return true
end

function this:getCurrentGamepadAreaName()
  local state = CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance.CurrentState
  if state and state.pageName == self._currentPageName then
    return state.areaName
  end
  return nil
end

function this:changeBottomGamepadCuts(ownerName, groupName)
  self._gamepadCutsArgs.luaTable.moduleOrPageName = ownerName
  self._gamepadCutsArgs.luaTable.changeGroupName = groupName
  C_ExternalManager.DispatchEvent(C_EExternalEventType.BottomGamepadCutsGroupChange, self._gamepadCutsArgs)
end

function this:onSelectPetExpandModuleExpand()
  self:pushGamepadArea(GamepadAreaName.SelectPetExpand)
end

function this:onSelectPetExpandModuleShrink()
  if not self:isSelectPetExpandModuleExpand() then
    self:popGamepadArea(GamepadAreaName.SelectPetExpand)
  end
end

function this:onSelectPetBoxModuleExpand()
  self:pushGamepadArea(GamepadAreaName.SelectPetBox)
end

function this:onSelectPetBoxModuleFold()
  self:popGamepadArea(GamepadAreaName.SelectPetBox)
end

function this:isSelectPetRecommendPetModuleOpen()
  return self.bind.module_recommendName ~= ""
end

function this:closeSelectPetRecommendPetModule()
  if self:isSelectPetRecommendPetModuleOpen() then
    local recommend = self.modules.module_recommend.moduleRecommend
    if recommend then
      recommend:doClose()
    end
    self.bind.module_recommendName = ""
  end
end

function this:onSelectPetRecommendPetModuleOpen()
  self:pushGamepadArea(GamepadAreaName.SelectPetRecommendPet)
end

function this:onSelectPetRecommendPetModuleClose()
  self:popGamepadArea(GamepadAreaName.SelectPetRecommendPet)
end

function this:isSelectPetRecommendPetFilterModuleOpen()
  if not self:isSelectPetRecommendPetModuleOpen() then
    return false
  end
  local recommend = self.modules.module_recommend.moduleRecommend
  if not recommend then
    return false
  end
  return recommend:isFilterOpen()
end

function this:closeSelectPetRecommendPetFilterModule()
  local recommend = self.modules.module_recommend.moduleRecommend
  if not recommend then
    return
  end
  recommend:closeFilter()
end

function this:onSelectPetRecommendPetFilterModuleOpen()
  self:pushGamepadArea(GamepadAreaName.SelectPetRecommendPetFilter)
end

function this:onSelectPetRecommendPetFilterModuleClose()
  self:popGamepadArea(GamepadAreaName.SelectPetRecommendPetFilter)
end

function this:isSelectPetExpandModuleExpand()
  if not self._expandModule then
    return false
  end
  return self._expandModule:isExpand()
end

function this:isSelectPetBoxModuleExpand()
  if not self.modules.module_petBoxSortFilter then
    return false
  end
  return self.modules.module_petBoxSortFilter:isExpand()
end

function this:closeSelectPetBoxModule()
  if not self.modules.module_petBoxSortFilter then
    return
  end
  self.modules.module_petBoxSortFilter:fold()
end

function this:showPetPropertyDirectly()
  if not self._petPropertyModule then
    self.bind.module_formationPetPropertyName = "moduleFormationPetProperty"
    self._petPropertyModule = self.modules.module_formationPetProperty.moduleFormationPetProperty
    self._petPropertyModule:setInteractionMode(self._petPropertyModule.InteractionMode.Hover)
    if self.enableDetailBtnFlag then
      self._petPropertyModule:openDetailBtn()
    end
  end
  self:refreshPropertyDetailTipEnabled()
  self._petPropertyModule:showModuleInfoDirect(true)
end

function this:onShowPetProperty()
end

function this:onHidePetProperty()
end

function this:onShowPetPropertyDetail()
  self:pushGamepadArea(GamepadAreaName.SelectPetDetailTip)
end

function this:onHidePetPropertyDetail()
  self:popGamepadArea(GamepadAreaName.SelectPetDetailTip)
end

function this:openPetSortFilter()
  local sortFilterModule = self.modules.module_sortFilter_shrink
  if not sortFilterModule then
    return
  end
  sortFilterModule:openMultiplyPage(L_SortFilterConst.SortFilterStyle.Button)
end

function this:setInputActionEnabled(enable)
  local inputActionBinding = self.bindComponents.UIInputActionBinding
  if inputActionBinding and inputActionBinding.inputEnabled ~= enable then
    inputActionBinding.inputEnabled = enable
    inputActionBinding.inputIconEnabled = enable
  end
end

function this:notifyPetPropertyVisibility(visible)
  if self.bind.onPetPropertyVisibility then
    self.bind.onPetPropertyVisibility(visible)
  end
end

function this:isShowPetProperty()
  if not self._petPropertyModule then
    return false
  end
  return self._petPropertyModule:isShowModuleInfo()
end

function this:isShowPetPropertyDetail()
  if not self._petPropertyModule then
    return false
  end
  return self._petPropertyModule:isShowModuleInfoDetail()
end

function this:getEquippedPetGuid()
  if self._param and self._param.heroGuid then
    local hero = L_HeroStore:getHero(self._param.heroGuid)
    local petGuid = hero and L_HeroStore:getHeroPetGuid(hero)
    if not math.isEmpty(petGuid) and 0 < petGuid then
      return petGuid
    end
    return nil
  end
  local formationType = L_FormationManager:getRuntimeFormationType()
  local formationIndex = L_FormationManager:getRuntimeFormationIndex()
  local focusIndex = L_FormationManager:getFocusIndex()
  if formationType and formationIndex and focusIndex then
    local guid = L_FormationManager:getFormationPosPetGuid(formationType, formationIndex, focusIndex)
    if not math.isEmpty(guid) and 0 < guid then
      return guid
    end
  end
  if self.heroConfigId then
    local hero = L_HeroStore:getHeroByConfigId(self.heroConfigId)
    if hero then
      local petGuid = L_HeroStore:getHeroPetGuid(hero)
      if not math.isEmpty(petGuid) and 0 < petGuid then
        return petGuid
      end
    end
  end
  return nil
end

function this:getComparePropertyModule()
  if not self._comparePropertyModule then
    self.bind.module_comparePetPropertyName = "moduleComparePetProperty"
    self._comparePropertyModule = self.modules.module_comparePetProperty.moduleComparePetProperty
    self._comparePropertyModule:setInteractionMode(self._comparePropertyModule.InteractionMode.Hover)
    if self.enableDetailBtnFlag then
      self._comparePropertyModule:openDetailBtn()
    end
  end
  self:refreshPropertyDetailTipEnabled()
  return self._comparePropertyModule
end

function this:showPetProperty(go, guid)
  self:setInputActionEnabled(false)
  self:notifyPetPropertyVisibility(true)
  if not self._petPropertyModule then
    self.bind.module_formationPetPropertyName = "moduleFormationPetProperty"
    self._petPropertyModule = self.modules.module_formationPetProperty.moduleFormationPetProperty
    self._petPropertyModule:setInteractionMode(self._petPropertyModule.InteractionMode.Hover)
    if self.enableDetailBtnFlag then
      self._petPropertyModule:openDetailBtn()
    end
    self._petPropertyModule:setCallbacks({
      showInfoCallback = function()
        self:onShowPetProperty()
      end,
      hideInfoCallback = function()
        self:onHidePetProperty()
      end,
      showBattleSkillDetailCallback = function()
        self:onShowPetPropertyDetail()
      end,
      hideBattleSkillDetailCallback = function()
        self:onHidePetPropertyDetail()
      end
    })
  end
  self:refreshPropertyDetailTipEnabled()
  local targetPosX = self.bindComponents.rect_moduleSelectPet.transform:InverseTransformPoint(go.transform.position).x
  local halfScreenWidth = self.bindComponents.rect_moduleSelectPet.transform.rect.width / 2
  self._petPropertyModule.bind.go_currentTab = false
  self._petPropertyModule.bind.icon_arrowLeft = false
  self._petPropertyModule.bind.arrowActive = true
  self._petPropertyModule:showModuleInfo(true, guid, false, nil, true)
  if isCompareModeEnabled() then
    local equippedGuid = self:getEquippedPetGuid()
    if equippedGuid and equippedGuid ~= guid then
      local compareModule = self:getComparePropertyModule()
      compareModule.bind.go_currentTab = true
      compareModule.bind.icon_arrowLeft = false
      compareModule:showModuleInfo(true, equippedGuid, false, nil, true)
      self:setDualPanelPosition(targetPosX, halfScreenWidth, go, self._petPropertyModule, compareModule)
    else
      self._petPropertyModule:setLocalPosAndArrow(targetPosX, halfScreenWidth, go)
      if self._comparePropertyModule then
        self._comparePropertyModule:showModuleInfo(false)
      end
    end
  else
    self._petPropertyModule:setLocalPosAndArrow(targetPosX, halfScreenWidth, go)
    if self._comparePropertyModule then
      self._comparePropertyModule:showModuleInfo(false)
    end
  end
  self._petPropertyHoverController:refreshOpenTipBubble()
end

function this:setDualPanelPosition(targetPosX, halfScreenWidth, go, mainPanel, comparePanel)
  mainPanel:setLocalPosAndArrow(targetPosX, halfScreenWidth, go)
  local panelWidth = mainPanel.bindComponents.rect_moduleFormationPetProperty.sizeDelta.x * 0.6
  local halfWidth = panelWidth * 0.5
  local panelDistance = panelWidth + ComparePanelGap
  local mainPosX = mainPanel.bind.localPosition_propertyModule.x
  local comparePosX = mainPosX - panelDistance
  if comparePosX - halfWidth < -halfScreenWidth then
    comparePosX = mainPosX + panelDistance
  end
  if comparePosX > halfScreenWidth - halfWidth then
    comparePosX = halfScreenWidth - halfWidth
  elseif comparePosX < -halfScreenWidth + halfWidth then
    comparePosX = -halfScreenWidth + halfWidth
  end
  local boardHeightDelta = mainPanel:getBoardHeight() - comparePanel:getBoardHeight()
  comparePanel:setLocalPosWithoutArrow(comparePosX, boardHeightDelta)
end

function this:hidePetProperty()
  if not self:isShowPetProperty() then
    return
  end
  if self:isCurrentGamepadArea(GamepadAreaName.SelectPetDetail) then
    self:popGamepadArea(GamepadAreaName.SelectPetDetail)
    return
  end
  if self._petPropertyHoverController then
    self._petPropertyHoverController:stop()
  end
  self._petPropertyModule:showModuleInfo(false)
  if self._comparePropertyModule then
    self._comparePropertyModule:showModuleInfo(false)
  end
  self:setInputActionEnabled(true)
  self:notifyPetPropertyVisibility(false)
  self:refreshBottomGamepadCuts()
end

function this:hidePetPropertyDetail()
  if not self:isShowPetPropertyDetail() then
    return
  end
  self._petPropertyModule:HideBattleSkillDetail()
  self._petPropertyModule:closeGeneSkillTip()
end

function this:onGamepadShowProperty()
  if self:isShowPetProperty() then
    return
  end
  local cell = self:getSelectedPetCell()
  if cell then
    local raycastGo = cell:getRaycastGo()
    local guid = cell.bind.guid
    if raycastGo and not math.isEmpty(guid) and 0 < guid then
      self:showPetProperty(raycastGo, guid)
      self:refreshBottomGamepadCuts()
    end
  end
end

function this:onGamepadFocusPropertyDetail()
  if self:isShowPetProperty() then
    local focusedId = self._focusedId
    if not math.isEmpty(focusedId) then
      if UseCompareMode then
        local equipedId = self:getEquippedPetGuid()
        if focusedId == equipedId then
          self:pushGamepadArea(GamepadAreaName.SelectPetDetail)
          self:refreshBottomGamepadCuts()
        end
      else
        self:pushGamepadArea(GamepadAreaName.SelectPetDetail)
        self:refreshBottomGamepadCuts()
      end
    end
  else
    self:openPetSortFilter()
  end
end

function this:refreshBottomGamepadCuts()
  local areaName = self:getCurrentGamepadAreaName()
  if areaName == GamepadAreaName.SelectPetExpand then
    return
  end
  if areaName == GamepadAreaName.SelectPet then
    local equipedId = self:getEquippedPetGuid()
    local focusedId = self._focusedId
    local operation = 3
    if math.isEmpty(equipedId) then
      operation = 1
    elseif equipedId == focusedId then
      operation = 2
    else
      operation = 3
    end
    if self:isShowPetProperty() then
      if UseCompareMode and equipedId ~= focusedId then
        if operation == 1 then
          self:changeBottomGamepadCuts("moduleSelectPet", BottomGamepadCutsGroupName.SelectPetDeployCompare)
        elseif operation == 2 then
          self:changeBottomGamepadCuts("moduleSelectPet", BottomGamepadCutsGroupName.SelectPetWithdrawCompare)
        else
          self:changeBottomGamepadCuts("moduleSelectPet", BottomGamepadCutsGroupName.SelectPetReplaceCompare)
        end
      elseif operation == 1 then
        self:changeBottomGamepadCuts("moduleSelectPet", BottomGamepadCutsGroupName.SelectPetDeployProperty)
      elseif operation == 2 then
        self:changeBottomGamepadCuts("moduleSelectPet", BottomGamepadCutsGroupName.SelectPetWithdrawProperty)
      else
        self:changeBottomGamepadCuts("moduleSelectPet", BottomGamepadCutsGroupName.SelectPetReplaceProperty)
      end
    elseif operation == 1 then
      self:changeBottomGamepadCuts("moduleSelectPet", BottomGamepadCutsGroupName.SelectPetDeploy)
    elseif operation == 2 then
      self:changeBottomGamepadCuts("moduleSelectPet", BottomGamepadCutsGroupName.SelectPetWithdraw)
    else
      self:changeBottomGamepadCuts("moduleSelectPet", BottomGamepadCutsGroupName.SelectPetReplace)
    end
  elseif areaName == GamepadAreaName.SelectPet and self:isShowPetPropertyDetail() then
    self:changeBottomGamepadCuts("moduleSelectPet", "selectpet_property_detail")
  end
end

function this:getSelectedPetCell()
  local selGo = C_GamepadUtility.GetCurrentSelectedGameObject()
  if not selGo then
    return nil
  end
  for i, cell in ipairs(self.modules.list_pet_shrink) do
    if cell and cell._cellPixelPet and selGo.transform.parent.gameObject == cell._cellPixelPet.gameObject and cell._cellPixelPet.isBind then
      return cell._cellPixelPet
    end
  end
  return nil
end

function this:isSelectedPetInTeam()
  local selGo = C_GamepadUtility.GetCurrentSelectedGameObject()
  if not selGo then
    return false
  end
  for i, cell in ipairs(self.modules.list_pet_shrink) do
    if cell and cell._cellPixelPet and selGo.transform.parent.gameObject == cell._cellPixelPet.gameObject then
      return cell._cellPixelPet.bind.selected
    end
  end
  return false
end

function this:onPetCellSelected(cell)
  local oldId = self._focusedId
  self._focusedId = cell:getPetId()
  if not L_DeviceTpl:getIsPc() then
    return
  end
  if not C_InputManager.IsEnableGamePad then
    return
  end
  if self:isShowPetProperty() then
    local pixelCell = cell._cellPixelPet
    if pixelCell and pixelCell.isBind then
      local raycastGo = pixelCell:getRaycastGo()
      local guid = pixelCell.bind.guid
      if raycastGo and not math.isEmpty(guid) and 0 < guid and oldId ~= guid then
        self:showPetProperty(raycastGo, guid)
      end
    end
  end
  self:refreshBottomGamepadCuts()
end

function this:onPetCellDeselected(cell)
end

function this:playExpandVFX()
  if not self.isBind then
    return
  end
  if self._isPlayingVFX then
    return
  end
  self:hideAllPropertyPanels()
  self:configTouch("-")
  if self.bindComponents.ani_moduleSelectPet then
    self.bindComponents.ani_moduleSelectPet:SetBool("Expand", true)
  end
  self._isExpand = true
  self._isPlayingVFX = true
  self:onSelectPetExpandModuleExpand()
  L_TimerManager:newOrResetTimer(self, "playExpandVFX", function()
    self._isPlayingVFX = false
    self.bindComponents.shrinkGroup.alpha = 0
    local expandModule = self:getExpandModule()
    if expandModule then
      expandModule:setPetSortFilter(self._petSortFilter)
      expandModule:setPetBoxMode(self._isPetBoxMode)
      expandModule:setPetTotalDataList(self._petTotalDataList)
      expandModule:setPetBoxIndex(self._petBoxIndex)
      expandModule:playExpandVFX()
    end
  end, 0.17)
end

function this:playShrinkVFX()
  if not self.isBind then
    return
  end
  if self._isPlayingVFX then
    return
  end
  self.bindComponents.shrinkGroup.alpha = 1
  self._isExpand = false
  self._isPlayingVFX = true
  if self.bindComponents.ani_moduleSelectPet then
    self.bindComponents.ani_moduleSelectPet:SetBool("Expand", false)
  end
  L_TimerManager:newOrResetTimer(self, "playShrinkVFX", function()
    self._isPlayingVFX = false
  end, 0.17)
end

function this:playShowVFX()
  if self.bindComponents.ani_moduleSelectPet then
    self.bindComponents.ani_moduleSelectPet:Play("Show")
  end
end

function this:playHideVFX()
  self._isPlayingVFX = true
  if self.bindComponents.ani_moduleSelectPet then
    self.bindComponents.ani_moduleSelectPet:Play("Hide")
  end
  L_TimerManager:newOrResetTimer(self, "playHideVFX", function()
    self:emit("onVFXPlay_hide")
    if self.bind.onVFXPlayHideCb then
      self.bind:onVFXPlayHideCb()
    end
    self._isPlayingVFX = false
  end, 0.17)
end

function this:enableDetailBtn()
  self.enableDetailBtnFlag = true
end

function this:onLateUpdate()
end

function this:onShrinkScrollEnd(scroll)
  if scroll == self.scrollMid then
    local pos = self.scrollMid.horizontalNormalizedPosition
    local boxNum = L_PetStore:getPetBoxNum()
    local realCount = PageCount + 1
    local offset = 1.0 / boxNum * (3.0 / realCount)
    local startSnapIndex = math.floor(boxNum * (pos + offset)) * realCount + 1
    local endSnapIndex = startSnapIndex + PageCount - 1
    self.bind.list_pet_snap_start_index = startSnapIndex
    self.bind.list_pet_snap_end_index = endSnapIndex
    local newIndex = math.floor(startSnapIndex / realCount) + 1
    if newIndex < 1 then
      newIndex = 1
    end
    if boxNum < newIndex then
      newIndex = boxNum
    end
    if newIndex ~= self._petBoxIndex then
      self._petBoxIndex = newIndex
      self.modules.module_petBoxSortFilter:refreshInfoWithoutCallback(self._petBoxIndex)
      L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Button_Slide")
    end
  end
end

function this:refreshPetStatus()
  for i, v in ipairs(self.modules.list_pet_shrink) do
    v:refreshView()
  end
  self:refreshBottomGamepadCuts()
end

function this:refreshAllSelect()
  if not self.isBind then
    return
  end
  if self._param and self._param.heroGuid then
    self:setListSelect(self.selectDic)
    self:refreshBottomGamepadCuts()
    return
  end
  local runtimeFormationType = L_FormationManager:getRuntimeFormationType()
  local hasRuntimeFormation = runtimeFormationType ~= nil
  local selectedPetGuid
  if hasRuntimeFormation then
    selectedPetGuid = L_FormationManager:getFormationPosPetGuid(runtimeFormationType, L_FormationManager:getRuntimeFormationIndex(), L_FormationManager:getFocusIndex())
  end
  if self._isExpand then
    self._expandModule:refreshAllSelect(selectedPetGuid, hasRuntimeFormation)
  else
    for i, v in ipairs(self.modules.list_pet_shrink) do
      local cell = v
      cell:refreshSelect(selectedPetGuid, hasRuntimeFormation)
    end
  end
  self:refreshBottomGamepadCuts()
end

function this:petRecommend()
  if not self.heroConfigId then
    return
  end
  self.bind.go_btnRecommend = false
  self.bind.module_recommendName = "moduleRecommend"
  if self.modules.module_recommend.moduleRecommend then
    self.modules.module_recommend.moduleRecommend:initModule({
      configId = self.heroConfigId,
      SetBtnRecommendVisible = function(module, visible)
        self:SetBtnRecommendVisible(visible)
      end,
      pageName = self._currentPageName,
      openCallback = function()
        self:onSelectPetRecommendPetModuleOpen()
      end,
      closeCallback = function()
        self:onSelectPetRecommendPetModuleClose()
      end,
      filterOpenCallback = function()
        self:onSelectPetRecommendPetFilterModuleOpen()
      end,
      filterCloseCallback = function()
        self:onSelectPetRecommendPetFilterModuleClose()
      end
    })
    
    function self.modules.module_recommend.moduleRecommend.bind.onClickSelectPet(cell, petGuid)
      self:emit("onClick_selectPet", petGuid)
      if self.bind.onClickSelectPet then
        self.bind:onClickSelectPet(petGuid)
      end
    end
  end
end

function this:SetBtnRecommendVisible(visible)
  self.bind.go_btnRecommend = visible
end

function this:refreshPetRecommend()
  self.bind.go_btnRecommend = false
  self.bind.go_btnUnrecommend = false
  self.bind.module_recommendName = ""
  local tpl = _heroTpl:getTplById(self.heroConfigId)
  local petTable = _heroTpl:getHeroRecommendPet(tpl)
  if not (tpl and petTable) or table.isEmpty(petTable) then
    self.bind.go_btnRecommend = false
    self.bind.go_btnUnrecommend = self._param.showRecommend
  else
    self.bind.go_btnRecommend = self._param.showRecommend
    self.bind.go_btnUnrecommend = false
  end
end

function this:initPetPropertyHover()
  self._petPropertyHoverController = PetPropertyHoverController.new(self, {
    scrolls = {
      self.scrollMid
    },
    getCellLists = function()
      return {
        self.modules.list_pet_shrink
      }
    end,
    getPropertyModules = function()
      local modules = {}
      if self._petPropertyModule then
        table.insert(modules, self._petPropertyModule)
      end
      if self._comparePropertyModule then
        table.insert(modules, self._comparePropertyModule)
      end
      return modules
    end,
    showProperty = function(cell)
      self:showPetProperty(cell:getRaycastGo(), cell.bind.guid)
    end,
    hideProperty = function()
      self:hideAllPropertyPanels()
    end,
    onScrollEnd = function(scroll)
      self:onShrinkScrollEnd(scroll)
    end
  })
  self._onPointEnterPetCellHandler = self._petPropertyHoverController.onCellEnterHandler
  self._onPointExitPetCellHandler = self._petPropertyHoverController.onCellExitHandler
end

function this:disposePetPropertyHover()
  if self._petPropertyHoverController then
    self._petPropertyHoverController:dispose()
    self._petPropertyHoverController = nil
  end
  self._onPointEnterPetCellHandler = nil
  self._onPointExitPetCellHandler = nil
end

function this:refreshPropertyDetailTipEnabled()
  local enabled = not isCompareModeEnabled()
  if self._petPropertyModule then
    self._petPropertyModule:setDetailTipEnabled(enabled)
  end
  if self._comparePropertyModule then
    self._comparePropertyModule:setDetailTipEnabled(enabled)
  end
end

return this
