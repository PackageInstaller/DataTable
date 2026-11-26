local PETSCENEPATH = "Program/UIScene/petCatalogScene.prefab"
local page = class("pagePetCatalogDetail", G_UIPageBase)
local PageCount = 30
local EXPAND_BOX_WIDTH = 1741.51
local isPc = L_DeviceTpl:getIsPc()
local isMobile = L_DeviceTpl:getIsMobile()
local petTpl = L_GameTpl:getPetTpl()
local TAB_ID_INFO = 1
local TAB_ID_MAP = 2
local GamepadNavigationAreas = {
  Default = C_UIInputActionBinding.DEFAULT_AREA_NAME,
  DetailInfoAreaElement = "DetailInfoAreaElement",
  DetailInfoAreaLeft = "DetailInfoAreaLeft",
  DetailInfoAreaRight = "DetailInfoAreaRight",
  ExpandPet = "ExpandPetArea",
  SpecialList = "SpecialListArea",
  StarColorList = "StarColorListArea",
  DetailInfoAreaMid = "DetailInfoAreaMid"
}
local GamepadNavigationButtomGroup = {
  DefaultGroup = "DefaultGroup",
  MapGroup = "MapGroup",
  PetRotateGroup = "PetRotateGroup",
  InfoGroup = "InfoGroup"
}

function page:ctor(...)
  page.super.ctor(self, ...)
  self.data = {
    listCatalog = {},
    curListIdx = nil
  }
end

function page:created(obj, pageConfig)
  page.super.created(self, obj, pageConfig)
end

function page.bind()
  return {
    moduleCommonTab = {
      moduleName = "pages/common/modules/moduleCommonTab"
    },
    tempListBox = {
      moduleName = "pages/petCatalogue/cellCatalogPet"
    },
    pos_tempListBox = C_Vector2.zero,
    catalogInfoActive = true,
    moduleCatalogInfo = {
      moduleName = "pages/petCatalogue/modulePetCatalogDetail"
    },
    mapInfoActive = false,
    moduleMapInfo = {
      moduleName = "pages/petCatalogue/modulePetCatalogMap"
    },
    list_pet_expand = {
      moduleName = "pages/petCatalogue/cellPetCatalogDetailBox"
    },
    bottomActive = true,
    obj_Expend = false,
    obj_tempListBox = true,
    obj_expentBtn = true,
    obj_btn_shrink = false,
    go_changePageTab = false,
    go_lastBtn = false,
    go_nextBtn = false,
    listDotLine = {
      moduleName = "pages/Main/cellActivityPoint"
    },
    activeBtnTaskReward = false
  }
end

function page.methods()
  return {
    onClickFilter = function(self)
      self:_onClickFilter()
    end,
    onClickExpand = function(self)
      self:refreshCatalogInfoActive(false)
      self.isExpend = true
      self.bind.obj_Expend = true
      self.bind.obj_btn_shrink = true
      self.bind.obj_tempListBox = false
      self.bind.obj_expentBtn = false
      C_IntegrateMgr.TopBarModule:SetTopBarVisible(false)
      self.modules.moduleCommonTab:SetActive(false, false)
      self:initCatalogBox()
      self:refreshPageTabInfo()
      C_UIPageAreaStateMachine.instance:PushArea(self.pageName, GamepadNavigationAreas.ExpandPet)
      self:gamepadEnableNavigate()
    end,
    onCloseExpand = function(self)
      self:onCloseExpand()
    end,
    onClick_lastPage = function(self)
      self:changePageIndex(-1)
    end,
    onClick_nextPage = function(self)
      self:changePageIndex(1)
    end,
    onCloseExpand_Bg = function(self)
      self:onCloseExpand()
    end,
    onClickTaskReward = function(self)
      L_CatalogStore:tryGetReward()
    end
  }
end

function page:onCloseExpand()
  self.isExpend = false
  self:refreshCatalogInfoActive(true)
  self.bind.obj_Expend = false
  self.bind.obj_btn_shrink = false
  self.bind.obj_tempListBox = true
  self.bind.obj_expentBtn = true
  C_IntegrateMgr.TopBarModule:SetTopBarVisible(true)
  self.modules.moduleCommonTab:SetActive(true, false)
  self:initCatalog(false)
  self:setSelect(self.data.curListIdx, true)
  self:_stopExpandScrollPoll()
  C_UIPageAreaStateMachine.instance:PopArea(self.pageName, GamepadNavigationAreas.ExpandPet)
  if self.isMap then
    self:gamepadDisableNavigate()
  end
end

function page:initTab()
  local tabList = {
    {
      id = TAB_ID_INFO,
      name = L_WordsTpl:getValue("ui_pagePetCatalogDetail_topTab_message")
    },
    {
      id = TAB_ID_MAP,
      name = L_WordsTpl:getValue("ui_pagePetCatalogDetail_topTab_habitat")
    }
  }
  self.modules.moduleCommonTab:initData(tabList, function(tabId)
    self:onTabChanged(tabId)
  end, 1)
  self.modules.moduleCommonTab:setWillSelectTab(function(tabId)
    if tabId == TAB_ID_MAP then
      return self:getUnlockHabitat(self.currShowPetId)
    end
    return true
  end)
end

function page:onTabChanged(tabId)
  if tabId == TAB_ID_INFO then
    if not self.isMap then
      return
    end
    self:resetGamepadAreaForTabChange()
    self:refreshCatalogInfoActive(true)
    self.bind.mapInfoActive = false
    self.bind.obj_Expend = false
    self.isMap = false
    self:ShowPetById()
    C_IntegrateMgr.TopBarModule:SetTopBarThemeStyle(2)
  elseif tabId == TAB_ID_MAP then
    if self.isMap then
      return
    end
    self:resetGamepadAreaForTabChange()
    self:refreshCatalogInfoActive(false)
    self.bind.mapInfoActive = true
    self.bind.obj_Expend = false
    self.isMap = true
    self.modules.moduleMapInfo:isJumpAction()
    self:ShowPetById()
    self.modules.moduleCatalogInfo:CloseFlash(false)
    C_IntegrateMgr.TopBarModule:SetTopBarThemeStyle(0)
  end
end

function page:onTopBarRefresh()
  if self.isMap then
    C_IntegrateMgr.TopBarModule:SetTopBarThemeStyle(0)
  end
end

function page:setExpendPetIdWhitPage()
  local _index
  local flag = false
  local curPetId = self.currShowPetId
  for i = 1, #self.petDatas do
    for j = 1, #self.petDatas[i] do
      if self.petDatas[i][j].petId == curPetId then
        _index = i
        flag = true
        break
      end
    end
    if flag then
      break
    end
  end
  self._petBoxIndex = _index
end

function page:refreshCurPagePet_expand()
  self._petBoxIndex = self._petBoxIndex or 1
  if self.petDatas[self._petBoxIndex] == nil then
    self._petBoxIndex = 1
  end
  local temp = {}
  for i = 1, #self.petDatas do
    table.insert(temp, {
      normal = i ~= self._petBoxIndex,
      active = i == self._petBoxIndex
    })
  end
  self.bind.listDotLine:freshAll(temp)
end

function page:initCatalogBox()
  local curPetId = self.currShowPetId
  local tempBox = {}
  local foundPageIndex
  for i = 1, #self.petDatas do
    local hasCurPet = false
    for j = 1, #self.petDatas[i] do
      if self.petDatas[i][j].petId == curPetId then
        hasCurPet = true
        break
      end
    end
    if hasCurPet then
      foundPageIndex = i
    end
    table.insert(tempBox, {
      petList = self.petDatas[i],
      onClickCb = function(cell)
        self:_onClickCatalog(cell)
      end,
      curPetId = curPetId
    })
  end
  self._petBoxIndex = foundPageIndex or 1
  self:_fitExpandViewport()
  self.bind.list_pet_expand:clear()
  self.bind.list_pet_expand:insert_array(tempBox)
  self:refreshCurPagePet_expand()
  local scroll = self.bindComponents.listCatalogBoxScroll
  if scroll then
    scroll:FocusItemIndex(self._petBoxIndex - 1, true)
    scroll:ScrollToCellImmediate(self._petBoxIndex - 1)
  end
  self:_startExpandScrollPoll()
  self:changePetExpandSelect()
end

function page:_fitExpandViewport()
  local scroll = self.bindComponents.listCatalogBoxScroll
  local viewport = scroll and scroll.viewport
  if viewport == nil then
    return
  end
  local halfExtra = (EXPAND_BOX_WIDTH - viewport.rect.width) * 0.5
  viewport.offsetMin = C_Vector2(viewport.offsetMin.x - halfExtra, viewport.offsetMin.y)
  viewport.offsetMax = C_Vector2(viewport.offsetMax.x + halfExtra, viewport.offsetMax.y)
end

function page:_startExpandScrollPoll()
  if self._expandScrollTimer then
    return
  end
  self._expandScrollTimer = Timer.repeated(0.33, function()
    if not self.isBind or not self.isExpend then
      return
    end
    local scroll = self.bindComponents.listCatalogBoxScroll
    if not scroll then
      return
    end
    local index = scroll:GetSnapIndex()
    if index and 0 <= index then
      local newPageIndex = index + 1
      if newPageIndex ~= self._petBoxIndex then
        self._petBoxIndex = newPageIndex
        self:refreshCurPagePet_expand()
        self:refreshPageTabInfo()
      end
    end
  end, self)
end

function page:_stopExpandScrollPoll()
  if self._expandScrollTimer then
    Timer.remove(self._expandScrollTimer)
    self._expandScrollTimer = nil
  end
end

function page:changePageIndex(delta)
  self._petBoxIndex = math.clamp(self._petBoxIndex + delta, 1, #self.petDatas)
  self:refreshPageTabInfo()
  self.bindComponents.listCatalogBoxScroll:ScrollToCell(self._petBoxIndex - 1, 3000, nil, function()
    self:onCatalogScrollToIndex()
  end)
end

function page:changePetExpandSelect()
  if self.isExpend then
    for i = 1, #self.bind.list_pet_expand do
      local box = self.bind.list_pet_expand:getItemCls(i)
      if box then
        box:refreshSelection(self.currShowPetId)
      end
    end
  end
end

function page:refreshPageTabInfo(isInit)
  local totalPage, curPage
  totalPage = #self.petDatas
  curPage = self._petBoxIndex
  local needShowTab = 1 < totalPage
  self.bind.go_changePageTab = needShowTab
  if needShowTab then
    self.bind.go_lastBtn = 1 < curPage
    self.bind.go_nextBtn = totalPage > curPage
  end
end

function page:preOpen(options)
  local originTime = C_RealWeather.GetTimeOfDay()
  local originTimeTick = C_RealWeather.GetTimeTick()
  self.originTime = 0 <= originTime and originTime or nil
  self.originTimeTick = 0 <= originTimeTick and originTimeTick or nil
  self._filterKeyDic = options.filter
  self._cacheOption = options
  C_CameraManager.SetBrainBlendStyle(L_Const.blendStyle.cut)
  local brain = C_CameraManager.GetMainCameraBrain()
  brain.m_CustomBlends = nil
  C_UISceneManager.SetUISceneEntryType(C_EUISceneType.PetCatalogDetail)
end

function page:initPage()
  self.pageInited = true
  local options = self._cacheOption
  self.currShowPetId = options.petId
  self.currCatalogId = options.catalogId
  self:initCatalog()
  L_GameUtil.forceRebuildLayout(self.bindComponents.ContentTrans)
  L_GameUtil.forceRebuildLayout(self.bindComponents.scrollRectTrans)
  self:SetCatalogContentTrans(self.currCatalogId)
  self:setSelect(self.currCatalogId, nil, true)
  self:refreshCatalogInfoActive(true)
  self.bind.mapInfoActive = false
  self.bind.obj_Expend = false
  self:initTab()
  C_RealWeather.SetTime(1650)
  C_RealWeather.SetTimeTick(0)
end

function page:onPetLoaded()
  self.bindComponents.blackMask.gameObject:ActiveTrans(false)
  if not self.animInitialed then
    self.bindComponents.anim:Stop()
    self.bindComponents.anim:Play("Anim_PetCatalogDetail_In")
    self.animInitialed = true
    Timer.once(0.5, function()
      if self.bindComponents.UINavigationBinding then
        self.bindComponents.UINavigationBinding.navigationEnabled = true
      end
    end)
  end
end

function page:closeFrameTimer()
  if self.frameTimerId then
    FrameScheduler.remove(self.frameTimerId)
  end
end

function page:SetCatalogContentTrans(catalogId)
  self:closeFrameTimer()
  self.frameTimerId = FrameScheduler.add(function()
    local maxJumpIndex = #self.data.listCatalog - self:getMaxShowCount()
    self.bindComponents.scrollRectPetCatalog.velocity = C_Vector2.zero
    if catalogId then
      if maxJumpIndex < catalogId then
        self.bindComponents.scrollRect.horizontalNormalizedPosition = 1
      else
        self.bindComponents.scrollRect:FocusItemIndex(catalogId - 1)
      end
    end
  end)
end

function page:getMaxShowCount()
  local viewPortWidth = self.bindComponents.viewportTsf.rect.width
  return math.floor(viewPortWidth / 207)
end

function page:open()
  self.animInitialed = nil
  if self.sceneGo == nil and self.sceneLoadHandle == nil then
    self.sceneLoadHandle = L_ResPool:asyncGameObject(PETSCENEPATH, function(id, go)
      self.sceneGo = go
      self.sceneGo.transform:SetParent(C_LuaUtility.GetRootNode())
      L_Vector3.setPos(self.sceneGo.transform, C_UIMgr.SceneLoadDefaultPosition)
      self.modules.moduleCatalogInfo:setSceneGo(go)
      self:initPage()
      if self._rootActive == false or not self.gameObject.activeInHierarchy then
        go:SetActive(false)
      end
    end)
  end
  self:watchCatalogSceneRoot()
  self:registerGamepadKeyEvent()
end

function page:show()
  if self.pageInited ~= nil and self.currShowPetId and self.scenego ~= nil then
    self:ShowPetById()
  end
  C_UISceneManager.SetSceneVisible()
  C_UISceneManager.SetUISceneEntryType(C_EUISceneType.PetCatalogDetail)
  local rootActive = self.gameObject.activeInHierarchy
  self._catalogRootSeen = rootActive
  self:onRootActive(rootActive)
  self:refreshRewardBtnActive()
  L_CatalogStore:listenCallFunc(L_CatalogStore.event.getCatalogReward, self.onEvent_getCatalogReward, self)
  if self.isMap then
    self:gamepadDisableNavigate()
  end
end

function page:hide()
  self:onRootActive(false)
  L_CatalogStore:unListenCallFunc(L_CatalogStore.event.getCatalogReward, self.onEvent_getCatalogReward, self)
end

function page:onRootActive(active)
  self._rootActive = active and true or false
  if L_CommonUtil.isValid(self.sceneGo) then
    self.sceneGo:SetActive(self._rootActive)
  end
end

function page:watchCatalogSceneRoot()
  if self._catalogSceneWatching then
    return
  end
  self._catalogSceneWatching = true
  self._catalogRootSeen = self.gameObject.activeInHierarchy
  L_TimerManager:newOrResetTimer(self, "catalogSceneRoot", function()
    local rootActive = self.gameObject.activeInHierarchy
    if rootActive == self._catalogRootSeen then
      return
    end
    self._catalogRootSeen = rootActive
    self:onRootActive(rootActive)
  end, 0, -1)
end

function page:tryCloseDetailOption()
  if self.modules.moduleCatalogInfo._isSpecial then
    self.modules.moduleCatalogInfo:refreshBtnSpecial()
    return true
  end
  local starColor = self.modules.moduleCatalogInfo.modules.modulePetStarColor
  if starColor:isOptionActive() then
    starColor:setOptionActive(false)
    return true
  end
  return false
end

function page:escHandle()
  if self:tryCloseDetailOption() then
    return
  end
  if self.isExpend then
    self:onCloseExpand()
    return
  end
  local navAction = C_InputManager.GetAction("Navigate")
  navAction:Enable()
  L_UI:close(self.pageName)
end

function page:gamepadEsc()
  return self:tryCloseDetailOption()
end

function page:close()
  if self.sceneLoadHandle then
    L_ResPool:destroyGo(self.sceneLoadHandle)
    self.sceneLoadHandle = nil
  end
  self.modules.moduleCatalogInfo:removePet()
  if self.openTimer then
    Timer.remove(self.openTimer)
    self.openTimer = nil
  end
  if self.frameTaskId then
    FrameScheduler.remove(self.frameTaskId)
    self.frameTaskId = nil
  end
  self._filterKeyDic = nil
  if L_CommonUtil.isValid(self.sceneGo) then
    C_GameObject.Destroy(self.sceneGo)
  end
  C_UISceneManager.SetSceneVisible()
  if self.originTime then
    C_RealWeather.SetTime(self.originTime)
  end
  if self.originTimeTick then
    C_RealWeather.SetTimeTick(self.originTimeTick)
  end
  self:closeFrameTimer()
  self._catalogSceneWatching = nil
  L_TimerManager:stopTimer(self, "catalogSceneRoot")
  self:_stopExpandScrollPoll()
  self:unregisterGamepadKeyEvent()
end

function page:onTopChange(options)
  if C_DeviceGradeHelper.IsLowMemoryDevice() or not C_AppConfigManager.IsPcPlatformForUI then
    if options.topLv == 0 and 0 < options.lastTopLv and self.topStateDirty then
      self.sceneLoadHandle = L_ResPool:asyncGameObject(PETSCENEPATH, function(id, go)
        self.sceneGo = go
        self.sceneGo.transform:SetParent(C_LuaUtility.GetRootNode())
        L_Vector3.setPos(self.sceneGo.transform, C_UIMgr.SceneLoadDefaultPosition)
        C_UIMgr.CloseCutin()
        self.modules.moduleCatalogInfo:setSceneGo(go)
        if self.pageInited ~= nil and self.currShowPetId then
          self:ShowPetById(true)
        end
        self.modules.moduleCatalogInfo:setSceneBind()
        if self._rootActive == false or not self.gameObject.activeInHierarchy then
          go:SetActive(false)
        end
      end)
      self.topStateDirty = false
    elseif options.topLv == 1 and options.lastTopLv < 1 then
      if self.sceneLoadHandle then
        L_ResPool:destroyGo(self.sceneLoadHandle)
        self.sceneLoadHandle = nil
      end
      if L_CommonUtil.isValid(self.sceneGo) then
        C_GameObject.Destroy(self.sceneGo)
        self.sceneGo = nil
      end
      if self.csharpPage then
        self.csharpPage.needCutback = true
      end
      self.modules.moduleCatalogInfo:removePet()
      self.modules.moduleCatalogInfo:setSceneGo(nil)
      self.topStateDirty = true
    end
  end
end

function page:initCatalog(resetList)
  table.clear(self.data.listCatalog)
  for pid, pConfig in pairs(petTpl.data) do
    if pConfig.iconographyshow and pConfig.iconographyshow == 1 then
      if self._filterKeyDic and self._filterKeyDic[18] then
        local elementType = self._filterKeyDic[18][1] or 0
        local petType = petTpl:getFirstElement(pConfig)
        if petType == elementType then
          table.insert(self.data.listCatalog, {
            petId = pid,
            onClickCb = function(cell)
              self:_onClickCatalog(cell)
            end
          })
        end
      else
        table.insert(self.data.listCatalog, {
          petId = pid,
          onClickCb = function(cell)
            self:_onClickCatalog(cell)
          end
        })
      end
    end
  end
  table.sort(self.data.listCatalog, function(a, b)
    local aTpl = petTpl:getTplById(a.petId)
    local bTpl = petTpl:getTplById(b.petId)
    if aTpl.iconographyNum == bTpl.iconographyNum then
      return a.petId < b.petId
    end
    return aTpl.iconographyNum < bTpl.iconographyNum
  end)
  for i = 1, #self.data.listCatalog do
    self.data.listCatalog[i].idx = i
  end
  if self.currCatalogId == nil and self.currShowPetId then
    for i = 1, #self.data.listCatalog do
      if self.data.listCatalog[i].petId == self.currShowPetId then
        self.currCatalogId = i
        break
      end
    end
  end
  self:OnPetDataTabelSet()
  self:refreshCurPagePet_expand()
  self:refreshPageTabInfo()
  if resetList == nil then
    resetList = true
  end
  if resetList then
    self.bind.tempListBox:clear()
    self.bind.tempListBox:insert_array(self.data.listCatalog)
    self.bind.pos_tempListBox = C_Vector2.zero
  end
end

function page:OnPetDataTabelSet()
  self.petDatas = {}
  local index = 0
  local arrIndex = 1
  self.petDatas[arrIndex] = {}
  for k, v in pairs(self.data.listCatalog) do
    if index == 24 then
      index = 0
      arrIndex = arrIndex + 1
      self.petDatas[arrIndex] = {}
    end
    index = index + 1
    table.insert(self.petDatas[arrIndex], v)
  end
end

function page:refreshTaskRedDot()
  local cell = self.bind.tempListBox:getItemCls(self.data.curListIdx)
  if cell then
    cell:refreshRedDot()
  end
end

function page:_onClickCatalog(cell)
  if cell and cell.bind.idx then
    self:setSelect(cell.bind.idx)
    self:setExpendPetIdWhitPage()
    if self.isExpend then
      self:SetCatalogContentTrans(cell.bind.idx)
      self:onCloseExpand()
    end
  end
end

function page:setSelect(idx, force, noVX)
  if not idx then
    error("PetCatalog: select index is nil")
    return
  end
  if self.data.curListIdx and self.data.curListIdx == idx and not force then
    return
  end
  if self.data.curListIdx and self.data.curListIdx > 0 then
    local oldSelectCell = self.bind.tempListBox:getItemCls(self.data.curListIdx)
    if oldSelectCell then
      oldSelectCell:setSelect(false)
    else
      self.bindComponents.ContentTrans.localPosition = L_Vector3.new(0, self.bindComponents.ContentTrans.localPosition.y, 0)
    end
  end
  local newSelectCell = self.bind.tempListBox:getItemCls(idx)
  if newSelectCell then
    newSelectCell:setSelect(true)
  end
  self.data.curListIdx = idx
  self.currShowPetId = newSelectCell.bind.petId
  self:ShowPetById(noVX)
end

function page:ShowPetById(noVX)
  if self.isMap and self:getUnlockHabitat(self.currShowPetId) then
    self:showMap(noVX)
    self.modules.moduleCommonTab:setSelectTabId(TAB_ID_MAP)
    self:gamepadDisableNavigate()
  else
    self.modules.moduleMapInfo:hideMapChangeVx()
    self:showInfo()
    self:setBlur(false)
    self.modules.moduleCommonTab:setSelectTabId(TAB_ID_INFO)
    self.bindComponents.anim:Stop()
    self.bindComponents.anim:Play("Anim_PetCatalogDetail_switch")
    self:gamepadEnableNavigate()
  end
end

function page:getUnlockHabitat(petId, blockNotice)
  local petCatalogData = L_CatalogStore:getPetCatalogByPetId(petId) or {}
  local taskLevel = petCatalogData.lv or 1
  if taskLevel < L_GameTpl:getGameConstTpl():getData("ICONOGRAPHYLEVEL_UNLOCK_HABITAT", L_Const.GameTplType.int) and not blockNotice then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_habitat_01"))
  end
  return taskLevel >= L_GameTpl:getGameConstTpl():getData("ICONOGRAPHYLEVEL_UNLOCK_HABITAT", L_Const.GameTplType.int)
end

function page:getScreenOffsetMinY()
  local rectTransform = self.bindComponents.screenOffsetMinY
  local position = rectTransform.position
  local sizeDelta = rectTransform.sizeDelta
  local screenPosition = C_CameraManager.uiCamera:WorldToScreenPoint(L_Vector3.new(position.x, position.y, position.z))
  local minY = screenPosition.y + sizeDelta.y / 2
  return minY
end

function page:showMap(noVX)
  self:refreshCatalogInfoActive(false)
  self.bind.mapInfoActive = true
  self.isMap = true
  self.modules.moduleMapInfo:initMap()
  local areaId = AzurWorld.areaManager:GetMapAreaId()
  self.modules.moduleMapInfo:setArea(areaId, noVX)
  self.modules.moduleMapInfo:showPet(self.currShowPetId)
  self.modules.moduleMapInfo.modules.moduleMap:setScreenOffsetMinY(self:getScreenOffsetMinY())
end

function page:showInfo()
  if not self.isExpend then
    self:refreshCatalogInfoActive(true)
    self.bind.mapInfoActive = false
  end
  self.isMap = false
  self.modules.moduleCatalogInfo:showPet(self.currShowPetId, true)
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
  self:initCatalog()
  self:setSelect(1, true)
  if self.isExpend then
    self:initCatalogBox()
  end
end

function page:setBlur(isBlur)
  if self._blurTimer then
    Timer.remove(self._blurTimer)
    self._blurTimer = nil
  end
  if isBlur then
    C_LBlurStack.ClearRenderTexturByInstanceId(self.gameObject:GetInstanceID())
    self._blurTimer = Timer.once(0.15, function()
      if self.bind.mapInfoActive then
        self._blurTimer = nil
        self.bindComponents.blur.enabled = true
      end
    end)
  else
    self.bindComponents.blur.enabled = false
  end
end

function page:refreshCatalogInfoActive(active)
  self.bind.catalogInfoActive = active
  self:refreshRewardBtnActive()
end

function page:refreshRewardBtnActive()
  self.bind.activeBtnTaskReward = self.bind.catalogInfoActive and L_CatalogStore:checkCanGetReward()
end

function page:onEvent_getCatalogReward()
  self:refreshRewardBtnActive()
end

function page:onCatalogScrollToIndex(index)
  self:resetExpandPetListNavigation()
end

function page:resetExpandPetListNavigation()
  if self.bindComponents and self.bindComponents.UINavigationBinding then
    local isExpandArea = C_UIPageAreaStateMachine.instance:IsCurrentArea(self.pageName, GamepadNavigationAreas.ExpandPet)
    if isExpandArea then
      self.bindComponents.UINavigationBinding:ResetCurrentArea()
    end
  end
end

function page:registerGamepadKeyEvent()
  self.onGamepadAreaToInfoAreaHandler = handler(self, self.onGamepadAreaToInfoArea)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, GamepadNavigationAreas.Default, C_InputManager_KeyType.ESubmit, self.onGamepadAreaToInfoAreaHandler)
  self.onDpadLeftHandler = handler(self, self.onDpadLeft)
  self.onDpadRightHandler = handler(self, self.onDpadRight)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, GamepadNavigationAreas.Default, C_InputManager_KeyType.EGamepadUI_DpadLeft, self.onDpadLeftHandler)
  C_UIPageAreaStateMachine.instance:AddKeyListener(self.pageName, GamepadNavigationAreas.Default, C_InputManager_KeyType.EGamepadUI_DpadRight, self.onDpadRightHandler)
end

function page:unregisterGamepadKeyEvent()
  if self.onGamepadAreaToInfoAreaHandler then
    C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, GamepadNavigationAreas.Default, C_InputManager_KeyType.ESubmit, self.onGamepadAreaToInfoAreaHandler)
    self.onGamepadAreaToInfoAreaHandler = nil
  end
  if self.onDpadLeftHandler then
    C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, GamepadNavigationAreas.Default, C_InputManager_KeyType.EGamepadUI_DpadLeft, self.onDpadLeftHandler)
    self.onDpadLeftHandler = nil
  end
  if self.onDpadRightHandler then
    C_UIPageAreaStateMachine.instance:RemoveKeyListener(self.pageName, GamepadNavigationAreas.Default, C_InputManager_KeyType.EGamepadUI_DpadRight, self.onDpadRightHandler)
    self.onDpadRightHandler = nil
  end
end

function page:resetGamepadAreaForTabChange()
  local areaStateMachine = C_UIPageAreaStateMachine.instance
  local isDetailArea = areaStateMachine:IsCurrentArea(self.pageName, GamepadNavigationAreas.DetailInfoAreaElement) or areaStateMachine:IsCurrentArea(self.pageName, GamepadNavigationAreas.DetailInfoAreaLeft) or areaStateMachine:IsCurrentArea(self.pageName, GamepadNavigationAreas.DetailInfoAreaMid) or areaStateMachine:IsCurrentArea(self.pageName, GamepadNavigationAreas.DetailInfoAreaRight)
  if not isDetailArea then
    return
  end
  areaStateMachine:RequireSwitchArea(self.pageName, GamepadNavigationAreas.Default, false, -1, -1, true, false, false)
end

function page:onGamepadAreaToInfoArea()
  if not self.isMap then
    C_UIPageAreaStateMachine.instance:RequireSwitchArea(self.pageName, GamepadNavigationAreas.DetailInfoAreaLeft)
  end
end

function page:gamepadSpecialButton()
  local isSpecial = self.modules.moduleCatalogInfo._isSpecial
  if isSpecial then
    C_UIPageAreaStateMachine.instance:PushArea(self.pageName, GamepadNavigationAreas.SpecialList)
  else
    C_UIPageAreaStateMachine.instance:PopArea(self.pageName, GamepadNavigationAreas.SpecialList)
  end
end

function page:gamepadStarColorButton(active)
  if active then
    C_UIPageAreaStateMachine.instance:PushArea(self.pageName, GamepadNavigationAreas.StarColorList)
  else
    C_UIPageAreaStateMachine.instance:PopArea(self.pageName, GamepadNavigationAreas.StarColorList)
  end
end

function page:switchBottomOnPet3DModel(isRotateGroup)
  if not self.bindComponents.UIInputActionBinding then
    return
  end
  if isRotateGroup then
    self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(GamepadNavigationButtomGroup.PetRotateGroup, GamepadNavigationAreas.DetailInfoAreaMid, true)
  else
    self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(GamepadNavigationButtomGroup.InfoGroup, GamepadNavigationAreas.DetailInfoAreaMid, true)
  end
end

function page:gamepadDisableNavigate()
  local navAction = C_InputManager.GetAction("Navigate")
  if navAction then
    navAction:Disable()
  end
  if self.bindComponents.UIInputActionBinding then
    self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(GamepadNavigationButtomGroup.MapGroup, GamepadNavigationAreas.Default, true)
  end
end

function page:gamepadEnableNavigate()
  local navAction = C_InputManager.GetAction("Navigate")
  if navAction then
    navAction:Enable()
  end
  if self.bindComponents.UIInputActionBinding then
    self.bindComponents.UIInputActionBinding:SetBottomCutsGroupInitName(GamepadNavigationButtomGroup.DefaultGroup, GamepadNavigationAreas.Default, true)
  end
end

function page:onDpadLeft()
  if not self.isMap then
    return
  end
  local go = Unity.EventSystems.EventSystem.current.currentSelectedGameObject
  if not go then
    return
  end
  local sel = go:GetComponent(typeof(CS.UnityEngine.UI.Selectable))
  if not sel then
    return
  end
  local nextSel = sel:FindSelectableOnLeft()
  if nextSel then
    nextSel:Select()
  end
end

function page:onDpadRight()
  if not self.isMap then
    return
  end
  local go = Unity.EventSystems.EventSystem.current.currentSelectedGameObject
  if not go then
    return
  end
  local sel = go:GetComponent(typeof(CS.UnityEngine.UI.Selectable))
  if not sel then
    return
  end
  local nextSel = sel:FindSelectableOnRight()
  if nextSel then
    nextSel:Select()
  end
end

return page
