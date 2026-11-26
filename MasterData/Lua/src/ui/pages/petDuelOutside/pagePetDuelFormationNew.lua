local cls = class("pagePetDuelFormationNew", G_UIPageBase)
table.merge(cls, require("ui.pages.petDuelOutside.petDuelEditCore"))
local _kiBoDuelTpl = L_GameTpl:getKiboDuelTpl()
local TIP_AREA = "Tip"

function cls.bind()
  return {
    module_petDuelPetEdit = {
      type = "toggleModule",
      modulePetDuelPetEdit = {
        assetName = "UI/Pages/PetDuelOutside/modulePetDuelPetEdit",
        moduleName = "pages/petDuelOutside/modulePetDuelPetEdit"
      }
    },
    module_petDuelPetEditName = ""
  }
end

function cls.methods()
  return {}
end

function cls:preOpen(options)
  cls.super.preOpen(self, options)
  self.isSubFormation = true
  self.closeCallback = options and options.callback or nil
  self.hideCallback = options and options.setShowCallBack or nil
  self.setSelectTabIdCallBack = options and options.setSelectTabIdCallBack or nil
  self.dontBack2RootWhenClose = options and options.dontBack2RootWhenClose or false
  self.gameMode = options and options.gameMode or L_PetConst.PetDuelGameType.Arena
  self.levelId = options and options.levelId or nil
  if self.levelId then
    self.kiBoDuelCfg = _kiBoDuelTpl:getTplById(self.levelId)
    self.levelType = _kiBoDuelTpl:getLevelType(self.kiBoDuelCfg)
  else
    self.levelType = L_Const.kiBoDuelLevelType.player
  end
  self:initFormationDataOnly()
  self._petEditContext = {
    isPetEdit = true,
    saveAndStay = true,
    pureUIHost = true,
    noSaveConfirm = true
  }
  self.bind.module_petDuelPetEditName = "modulePetDuelPetEdit"
  self:RegisterEventListeners()
  C_UIMgr.CloseCutin()
end

function cls:RegisterEventListeners()
  AzurWorld.HUDMgr:SetAllVisible(false, self.pageName)
end

function cls:unRegisterEventListeners()
  AzurWorld.HUDMgr:SetAllVisible(true, self.pageName)
end

function cls:onTopBarRefresh()
  C_IntegrateMgr.TopBarModule:SetTopBarCloseFunc(handler(self, self.escHandle))
  C_IntegrateMgr.TopBarModule:SetTopBarMainBtnFunc(handler(self, self.backToMainHandle))
  C_IntegrateMgr.TopBarModule:SetTopBarBackName(L_WordsTpl:getValue("ui_systemMessage_17"))
end

function cls:show()
  C_IntegrateMgr.TopBarModule:SetTopBarCloseFunc(handler(self, self.escHandle))
end

function cls:hide()
end

function cls:onModuleEditExit(saved, slotId)
  if slotId then
    self.selectFormationSlotId = slotId
  end
  if self.dontBack2RootWhenClose then
    L_UI:close(self.pageName)
    return
  end
  L_UI:backToRoot()
end

function cls:closeCheck()
  local petEditModule = self:_getPetEditModule()
  if not petEditModule then
    return true
  end
  if petEditModule.gameMode == L_PetConst.PetDuelGameType.Arena and L_PetDuelStore:checkCostCondition(petEditModule.curFormationPetData[petEditModule.selectFormationSlotId]) then
    petEditModule:showCostConfirmTips(function()
      petEditModule:revertArenaFormationSlotData(petEditModule.selectFormationSlotId)
      if self.setSelectTabIdCallBack then
        self.setSelectTabIdCallBack(L_FormationConst.FormationType.world)
      end
    end)
    return false
  end
  return true
end

function cls:escHandle()
  local curArea = C_UIPageAreaStateMachine.instance.CurrentState
  if C_InputManager.IsEnableGamePad and curArea and curArea.areaName == TIP_AREA then
    C_UIPageAreaStateMachine.instance:Pop()
    return
  end
  local petEditModule = self:_getPetEditModule()
  if petEditModule then
    petEditModule:cancelEdit()
    return
  end
  if self.dontBack2RootWhenClose then
    L_UI:close(self.pageName)
    return
  end
  L_UI:backToRoot()
end

function cls:backToMainHandle()
  L_UI:backToRoot()
end

function cls:_getPetEditModule()
  if self.bind.module_petDuelPetEditName ~= "modulePetDuelPetEdit" then
    return nil
  end
  local toggle = self.modules.module_petDuelPetEdit
  return toggle and toggle.modulePetDuelPetEdit
end

function cls:close(options)
  self:unRegisterEventListeners()
  if self.closeCallback then
    self.closeCallback()
  end
  self.curFormationPetData = nil
  self.curFormationHeroData = nil
  self.curFormationSkillData = nil
  L_TimerManager:clearTimer(self)
  cls.super.close(self, options)
end

function cls:check(options, callback)
  if AzurWorld.FunctionModuleForbidMgr:CheckIsFunctionModuleForbid(C_EForbidModuleType.KiboDuel, true) then
    callback(false)
    return
  end
  callback(true)
end

return cls
