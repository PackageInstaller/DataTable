local this = class("pageMountEditRoulette", G_UIPageBase)
local _petTpl = L_GameTpl:getPetTpl()
local _mountTpl = L_GameTpl:getMountTpl()
local columnNum = 5
local minLineNum = 3
local NAV_AREA_MountGrid = "Default"
local NAV_AREA_FilterBar = "FilterBar"
local BOTTOM_GROUP_CAN_ADD = "OnMountGridCanAdd"
local BOTTOM_GROUP_CAN_ADD_VEHICLE = "OnMountGridCanAddVehicle"
local BOTTOM_GROUP_NO_ADD = "OnMountGridNoAdd"
local BOTTOM_GROUP_ON_FILTER_BAR = "OnFilterBar"
local ROULETTE_MAX_COUNT = 8

function this.bind()
  return {
    go_empty = false,
    scrollList_mount = {
      moduleName = "pages/mount/cellEditMount"
    },
    module_mountRoulette = {
      moduleName = "pages/mount/moduleMountRoulette"
    },
    module_sortFilter = L_Const.ModuleInfo.SortFilterModule,
    moduleTabList = {
      moduleName = "pages/common/modules/moduleCommonTab"
    },
    txt_edit_tip = "",
    txt_empty_tip = "",
    txt_remove = ""
  }
end

function this.methods()
  return {
    onClick_close = function(self)
      self:playAnimation(false)
    end,
    onClick_bgClose = function(self)
      self:playAnimation(false)
    end,
    scrollList_mount = {
      onClick_select = function(self, bind)
        L_AudioUtil.playSound("Play_SFX_System_UI_QiboHouse_Select")
        local isUnlockRiding, itemId = L_MountManager:getIsMountUnlock(bind.guid)
        if not isUnlockRiding then
          local configTpl = L_ItemTplManager:getMountSaddleItem(itemId)
          L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("petsaddle_no_saddles", {
            name = configTpl.name
          }))
          L_UI:open("pageMountRidingInfo", {
            petId = bind.guid
          })
          return
        end
        L_MountManager:reqSetMountRoulettePos(bind.guid, self._selectIndex, self.curMountType, function()
          if self.curMountType == L_MountConst.EMountType.Kibo then
            L_AudioUtil.stopSound(self.petVoiceWrap)
            self.petVoiceWrap = L_PetStore:playPetVoiceSound(bind.itemId, L_PetConst.PetSystemVoiceType.IntoWheel)
          end
          C_AudioManager.Play("Play_SFX_System_UI_MountRoulette_Edit_MountOn")
          self:refreshGamepadCuts(NAV_AREA_MountGrid)
        end)
      end
    },
    module_mountRoulette = {
      onClick_empty = function(self, index)
        self:setRouletteModuleSelectIndex(index)
        C_AudioManager.Play("Play_SFX_System_UI_MountRoulette_Edit_Tab_Slide")
      end,
      onClick_inMounting = function(self)
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_mount_unable_replace"))
      end,
      onClick_equipped = function(self, index)
        self:removeFromRoulette(index)
      end,
      onClick_notEquipped = function(self, index)
        self:removeFromRoulette(index)
      end
    }
  }
end

function this:check(options, callback)
  if L_BattleDataManager:checkPlayerBattle() then
    L_FlyMsgManager:showNormalMsg(L_BattleDataManager:getBattleBlockTips(L_Const.BattleBlockType.EditMountRoulette))
    if callback ~= nil then
      callback(false)
    end
    return
  end
  local result = C_IntegrateMgr.SystemUnlockModule:getSystemIsOpen(L_SystemConst.enum.mount)
  local isMountEditLock = result and C_IntegrateMgr.SystemUnlockModule:getSystemIsOpen(L_SystemConst.enum.mountEditRoulette)
  if callback ~= nil then
    callback(isMountEditLock)
  end
end

function this:preOpen(options)
  this.super.preOpen(self, options)
  options = options or {}
  self._callback = options.callback
  self.curMountType = options.mountType
  self.assignedIndexOnOpen = 0
  if options.assignedIndex ~= nil and options.assignedIndex ~= 0 then
    self.assignedIndexOnOpen = options.assignedIndex
  end
  self.hasFirstSwitchTab = false
  self:initRouletteModule()
  self:initSortFilterModule()
  self:initMountList()
  self:initTabList()
  self._ESyncMountRouletteServerDataHandler = handler(self, self.onEvent_refreshMount)
  AzurWorld.mountMgr:RegisterEvent(C_EMountEvent.ESyncMountRouletteServerData, self._ESyncMountRouletteServerDataHandler)
  self._ESyncEquipMountIdHandler = handler(self, self.onEvent_refreshMount)
  AzurWorld.mountMgr:RegisterEvent(C_EMountEvent.ESyncEquipMountId, self._ESyncEquipMountIdHandler)
end

function this:open()
  self:playAnimation(true)
end

function this:show()
  L_ShortCutManager:registerShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_Triangle, function()
    local guid = L_MountStore:getMountMap(self.curMountType)[self._rouletteModule:getSelectIndex()]
    if math.isEmpty(guid) then
      return
    end
    self:removeFromRoulette(self._rouletteModule:getSelectIndex())
  end)
  C_InputManager.SetGamepadUIInputMap(self.pageName, true)
end

function this:hide()
  L_ShortCutManager:unregisterShortCut(self.pageName, C_InputManager_KeyType.EGamepadUI_Triangle)
  C_InputManager.SetGamepadUIInputMap(self.pageName, false)
end

function this:close()
  this.super.close(self)
  L_UI:restoreMainCityScale()
  AzurWorld.mountMgr:UnregisterEvent(C_EMountEvent.ESyncMountRouletteServerData, self._ESyncMountRouletteServerDataHandler)
  AzurWorld.mountMgr:UnregisterEvent(C_EMountEvent.ESyncEquipMountId, self._ESyncEquipMountIdHandler)
  if self._callback then
    self._callback()
  end
  self:clearMountNew()
  L_AudioUtil.stopSound(self.petVoiceWrap)
end

function this:escHandle()
  L_UI:close(self.pageName)
end

function this:initTabList()
  local tabList = {
    [1] = {
      id = 1,
      name = L_WordsTpl:getValue("MountTypeName_Kibo")
    },
    [2] = {
      id = 2,
      name = L_WordsTpl:getValue("MountTypeName_Vehicle")
    }
  }
  local autoSelectTabId = 1
  if self.curMountType == L_MountConst.EMountType.Vehicle then
    autoSelectTabId = 2
  end
  self.modules.moduleTabList:initData(tabList, function(tabId)
    if tabId == -1 then
      return
    end
    self:SwitchTagTab(tabId)
  end, autoSelectTabId)
end

function this:initSortFilterModule()
  if self._sortFilter_kibo == nil then
    self._sortFilter_kibo = self:createSortFilter(L_SystemConst.enum.mountEditRoulette)
  end
  if self._sortFilter_vehicle == nil then
    self._sortFilter_vehicle = self:createSortFilter(L_SystemConst.enum.vehicleEditRoulette)
  end
  if self.curMountType == L_MountConst.EMountType.Kibo then
    self._sortFilter_kibo:bindModule(self.modules.module_sortFilter)
  elseif self.curMountType == L_MountConst.EMountType.Vehicle then
    self._sortFilter_vehicle:bindModule(self.modules.module_sortFilter)
  end
end

function this:createSortFilter(filterType)
  local _sortFilter = {}
  _sortFilter = L_SortFilterManager:createSortFilter(filterType, function()
    self.bindComponents.ani_verGridView_mount:Stop()
    self.bindComponents.ani_verGridView_mount:Play("anim_mounteditroulette_change")
    self:initMountList()
  end, function()
    self:initMountList()
  end)
  return _sortFilter
end

function this:initRouletteModule()
  self._rouletteModule = self.modules.module_mountRoulette
  if self.assignedIndexOnOpen ~= 0 then
    self._selectIndex = self.assignedIndexOnOpen
  else
    self._selectIndex = L_MountManager:getMinCanAddMountRoulettePos(self.curMountType)
  end
  self._rouletteModule:setData_rouletteEdit(self._selectIndex, self.curMountType)
  self:refreshGamepadCuts(NAV_AREA_MountGrid)
end

function this:update()
  if self._isPause then
    return
  end
  self._rouletteModule:updateEdit()
  if C_InputManager.IsEnableGamePad then
    local curIdx = self._rouletteModule:getSelectIndex()
    if 0 < curIdx then
      self._selectIndex = curIdx
    end
  end
end

function this:AutoSelectMountTypeTab()
  if self.curMountType == L_MountConst.EMountType.Kibo then
    self.bind.isOn_mountTypeTab = true
  elseif self.curMountType == L_MountConst.EMountType.Vehicle then
    self.bind.isOn_mountTypeTab = false
  end
end

function this:SwitchTagTab(tabId)
  if tabId == 1 then
    self.bind.txt_remove = L_WordsTpl:getValue("ui_shortcut_text_module_select_pet_select_pet")
    self:OnClickTabKibo()
  elseif tabId == 2 then
    self.bind.txt_remove = L_WordsTpl:getValue("ui_text_controller_delete_car")
    self:OnClickTabVehicle()
  end
  if self.hasFirstSwitchTab then
    self:playAnim_switchTagTab()
  end
  self.hasFirstSwitchTab = true
  local navMng = self.gameObject:GetComponent(typeof(C_UINavigationBinding))
  self:refreshGamepadCuts(navMng.currentAreaName)
end

function this:RefreshIndexOnSwitchTab()
  if self.hasFirstSwitchTab == false and self.assignedIndexOnOpen ~= 0 then
    self._selectIndex = self.assignedIndexOnOpen
  else
    self._selectIndex = L_MountManager:getMinCanAddMountRoulettePos(self.curMountType)
  end
end

function this:OnClickTabKibo()
  local isSwitchTab = self.curMountType ~= L_MountConst.EMountType.Kibo
  self.curMountType = L_MountConst.EMountType.Kibo
  if isSwitchTab then
    self._sortFilter_kibo:resetSortFiter(self.modules.module_sortFilter)
  else
    self._sortFilter_kibo:bindModule(self.modules.module_sortFilter)
  end
  self:initMountList()
  self:RefreshIndexOnSwitchTab()
  self._rouletteModule:setData_rouletteEdit(self._selectIndex, self.curMountType)
  self.bind.txt_edit_tip = L_WordsTpl:getValue("MountEdit_Kibo_Tip2")
end

function this:OnClickTabVehicle()
  local isSwitchTab = self.curMountType ~= L_MountConst.EMountType.Vehicle
  self.curMountType = L_MountConst.EMountType.Vehicle
  if isSwitchTab then
    self._sortFilter_vehicle:resetSortFiter(self.modules.module_sortFilter)
  else
    self._sortFilter_vehicle:bindModule(self.modules.module_sortFilter)
  end
  self:initMountList()
  self:RefreshIndexOnSwitchTab()
  self._rouletteModule:setData_rouletteEdit(self._selectIndex, self.curMountType)
  self.bind.txt_edit_tip = L_WordsTpl:getValue("MountEdit_Vehicle_Tip2")
end

function this:setRouletteModuleSelectIndex(index)
  self._selectIndex = index
  self._rouletteModule:setSelectIndex(self._selectIndex)
end

function this:initMountList()
  local dataList = {}
  if self.curMountType == L_MountConst.EMountType.Kibo then
    local petList = L_PetStore:getPetList()
    self.bind.txt_remove = L_WordsTpl:getValue("ui_shortcut_text_module_select_pet_select_pet")
    for i, v in pairs(petList) do
      local tpl = _petTpl:getTplById(v.id)
      local isMount = _petTpl:getIsMount(tpl)
      if isMount then
        table.insert(dataList, {
          itemType = L_Const.resType.pet,
          itemId = v.id,
          guid = v.guid,
          mountType = self.curMountType,
          firstSortKey = L_SortFilterManager:getNotDefaultFirstSortKey(L_SystemConst.enum.mountEditRoulette, self._sortFilter_kibo.sortKeyList)
        })
      end
    end
    self._sortFilter_kibo:sortFilterList(dataList)
  elseif self.curMountType == L_MountConst.EMountType.Vehicle then
    local vehicleList = L_MountStore:getVehicleDataList()
    self.bind.txt_remove = L_WordsTpl:getValue("ui_text_controller_delete_car")
    for k, v in pairs(vehicleList) do
      table.insert(dataList, {
        itemType = L_Const.resType.vehicle,
        itemId = v.CfgId,
        guid = v.Guid,
        mountType = self.curMountType,
        firstSortKey = L_SortFilterManager:getNotDefaultFirstSortKey(L_SystemConst.enum.vehicleEditRoulette, self._sortFilter_vehicle.sortKeyList)
      })
    end
    self._sortFilter_vehicle:sortFilterList(dataList)
  end
  local isEmpty = table.isEmpty(dataList)
  self.bind.go_empty = isEmpty
  if not isEmpty then
    local lineNum = math.ceil(#dataList / columnNum)
    lineNum = math.max(minLineNum, lineNum)
    self.bindComponents.verGridView_mount.disableScroll = lineNum <= minLineNum
    local dataListCount = #dataList
    for i = 1, lineNum * columnNum - dataListCount do
      table.insert(dataList, {})
    end
  elseif self.curMountType == L_MountConst.EMountType.Kibo then
    self.bind.txt_empty_tip = L_WordsTpl:getValue("MountEdit_Empty1")
  elseif self.curMountType == L_MountConst.EMountType.Vehicle then
    self.bind.txt_empty_tip = L_WordsTpl:getValue("MountEdit_Empty2")
  end
  self.bind.scrollList_mount:clear()
  self.bind.scrollList_mount:insert_array(dataList)
end

function this:clearMountNew()
  local allMount = _mountTpl.data
  for i, v in pairs(allMount) do
    L_ReddotManager:clearNew(L_ReddotManager.DotDef.MountNew, _mountTpl:getId(v))
  end
end

function this:refreshMountList()
  for i, v in pairs(self.modules.scrollList_mount) do
    local cell = v
    cell:initCell()
  end
end

function this:removeFromRoulette(index)
  L_MountManager:reqRemoveMountFormRoulettePos(self.curMountType, index, function()
    C_AudioManager.Play("Play_SFX_System_UI_MountRoulette_Edit_MountOff")
    self:setRouletteModuleSelectIndex(index)
    local navMng = self.gameObject:GetComponent(typeof(C_UINavigationBinding))
    self:refreshGamepadCuts(navMng.currentAreaName)
  end)
end

function this:onEvent_refreshMount()
  self:refreshMountList()
  local mountMap = L_MountStore:getMountMap(self.curMountType)
  if not math.isEmpty(mountMap[self._selectIndex]) then
    local newIndex = L_MountManager:getMinCanAddMountRoulettePos(self.curMountType)
    self:setRouletteModuleSelectIndex(newIndex)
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
      L_UI:close(self.pageName)
    end, 0.15)
  end
  local mobileStr = ""
  self.bindComponents.anim_commonEditRoulette:Play(string.format("anim_common_editroulette_%s", inStr .. mobileStr))
end

function this:playAnim_switchTagTab()
  if not self.isBind or not self.bindComponents.anim_commonEditRoulette then
    return
  end
  local animationName = "anim_common_editroulette_change"
  local animation = self.bindComponents.anim_commonEditRoulette
  local animationState = animation:get_Item(animationName)
  animation:Stop(animationName)
  if animationState then
    animationState.time = 0
  end
  animation:Play(animationName)
  animation:Sample()
  L_AudioUtil.playSound("Play_SFX_System_UI_General_Icon_Click_L2")
end

function this:switchTab(delta)
  local newIdx = self._selectIndex + delta
  if newIdx > ROULETTE_MAX_COUNT then
    newIdx = 1
  elseif newIdx <= 0 then
    newIdx = ROULETTE_MAX_COUNT
  end
  self._selectIndex = newIdx
  self._rouletteModule:setSelectIndex(self._selectIndex)
end

function this:refreshGamepadCuts(currentNavArea)
  local groupName = BOTTOM_GROUP_CAN_ADD
  if self.curMountType == L_MountConst.EMountType.Kibo then
    groupName = BOTTOM_GROUP_CAN_ADD
  elseif self.curMountType == L_MountConst.EMountType.Vehicle then
    groupName = BOTTOM_GROUP_CAN_ADD_VEHICLE
  end
  if currentNavArea == NAV_AREA_MountGrid then
    local pos = L_MountManager:getMinCanAddMountRoulettePos(self.curMountType)
    groupName = math.isEmpty(pos) and BOTTOM_GROUP_NO_ADD or BOTTOM_GROUP_CAN_ADD
    if self.curMountType == L_MountConst.EMountType.Kibo then
      groupName = math.isEmpty(pos) and BOTTOM_GROUP_NO_ADD or BOTTOM_GROUP_CAN_ADD
    elseif self.curMountType == L_MountConst.EMountType.Vehicle then
      groupName = math.isEmpty(pos) and BOTTOM_GROUP_NO_ADD or BOTTOM_GROUP_CAN_ADD_VEHICLE
    end
  elseif currentNavArea == NAV_AREA_FilterBar then
    groupName = BOTTOM_GROUP_ON_FILTER_BAR
  end
  local inputActionBinding = self.gameObject:GetComponent(typeof(C_UIInputActionBinding))
  if inputActionBinding then
    inputActionBinding:SetBottomCutsGroupInitName(groupName, currentNavArea, true)
  end
end

return this
