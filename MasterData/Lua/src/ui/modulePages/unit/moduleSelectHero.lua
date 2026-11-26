local this = class("moduleSelectHero", G_UIModuleBase)
local PageCount = 30
local GamepadAreaName = {
  SelectHero = "SelectHero",
  SelectHeroExpand = "SelectHeroExpand"
}
local BottomGamepadCutsGroupName = {
  SelectHeroWithdraw = "SelectHeroWithdraw",
  SelectHeroReplace = "SelectHeroReplace",
  SelectHeroDeploy = "SelectHeroDeploy"
}
local GamepadModuleName = this.__cname

function this.bind()
  return {
    go_expand = false,
    go_shrink = false,
    go_expandFilter = nil,
    go_shrinkFilter = nil,
    list_hero_shrink = L_Const.ModuleInfo.CellIconUnit,
    module_sortFilter_shrink = L_Const.ModuleInfo.SortFilterModule,
    list_hero_expand = L_Const.ModuleInfo.CellIconUnit,
    go_changePageTab = false,
    go_lastBtn = false,
    go_nextBtn = false,
    list_tab = {
      moduleName = "pages/formation/formationModule/cellQuickFormationPageTab"
    },
    selectId_pageTab = 0,
    module_sortFilter_expand = L_Const.ModuleInfo.SortFilterModule,
    module_switchName = {
      moduleName = "modulePages/moduleSwitchName"
    }
  }
end

function this.methods()
  return {
    onClick_viewDetail = function(self)
    end,
    onClick_lastPage = function(self)
      self:changePageIndex(-1)
    end,
    onClick_nextPage = function(self)
      self:changePageIndex(1)
    end,
    onClick_shrink = function(self)
      if self._isPlayingVFX then
        return
      end
      C_AudioManager.Play("Play_SFX_System_UI_General_Halfscreen_Close")
      self:playShrinkVFX()
      self:refreshContent()
    end,
    onClick_expand = function(self)
      if self._isPlayingVFX then
        return
      end
      C_AudioManager.Play("Play_SFX_System_UI_General_Halfscreen_Open")
      self:playExpandVFX()
      self:refreshContent()
    end,
    onClick_closeExpand = function(self)
      if self._isPlayingVFX then
        return
      end
      self:playShrinkVFX()
      self:refreshContent()
    end,
    onClick_btnBg = function(self)
      self:escHandle()
    end,
    onClick_detail = function(self)
      local posData = L_FormationManager:getFormationPosData(L_FormationManager:getRuntimeFormationType(), L_FormationManager:getRuntimeFormationIndex())
      local heroGuid = posData[L_FormationManager:getFocusIndex()]
      if math.isEmpty(heroGuid) then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("residual_code_moduleselecthero_01"))
        return
      end
      self:onNotifyGotoHeroDetail()
      L_UI:open("pageHero", {
        heroId = heroGuid,
        pageType = L_Const.heroPageType.DetailMode,
        clearStackOnGoToNextStack = false,
        callBack = function()
          Timer.once(0.2, function()
            if self.isBind and self.methods then
              self.methods.onClick_expand(self)
            end
          end)
        end
      })
    end
  }
end

function this:open()
  self._selectHeroHandler = handler(self, self.selectHero)
  self._selectCellHandler = handler(self, self.onSelectCell)
  self._gamepadCutsArgs = CS.Lens.Gameplay.UI.BottomGamepadCutsEventArgs()
  self._gamepadCutsArgs.isLuaEvent = true
  self._gamepadCutsArgs.luaTable = {}
  C_InputManager.SetGamepadUIInputMap("moduleSelectHero", true)
  L_ShortCutManager:registerShortCut("moduleSelectHero", C_InputManager_KeyType.EGamepadUI_Square, function()
    self:onGamepadSquare()
  end)
  L_ShortCutManager:registerShortCut("moduleSelectHero", C_InputManager_KeyType.EGamepadUI_R3, function()
    self:onGamepadR3()
  end)
end

function this:close(options)
  L_TimerManager:clearTimer(self)
  C_InputManager.SetGamepadUIInputMap("moduleSelectPet", false)
  L_ShortCutManager:unregisterShortCut("moduleSelectHero", C_InputManager_KeyType.EGamepadUI_Square)
  L_ShortCutManager:unregisterShortCut("moduleSelectHero", C_InputManager_KeyType.EGamepadUI_R3)
end

function this:initModule(param)
  self._param = param
  self._switchNameKey = "moduleSelectHero"
  self.showNameReplaceLevel = false
  self:initSortFilterModule()
  self.bind.go_shrink = false
  self:pushGamepadArea(GamepadAreaName.SelectHero)
  self:playShrinkVFX()
  self:initHeroList()
  self:refreshContent()
  self:initSwitchNameModule()
end

function this:initSwitchNameModule()
  self.modules.module_switchName:initModule(self._switchNameKey, handler(self, this.changeShowNameReplaceLevel))
end

function this:initSortFilterModule()
  if L_FormationManager:getRuntimeFormationIndex() ~= nil and self._lastEditFormationIndex == L_FormationManager:getRuntimeFormationIndex() then
    return
  end
  self._lastEditFormationIndex = L_FormationManager:getRuntimeFormationIndex()
  self._sortFilter = L_SortFilterManager:createSortFilter(self._param.systemId, function()
    self._heroPageIndex = 1
    self:initHeroList()
    self:refreshContent()
    if self.selectList ~= nil then
      self:setListSelect(self.selectList)
    end
  end, function()
    self._heroPageIndex = 1
    self:initHeroList()
    self:refreshContent()
  end)
end

function this:toBind(uiBinding)
  self.super.toBind(self, uiBinding)
  if self._sortFilter then
    if self._isExpand then
      if self.modules.module_sortFilter_expand then
        self._sortFilter:bindModule(self.modules.module_sortFilter_expand)
      end
    elseif self.modules.module_sortFilter_shrink then
      self._sortFilter:bindModule(self.modules.module_sortFilter_shrink)
    end
  end
end

function this:refreshContent()
  if self._isExpand then
    if self.modules.module_sortFilter_expand ~= nil then
      self._sortFilter:bindModule(self.modules.module_sortFilter_expand)
    end
    self:refreshCurPageHero_expand()
    self:refreshPageTabInfo(true)
  else
    if self.modules.module_sortFilter_shrink ~= nil then
      self._sortFilter:bindModule(self.modules.module_sortFilter_shrink)
    end
    self:refreshCurPageHero_shrink()
  end
end

function this:initHeroList()
  local allHero = L_HeroStore:getAllHero()
  self._heroTotalDataList = {}
  for i, v in pairs(allHero) do
    local data = {
      itemType = L_Const.resType.hero,
      itemId = L_HeroStore:getHeroConfigId(v),
      guid = L_HeroStore:getHeroGuid(v)
    }
    table.insert(self._heroTotalDataList, data)
  end
  self._sortFilter:sortFilterList(self._heroTotalDataList)
end

function this:changePageIndex(delta)
  self._heroPageIndex = math.clamp(self._heroPageIndex + delta, 1, self._heroTotalPageNum)
  self:refreshCurPageHero_expand()
  self:refreshPageTabInfo()
end

function this:changeShowNameReplaceLevel(showFlag)
  self.showNameReplaceLevel = showFlag
  if self._isExpand then
    for i, cell in pairs(self.modules.list_hero_expand) do
      cell.bind.showNameReplaceLevel = showFlag
      cell:refresh()
    end
  else
    for i, cell in pairs(self.modules.list_hero_shrink) do
      cell.bind.showNameReplaceLevel = showFlag
      cell:refresh()
    end
  end
end

function this:refreshCurPageHero_expand()
  self:moveToPage()
  self._heroPageIndex = self._heroPageIndex or 1
  local curPageData = {}
  for i = (self._heroPageIndex - 1) * PageCount + 1, self._heroPageIndex * PageCount do
    if not self._heroTotalDataList[i] then
      break
    end
    local guid = self._heroTotalDataList[i].guid
    local hp = L_FormationManager:getFormationHeroHp(guid)
    table.insert(curPageData, {
      itemType = L_Const.resType.hero,
      itemId = self._heroTotalDataList[i].itemId,
      guid = guid,
      callback = self._selectHeroHandler,
      die = not self._param.ignoreState and hp <= 0 or false,
      systemId = self._param.systemId,
      showNameReplaceLevel = self.showNameReplaceLevel
    })
  end
  if #self.bind.list_hero_expand == #curPageData then
    for i, v in pairs(curPageData) do
      self.bind.list_hero_expand:change(i, v)
    end
  else
    self.bind.list_hero_expand:clear()
    self.bind.list_hero_expand:insert_array(curPageData)
  end
  if 0 < #self.bind.list_hero_expand then
    local navigation = self.bindComponents.UINavigationBinding
    if navigation then
      navigation:ResetCurrentArea()
    end
  end
end

function this:refreshCurPageHero_shrink()
  local temp = {}
  for i, v in ipairs(self._heroTotalDataList) do
    local guid = v.guid
    local isMask = self:getisHeroInScene(guid)
    local hp = L_FormationManager:getFormationHeroHp(guid)
    table.insert(temp, {
      index = i,
      itemType = L_Const.resType.hero,
      itemId = v.itemId,
      guid = guid,
      activeAdd = isMask,
      callback = self._selectHeroHandler,
      die = not self._param.ignoreState and hp <= 0 or false,
      systemId = self._param.systemId,
      showNameReplaceLevel = self.showNameReplaceLevel,
      selectCallback = self._selectCellHandler
    })
  end
  if #self.bind.list_hero_shrink == #temp then
    for i, v in pairs(temp) do
      self.bind.list_hero_shrink:change(i, v)
    end
  else
    self.bind.list_hero_shrink:clear()
    self.bind.list_hero_shrink:insert_array(temp)
  end
  if #self.bind.list_hero_shrink == 0 then
    self._selectedIndex = nil
  else
    if self._selectedIndex == nil or self._selectedIndex > #self.bind.list_hero_shrink then
      self._selectedIndex = 1
    end
    self:refreshBottomGamepadCuts()
  end
end

function this:getisHeroInScene(guid)
  if L_FormationManager.runtimeData == nil then
    return false
  end
  local posData = L_FormationManager:getFormationPosData(L_FormationManager:getRuntimeFormationType(), L_FormationManager:getRuntimeFormationIndex())
  for index = 1, L_FormationConst.FormationPosNum do
    local heroId = posData[index]
    if guid == heroId then
      return true
    end
  end
  return false
end

function this:refreshPageTabInfo(isInit)
  local totalPage, curPage
  totalPage = math.ceil(#self._heroTotalDataList / PageCount)
  curPage = self._heroPageIndex
  local needShowTab = 1 < totalPage
  self.bind.go_changePageTab = needShowTab
  if needShowTab then
    self.bind.go_lastBtn = 1 < curPage
    self.bind.go_nextBtn = totalPage > curPage
    if isInit then
      local temp = {}
      for i = 1, totalPage do
        table.insert(temp, {id_tabItem = i})
      end
      self.bind.list_tab:clear()
      self.bind.list_tab:insert_array(temp)
    end
    self.bind.selectId_pageTab = curPage
  end
end

function this:selectHero(cell)
  self:emit("onClick_selectHero", cell.bind.guid, function()
    local isIn = self:getisHeroInScene(cell.bind.guid)
    self.selectId = cell.bind.guid
    cell.bind.activeAdd = isIn
  end)
  if self.bind.onClickSelectHero then
    self.bind:onClickSelectHero(cell.bind.guid, function()
      local isIn = self:getisHeroInScene(cell.bind.guid)
      self.selectId = cell.bind.guid
      cell.bind.activeAdd = isIn
      self:refreshBottomGamepadCuts()
    end)
  end
end

function this:moveToPage()
  if math.isEmpty(self._moveToId) then
    return
  end
  for i, v in ipairs(self._heroTotalDataList) do
    if v.guid == self._moveToId then
      self._heroPageIndex = math.ceil(i / PageCount)
      break
    end
  end
  self._moveToId = nil
end

function this:escHandle()
  if self._isPlayingVFX then
    return true
  end
  if self._isExpand then
    self:playShrinkVFX()
    self:refreshContent()
    return true
  end
  self:popGamepadArea(GamepadAreaName.SelectHero)
end

function this:playExpandVFX()
  if not self.isBind then
    return
  end
  if self.bindComponents.ani_moduleSelectHero then
    self.bindComponents.ani_moduleSelectHero:SetBool("Expand", true)
  end
  self.bind.go_expand = true
  self.bind.go_expandFilter = true
  self.bind.go_shrinkFilter = false
  self._isExpand = true
  self._isPlayingVFX = true
  self:onSelectHeroExpandModuleExpand()
  L_TimerManager:newOrResetTimer(self, "playExpandVFX", function()
    if self.isBind then
      self._isPlayingVFX = false
      self.bind.go_shrink = false
      self.bind.list_hero_shrink:clear()
    end
  end, 0.17)
end

function this:playShrinkVFX()
  if not self.isBind then
    return
  end
  self.bind.go_shrink = true
  self._isExpand = false
  self.bind.go_expandFilter = false
  self.bind.go_shrinkFilter = true
  if L_CommonUtil.isValid(self.bindComponents.ani_moduleSelectHero) then
    self.bindComponents.ani_moduleSelectHero:SetBool("Expand", false)
  end
  self._isPlayingVFX = true
  self:onSelectHeroExpandModuleShrink()
  L_TimerManager:newOrResetTimer(self, "playShrinkVFX", function()
    if self.isBind then
      self.bind.go_expand = false
      self._isPlayingVFX = false
      self.bind.list_hero_expand:clear()
    end
  end, 0.17)
end

function this:playShowVFX()
  if self.bindComponents.ani_moduleSelectHero then
    self.bindComponents.ani_moduleSelectHero:Play("Show")
  end
end

function this:playHideVFX()
  if not self.isBind then
    return
  end
  if self.bindComponents.ani_moduleSelectHero then
    self.bindComponents.ani_moduleSelectHero:Play("Hide")
  end
  L_TimerManager:newOrResetTimer(self, "playHideVFX", function()
    if self.bind.onVFXPlayHideCb then
      self.bind:onVFXPlayHideCb()
    end
    self:emit("onVFXPlay_hide")
  end, 0.17)
end

function this:setListSelect(selectDic)
  selectDic = selectDic or {}
  self.selectList = selectDic
  for i, v in pairs(self.modules.list_hero_shrink) do
    local cell = v
    local petParams = selectDic[cell.bind.guid]
    cell:setSelectState((petParams and petParams.isSelect) == true)
    cell:setPosIndex(petParams and petParams.index)
  end
  for i, v in pairs(self.modules.list_hero_expand) do
    local cell = v
    local petParams = selectDic[cell.bind.guid]
    cell:setSelectState((petParams and petParams.isSelect) == true)
    cell:setPosIndex(petParams and petParams.index)
  end
end

function this:onGamepadSquare()
  if self:isCurrentGamepadArea(GamepadAreaName.SelectHero) and self.bind.onGamepadGotoEditPet then
    self.bind.onGamepadGotoEditPet()
  end
end

function this:onGamepadR3()
  if self:isCurrentGamepadArea(GamepadAreaName.SelectHero) then
    local editStatus = L_FormationManager:getEditStatus()
    if editStatus == L_FormationConst.FormationEditStatus.EditHero then
      local runtimeFormationType = L_FormationManager:getRuntimeFormationType()
      local runtimeFormationIndex = L_FormationManager:getRuntimeFormationIndex()
      local posData = L_FormationStore:getFormationPosData(runtimeFormationType, runtimeFormationIndex)
      local heroId = posData[L_FormationManager:getFocusIndex()]
      if not math.isEmpty(heroId) then
        L_UI:open("pageHero", {
          heroId = heroId,
          pageType = L_Const.heroPageType.DetailMode,
          clearStackOnGoToNextStack = true
        })
      end
    end
  end
end

function this:onNotifyGotoHeroDetail()
  self:popGamepadArea(GamepadAreaName.SelectHeroExpand)
end

function this:onSelectHeroExpandModuleExpand()
  self:pushGamepadArea(GamepadAreaName.SelectHeroExpand)
end

function this:onSelectHeroExpandModuleShrink()
  self:popGamepadArea(GamepadAreaName.SelectHeroExpand)
end

function this:onSelectCell(cell)
  self._selectedIndex = cell.bind.index
  self:emit("onSelect_selectHero", cell.bind.guid)
  self:refreshBottomGamepadCuts()
end

function this:refreshBottomGamepadCuts()
  if L_FormationManager.runtimeData == nil then
    return
  end
  local cell = self.bind.list_hero_shrink:getItemCls(self._selectedIndex)
  if not cell then
    return
  end
  local heroId = cell.bind.guid
  local posData = L_FormationStore:getFormationPosData(L_FormationManager:getRuntimeFormationType(), L_FormationManager:getRuntimeFormationIndex())
  local currentId = posData[L_FormationManager:getFocusIndex()]
  if currentId == nil or currentId == 0 then
    self:changeBottomGamepadCuts(GamepadModuleName, BottomGamepadCutsGroupName.SelectHeroDeploy)
  elseif currentId == heroId then
    self:changeBottomGamepadCuts(GamepadModuleName, BottomGamepadCutsGroupName.SelectHeroWithdraw)
  else
    self:changeBottomGamepadCuts(GamepadModuleName, BottomGamepadCutsGroupName.SelectHeroReplace)
  end
end

function this:pushGamepadArea(areaName)
  CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance:PushArea("pageFormationMain", areaName)
end

function this:changeGamepadArea(areaName)
  CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance:ReplaceArea("pageFormationMain", areaName)
end

function this:popGamepadArea(areaName)
  if areaName then
    local state = CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance.CurrentState
    if not state or state.pageName ~= "pageFormationMain" or state.areaName ~= areaName then
      return
    end
  end
  CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance:Pop()
end

function this:isCurrentGamepadArea(areaName)
  local state = CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance.CurrentState
  if not (state and state.pageName and state.areaName) or state.pageName ~= "pageFormationMain" then
    return false
  end
  return true
end

function this:changeBottomGamepadCuts(ownerName, groupName)
  self._gamepadCutsArgs.luaTable.moduleOrPageName = ownerName
  self._gamepadCutsArgs.luaTable.changeGroupName = groupName
  C_ExternalManager.DispatchEvent(C_EExternalEventType.BottomGamepadCutsGroupChange, self._gamepadCutsArgs)
end

return this
