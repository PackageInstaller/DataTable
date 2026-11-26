local this = class("modulePetDevelop", G_UIModuleBase)

function this.bind()
  return {
    toggleModuleName = "",
    moduleTabList = {
      moduleName = "pages/common/modules/moduleCommonTab"
    },
    toggleModuleBar = {
      type = "toggleModule",
      modulePetFeed = {
        assetName = "UI/Pages/Pet/modulePetFeed",
        moduleName = "pages/Pet/modulePetFeed"
      },
      modulePetStarSoul = {
        assetName = "UI/Pages/Pet/modulePetStarSoul",
        moduleName = "pages/Pet/modulePetStarSoul"
      }
    },
    active_topBar = true
  }
end

function this:open()
  this.super.open(self)
  self:initTabList()
  self:adjustTabListPosForMobile()
  self:switchPage(1)
  self._onBagNumChangeHandle = handler(self, self.refreshReddot)
  C_BagEvent.instance:Listen(C_EBagEvent.BagChange, self._onBagNumChangeHandle)
end

function this:close()
  if self._trainReddotKey then
    self:unregisterReddot(self._trainReddotOwner, self._trainReddotKey)
    self._trainReddotKey = nil
    self._trainReddotOwner = nil
  end
  if self._onBagNumChangeHandle then
    C_BagEvent.instance:Cancel(C_EBagEvent.BagChange, self._onBagNumChangeHandle)
    self._onBagNumChangeHandle = nil
  end
  this.super.close(self)
end

function this:adjustTabListPosForMobile()
  if not L_DeviceTpl:getIsMobile() then
    return
  end
  local root = self.modules.moduleTabList and self.modules.moduleTabList.bindComponents and self.modules.moduleTabList.bindComponents.root
  if root == nil then
    return
  end
  root.anchoredPosition = C_Vector2(root.anchoredPosition.x, -80.24)
end

function this:setShowPetGuid(petGuid)
  self.petGuid = petGuid
end

function this:setPetTrainOpen(isOpen)
  self.isPetTrainOpen = isOpen == true
  self:refreshTopBarState()
end

function this:refreshTopBarState()
  self.bind.active_topBar = not self.isPetTrainOpen and C_IntegrateMgr.SystemUnlockModule:check(L_SystemConst.enum.petFruitStrengthen)
end

function this:refreshUI()
  self:refreshTopBarState()
  if not self.petGuid then
    return
  end
  if self.tabIdx == 1 then
    self.modules.toggleModuleBar.modulePetFeed:setShowPetGuid(self.petGuid)
    self.modules.toggleModuleBar.modulePetFeed:refreshUI()
  end
  if self.tabIdx == 2 then
    self.modules.toggleModuleBar.modulePetStarSoul:setShowPetGuid(self.petGuid)
    self.modules.toggleModuleBar.modulePetStarSoul:refreshUI()
    self.modules.toggleModuleBar.modulePetStarSoul:SetJumpCall(function()
      self:switchTab(1)
      self.modules.toggleModuleBar.modulePetFeed:onClickCultivate()
    end)
  end
  self:refreshReddot()
end

function this:refreshReddot()
  if math.isEmpty(self.petGuid) then
    if self._trainReddotKey then
      self:unregisterReddot(self._trainReddotOwner, self._trainReddotKey)
      self._trainReddotKey = nil
      self._trainReddotOwner = nil
    end
    self.modules.moduleTabList:refreshReddot(1, false)
    self.modules.moduleTabList:refreshReddot(2, false)
    return
  end
  local cell = self.modules.moduleTabList:getItmById(1)
  local owner = cell:getReddotObj()
  local key = string.format(L_ReddotManager.DotDef.PetTrainPet, self.petGuid)
  if self._trainReddotKey ~= key or self._trainReddotOwner ~= owner then
    if self._trainReddotKey then
      self:unregisterReddot(self._trainReddotOwner, self._trainReddotKey)
    end
    self._trainReddotKey = key
    self._trainReddotOwner = owner
    self:registerReddot(owner, key)
  end
  self.modules.moduleTabList:refreshReddot(2, L_PetStore:canUpgradeStarSoul(self.petGuid))
end

function this:initTabList()
  local tabList = {
    [1] = {
      id = 1,
      name = L_WordsTpl:getValue("ui_kibo_fruit_tab")
    },
    [2] = {
      id = 2,
      name = L_WordsTpl:getValue("ui_kibo_starsoul_tab")
    }
  }
  self.modules.moduleTabList:initData(tabList, function(tabId)
    if tabId == -1 then
      return
    end
    self:switchPage(tabId)
  end, 1)
  self.modules.moduleTabList:setWillSelectTab(function(tabId)
    if tabId == 2 then
      return C_IntegrateMgr.SystemUnlockModule:checkAndTip(L_SystemConst.enum.petFruitStrengthen)
    end
    return true
  end)
end

function this:switchTab(idx)
  self.modules.moduleTabList:setSelectTabId(idx)
end

function this:switchPage(idx)
  if self.tabIdx == idx then
    return
  end
  if self.tabIdx ~= nil then
    L_AudioUtil.playSound("Play_SFX_System_UI_General_Tab_Click_L1")
  end
  if idx == 1 then
    self.bind.toggleModuleName = "modulePetFeed"
    L_PetManager:switchToFeed()
    local args = CS.Lens.Gameplay.Modules.BigWorld.CommonIntEventArgs()
    args.objIndex = 1
    C_ExternalManager.DispatchEvent(C_EExternalEventType.SwitchPetPage, args)
    if C_UIPageAreaStateMachine.instance.CurrentState and C_UIPageAreaStateMachine.instance.CurrentState.areaName == "SourceVeinArea" then
      C_UIPageAreaStateMachine.instance:PopArea(self.parent.pageName, "SourceVeinArea")
    end
  else
    self.bind.toggleModuleName = "modulePetStarSoul"
    L_PetManager:switchToStarSoul()
    local args = CS.Lens.Gameplay.Modules.BigWorld.CommonIntEventArgs()
    args.objIndex = 2
    C_ExternalManager.DispatchEvent(C_EExternalEventType.SwitchPetPage, args)
    if C_UIPageAreaStateMachine.instance.CurrentState and C_UIPageAreaStateMachine.instance.CurrentState.areaName == "TipsArea" then
      C_UIPageAreaStateMachine.instance:PopArea(self.parent.pageName, "TipsArea")
    end
  end
  self.tabIdx = idx
  self:refreshUI()
end

function this:setTabListShow(isShow)
  if isShow then
    self.modules.moduleTabList:customShow()
  else
    self.modules.moduleTabList:customHide()
  end
end

return this
