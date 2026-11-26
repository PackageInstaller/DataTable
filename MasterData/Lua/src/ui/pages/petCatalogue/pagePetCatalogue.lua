local page = class("pagePetCatalogue", G_UIPageBase)
local petTpl = L_GameTpl:getPetTpl()
local wordsTpl = L_GameTpl:getWordsTpl()
local _systemUnlockTpl = L_GameTpl:getSystemUnlockTpl()
local _systemFilterTpl = L_GameTpl:getSystemFilterTpl()
local GamepadNavigationAreas = {
  Default = C_UIInputActionBinding.DEFAULT_AREA_NAME,
  AttrAddition = "AttrAdditionArea"
}

function page:ctor(...)
  page.super.ctor(self, ...)
  self.data = {
    curPageIdx = 0,
    totalPage = 0,
    maxPerPage = 21,
    listCatalogIdx = {},
    filterDirty = false,
    isAttrView = false
  }
  self.init = false
end

function page:created(obj, pageConfig)
  page.super.created(self, obj, pageConfig)
end

function page.bind()
  return {
    listCatalogBox = {
      moduleName = "pages/petCatalogue/cellPetCatalogBox"
    },
    listDotLine = {
      moduleName = "pages/Main/cellActivityPoint"
    },
    btnPreviewActive = false,
    btnNextActive = false,
    color_selectName = C_Color(1, 1, 1, 1),
    addSelectActive = false,
    noSelectActive = true,
    catalogMainActive = true,
    catalogAddActive = false,
    moduleAttrView = {
      moduleName = "pages/petCatalogue/moduleAttrView"
    },
    cellsize = C_Vector2(2148, 1028),
    activeBtnTaskReward = false
  }
end

function page.methods()
  return {
    onclickPrev = function(self)
      self:_scrollCatalogPageByGamepad(-1)
    end,
    onclickNext = function(self)
      self:_scrollCatalogPageByGamepad(1)
    end,
    onSnapFinished = function(self, index)
      self.realIndex = index
      self._catalogueScrolling = false
      self._catalogueScrollTarget = index
      self._pendingFocusPageIndex = nil
      self.bindComponents.listCatalogBoxScroll:ScrollToCell(index, 3000)
      local tempIndex = self:_realSnapToItemIndex(index + 1)
      self:setPointListActive(tempIndex)
      self.data.curPageIdx = tempIndex
      self.bind.btnPreviewActive = self.data.curPageIdx ~= 1
      self.bind.btnNextActive = self.data.curPageIdx ~= self.data.totalPage
    end,
    onclickFilter = function(self)
      self:_onClickFilter()
    end,
    onclickBuffView = function(self)
      if self.data.isAttrView then
        self.data.isAttrView = false
      else
        self.data.isAttrView = true
      end
      self.bind.addSelectActive = self.data.isAttrView
      self.bind.noSelectActive = not self.data.isAttrView
      self.bind.color_selectName = self.data.isAttrView and C_Color(0.9058824, 0.9215686, 0.6666667, 1) or C_Color(1, 1, 1, 1)
      self:setAttrView(self.data.isAttrView)
      self.bindComponents.anim:Play("Anim_PetCatalogue_Click")
    end,
    onSwitchView = function(self)
      self:onClickSwitchView(not self.showMainView)
    end,
    onClickTaskReward = function(self)
      L_CatalogStore:tryGetReward()
    end
  }
end

function page:preOpen(options)
  self.showMainView = true
  self.bind.txtAllBuff = L_WordsTpl:getValue("notice_pagePetCatalogue_01")
  self.realIndex = 0
  self._filterKeyDic = nil
  self._catalogueScrollTarget = 0
  self._catalogueScrolling = false
  self._pendingFocusPageIndex = nil
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.ENextBox, function()
    self:_scrollCatalogPageByGamepad(1)
  end)
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.ELastBox, function()
    self:_scrollCatalogPageByGamepad(-1)
  end)
  self.objPerRow = 7
  self.catalogBoxWidth = 2080
  if C_ResolutionUtility.CheckSuperWidthScreen() then
    self.data.maxPerPage = 27
    self.objPerRow = 9
    self.catalogBoxWidth = 2740
    self.bind.cellsize = C_Vector2(2740, 1028)
  else
    self.bind.cellsize = C_Vector2(2148, 1028)
  end
  if not L_DeviceTpl:getIsPc() then
    self.data.maxPerPage = 12
    self.objPerRow = 6
    self.catalogBoxWidth = 1920
    self.bind.cellsize = C_Vector2(1850, 1028)
  end
  self:_fitCatalogViewport()
  self.bindComponents.listCatalogBoxScroll:ScrollToCell(0, 3000)
end

function page:open()
end

function page:show()
  if not self.updateTimer then
    self.updateTimer = Timer.repeated(0.33, function()
      self:onScrollBox()
    end, self)
  end
  if not self.init then
    self:initCatalog()
    self.init = true
  else
    for i = 1, #self.bind.listCatalogBox do
      local box = self.bind.listCatalogBox:getItemCls(i)
      if box then
        box:refreshRedDot()
      end
    end
  end
  self:refreshRewardBtnActive()
  L_CatalogStore:listenCallFunc(L_CatalogStore.event.getCatalogReward, self.onEvent_getCatalogReward, self)
end

function page:hide()
  if self.updateTimer then
    Timer.remove(self.updateTimer)
    self.updateTimer = nil
  end
  L_CatalogStore:unListenCallFunc(L_CatalogStore.event.getCatalogReward, self.onEvent_getCatalogReward, self)
end

function page:close()
  self.init = false
  self._filterKeyDic = nil
  if self.updateTimer then
    Timer.remove(self.updateTimer)
    self.updateTimer = nil
  end
end

function page:update()
  if self.bind.catalogAddActive then
    self.modules.moduleAttrView:update()
  end
  if not self._catalogueScrolling and self._pendingFocusPageIndex ~= nil then
    self:_ensureFocusOnCatalogPage(self._pendingFocusPageIndex)
  end
  self:_checkGamepadCrossPageSelection()
end

function page:initCatalog()
  table.clear(self.data.listCatalogIdx)
  for pid, tpl in pairs(petTpl.data) do
    if tpl.iconographyshow and tpl.iconographyshow == 1 then
      local tpl_sys = _systemUnlockTpl:getTplById(L_SystemConst.enum.petCatalog)
      local filterID = _systemUnlockTpl:getFilterConfig(tpl_sys)
      local tpl_sortFilter = _systemFilterTpl:getTplById(filterID)
      local filterConfig = _systemFilterTpl:getFilterConfig(tpl_sortFilter)
      local fId = filterConfig[1][1]
      if self._filterKeyDic and self._filterKeyDic[fId] then
        local elementType = self._filterKeyDic[fId][1] or 0
        local petType = petTpl:getFirstElement(tpl)
        if petType == elementType then
          table.insert(self.data.listCatalogIdx, pid)
        end
      else
        table.insert(self.data.listCatalogIdx, pid)
      end
    end
  end
  table.sort(self.data.listCatalogIdx, function(a, b)
    local aTpl = petTpl:getTplById(a)
    local bTpl = petTpl:getTplById(b)
    if aTpl.iconographyNum == bTpl.iconographyNum then
      return a < b
    end
    return aTpl.iconographyNum < bTpl.iconographyNum
  end)
  self.data.totalPage = math.ceil(#self.data.listCatalogIdx / self.data.maxPerPage)
  local temp = {}
  local tempBox = {}
  for i = 1, self.data.totalPage do
    table.insert(temp, {
      normal = i ~= 1,
      active = i == 1
    })
    table.insert(tempBox, {
      petList = self:_getPetByPage(i),
      onClickCb = function(cell)
        self:_onClickCatalog(cell)
      end,
      pageIdxBase = (i - 1) * self.data.maxPerPage,
      objPerRow = self.objPerRow,
      size = self.catalogBoxWidth
    })
  end
  self.bind.listDotLine:clear()
  self.bind.listDotLine:insert_array(temp)
  self.bind.listCatalogBox:clear()
  self.bind.listCatalogBox:insert_array(tempBox)
end

function page:_fitCatalogViewport()
  local viewport = self.bindComponents.listCatalogBoxScroll.viewport
  if viewport == nil then
    return
  end
  local pivotOffset = 0.5 - viewport.pivot.x
  local sizeDelta = viewport.sizeDelta
  local anchoredPos = viewport.anchoredPosition
  local centerX = anchoredPos.x + sizeDelta.x * pivotOffset
  viewport.sizeDelta = C_Vector2(self.catalogBoxWidth, sizeDelta.y)
  viewport.anchoredPosition = C_Vector2(centerX - self.catalogBoxWidth * pivotOffset, anchoredPos.y)
end

function page:setPointListActive(index)
  local temp = {}
  for i = 1, self.data.totalPage do
    table.insert(temp, {
      normal = i ~= index,
      active = i == index
    })
  end
  self.bind.listDotLine:freshAll(temp)
end

function page:setAttrView(isAttr)
  for i = 1, #self.bind.listCatalogBox do
    local box = self.bind.listCatalogBox:getItemCls(i)
    if box then
      box:setAttrView(isAttr)
    end
  end
end

function page:getIsAttrView()
  return self.data.isAttrView
end

function page:_onClickCatalog(cell)
  if cell.bind.petId then
    L_UI:open("pagePetCatalogDetail", {
      filter = self._filterKeyDic,
      petId = cell.bind.petId,
      catalogId = cell.bind.catalogId
    })
  end
end

function page:_realSnapToItemIndex(snapIndex)
  local index = snapIndex
  if index == 0 then
    index = self.data.totalPage
  else
    index = math.max(1, math.min(snapIndex, self.data.totalPage))
  end
  return index
end

function page:onScrollBox()
  if not self.isBind then
    return
  end
  local loopListViewRoot = self.bindComponents.listCatalogBoxScroll
  if loopListViewRoot == nil then
    return
  end
  local index = loopListViewRoot:GetSnapIndex()
  if index == nil then
    return
  end
  self.realIndex = index
  if not self._catalogueScrolling then
    self._catalogueScrollTarget = index
  end
  local snapIndex = index + 1
  local realBoxIndex = self:_realSnapToItemIndex(snapIndex)
  self:setPointListActive(realBoxIndex)
  self.data.curPageIdx = realBoxIndex
  self.bind.btnPreviewActive = self.data.curPageIdx ~= 1
  self.bind.btnNextActive = self.data.curPageIdx ~= self.data.totalPage
end

function page:_getPetByPage(i)
  local result = {}
  for j = 1, self.data.maxPerPage do
    if not self.data.listCatalogIdx[j + (i - 1) * self.data.maxPerPage] then
      break
    end
    table.insert(result, {
      petId = self.data.listCatalogIdx[j + (i - 1) * self.data.maxPerPage]
    })
  end
  return result
end

function page:_onClickFilter()
  local function callback(filterKeyDic)
    self._filterKeyDic = filterKeyDic
    
    self:_filterCallback(filterKeyDic)
    self.bindComponents.ani_btn_filter:SetBool("On", not table.isEmpty(self._filterKeyDic))
  end
  
  local param = {
    type = L_SortFilterConst.SortOrFilter.Filter,
    systemId = L_SystemConst.enum.petCatalog,
    callback = callback,
    selectValue = self._filterKeyDic
  }
  L_UI:open("pageMultiplySortFilter", param)
end

function page:_filterCallback(filterKeyDic)
  self._catalogueScrolling = false
  self._catalogueScrollTarget = 0
  self._pendingFocusPageIndex = nil
  self:initCatalog()
  self.bind.moveToItemIndex = 0
end

function page:onClickSwitchView(isShowMainView)
  self.showMainView = isShowMainView
  self.bind.catalogMainActive = self.showMainView
  self.bind.catalogAddActive = not self.showMainView
  if not self.showMainView then
    self.bindComponents.switchBtnAnim:Play("Anim_PetCatalogue_change")
    self.modules.moduleAttrView:showView()
    C_UIPageAreaStateMachine.instance:PushArea(self.pageName, GamepadNavigationAreas.AttrAddition)
  else
    self.bindComponents.switchBtnAnim:Play("Anim_PetCatalogue_change_2")
    self.bindComponents.anim:Play("Anim_PetCatalogue_Click")
    C_UIPageAreaStateMachine.instance:PopArea(self.pageName, GamepadNavigationAreas.AttrAddition)
  end
end

function page:CheckCanFindTargetCellItem(guideSerializeId, guideParam)
  return true
end

function page:FindTargetCellItem(guideSerializeId, guideParam)
  if guideSerializeId == L_Const.GuideSerializeId.PetCatalogGuide then
    local snapIdex, itemIndex = self:findPetSnapIndex(guideParam)
    if snapIdex < 0 then
      return nil
    end
    local box = self.bind.listCatalogBox:getItemCls(snapIdex + 1)
    if box then
      return box:getItemByIndex(itemIndex)
    end
  elseif guideSerializeId == L_Const.GuideSerializeId.PetCatalogGuideChangePage then
    local snapIdex, itemIndex = self:findPetSnapIndex(guideParam)
    if snapIdex < 0 then
      return nil
    end
    self.bind.snapToItemIndex = snapIdex
  end
  return nil
end

function page:findPetSnapIndex(petTplId)
  for i = 1, self.data.totalPage do
    for j = 1, self.data.maxPerPage do
      local petId = self.data.listCatalogIdx[j + (i - 1) * self.data.maxPerPage]
      if not petId then
        break
      end
      if petId == petTplId then
        return i - 1, j - 1
      end
    end
  end
  return -1, 0
end

function page:refreshRewardBtnActive()
  self.bind.activeBtnTaskReward = L_CatalogStore:checkCanGetReward()
end

function page:onEvent_getCatalogReward()
  self:refreshRewardBtnActive()
end

function page:onCatalogScrollToIndex(index)
  self.realIndex = index
  self._catalogueScrollTarget = index
  self._catalogueScrolling = false
  self:resetPetCatalogNavigation()
  self:_ensureFocusOnCatalogPage(index)
end

function page:_scrollCatalogPageByGamepad(delta)
  if not self.isBind then
    return
  end
  if not self.data.totalPage or self.data.totalPage <= 0 then
    return
  end
  local loopListViewRoot = self.bindComponents and self.bindComponents.listCatalogBoxScroll
  if loopListViewRoot == nil then
    return
  end
  local base = self._catalogueScrollTarget or self.realIndex or 0
  local target = math.max(0, math.min(base + delta, self.data.totalPage - 1))
  if target == base then
    return
  end
  self._catalogueScrollTarget = target
  self._catalogueScrolling = true
  self.isManualSwitch = true
  loopListViewRoot:ScrollToCell(target, 3000, nil, function(index)
    self._catalogueScrolling = false
    self:onCatalogScrollToIndex(index)
  end)
end

function page:_ensureFocusOnCatalogPage(pageIndex)
  if not C_InputManager.IsEnableGamePad then
    return
  end
  if not self.isBind then
    return
  end
  local isDefault = C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, GamepadNavigationAreas.Default)
  if not isDefault then
    return
  end
  local eventSystem = CS.UnityEngine.EventSystems.EventSystem.current
  if eventSystem == nil then
    return
  end
  local box = self.bind.listCatalogBox:getItemCls(pageIndex + 1)
  if box == nil or box.gameObject == nil then
    return
  end
  local selectedGo = eventSystem.currentSelectedGameObject
  if selectedGo ~= nil and selectedGo.transform:IsChildOf(box.gameObject.transform) and selectedGo.activeInHierarchy then
    self._pendingFocusPageIndex = nil
    return
  end
  local cellBinding = box:getItemByIndex(0)
  if cellBinding == nil or cellBinding.gameObject == nil then
    self._pendingFocusPageIndex = pageIndex
    return
  end
  local selectables = cellBinding.gameObject:GetComponentsInChildren(typeof(CS.UnityEngine.UI.Selectable), true)
  for i = 0, selectables.Length - 1 do
    local sel = selectables[i]
    if sel.isActiveAndEnabled and sel.interactable then
      sel:Select()
      self._pendingFocusPageIndex = nil
      return
    end
  end
  self._pendingFocusPageIndex = pageIndex
end

function page:resetPetCatalogNavigation()
  if self.bindComponents and self.bindComponents.UINavigationBinding then
    local isDefault = C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, GamepadNavigationAreas.Default)
    if isDefault then
      self.bindComponents.UINavigationBinding:ResetCurrentArea(0, -1, true)
    end
  end
end

function page:_checkGamepadCrossPageSelection()
  if not C_InputManager.IsEnableGamePad then
    return
  end
  if not self.isBind or not self.showMainView then
    return
  end
  if self._catalogueScrolling then
    return
  end
  if self._pendingFocusPageIndex ~= nil then
    return
  end
  local loopListViewRoot = self.bindComponents and self.bindComponents.listCatalogBoxScroll
  if loopListViewRoot == nil then
    return
  end
  local contentX = loopListViewRoot.content.anchoredPosition.x
  if self._lastCatalogueContentX and math.abs(contentX - self._lastCatalogueContentX) > 0.5 then
    self._lastCatalogueContentX = contentX
    return
  end
  self._lastCatalogueContentX = contentX
  local eventSystem = CS.UnityEngine.EventSystems.EventSystem.current
  local selectedGo = eventSystem and eventSystem.currentSelectedGameObject or nil
  if selectedGo == nil then
    self:resetPetCatalogNavigation()
    local snapIndex = loopListViewRoot:GetSnapIndex()
    if snapIndex ~= nil then
      self:_ensureFocusOnCatalogPage(snapIndex)
    end
    return
  end
  for i = 1, #self.bind.listCatalogBox do
    local box = self.bind.listCatalogBox:getItemCls(i)
    if box and box.gameObject and selectedGo.transform:IsChildOf(box.gameObject.transform) then
      local boxIndex = i - 1
      if boxIndex ~= self.realIndex then
        self._catalogueScrollTarget = boxIndex
        self._catalogueScrolling = true
        self.isManualSwitch = true
        loopListViewRoot:ScrollToCell(boxIndex, 3000, nil, function(index)
          self._catalogueScrolling = false
          self:onCatalogScrollToIndex(index)
        end)
      end
      return
    end
  end
end

function page:escHandle()
  if not self.showMainView then
    self:onClickSwitchView(not self.showMainView)
    return
  end
  L_UI:close(self.pageName)
end

return page
