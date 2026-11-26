local this = class("pagePetDecryptEditRoulette", G_UIPageBase)
local _petTpl = L_GameTpl:getPetTpl()
local _homeBlockTpl = L_GameTpl:getHomeBlockTpl()
local INPUT_AREA_LEFT = "LeftArea"
local INPUT_AREA_RIGHT = "RightArea"
local L_GroupName = {
  uninst = "RightAreaBottom1",
  choose = "RightAreaBottom2"
}

function this.bind()
  return {
    scrollList_pet = {
      moduleName = "pages/petDecryptRoulette/cellEditDecrypt"
    },
    module_sortFilter = L_Const.ModuleInfo.SortFilterModule,
    module_petDecryptRoulette = {
      moduleName = "pages/petDecryptRoulette/modulePetDecryptRoulette"
    },
    active_petContent = false,
    active_emptyTips = false
  }
end

function this.methods()
  return {
    onClick_autoEquip = function(self)
      self:onBtnAutoSet()
    end,
    onClick_close = function(self)
      self:playAnimation(false)
    end
  }
end

function this:preOpen(options)
  options = options or {}
  self._callback = options.callback
end

function this:open(options)
  L_QuickRouletteStore:listenCallFunc(L_QuickRouletteStore.event.refreshPetPuzzleRouletteInfo, self.onEvent_refreshPetPuzzleRouletteInfo, self)
  self.onEvent_homeHubRefreshSync = self.onEvent_homeHubRefreshSync or handler(self, self.homeHubRefresh)
  C_HomeStoreEvent.instance:Listen(C_EHomeStoreEvent.HomeHubRefresh, self.onEvent_homeHubRefreshSync)
  self:initPage()
end

function this:initPage()
  self.selectIndex = self:getDefaultRouletteSelectIndex()
  self:initSortFilterModule()
  self:updatePetList()
  self:refreshPetRouletteInfo()
  self:playAnimation(true)
end

function this:initSortFilterModule()
  local function callback()
    self:updatePetList()
  end
  
  self._petSortFilter = self._petSortFilter or L_SortFilterManager:createSortFilter(L_SystemConst.enum.petPuzzleRoulette, nil, callback)
  self._petSortFilter:bindModule(self.modules.module_sortFilter)
end

function this:updatePetList()
  self:getPetData()
  self:insertArrayDataList()
end

function this:getPetData()
  self._dataList = self:getPetDataList()
  self:sortData()
end

function this:getPetDataList()
  local tmp = {}
  local pet = L_PetStore:getPetList()
  for _, v in pairs(pet) do
    local cell = {
      guid = v.guid,
      itemType = L_Const.resType.pet,
      itemId = v:petCfgId()
    }
    table.insert(tmp, cell)
  end
  self._petSortFilter:sortFilterList(tmp)
  return tmp
end

function this:sortData()
  table.sort(self._dataList, function(a, b)
    local indexA = L_QuickRouletteStore:checkInRoulette(L_Const.quickRouletteType.petPuzzle, a.guid)
    local indexB = L_QuickRouletteStore:checkInRoulette(L_Const.quickRouletteType.petPuzzle, b.guid)
    local PetCfgA = _petTpl:getTplById(a.itemId)
    local petCfgB = _petTpl:getTplById(b.itemId)
    local weightA = 10000 * (0 < indexA and 1 or 0) + (10 - indexA) * 100 + (10 - _petTpl:getFirstElement(PetCfgA))
    local weightB = 10000 * (0 < indexB and 1 or 0) + (10 - indexB) * 100 + (10 - _petTpl:getFirstElement(petCfgB))
    if weightA == weightB then
      if a.itemId == b.itemId then
        return a.guid < b.guid
      end
      return a.itemId < b.itemId
    end
    return weightA > weightB
  end)
end

function this:insertArrayDataList()
  local tmp = {}
  
  local function onClick_select(cell)
    if self.selectIndex <= 0 then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_pet_puzzla_roulette02"))
      return
    end
    local gameplayStatus = L_Const.PetState.PET_NORMAL
    local pet = L_PetStore:getPetItem(cell.bind.guid)
    if pet then
      gameplayStatus = pet:getGameplayStatus()
    end
    if gameplayStatus == L_Const.PetState.PET_WORKING or gameplayStatus == L_Const.PetState.PET_RESTING or gameplayStatus == L_Const.PetState.PET_HUB then
      L_GameUtil.showCommonTip({
        txtContent = L_WordsTpl:getValue("notice_pet_puzzla_roulette03"),
        confirmCallback = function()
          if pet.work_status == L_Const.PetStationedWorkStatusType.PSWST_RANCH_WORK then
            local blockId = pet.work_build
            if math.isEmpty(blockId) then
              blockId = _homeBlockTpl:getId(_homeBlockTpl:getBlockTypeList(L_HomeConst.blockType.RANCH)[1])
            end
            local ranchData = C_HomeManager:GetHomeStore():GetRanchData(blockId)
            local slot = ranchData and ranchData:GetSlotByGuid(cell.bind.guid) or 0
            local harvestGuid = ranchData and ranchData.harvestPetGuid or 0
            if 0 < slot then
              C_HomeManager:GetHomeStore():ReqSetProductPet(blockId, slot, cell.bind.guid, function(errorCode)
                if errorCode ~= 0 then
                  return
                end
                self:refreshLeaveInfo(self.selectIndex, cell.bind.guid)
              end)
            elseif harvestGuid == cell.bind.guid then
              local csPetData = L_PetStore:getCsPetData(cell.bind.guid)
              local outHub = csPetData and (csPetData:GetIsInHomeHub() or csPetData:GetIsStationLock()) or false
              local isLocked = csPetData and csPetData:GetIsStationLock() or false
              
              local function reqCancelGatherPet(canRetry)
                C_HomeManager:GetHomeStore():ReqSetGatherPet(blockId, cell.bind.guid, function(errorCode)
                  if errorCode ~= 0 then
                    return
                  end
                  local latestPet = L_PetStore:getPetItem(cell.bind.guid)
                  if canRetry and latestPet and latestPet.work_status == L_Const.PetStationedWorkStatusType.PSWST_RANCH_WORK then
                    reqCancelGatherPet(false)
                    return
                  end
                  self:refreshLeaveInfo(self.selectIndex, cell.bind.guid)
                end, outHub)
              end
              
              reqCancelGatherPet(not isLocked)
            end
            return
          else
            L_HomeStore:reqPetExitHomeHub(cell.bind.guid, function(errorCode)
              if errorCode ~= 0 then
                return
              end
              self:refreshLeaveInfo(self.selectIndex, cell.bind.guid)
            end)
          end
        end
      })
      return
    end
    local rouletteInfo = L_QuickRouletteStore:getRouletteInfoByType(L_Const.quickRouletteType.petPuzzle)
    local nowIndex = L_QuickRouletteStore:checkInRoulette(L_Const.quickRouletteType.petPuzzle, cell.bind.guid)
    if 0 < nowIndex then
      rouletteInfo[nowIndex] = 0
    end
    rouletteInfo[self.selectIndex] = cell.bind.guid
    L_QuickRouletteStore:req_SaveRouletteInfo(L_Const.quickRouletteType.petPuzzle, rouletteInfo)
  end
  
  for index, v in ipairs(self._dataList or {}) do
    table.insert(tmp, {
      guid = v.guid,
      index = index,
      cbk = onClick_select,
      selected = L_QuickRouletteStore:checkInRoulette(L_Const.quickRouletteType.petPuzzle, v.guid) > 0
    })
  end
  self.bind.scrollList_pet:clear()
  self.bind.scrollList_pet:insert_array(tmp)
  self.bind.active_emptyTips = #tmp <= 0
  self.bind.active_petContent = 0 < #tmp
end

function this:refreshLeaveInfo(selectIndex, leaveGuid)
  local rouletteInfo = L_QuickRouletteStore:getRouletteInfoByType(L_Const.quickRouletteType.petPuzzle)
  local nowIndex = L_QuickRouletteStore:checkInRoulette(L_Const.quickRouletteType.petPuzzle, leaveGuid)
  if 0 < nowIndex then
    rouletteInfo[nowIndex] = 0
  end
  rouletteInfo[selectIndex] = leaveGuid
  L_QuickRouletteStore:req_SaveRouletteInfo(L_Const.quickRouletteType.petPuzzle, rouletteInfo)
end

function this:getDefaultRouletteSelectIndex()
  local index = self.selectIndex and self.selectIndex > 0 and self.selectIndex or 1
  local bFind = false
  local rouletteInfo = L_QuickRouletteStore:getRouletteInfoByType(L_Const.quickRouletteType.petPuzzle)
  for i = index, #rouletteInfo do
    if rouletteInfo[i] <= 0 then
      index = i
      bFind = true
      break
    end
  end
  if not bFind then
    for i = 1, index - 1 do
      if rouletteInfo[i] <= 0 then
        index = i
        break
      end
    end
  end
  if 0 < rouletteInfo[index] then
    return -1
  end
  return index
end

function this:homeHubRefresh(eventId, leave)
  if leave then
    local leavePets = leave:GetObject(0)
    local needRefresh = false
    for i, guid in pairs(leavePets) do
      local rouletteInfo = L_QuickRouletteStore:getRouletteInfoByType(L_Const.quickRouletteType.petPuzzle)
      local nowIndex = L_QuickRouletteStore:checkInRoulette(L_Const.quickRouletteType.petPuzzle, guid)
      if nowIndex <= 0 then
        rouletteInfo[self.selectIndex] = guid
        L_QuickRouletteStore:req_SaveRouletteInfo(L_Const.quickRouletteType.petPuzzle, rouletteInfo)
      else
        needRefresh = true
      end
    end
    if needRefresh then
      self:onEvent_refreshPetPuzzleRouletteInfo()
    end
  end
end

function this:refreshPetRouletteInfo()
  local rouletteInfo = L_QuickRouletteStore:getRouletteInfoByType(L_Const.quickRouletteType.petPuzzle)
  local data = {}
  
  local function refreshBottomGamepadCuts(cell, groupName)
    local args = CS.Lens.Gameplay.UI.BottomGamepadCutsEventArgs()
    args.isLuaEvent = true
    args.luaTable = {
      moduleOrPageName = "pagePetDecryptEditRoulette",
      changeGroupName = groupName
    }
    C_ExternalManager.DispatchEvent(C_EExternalEventType.BottomGamepadCutsGroupChange, args)
  end
  
  local function onClick_select(cell)
    if cell.bind.guid > 0 then
      rouletteInfo[cell.bind.index] = 0
      self.selectIndex = cell.bind.index
      L_QuickRouletteStore:req_SaveRouletteInfo(L_Const.quickRouletteType.petPuzzle, rouletteInfo)
      refreshBottomGamepadCuts(cell, L_GroupName.choose)
      self:returnToPetListNavigation()
      return
    end
    self.selectIndex = cell.bind.index
    self:setPetRouletteListActive(self.selectIndex)
    self:returnToPetListNavigation()
  end
  
  local function onSelect_select(cell)
    local isEmpty = cell.bind.active_none
    local groupName = isEmpty and L_GroupName.choose or L_GroupName.uninst
    refreshBottomGamepadCuts(cell, groupName)
  end
  
  for index, guid in ipairs(rouletteInfo) do
    table.insert(data, {
      guid = guid,
      index = index,
      cbk = onClick_select,
      onBtnSelect = onSelect_select
    })
  end
  local modulePetDecryptRoulette = self.modules.module_petDecryptRoulette
  modulePetDecryptRoulette:refreshPetData(data)
  self:setPetRouletteListActive(self.selectIndex)
end

function this:returnToPetListNavigation(restoreCurrentArea)
  if not C_InputManager.IsEnableGamePad then
    return
  end
  local areaStateMachine = C_UIPageAreaStateMachine.instance
  local isLeftArea = areaStateMachine:IsCurrentArea(self.pageName, INPUT_AREA_LEFT)
  if not areaStateMachine:IsCurrentArea(self.pageName, INPUT_AREA_RIGHT) and (not restoreCurrentArea or not isLeftArea) then
    return
  end
  if #self.bind.scrollList_pet == 0 then
    return
  end
  self.bindComponents.scrollList_pet:FocusItemIndex(0, true, true)
  areaStateMachine:ClearPrevSelectable(self.pageName, INPUT_AREA_LEFT)
  if isLeftArea then
    self.csharpPage.navigationBinding:ResetCurrentArea(0, 0)
  else
    areaStateMachine:RequireSwitchArea(self.pageName, INPUT_AREA_LEFT, true, 0, 0)
  end
end

function this:setPetRouletteListActive(selectIndex)
  local modulePetDecryptRoulette = self.modules.module_petDecryptRoulette
  modulePetDecryptRoulette:setPetRouletteActive(selectIndex)
end

function this:onEvent_refreshPetPuzzleRouletteInfo()
  local restoreFirstPet = false
  local areaStateMachine = C_UIPageAreaStateMachine.instance
  local eventSystem = CS.UnityEngine.EventSystems.EventSystem.current
  if C_InputManager.IsEnableGamePad and areaStateMachine:IsCurrentArea(self.pageName, INPUT_AREA_LEFT) and eventSystem then
    local selected = eventSystem.currentSelectedGameObject
    local cells = self.bindComponents.scrollList_pet.usingCells
    for index = 0, cells.Count - 1 do
      local cell = cells[index]
      if cell and cell.id == 0 and selected and selected.transform:IsChildOf(cell.transform) then
        restoreFirstPet = true
        break
      end
    end
  end
  self.selectIndex = self:getDefaultRouletteSelectIndex()
  self:updatePetList()
  self:refreshPetRouletteInfo()
  if restoreFirstPet then
    self:returnToPetListNavigation(true)
  end
end

function this:checkPetBusy(pet)
  local gameplayStatus = L_Const.PetState.PET_NORMAL
  gameplayStatus = pet:getGameplayStatus()
  return gameplayStatus == L_Const.PetState.PET_WORKING or gameplayStatus == L_Const.PetState.PET_RESTING or gameplayStatus == L_Const.PetState.PET_HUB
end

function this:getAutoSetData()
  local tmp = {}
  local result = {}
  for i = 1, 9 do
    table.insert(tmp, 0)
  end
  local mainTmp = {}
  local viceTmp = {}
  local pet = L_PetStore:getPetList()
  for _, v in pairs(pet) do
    if not self:checkPetBusy(v) then
      local element = _petTpl:getElement(_petTpl:getTplById(v:petCfgId()))
      if not mainTmp[element[1]] then
        mainTmp[element[1]] = {}
      end
      table.insert(mainTmp[element[1]], {
        guid = v.guid,
        lv = v:petLv(),
        score = v:getPetGrade()
      })
      for i = 2, #element do
        if not viceTmp[element[i]] then
          viceTmp[element[i]] = {}
        end
        table.insert(viceTmp[element[i]], {
          guid = v.guid,
          lv = v:petLv(),
          score = v:getPetGrade()
        })
      end
    end
  end
  for elementId, v in pairs(mainTmp) do
    table.sort(v, function(a, b)
      local weightA = a.lv * 1000000 + a.score
      local weightB = b.lv * 1000000 + b.score
      if weightA == weightB then
        return a.guid < b.guid
      end
      return weightA > weightB
    end)
  end
  for elementId, v in pairs(viceTmp) do
    table.sort(v, function(a, b)
      local weightA = a.lv * 1000000 + a.score
      local weightB = b.lv * 1000000 + b.score
      if weightA == weightB then
        return a.guid < b.guid
      end
      return weightA > weightB
    end)
  end
  for i = 1, 9 do
    if mainTmp[i] and tmp[i] == 0 then
      for _, v in ipairs(mainTmp[i]) do
        tmp[i] = v.guid
        table.insert(result, v.guid)
        break
      end
    end
  end
  for i = 1, 9 do
    if tmp[i] == 0 and viceTmp[i] then
      for _, v in ipairs(viceTmp[i]) do
        local bUsed = false
        for i = 1, 9 do
          if tmp[i] == v.guid then
            bUsed = true
            break
          end
        end
        if not bUsed then
          tmp[i] = v.guid
          table.insert(result, v.guid)
          break
        end
      end
    end
  end
  for i = 1, 9 do
    if tmp[i] == 0 and mainTmp[i] then
      for _, v in ipairs(mainTmp[i]) do
        local bUsed = false
        for i = 1, 9 do
          if tmp[i] == v.guid then
            bUsed = true
            break
          end
        end
        if not bUsed then
          tmp[i] = v.guid
          table.insert(result, v.guid)
          break
        end
      end
    end
  end
  for i = 1, 9 do
    if tmp[i] == 0 and viceTmp[i] then
      for _, v in ipairs(viceTmp[i]) do
        local bUsed = false
        for i = 1, 9 do
          if tmp[i] == v.guid then
            bUsed = true
            break
          end
        end
        if not bUsed then
          tmp[i] = v.guid
          table.insert(result, v.guid)
          break
        end
      end
    end
  end
  for i = 1, 9 do
    result[i] = result[i] or 0
  end
  return result
end

function this:onBtnAutoSet()
  local tmp = self:getAutoSetData()
  L_QuickRouletteStore:req_SaveRouletteInfo(L_Const.quickRouletteType.petPuzzle, tmp, nil, function()
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_pet_puzzla_roulette04"))
  end)
end

function this:close()
  L_QuickRouletteStore:unListenCallFunc(L_QuickRouletteStore.event.refreshPetPuzzleRouletteInfo, self.onEvent_refreshPetPuzzleRouletteInfo, self)
  C_HomeStoreEvent.instance:Cancel(C_EHomeStoreEvent.HomeHubRefresh, self.onEvent_homeHubRefreshSync)
  if self._callback then
    self._callback()
    self._callback = nil
  end
end

function this:playAnimation(isIn)
  if not self.isBind or not self.bindComponents.anim_commonEditRoulette then
    return
  end
  local inStr = "in"
  if not isIn then
    inStr = "out"
    L_TimerManager:newOrResetTimer(self, "editroulette_out", function()
      L_UI:close("pagePetDecryptEditRoulette")
    end, 0.15)
  end
  local mobileStr = ""
  self.bindComponents.anim_commonEditRoulette:Play(string.format("anim_common_editroulette_%s", inStr .. mobileStr))
end

return this
