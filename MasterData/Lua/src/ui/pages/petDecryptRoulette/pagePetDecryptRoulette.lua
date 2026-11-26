local this = class("pagePetDecryptRoulette", G_UIPageBase)

function this.bind()
  return {
    module_petDecryptRoulette = {
      moduleName = "pages/petDecryptRoulette/modulePetDecryptRoulette"
    },
    active_closeBtn = false
  }
end

function this.methods()
  return {
    onClick_editBtn = function(self)
      self:showAnimation(false)
    end,
    onClick_close = function(self)
      if self.needSecondPress then
        self.needSecondPress = false
        return
      end
      L_UI:close("pagePetDecryptRoulette")
    end
  }
end

function this:preOpen()
  self.bind.active_closeBtn = false
  self._isPause = false
  self.timer = Timer.once(0.2, function()
    self.bind.active_closeBtn = true
  end)
  if CS.UnityEngine.Input.GetMouseButton(0) or 0 < CS.UnityEngine.Input.touchCount then
    self.needSecondPress = true
  end
end

function this:open(options)
  L_QuickRouletteStore:listenCallFunc(L_QuickRouletteStore.event.refreshPetPuzzleRouletteInfo, self.onEvent_refreshPetPuzzleRouletteInfo, self)
  self._onControlSchemeChangeHandle = handler(self, self.onControlSchemeChange)
  C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self._onControlSchemeChangeHandle)
end

function this:show()
  self:refreshView()
end

function this:check(options, callback)
  if AzurWorld.PetCatchManagerMgr.IsRealTimePetCatchActive then
    callback(false)
    return
  end
  if C_IntegrateMgr.SystemUnlockModule:CheckIsDisableSystem(L_SystemConst.enum.petPuzzleRoulette, true) then
    callback(false)
    return
  end
  local result = C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.petPuzzleRoulette)
  if not result then
    callback(false)
    return
  end
  if C_HomeUtil.IsInHome() then
    callback(false)
    return
  end
  if L_BattleDataManager:checkPlayerBattle() then
    callback(false)
    return
  end
  if AzurWorld.FunctionModuleForbidMgr:CheckIsFunctionModuleForbid(C_EForbidModuleType.Pet, true) then
    callback(false)
    return
  end
  if L_PlayerManager:inKiBoTransformMainControl() then
    callback(false)
    return
  end
  if AzurWorld.UIBattleDataMgr:GetPetPuzzleDoing() and not AzurWorld.UIBattleDataMgr:CheckPetPuzzleOutMaxCD() then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_puzzle_cd_tips"))
    callback(false)
    return
  end
  local top = C_UIMgr.GetTopPage(0)
  if top and (top.name == "pageMainCity" or top.config.mode == CS.Azur.Gameplay.EUIMode.Coexist) then
    callback(true)
    return
  end
  callback(false)
end

function this:checkIsMounted(guid)
  local mountMap = AzurWorld.mountMgr:GetMountRouletteData(L_MountConst.EMountType.Kibo)
  for _, v in pairs(mountMap) do
    if v == guid then
      return true
    end
  end
  return false
end

function this:castPetDecryptSkill(guid)
  AzurWorld.UIBattleDataMgr:PetDecryptRoulette(guid)
end

function this:refreshView()
  local rouletteInfo = L_QuickRouletteStore:getRouletteInfoByType(L_Const.quickRouletteType.petPuzzle)
  local data = {}
  
  local function onClick_select(cell)
    if cell.bind.guid <= 0 then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_pet_puzzla_roulette01"))
      return
    end
    local isSwimming = AzurWorld.playerMgr.myPlayerData:GetIsSwimming()
    if isSwimming then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_swim_petpuzzle_tip"))
      return
    end
    self:castPetDecryptSkill(cell.bind.guid)
    L_UI:close("pagePetDecryptRoulette")
  end
  
  local function onDragEnter_cell(cell)
    cell:setSelectState(true)
  end
  
  local function onDragExit_cell(cell)
    cell:setSelectState(false)
  end
  
  for index, guid in ipairs(rouletteInfo) do
    table.insert(data, {
      guid = guid,
      index = index,
      cbk = onClick_select,
      onDragEnter = onDragEnter_cell,
      onDragExit = onDragExit_cell
    })
  end
  local modulePetDecryptRoulette = self.modules.module_petDecryptRoulette
  modulePetDecryptRoulette:refreshPetData(data)
end

function this:onEvent_refreshPetPuzzleRouletteInfo()
  self:refreshView()
end

function this:close()
  L_QuickRouletteStore:unListenCallFunc(L_QuickRouletteStore.event.refreshPetPuzzleRouletteInfo, self.onEvent_refreshPetPuzzleRouletteInfo, self)
  if self.timer then
    Timer.remove(self.timer)
    self.timer = nil
  end
  C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self._onControlSchemeChangeHandle)
end

function this:showAnimation(isIn)
  if not self.isBind or not self.bindComponents.anim_commonEditRoulette then
    return
  end
  self._isPause = true
  self.bindComponents.anim_commonEditRoulette:Stop()
  self.bindComponents.anim_commonEditRoulette:Play("anim_petdecryptroulette_hide")
  L_TimerManager:newOrResetTimer(self, "petdecryptroulette_openEdit", function()
    if self.bindComponents.anim_commonEditRoulette.gameObject then
      self.bindComponents.anim_commonEditRoulette.gameObject:SetActive(false)
    end
    L_UI:open("pagePetDecryptEditRoulette", {
      callback = function()
        self._isPause = false
        if self.bindComponents and self.bindComponents.anim_commonEditRoulette and self.bindComponents.anim_commonEditRoulette.gameObject then
          self.bindComponents.anim_commonEditRoulette.gameObject:SetActive(true)
        end
        self.bindComponents.anim_commonEditRoulette:Stop()
        self.bindComponents.anim_commonEditRoulette:Play("anim_petdecryptroulette_show")
      end
    })
  end, 0.1)
end

function this:onControlSchemeChange()
  local disabled = not C_InputManager.IsEnableGamePad
  local module = self.modules.module_petDecryptRoulette
  if module == nil then
    return
  end
  for _, cell in pairs(module.modules.list_decryptPet) do
    cell:setNavigationMode(disabled)
  end
  if CS.UnityEngine.EventSystems.EventSystem.current then
    if disabled then
      self._lastSelectedGameObject = CS.UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject
      CS.UnityEngine.EventSystems.EventSystem.current:SetSelectedGameObject(nil)
    else
      local target = self._lastSelectedGameObject
      if target then
        CS.UnityEngine.EventSystems.EventSystem.current:SetSelectedGameObject(target)
      else
        for _, cell in pairs(module.modules.list_decryptPet) do
          if cell.bindComponents and cell.bindComponents.btn_item and cell.bindComponents.btn_item.gameObject then
            CS.UnityEngine.EventSystems.EventSystem.current:SetSelectedGameObject(cell.bindComponents.btn_item.gameObject)
            break
          end
        end
      end
    end
  end
end

return this
