local this = class("moduleDisplaySelectPet", G_UIModuleBase)
local PetPropertyHoverController = require("ui.modulePages.unit.petPropertyHoverController")
local PageCount = 30

function this.bind()
  return {
    go_shrink = false,
    list_pet_snap_start_index = 0,
    list_pet_snap_end_index = 0,
    go_compareMode = false,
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
    module_formationPetPropertyName = ""
  }
end

function this:open()
  self._selectPetHandler = handler(self, self.selectPet)
  self._onPetCellSelectedHandler = handler(self, self.onPetCellSelected)
  self._onPetCellDeselectedHandler = handler(self, self.onPetCellDeselected)
  L_ShortCutManager:registerShortCut("moduleSelectPet", C_InputManager_KeyType.EGamepadUI_L3, function()
    if not self._PropertyShowed then
      self._shouldShowProperty = true
      self:showPetProperty(self.CurSelCell:getRaycastGo(), self.CurSelCell.bind.guid)
      self:checkBottomCutsGroupShow()
    end
  end)
  self._shouldShowProperty = false
  self._PropertyShowed = self._shouldShowProperty
  self.rectListMain = self.bindComponents.rect_pet_shrinkMid
  self.bindListMain = self.bind.list_pet_shrink
  self.scrollMain = self.bindComponents.scrollRect_shrink
  self.go_compareMode = false
  self:initPetPropertyHover()
  self.enableDetailBtnFlag = true
end

function this:close(options)
  self:configTouch("-")
  self:disposePetPropertyHover()
  L_TimerManager:clearTimer(self)
  L_ShortCutManager:unregisterShortCut("moduleSelectPet", C_InputManager_KeyType.EGamepadUI_L3)
end

function this:initModule(param)
  self._param = param or {}
  if not self.hasInit then
    self._petBoxIndex = param.defaultSelectBoxIndex
  end
  self.cellType = param.cellType
  self.editMode = param.editMode or false
  self:initSortFilterModule()
  self.hasInit = true
  self.bind.go_shrink = false
  self:playShrinkVFX()
  self:initPetList()
  self:refreshContent()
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

function this:refreshContent(isFilter)
  self._petSortFilter:bindModule(self.modules.module_sortFilter_shrink)
  self:refreshPetList(isFilter)
  self.bind.go_boxInfo_shrink = self._isPetBoxMode
  if self._isPetBoxMode or self._param.systemId == L_SystemConst.enum.petDisplay then
    self:initPetBoxFilterModule(isFilter)
  end
  self:configTouch("+")
end

function this:initPetList()
  local wasPetBoxMode = self._isPetBoxMode
  self._isPetBoxMode = self._petSortFilter.filterKeyDic[L_SortFilterConst.FilterType.QiBoBoxMode] == nil
  self._restoreBoxFocus = wasPetBoxMode == false and self._isPetBoxMode
  self._petTotalDataList = {}
  if not self._isPetBoxMode then
    local allPet = L_PetStore:getPetList()
    for i, pet in pairs(allPet) do
      table.insert(self._petTotalDataList, {
        itemType = L_Const.resType.pet,
        itemId = pet.id,
        guid = pet.guid
      })
    end
    self._petSortFilter:sortFilterList(self._petTotalDataList)
  end
end

function this:refreshPetList(isFilter)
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
      callback = false,
      pointEnterCallback = false,
      pointExitCallback = false,
      selectedEmptyCallback = self._onPetCellSelectedHandler,
      deselectedEmptyCallback = self._onPetCellDeselectedHandler
    }
  end
  
  local function buildGroupHeadPaddingCell(groupId)
    return {
      itemType = 0,
      itemId = 0,
      guid = 0,
      callback = false,
      pointEnterCallback = false,
      pointExitCallback = false,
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
    return curPageData
  end
  
  if self._isPetBoxMode then
    local curPageData = buildAllPetDataWithSlot()
    self.rectListMain.gameObject:SetActive(true)
    if #self.bindListMain == #curPageData then
      for i, v in pairs(curPageData) do
        self.bindListMain:change(i, v)
      end
    else
      self.bindListMain:clear()
      self.bindListMain:insert_array(curPageData)
    end
    self.bind.isOn_listEmpty_shrink = table.isEmpty(curPageData)
    self.scrollMain:StopMovement()
    if not isFilter then
      self.scrollMain:FocusItemIndex(1)
    end
    self:refreshShrinkInteractive()
  else
    local curPageData = {}
    for _, v in ipairs(self._petTotalDataList or {}) do
      table.insert(curPageData, {
        guid = v.guid,
        callback = self._selectPetHandler,
        pointEnterCallback = self._onPointEnterPetCellHandler,
        pointExitCallback = self._onPointExitPetCellHandler,
        selectedCallback = self._onPetCellSelectedHandler,
        deselectedCallback = self._onPetCellDeselectedHandler
      })
    end
    self.bind.isOn_listEmpty_shrink = table.isEmpty(curPageData)
    if #self.bindListMain == #curPageData then
      for i, v in pairs(curPageData) do
        self.bindListMain:change(i, v)
      end
    else
      self.bindListMain:clear()
      self.bindListMain:insert_array(curPageData)
    end
    self.rectListMain.gameObject:SetActive(true)
    self.bind.list_pet_snap_start_index = 0
    self.bind.list_pet_snap_end_index = 0
    self.scrollMain:StopMovement()
    if not isFilter then
      self.scrollMain:FocusItemIndex(0)
    end
  end
  self:setListSelect(self.selectDic)
end

function this:initPetBoxFilterModule(isFilter)
  local module_petBoxSortFilter = self.modules.module_petBoxSortFilter
  module_petBoxSortFilter.bind.onFoldCallback = handler(self, self.onPetBoxFold)
  local isInit = false
  local restoreBoxFocus = self._restoreBoxFocus
  self._restoreBoxFocus = false
  module_petBoxSortFilter:initModuleByDefaultIndex(self._petBoxIndex, function(selectIndex)
    if not self._isPetBoxMode then
      return
    end
    self._petBoxIndex = selectIndex
    local realCount = PageCount + 1
    local startIndex = (self._petBoxIndex - 1) * realCount + 1
    self.bind.list_pet_snap_start_index = startIndex
    self.bind.list_pet_snap_end_index = startIndex + PageCount - 1
    if not (not isInit and isFilter) or restoreBoxFocus then
      self.scrollMain:FocusItemIndex(startIndex)
    end
    isInit = true
  end)
end

function this:onPetBoxFold(isOpen)
  if isOpen then
    self:hidePetProperty()
    self:checkBottomCutsGroupShow()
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
  self:checkBottomCutsGroupShow()
  if L_DeviceTpl:getIsPc() or C_InputManager.IsEnableGamePad then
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
  if self._PropertyShowed then
    self._shouldShowProperty = false
    self:hidePetProperty()
    self:checkBottomCutsGroupShow()
    return true
  end
  return false
end

function this:setListSelect(selectDic)
  self.selectDic = selectDic or {}
  for _, v in pairs(self.modules.list_pet_shrink) do
    local cell = v
    local petParams = self.selectDic[cell.bind.guid]
    cell:setSelect((petParams and petParams.isSelect) == true)
    cell:setPosIndex(petParams and petParams.index)
  end
end

function this:hidePetProperty()
  if self._petPropertyHoverController then
    self._petPropertyHoverController:stop()
  end
  if L_UI:checkPageOpen("pageTipBubble") then
    L_UI:close("pageTipBubble")
  end
  if self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false)
  end
  self._PropertyShowed = false
end

function this:configTouch(operator)
  if not L_DeviceTpl:getIsMobile() then
    return
  end
  self.onUIClickHandle = self.onUIClickHandle or L_CommonUtil.handle(self.onUI_clickHandle, self)
  C_ScreenTouch.OnUI_Click(operator, self.onUIClickHandle)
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
  if not self.isBind then
    return
  end
  if self._petPropertyHoverController and self._petPropertyHoverController:isInHoverArea(gesture.position) then
    return
  end
  self:hidePetProperty()
end

function this:getHoldInfo(go)
  for _, v in ipairs(self.modules.list_pet_shrink) do
    local module = v
    if module:getRaycastGo() == go then
      return module.bind.guid
    end
  end
end

function this:showPetProperty(go, guid)
  if not self._petPropertyModule then
    self.bind.module_formationPetPropertyName = "moduleFormationPetProperty"
    self._petPropertyModule = self.modules.module_formationPetProperty.moduleFormationPetProperty
    self._petPropertyModule:setInteractionMode(self._petPropertyModule.InteractionMode.Hover)
    if self.enableDetailBtnFlag then
      self._petPropertyModule:openDetailBtn()
    end
    self._petPropertyModule.bind.arrowActive = false
    self._petPropertyModule.bind.icon_arrowLeft = false
    self._petPropertyModule.bind.go_currentTab = false
  end
  local targetPosX = self.bindComponents.rect_moduleSelectPet.transform:InverseTransformPoint(go.transform.position).x
  local halfScreenWidth = self.bindComponents.rect_moduleSelectPet.transform.rect.width / 2
  self._petPropertyModule:showModuleInfo(true, guid, false, nil, true)
  self._petPropertyModule:setLocalPosAndArrow(targetPosX, halfScreenWidth, go)
  self._PropertyShowed = true
end

function this:playShrinkVFX()
  if not self.isBind then
    return
  end
  if self._isPlayingVFX then
    return
  end
  self.bind.go_shrink = true
  self._isPlayingVFX = true
  if self.bindComponents.ani_moduleSelectPet then
    self.bindComponents.ani_moduleSelectPet:SetBool("Expand", false)
  end
  L_TimerManager:newOrResetTimer(self, "playShrinkVFX", function()
    self._isPlayingVFX = false
  end, 0.17)
end

function this:onShrinkScrollEnd(scroll)
  if scroll == self.scrollMain then
    if not self._isPetBoxMode then
      self.bind.list_pet_snap_start_index = 0
      self.bind.list_pet_snap_end_index = 0
      return
    end
    local p = self.scrollMain.horizontalNormalizedPosition
    local boxNum = L_PetStore:getPetBoxNum()
    local realCount = PageCount + 1
    local offset = 1.0 / boxNum * (3.0 / realCount)
    local newIndex = math.clamp(math.floor(boxNum * (p + offset)) + 1, 1, boxNum)
    local startSnapIndex = (newIndex - 1) * realCount + 1
    local endSnapIndex = startSnapIndex + PageCount - 1
    self.bind.list_pet_snap_start_index = startSnapIndex
    self.bind.list_pet_snap_end_index = endSnapIndex
    if newIndex ~= self._petBoxIndex then
      self._petBoxIndex = newIndex
      self.modules.module_petBoxSortFilter:refreshInfoWithoutCallback(self._petBoxIndex)
    end
  end
end

function this:refreshShrinkInteractive()
  local canvasGroupMain = self.rectListMain:GetComponent(typeof(C_CanvasGroup))
  canvasGroupMain.blocksRaycasts = true
end

function this:onPetCellSelected(cell)
  self.CurSelCell = cell
  if not C_InputManager.IsEnableGamePad then
    return
  end
  local isPc = L_DeviceTpl:getIsPc()
  if isPc and self._shouldShowProperty then
    self:showPetProperty(cell:getRaycastGo(), cell.bind.guid)
  end
  self:checkBottomCutsGroupShow()
  if not isPc then
    return
  end
  local tableViewCellId = cell.bind.tableViewCellId
  local boxIdx = math.ceil(tableViewCellId / (PageCount + 1))
  if boxIdx ~= self._petBoxIndex then
    if not self._isPetBoxMode then
      return
    end
    local isForward = boxIdx > self._petBoxIndex
    self._petBoxIndex = boxIdx
    local realCount = PageCount + 1
    local startIndex = (self._petBoxIndex - 1) * realCount + 1
    self.bind.list_pet_snap_start_index = startIndex
    self.bind.list_pet_snap_end_index = startIndex + PageCount - 1
    self.scrollMain:FocusItemIndex(isForward and startIndex or self.bind.list_pet_snap_end_index)
    self.modules.module_petBoxSortFilter:refreshInfoWithoutCallback(self._petBoxIndex)
  end
end

function this:onPetCellDeselected(cell)
  self.CurSelCell = nil
  if not C_InputManager.IsEnableGamePad then
    return
  end
  self:checkBottomCutsGroupShow()
end

function this:onPropertyShowChanged()
  self._shouldShowProperty = not self._shouldShowProperty
  if self._shouldShowProperty then
    if not self._PropertyShowed then
      self:showPetProperty(self.CurSelCell:getRaycastGo(), self.CurSelCell.bind.guid)
    end
  elseif self._petPropertyModule then
    self._petPropertyModule:showModuleInfo(false)
  end
end

function this:checkBottomCutsGroupShow()
  if self.CurSelCell ~= nil then
    local petParams = self.selectDic and self.selectDic[self.CurSelCell.bind.guid]
    if petParams and petParams.isSelect == true then
      if self._PropertyShowed then
        self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName("PetOffCloseProperty", "Default", true)
      else
        self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName("PetOffOpenProperty", "Default", true)
      end
    elseif self._PropertyShowed then
      self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName("PetSelectCloseProperty", "Default", true)
    else
      self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName("PetSelectOpenProperty", "Default", true)
    end
  end
end

function this:initPetPropertyHover()
  self._petPropertyHoverController = PetPropertyHoverController.new(self, {
    scrolls = {
      self.scrollMain
    },
    getCellLists = function()
      return {
        self.modules.list_pet_shrink
      }
    end,
    getPropertyModules = function()
      return self._petPropertyModule and {
        self._petPropertyModule
      } or {}
    end,
    showProperty = function(cell)
      self:showPetProperty(cell:getRaycastGo(), cell.bind.guid)
    end,
    hideProperty = function()
      self:hidePetProperty()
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

return this
