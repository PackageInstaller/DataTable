local module = class("cellPetBox", G_UIModuleBase)
local FILTER_LIST_ROW_COUNT = 6
local FILTER_LIST_MIN_COUNT = 30

local function onClickChoose(cell)
  local parent = cell.parent
  if parent and parent.isBind then
    parent:onClickChoose(cell)
  end
end

local function onClickChooseGamepad(cell)
  if not C_InputManager.IsEnableGamePad then
    return
  end
  if L_PetReleaseManager:getIsReleaseMode() then
    return
  end
  if not cell or not cell.parent then
    return
  end
  local page = cell.parent.parent
  if page and page.isRestoringInitialPetNavigation and page:isRestoringInitialPetNavigation() then
    return
  end
  if cell.parent.bindComponents and cell.parent.bindComponents.boxList and not cell.parent.bindComponents.boxList:IsReloadingOrRefreshing() then
    onClickChoose(cell)
  end
end

function module.bind()
  return {
    list_pet = {
      moduleName = "pages/pet/cellPixelPet"
    }
  }
end

function module.methods()
  return {}
end

function module:open()
  self:setScrollViewEnabled(false)
  self:setGamepadNavigationUpdateHandler()
end

function module:show()
  L_PetStore:listenCallFunc(L_PetStore.event.refreshNewPet, self.refreshInfo, self)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPet, self.refreshSinglePet, self)
  L_PetStore:listenCallFunc(L_PetStore.event.setCurPetId, self.onEvent_setCurPetId, self)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPetBox, self.onEvent_refreshPetBox, self)
  L_PetStore:listenCallFunc(L_PetStore.event.setSelectReleasePet, self.onEvent_setSelectReleasePet, self)
  L_PetStore:listenCallFunc(L_PetStore.event.setPetReleaseMode, self.onEvent_setPetReleaseMode, self)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPetGeneMutation, self.onEvent_refreshPetGeneMutation, self)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPetBoxReddot, self.onEvent_refreshPetBoxReddot, self)
  self._onBagNumChangeHandle = self._onBagNumChangeHandle or handler(self, self.onEvent_bagChange)
  C_BagEvent.instance:Listen(C_EBagEvent.BagChange, self._onBagNumChangeHandle)
end

function module:hide()
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshNewPet, self.refreshInfo, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPet, self.refreshSinglePet, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.setCurPetId, self.onEvent_setCurPetId, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetBox, self.onEvent_refreshPetBox, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.setSelectReleasePet, self.onEvent_setSelectReleasePet, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.setPetReleaseMode, self.onEvent_setPetReleaseMode, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetGeneMutation, self.onEvent_refreshPetGeneMutation, self)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetBoxReddot, self.onEvent_refreshPetBoxReddot, self)
  if self._onBagNumChangeHandle then
    C_BagEvent.instance:Cancel(C_EBagEvent.BagChange, self._onBagNumChangeHandle)
  end
end

function module:refresh()
  if not self.isBind then
    return
  end
  local go = self.gameObject
  if go ~= nil and L_CommonUtil.isValid(go) and not go.activeSelf then
    return
  end
  local boxList = self.bindComponents.boxList
  if L_CommonUtil.isValid(boxList) then
  end
  self._isFilterListMode = false
  self:setScrollViewEnabled(false)
  print("petBox", self.bind.isTrail)
  if self.bind.isTrail then
    self.bind.petList = self.bind.petList or {}
  else
    self.bind.petList = L_PetStore:getPetBoxList(self.bind.boxIndex) or {}
  end
  self:refreshInfo()
end

function module:refreshSinglePet(pet)
  if not self.isBind then
    return
  end
  local petGuid = pet and pet.guid
  if not math.isEmpty(petGuid) then
    for _, cell in pairs(self.modules.list_pet or {}) do
      if cell.bind and cell.bind.guid == petGuid and cell.refreshView then
        cell:refreshView()
      end
    end
  end
  self:refreshBoxList(L_PetStore:getCurSelectPetId())
end

function module:onEvent_refreshPetBoxReddot(petGuid)
  self:refreshCultivateReddotTags(petGuid)
end

function module:onEvent_bagChange()
  self:refreshCultivateReddotTags(nil)
end

function module:refreshCultivateReddotTags(petGuid)
  if not self.isBind then
    return
  end
  for _, cell in pairs(self.modules.list_pet or {}) do
    if cell and cell.refreshCultivateReddotTags and (math.isEmpty(petGuid) or cell.bind and cell.bind.guid == petGuid) then
      cell:refreshCultivateReddotTags()
    end
  end
end

function module:onEvent_setCurPetId(guid)
  self:refreshBoxList(guid)
end

function module:onEvent_setSelectReleasePet(guid)
  self:refreshBoxList(guid)
end

function module:onEvent_setPetReleaseMode()
  self:refreshBoxList()
end

function module:onEvent_refreshPetBox(boxMap)
  if self.bind.isTrail or self.parent and self.parent._isTrailMode then
    return
  end
  if boxMap[self.bind.boxIndex] then
    if not self._isFilterListMode then
      self.bind.petList = L_PetStore:getPetBoxList(self.bind.boxIndex) or {}
    end
    self:refreshInfo()
    self:refreshBoxList()
  end
end

function module:onEvent_refreshPetGeneMutation(guid)
  self:refreshBoxList()
end

function module:getPetCellByGuid(guid)
  if math.isEmpty(guid) then
    return
  end
  if not self.modules then
    return
  end
  for _, cell in pairs(self.modules.list_pet or {}) do
    if cell and cell.bind and cell.bind.guid == guid then
      return cell
    end
  end
end

function module:refreshBoxList(guid)
  guid = guid or L_PetStore:getCurSelectPetId()
  CS.UnityEngine.Profiling.Profiler.BeginSample("cellPetBox refreshBoxList 1")
  local releaseMode = L_PetReleaseManager:getIsReleaseMode()
  if releaseMode then
    for _, v in pairs(self.modules.list_pet) do
      if not math.isEmpty(v.bind.guid) then
        v:setGifPlay(L_PetReleaseManager:isPetSelected(v.bind.guid))
      end
    end
    self._lastReleaseMode = true
  else
    if self._lastSelectGuid == nil or self._lastReleaseMode then
      for _, v in pairs(self.modules.list_pet) do
        if not math.isEmpty(v.bind.guid) then
          v:setGifPlay(false)
        end
      end
    end
    local lastSelectGuid = self._lastSelectGuid
    if not math.isEmpty(lastSelectGuid) and lastSelectGuid ~= guid then
      local lastCell = self:getPetCellByGuid(lastSelectGuid)
      if lastCell then
        lastCell:setGifPlay(false)
      end
    end
    local selectCell = self:getPetCellByGuid(guid)
    if selectCell then
      selectCell:setGifPlay(true)
      selectCell:setOutLineShow(true)
      L_ReddotManager:clearNew(L_ReddotManager.DotDef.PetNew, guid)
    end
    self._lastSelectGuid = guid
    self._lastReleaseMode = false
  end
  CS.UnityEngine.Profiling.Profiler.EndSample()
end

function module:padFilterListRow(lst)
  local count = #lst
  local rowPadCount = (FILTER_LIST_ROW_COUNT - count % FILTER_LIST_ROW_COUNT) % FILTER_LIST_ROW_COUNT
  local targetCount = math.max(FILTER_LIST_MIN_COUNT, count + rowPadCount)
  local padCount = targetCount - count
  for _ = 1, padCount do
    table.insert(lst, {filterEmpty = true})
  end
  return lst
end

function module:refreshFilterList(filteredPets, filterType, resetScroll)
  if not self.isBind or not self.bindComponents then
    self._isFilterListMode = true
    self.bind.petList = filteredPets or {}
    return
  end
  self:setScrollViewEnabled(true)
  self._isFilterListMode = true
  self.bind.petList = filteredPets or {}
  self:refreshInfo(filterType)
  self:refreshFilterListLayout()
  if resetScroll and self.bindComponents.scrollView then
    self.bindComponents.scrollView.verticalNormalizedPosition = 1
  end
end

function module:setScrollViewEnabled(enabled)
  if self.bindComponents.scrollView then
    self.bindComponents.scrollView.enabled = enabled
  end
end

function module:refreshFilterListLayout()
  local boxList = self.bindComponents and self.bindComponents.boxList
  if not boxList or not boxList.transform then
    return
  end
  local trans = boxList.transform
  Unity.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(trans)
  local scrollView = self.bindComponents.scrollView
  if scrollView and scrollView.SetLayoutVertical then
    scrollView:SetLayoutVertical()
  end
end

function module:getWorkStatusIcon(petItem)
  if petItem.work_status == L_Const.PetStationedWorkStatusType.PSWST_RANCH_WORK then
    return "UI/Page/PetBox/tex_pet_frame_homeranch.png"
  elseif petItem.work_status ~= L_Const.PetStationedWorkStatusType.PSWST_NONE then
    return "UI/Page/PetBox/tex_pet_frame_homework.png"
  elseif petItem.roulette_pos > 0 then
    return "UI/Page/PetBox/tex_pet_frame_zuoji.png"
  else
    local index = L_QuickRouletteStore:checkInRoulette(L_Const.quickRouletteType.petPuzzle, petItem.guid)
    if 0 <= index then
      return "UI/Page/PetBox/tex_pet_frame_jiemi.png"
    end
  end
end

function module:onClickChoose(cell)
  if L_PetReleaseManager:getIsReleaseMode() then
    local petId = cell.bind.guid
    L_PetReleaseManager:dealSelectPet(petId)
    return
  end
  if self.isDragging then
    return
  end
  local page = self.parent
  if page and page.clearInitialPetNavigationRestore then
    page:clearInitialPetNavigationRestore()
  end
  local petId = cell.bind.guid
  if L_PetStore:getCurSelectPetId() == petId then
    return
  end
  local lastPetId = L_PetStore:getCurSelectPetId()
  local lastPetItem = L_PetStore:getPetItem(lastPetId)
  if math.isEmpty(lastPetId) or lastPetItem then
  end
  if lastPetItem and lastPetItem.gene_infos and #lastPetItem.gene_infos > 0 then
    for i, v in ipairs(lastPetItem.gene_infos) do
      local keyString = L_PetStore:getPetGeneMutationNewSaveKeyByPos(lastPetId, v.pos)
      C_PlayerPrefsUtility.SetInt(keyString, 0)
    end
  end
  L_PetStore:setCurSelectPetId(petId)
  self.petId = petId
  self:refreshBoxList(petId)
end

function module:refreshInfo(filterType)
  if not self.isBind then
    return
  end
  if self.isBinded == nil then
    self.isBinded = true
  else
    self.bindComponents.boxList.IsRefreshType = true
  end
  local petStore = L_PetStore
  local countList = self.bind.petList or {}
  local lst = {}
  for i = 1, #countList do
    local cell = {filterEmpty = false}
    local src = countList[i]
    local guid, originBoxIndex, originSlot, petName, rarities
    if type(src) == "table" then
      guid = src.guid
      originBoxIndex = src.originBoxIndex
      originSlot = src.originSlot
      petName = src.petName
      rarities = src.rarities
    else
      guid = src
    end
    local pet = petStore:getPetItem(guid)
    if not table.isEmpty(pet) and not math.isEmpty(guid) then
      cell.choice = petStore:getCurSelectPetId() == guid
      if filterType then
        cell.filterType = filterType
        cell.workStatusIcon = self:getWorkStatusIcon(pet)
      end
      cell.guid = guid
      cell.itemType = L_Const.resType.pet
      cell.reddotName = string.format(L_ReddotManager.DotDef.PetNew, guid)
      cell.reddotGeneName = string.format(L_ReddotManager.DotDef.PetGeneMutation, guid)
      cell.pageType = self.bind.pageType
      cell.callback = onClickChoose
      cell.selectedCallback = onClickChooseGamepad
      if self._isFilterListMode then
        cell.originBoxIndex = originBoxIndex
        cell.originSlot = originSlot
        cell.petName = petName
        cell.rarities = rarities
        cell.isFilterItem = true
        cell.slotIndex = i
      else
        cell.originBoxIndex = self.bind.boxIndex
        cell.originSlot = i
        cell.isFilterItem = false
        cell.slotIndex = i
      end
    end
    table.insert(lst, cell)
  end
  if self._isFilterListMode then
    lst = self:padFilterListRow(lst)
  end
  local guidCheckResult = self:isGuidListSame(lst)
  if guidCheckResult == "skip" then
    return
  end
  if guidCheckResult == true and not self._isFilterListMode and filterType == nil then
    self:refreshBoxList(petStore:getCurSelectPetId())
    return
  end
  if not self._isFilterListMode and math.isEmpty(petStore:getCurSelectPetId()) and not L_PetReleaseManager:getIsReleaseMode() then
    local petGuid = petStore:getFirstOrderPet()
    petStore:setCurSelectPetId(petGuid)
  end
  if #self.bind.list_pet ~= #lst then
    self.bind.list_pet:clear()
    self.bind.list_pet:insert_array(lst)
  else
    for i = 1, #lst do
      if lst[i].guid then
        local cellModule = self.modules.list_pet[i]
        local cellBind = cellModule and cellModule.bind
        local isSameCell = cellBind and cellBind.guid == lst[i].guid and cellBind.filterEmpty == (lst[i].filterEmpty or false) and cellBind.originBoxIndex == lst[i].originBoxIndex and cellBind.originSlot == lst[i].originSlot
        if isSameCell and not self._isFilterListMode and filterType == nil then
          cellBind.choice = lst[i].choice
        else
          self.bind.list_pet:change(i, lst[i])
          if cellModule and cellModule.isBind and cellModule.bindComponents and cellModule.refreshNavigationSelection then
            cellModule:refreshNavigationSelection()
          end
        end
      else
        local cellModule = self.modules.list_pet[i]
        if cellModule then
          local cellBind = cellModule.bind
          local needRefreshEmpty = cellBind and (not math.isEmpty(cellBind.guid) or cellBind.filterEmpty ~= (lst[i].filterEmpty or false))
          if needRefreshEmpty then
            cellBind.guid = nil
            cellBind.choice = nil
            cellBind.originBoxIndex = lst[i].originBoxIndex
            cellBind.originSlot = lst[i].originSlot
            cellBind.isFilterItem = lst[i].isFilterItem
            cellBind.slotIndex = lst[i].slotIndex
            cellBind.filterEmpty = lst[i].filterEmpty or false
            cellModule:refreshView()
          end
        end
      end
    end
  end
  if self._isFilterListMode then
    self:refreshFilterPetCells()
  end
end

function module:refreshFilterPetCells()
  for _, cell in pairs(self.modules.list_pet or {}) do
    if cell and cell.refreshView and cell.bind and (not math.isEmpty(cell.bind.guid) or cell.bind.filterEmpty) then
      cell:refreshView()
    end
  end
end

function module:close()
  self:closeCell()
  self:clearGamepadNavigationUpdateHandler()
end

function module:closeCell()
end

function module:setIsDragging(bool)
  self.isDragging = bool
  self:gamepadSetIsDragging()
end

function module:isGuidListSame(newLst)
  local currentModules = self.modules.list_pet or {}
  if #currentModules ~= #newLst then
    return false
  end
  local hasSatietyChange = false
  for i = 1, #newLst do
    local currentCell = currentModules[i]
    local newCell = newLst[i]
    local currentGuid = ""
    if currentCell and currentCell.bind then
      currentGuid = currentCell.bind.guid or ""
    end
    local newGuid = newCell.guid or ""
    if currentGuid ~= newGuid then
      return false
    end
    local currentFilterEmpty = currentCell and currentCell.bind and currentCell.bind.filterEmpty or false
    local newFilterEmpty = newCell.filterEmpty or false
    if currentFilterEmpty ~= newFilterEmpty then
      return false
    end
    local currentOriginBoxIndex = currentCell and currentCell.bind and currentCell.bind.originBoxIndex or nil
    local currentOriginSlot = currentCell and currentCell.bind and currentCell.bind.originSlot or nil
    local newOriginBoxIndex = newCell.originBoxIndex
    local newOriginSlot = newCell.originSlot
    if currentOriginBoxIndex ~= newOriginBoxIndex or currentOriginSlot ~= newOriginSlot then
      return false
    end
    if not math.isEmpty(newGuid) then
      local currentPetEntity = L_PetStore:getPetItem(currentGuid)
      if currentCell.bind.lastSatietyVal == nil then
        currentCell.bind.lastSatietyVal = currentPetEntity and currentPetEntity.satiety_val or 0
      else
        local currentSatiety = currentPetEntity and currentPetEntity.satiety_val or 0
        if currentCell.bind.lastSatietyVal ~= currentSatiety then
          hasSatietyChange = true
          currentCell.bind.lastSatietyVal = currentSatiety
        end
      end
    end
  end
  if hasSatietyChange then
    return "skip"
  end
  return true
end

function module:refreshExistingCells(newLst)
  local currentModules = self.modules.list_pet or {}
  for i = 1, #newLst do
    local currentCell = currentModules[i]
    if currentCell and currentCell.bind then
      currentCell.bind.choice = newLst[i].choice
      currentCell.bind.originBoxIndex = newLst[i].originBoxIndex
      currentCell.bind.originSlot = newLst[i].originSlot
      currentCell.bind.isFilterItem = newLst[i].isFilterItem
      currentCell.bind.slotIndex = newLst[i].slotIndex
      currentCell.bind.filterEmpty = newLst[i].filterEmpty or false
      if currentCell.refresh then
        currentCell:refresh()
      end
    end
  end
end

function module:selectPetById(petId, navBinding)
  local cell = self:getPetCellByGuid(petId)
  if cell then
    cell:performClick()
    cell:setNavigationSelection(navBinding)
  end
end

function module:setGamepadNavigationUpdateHandler()
  if self.parent and self.parent.resetPetListNavigation and self.bindComponents.boxList then
    function self._onBoxListLoadCompleteHandler()
      self.parent:resetPetListNavigation(not self.bindComponents.boxList:IsReloadingOrRefreshing())
    end
    
    self.bindComponents.boxList.refreshCellsFinish = self._onBoxListLoadCompleteHandler
  end
end

function module:clearGamepadNavigationUpdateHandler()
  if self._onBoxListLoadCompleteHandler and self.bindComponents.boxList then
    self._onBoxListLoadCompleteHandler = nil
    self.bindComponents.boxList.refreshCellsFinish = nil
  end
end

function module:gamepadSetIsDragging()
  if not self.isDragging and self.modules and self.modules.list_pet then
    for i = 1, #self.modules.list_pet do
      local cellModule = self.modules.list_pet[i]
      if cellModule and cellModule.isBind and cellModule.bindComponents then
        if cellModule.refreshDraggingSelectState then
          cellModule:refreshDraggingSelectState()
        end
        if cellModule.isNavigationSelected and cellModule:isNavigationSelected() and cellModule.refreshNavigationSelection then
          cellModule:refreshNavigationSelection()
        end
      end
    end
  end
end

function module:setNavigatable(navigatable)
  if not self.isBind then
    return
  end
  if self.modules and self.modules.list_pet then
    for i = 1, #self.modules.list_pet do
      local cellModule = self.modules.list_pet[i]
      if cellModule then
        cellModule:setNavigatable(navigatable)
      end
    end
  end
end

return module
