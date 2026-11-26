local this = class("pagePetPreview", G_UIPageBase)
local wordsTpl = L_GameTpl:getWordsTpl()
local _homeBuildingTpl = L_GameTpl:getHomeBuildingTpl()
local petInfoTpl = L_GameTpl:getPetTpl()
local _petCustomizedTpl = L_GameTpl:getPetCustomizedTpl()

function this:ctor(...)
  this.super.ctor(self, ...)
end

function this.bind()
  return {
    toggleModuleBar = {
      type = "toggleModule",
      modulePetDetail = {
        assetName = "UI/Pages/Pet/modulePetDetail",
        moduleName = "pages/pet/modulePetDetail"
      }
    },
    toggleModuleName = "",
    modulePetSceneMod = {
      type = "toggleModule",
      modulePetSceneMod = {
        assetName = "UI/Pages/Pet/modulePetSceneMod",
        moduleName = "pages/Pet/modulePetSceneMod"
      }
    },
    modulePetSceneModName = ""
  }
end

function this.methods()
  return {}
end

function this:check(options, callback)
  local result = C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.pet)
  callback(result)
end

function this:preOpen(options)
  this.super.preOpen(self, options)
  self.itemType = options.itemType
  L_AudioUtil.playSound("Play_SFX_System_UI_General_Frame_Open")
  if self.itemType == L_Const.resType.petCustomized then
    self.petCustomizedId = options.configId
    local tpl = _petCustomizedTpl:getTplById(self.petCustomizedId)
    self.petConfigId = _petCustomizedTpl:getPetId(tpl)
    self:initCustomizedPetData(self.petConfigId, self.petCustomizedId)
  else
    self.petConfigId = options.configId
    self:initData(self.petConfigId)
  end
  local tpl = petInfoTpl:getTplById(self.petConfigId)
  local customSceneId = petInfoTpl:getHouseType(tpl)
  L_PetManager:loadPetDetailScene(customSceneId)
  L_PetManager:switchToFeed()
  self.bind.modulePetSceneModName = "modulePetSceneMod"
  if self.itemType == L_Const.resType.petCustomized then
    self:refreshSpecialPetMod()
  else
    self:refreshPetMod()
  end
  self.closeCurPageFunc = nil
  C_CameraManager.SetBrainBlendStyle(L_Const.blendStyle.cut)
  local brain = C_CameraManager.GetMainCameraBrain()
  brain.m_CustomBlends = nil
  self.onRStickMoveHandle = self.onNavigateHandle or L_CommonUtil.handle(self.onRStickMove, self)
  C_InputManager.AddAxisListener(L_Const.axisType.eCommonRStickMove, self.onRStickMoveHandle)
end

function this:onTopBarRefresh()
  C_IntegrateMgr.TopBarModule:SetTopBarBackName(L_WordsTpl:getValue("ui_pagePetPreview"))
  C_IntegrateMgr.TopBarModule:SetTopBarCloseFunc(function()
    if self.closeCurPageFunc then
      self.closeCurPageFunc()
      self.closeCurPageFunc = nil
      C_IntegrateMgr.TopBarModule:SetTopBarBackName(L_WordsTpl:getValue("ui_pagePetPreview"))
      return
    end
    L_UI:close(self.pageName)
  end)
end

function this:setCommonTopData(func, name)
  self.closeCurPageFunc = func
  C_IntegrateMgr.TopBarModule:SetTopBarBackName(name)
end

function this:close(options)
  this.super.close(self, options)
  self:disableAllModule()
  L_PetManager:removePetScene()
  C_InputManager.RemoveAxisListener(L_Const.axisType.eCommonRStickMove, self.onRStickMoveHandle)
end

function this:initData(petConfigId)
  if not math.isEmpty(petConfigId) then
    self.petConfigId = petConfigId
    self.bind.toggleModuleName = "modulePetDetail"
    L_PetStore:playPetVoiceSound(self.petConfigId, L_PetConst.PetSystemVoiceType.PropertyDetail)
    self.modules.toggleModuleBar.modulePetDetail:infoRefresh(self.petConfigId)
  end
end

function this:initCustomizedPetData(petConfigId, petCustomizedId)
  if not math.isEmpty(petConfigId) then
    self.petConfigId = petConfigId
    self.petCustomizedId = petCustomizedId
    self.bind.toggleModuleName = "modulePetDetail"
    L_PetStore:playPetVoiceSound(self.petConfigId, L_PetConst.PetSystemVoiceType.PropertyDetail)
    self.modules.toggleModuleBar.modulePetDetail:infoRefreshCustomized(self.petConfigId, self.petCustomizedId)
  end
end

function this:refreshPetMod()
  if self.petConfigId then
    self.modules.modulePetSceneMod.modulePetSceneMod:refreshPetMod(self.petConfigId, 0, false)
  else
    self.modules.modulePetSceneMod.modulePetSceneMod:disableMod()
  end
end

function this:refreshSpecialPetMod()
  if not self.petCustomizedId then
    self.modules.modulePetSceneMod.modulePetSceneMod:disableMod()
    return
  end
  local isSpecial, starColorId, isFlash = L_PetStore:resolvePetCustomizedVariant(self.petCustomizedId)
  self._isSpecial = isSpecial
  self._isFlash = isFlash
  self._starColorId = starColorId
  self.modules.modulePetSceneMod.modulePetSceneMod:refreshPetMod(self.petConfigId, isSpecial, isFlash, nil, nil, starColorId)
end

function this:disableAllModule()
  self.bind.toggleModuleName = ""
end

function this:returnToDefaultModule()
  local petConfigId = self.petConfigId
  if math.isEmpty(petConfigId) then
    return
  end
  self.bind.toggleModuleName = "modulePetDetail"
  if self.itemType == L_Const.resType.petCustomized then
    self:initCustomizedPetData(self.petConfigId, self.petCustomizedId)
  else
    self:initData(petConfigId)
  end
end

function this:closePetAdvance()
  self:returnToDefaultModule()
end

function this:update()
  local stickX = self._rStickX or 0
  if math.abs(stickX) < 0.01 then
    return
  end
  local sceneMod = self.modules and self.modules.modulePetSceneMod and self.modules.modulePetSceneMod.modulePetSceneMod
  if not sceneMod or not sceneMod.modEuler then
    return
  end
  local rotateSpeed = 150
  local deltaRot = stickX * rotateSpeed * C_Time.deltaTime
  sceneMod.modEuler = L_Vector3.new(0, sceneMod.modEuler.y + deltaRot, 0)
  L_PetManager:setScenePetRot(sceneMod.modEuler)
end

function this:onRStickMove(v2)
  local state = C_UIPageAreaStateMachine.instance.CurrentState
  local isDefaultArea = state and state.pageName == self.pageName and state.areaName == "Default"
  if math.abs(v2.y) < 0.3 and isDefaultArea then
    self._rStickX = v2.x
  else
    self._rStickX = 0
  end
end

return this
