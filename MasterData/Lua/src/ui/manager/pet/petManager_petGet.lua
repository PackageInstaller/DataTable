local this = {}
local sConcat = string.concat
local _petTpl = L_GameTpl:getPetTpl()
local elementTypeTpl = L_GameTpl:getElementTypeTpl()
local _unitTpl = L_GameTpl:getUnitTpl()
local PETGETSCENEPATH = "Program/UIScene/pre_petget_ui.prefab"
local PETGETBLACKPATH = "Program/UIScene/pre_KiboAddBlack.prefab"
local StateNotifyType = CS.Lens.Gameplay.Modules.BigWorld.PlayableAnimator.StateNotifyType
local PERSONAL_SHOW_RETRY_INTERVAL = 0.1
local PERSONAL_SHOW_RETRY_MAX = 30
local PATH_EFFECT_ELEMNT = "effect/pre_petget_loop/ElementFXRoot/"
local LIST_EFFECT_ELEMNT = {
  [1] = "pre_petget_fire",
  [2] = "pre_petget_wind",
  [3] = "pre_petget_earth",
  [4] = "pre_petget_wood",
  [5] = "pre_petget_ice",
  [6] = "pre_petget_water",
  [7] = "pre_petget_thunder",
  [8] = "pre_petget_light",
  [9] = "pre_petget_dark"
}
local petGetParam = L_GameConstTpl:getData("KIBO_GET_PETROOT_SCALE_PARAM", L_Const.GameTplType.list_int)

function this:loadPetGetScene()
  if self.runtimePetGetData and self.runtimePetGetData.petScene then
    C_UISceneManager.SetSceneVisible()
    self.runtimePetGetData.petScene:ActiveTrans(true)
    return
  end
  C_UISceneManager.SetSceneVisible()
  self.runtimePetGetData = require("ui.manager.pet.petGetSceneRuntimeData").new(L_ResPool:syncGameObject(PETGETSCENEPATH))
  local sceneTrans = self.runtimePetGetData.petScene.transform
  sceneTrans:SetParent(C_LuaUtility.GetRootNode())
  self.tempTexture = nil
  local bgBlurTrans = sceneTrans:Find("bg_blur")
  if L_CommonUtil.isValid(bgBlurTrans) then
    self.runtimePetGetData.bgBlur = bgBlurTrans:GetComponent(typeof(C_MeshRenderer))
  end
  local bgElementTrans = sceneTrans:Find("bg_element")
  if L_CommonUtil.isValid(bgElementTrans) then
    self.runtimePetGetData.bgElement = bgElementTrans:GetComponent(typeof(C_MeshRenderer))
  end
  self.runtimePetGetData.playableDirector = sceneTrans:GetComponent(typeof(CS.UnityEngine.Playables.PlayableDirector))
  L_Vector3.setPos(sceneTrans, C_UIMgr.SceneLoadDefaultPosition)
  L_Vector3.setRot(sceneTrans, L_Vector3.zero)
end

function this:getTimelineDynamicBinds()
  if table.isEmpty(self.runtimePetGetData) or table.isEmpty(self.runtimePetGetData.placePets) then
    return
  end
  local dynamicBindsData = {}
  local petAnimator = self.runtimePetGetData.placePets.obj:GetComponentInChildren(typeof(C_CsAnimator))
  dynamicBindsData.petAnimator = petAnimator
  local sceneAnimator = self.runtimePetGetData.petScene:GetComponent(typeof(C_CsAnimator))
  dynamicBindsData.sceneAnimator = sceneAnimator
  dynamicBindsData.cameraRoot = self.runtimePetGetData.cameraNode.gameObject
  dynamicBindsData.petRoot = self.runtimePetGetData.petPoints.gameObject
  return dynamicBindsData
end

function this:removePetGetScene()
  L_TimerManager:clearTimer(self)
  self:releaseBlurTexture()
  self:removePetGetModel()
  if self.runtimePetGetData then
    self.runtimePetGetData:destroy()
    self.runtimePetGetData = nil
  end
  if self._petFlashActiveJob then
    co.stop(self._petFlashActiveJob)
    self._petFlashActiveJob = nil
  end
  C_UISceneManager.SetSceneVisible()
  if self.timer then
    self.timer:destroy()
    Timer.remove(self.timer)
    self.timer = nil
  end
  self:stopFlashSound()
end

function this:loadPetGetModel(petConfigId, isSpecial, isFlash, starColorId)
  if math.isEmpty(petConfigId) then
    self:removePetGetModel()
    return
  else
    local curPlacePet = self:_getInPlacePetGet()
    if not table.isEmpty(curPlacePet) and curPlacePet.configId == petConfigId then
      self:_setPetGetFlashEft(isFlash, curPlacePet.obj)
      self:setPetModelStarColor(starColorId, curPlacePet.obj)
      return
    end
  end
  self:removePetGetModel()
  local runtimeData = self.runtimePetGetData
  if not table.isEmpty(self.runtimePetGetData.placePets) then
    local petObj = self.runtimePetGetData.placePets.obj
    local entity = self.runtimePetGetData.placePets.entity
    self:_onPetGetModelReady(petObj, entity, self.runtimePetGetData.placePets.request, petConfigId, isFlash, starColorId)
  else
    self:_fetchPetGetModel(petConfigId, isSpecial, function(petObj, entity, request)
      if self.runtimePetGetData ~= runtimeData or not L_CommonUtil.isValid(petObj) then
        if request then
          request:release()
        end
        return
      end
      self:_onPetGetModelReady(petObj, entity, request, petConfigId, isFlash, starColorId)
    end)
  end
end

function this:_onPetGetModelReady(petObj, entity, request, petConfigId, isFlash, starColorId)
  local pointTrans = self.runtimePetGetData.petPoints
  petObj.transform:SetParent(pointTrans)
  local unitId = L_GameUtil.getUnitIdByRole(petConfigId, L_Const.roleType.pet)
  local tpl = _petTpl:getTplById(petConfigId)
  local all_stage_scale = _petTpl:getUnitScale(tpl) or 10000
  local unitTpl = _unitTpl:getTplById(unitId)
  local worldScale = 1
  local bodyType = _petTpl:getBodyType(tpl)
  local pageScale = petGetParam[bodyType] / 10000
  local scale = all_stage_scale / 10000
  L_Vector3.setSize(petObj.transform, scale * worldScale * pageScale)
  local position = _petTpl:getUnitPositionGet(tpl)
  if table.isEmpty(position) then
    L_Vector3.setLocalPos(petObj.transform, L_Vector3.zero)
  else
    L_Vector3.setLocalPos(petObj.transform, L_Vector3.new(position[1], position[2], position[3]))
  end
  local rotation = _petTpl:getUnitRotationGet(tpl)
  local rot = L_Vector3.zero
  if not table.isEmpty(rotation) then
    rot = L_Vector3.new(rotation[1], rotation[2], rotation[3])
  end
  L_Vector3.setLocalRot(petObj.transform, rot)
  petObj:ActiveTrans(true)
  self.runtimePetGetData.placePets = {
    obj = petObj,
    configId = petConfigId,
    entity = entity,
    request = request,
    unitId = unitId
  }
  local animator = entity and entity.playableAnimator
  self.animator = L_CommonUtil.isValid(animator) and animator or nil
  if self.animator then
    self._stateNotifyHandler = handler(self, self.stateNotifyFunc)
    self.animator.stateNotify:Add(self._stateNotifyHandler)
  end
  local elementTypeId = _petTpl:getFirstElement(tpl)
  local elementTpl = elementTypeTpl:getTplById(elementTypeId)
  if elementTpl then
    local C_TextureManager = CS.Lens.Framework.Manager.TextureManager
    local readType = CS.Lens.Framework.Manager.ETextureReadType.DefaultSprite
    local PATH_BG_ELEMENT = string.format("UI/Texture/PetGet/tex_petduel_bg_element_%s__tss1.png", elementTypeId)
    local texture = C_TextureManager.Load(PATH_BG_ELEMENT, readType)
    if texture then
      self.textureElementWrapper = texture
      self:setElementTexture(texture.sprite.texture)
    else
      print("没有获取到")
    end
  end
  local sceneTrans = self.runtimePetGetData.petScene.transform
  if elementTypeId ~= 0 then
    local targetEffectTrans = sceneTrans:Find(PATH_EFFECT_ELEMNT .. LIST_EFFECT_ELEMNT[elementTypeId])
    if L_CommonUtil.isValid(targetEffectTrans) then
      targetEffectTrans.gameObject:SetActive(true)
    else
      warn(string.format("未找到名字为%s的预制体", PATH_EFFECT_ELEMNT .. LIST_EFFECT_ELEMNT[elementTypeId]))
    end
  end
  self:_setPetGetFlashEft(isFlash, petObj)
  self:setPetModelStarColor(starColorId, petObj)
  if self._pendingPersonalShow then
    self:playPetPersonalShow()
  end
end

function this:removePetGetModel()
  L_TimerManager:stopTimer(self, "petPersonalShowRetry")
  self._pendingPersonalShow = false
  self._personalShowRetryCount = 0
  if self.animator and self._stateNotifyHandler then
    self.animator.stateNotify:Remove(self._stateNotifyHandler)
    self._stateNotifyHandler = nil
  end
  self.state = nil
  local loadingRequest = self._petGetLoadRequest
  self._petGetLoadRequest = nil
  local placePets = self.runtimePetGetData and self.runtimePetGetData.placePets
  local placeRequest = placePets and placePets.request
  if loadingRequest and loadingRequest ~= placeRequest and not loadingRequest.completed then
    loadingRequest:cancel()
  end
  if table.isEmpty(placePets) then
    self.animator = nil
    return
  end
  self:_recyclePetGetModel(placePets)
  self.runtimePetGetData.placePets = nil
  self.animator = nil
  self:_setPetGetFlashEft(false)
end

function this:_getInPlacePetGet()
  return self.runtimePetGetData.placePets
end

function this:_fetchPetGetModel(petConfigId, isSpecial, callback)
  return L_PetManager:asyncLoadPetModelByConfigId(petConfigId, {
    usage = L_PetManager.PetModelLoadUsage.petGet,
    isSpecial = isSpecial or 0,
    slot = self,
    slotKey = "_petGetLoadRequest",
    validity = function()
      return self.runtimePetGetData ~= nil
    end
  }, function(petObj, entity, request)
    if not L_CommonUtil.isValid(petObj) or entity == nil then
      if callback then
        callback(nil, nil, request)
      end
      return
    end
    local blackObj = L_ResPool:syncGameObject(PETGETBLACKPATH)
    blackObj.transform:Reset(petObj.transform)
    blackObj.transform.localScale = L_Vector3.one
    blackObj.transform.localPosition = L_Vector3.zero
    blackObj.name = "blackRoot"
    local materialHelper = blackObj.transform:GetComponent(typeof(CS.EffectMaterialHelper))
    if materialHelper then
      materialHelper.characterRoot = petObj
    end
    local multiColor = blackObj.transform:GetComponent(typeof(CS.EffectAutoMultiCol))
    if multiColor then
      multiColor.characterRoot = petObj
    end
    if self.runtimePetGetData then
      self.runtimePetGetData.blackObj = blackObj
    end
    self:setPetBlackRootColor(C_Color(0, 0, 0, 0))
    if callback then
      callback(petObj, entity, request)
    end
  end)
end

function this:setPetBlackRootColor(color)
  if table.isEmpty(self.runtimePetGetData) or self.runtimePetGetData.blackObj == nil then
    return
  end
  local blackObj = self.runtimePetGetData.blackObj
  local effectMaterialHelper = blackObj.transform:GetComponent(typeof(CS.EffectMaterialHelper))
  local EffectAutoMultiColCom = blackObj.transform:GetComponent(typeof(CS.EffectAutoMultiCol))
  local material = effectMaterialHelper.insMaterial
  material:SetColor("_IB_Color", color)
  EffectAutoMultiColCom.effectMultiColor = C_Color(1, 1, 1, 1)
end

function this:_setPetGetFlashEft(bShow, petObj)
  if self._petFlashActiveJob then
    co.stop(self._petFlashActiveJob)
    self._petFlashActiveJob = nil
  end
  if not bShow then
    if L_CommonUtil.isValid(self.runtimePetGetData.petFlashObj) then
      L_CommonUtil.setObjActive(self.runtimePetGetData.petFlashObj, false)
      self.runtimePetGetData.petFlashObj.transform:SetParent(self.runtimePetGetData.modelCache)
    end
    return
  end
  local obj = self:bindPetFlashEffect(self.runtimePetGetData.petFlashObj, petObj)
  L_CommonUtil.setObjActive(obj, false)
  self._petFlashActiveJob = co.start(function()
    co.step(5)
    L_CommonUtil.setObjActive(obj, true)
  end)
  self:playFlashSound()
  self.runtimePetGetData.petFlashObj = obj
end

function this:playPetPersonalShow()
  if not self._pendingPersonalShow then
    self._pendingPersonalShow = true
    self._personalShowRetryCount = 0
  end
  if not L_CommonUtil.isValid(self.animator) then
    self.animator = nil
    self:_schedulePetPersonalShowRetry()
    return
  end
  local state = self.animator:GetState("Personl_Show")
  if state == nil then
    local idleStateName = self:_getPetGetIdleStateName()
    if idleStateName == nil then
      self:_schedulePetPersonalShowRetry()
      return
    end
    self._pendingPersonalShow = false
    self._personalShowRetryCount = 0
    self.animator:Play(idleStateName)
    return
  end
  self._pendingPersonalShow = false
  self._personalShowRetryCount = 0
  self.animator:Play("Personl_Show")
  self.state = "Personl_Show"
end

function this:_getPetGetIdleStateName()
  if self.animator:GetState("Personal_Idle") ~= nil then
    return "Personal_Idle"
  end
  if self.animator:GetState("Idle") ~= nil then
    return "Idle"
  end
  return nil
end

function this:_schedulePetPersonalShowRetry()
  if self._personalShowRetryCount >= PERSONAL_SHOW_RETRY_MAX then
    self._pendingPersonalShow = false
    self._personalShowRetryCount = 0
    return
  end
  self._personalShowRetryCount = self._personalShowRetryCount + 1
  L_TimerManager:newOrResetTimer(self, "petPersonalShowRetry", function()
    if self._pendingPersonalShow then
      self:playPetPersonalShow()
    end
  end, PERSONAL_SHOW_RETRY_INTERVAL)
end

function this:stateNotifyFunc(index, notifyType, stateName)
  if index ~= 0 or notifyType ~= StateNotifyType.Complete or stateName ~= "Personl_Show" or not L_CommonUtil.isValid(self.animator) then
    return
  end
  local idleStateName = self:_getPetGetIdleStateName()
  if self.animator:GetCurrentStateName(0) == "Personl_Show" and idleStateName ~= nil then
    self.state = nil
    self.animator:CrossFadeInFixedTime(idleStateName, 0.3, -1, 0, 0)
  end
end

function this:_recyclePetGetModel(placePet)
  self:_clearPetGetBlackRoots(placePet.obj)
  if placePet.request then
    placePet.request:release()
    placePet.request = nil
  elseif placePet.entity then
    placePet.entity:onDestroy()
  end
  placePet.entity = nil
end

function this:_clearPetGetBlackRoots(petObj)
  if self.runtimePetGetData then
    self.runtimePetGetData.blackObj = nil
  end
  if not L_CommonUtil.isValid(petObj) then
    return
  end
  local trans = petObj.transform
  for i = trans.childCount - 1, 0, -1 do
    local child = trans:GetChild(i)
    if child.name == "blackRoot" then
      L_ResPool:destroyGo(child.gameObject)
    end
  end
end

function this:setPetGetActive(active)
  if self.runtimePetGetData and L_CommonUtil.isValid(self.runtimePetGetData.petScene) then
    if active then
      C_UISceneManager.SetSceneVisible()
      self.runtimePetGetData.petScene:SetActive(active)
    else
      self.runtimePetGetData.petScene:SetActive(active)
      C_UISceneManager.SetSceneVisible()
    end
  end
end

function this:setPetGetRot(rot)
  if not table.isEmpty(self.runtimePetGetData.placePets) then
    L_Vector3.setLocalRot(self.runtimePetGetData.placePets.obj.transform, rot)
  end
end

function this:setBlurTexture(texture)
  if L_CommonUtil.isValid(self.runtimePetGetData.bgBlur) then
    self.runtimePetGetData.bgBlur.materials[0]:SetTexture("_BaseMap", texture)
    self.tempTexture = texture
  end
end

function this:setElementTexture(texture)
  if L_CommonUtil.isValid(self.runtimePetGetData.bgElement) then
    self.runtimePetGetData.bgElement.materials[0]:SetTexture("_BaseMap", texture)
    self.runtimePetGetData.bgElement.materials[0]:SetInt("_ColorGradingEnabled", 1)
    self.runtimePetGetData.bgElement.materials[0]:SetInt("_BloomEffectIntensity", -10)
    self.tempElementTexture = texture
  end
end

function this:setPlayableDirectorTime(time)
  if self.runtimePetGetData.playableDirector then
    self.runtimePetGetData.playableDirector.time = time
  end
end

function this:releaseBlurTexture()
  if self.textureWrapper then
    local C_TextureManager = CS.Lens.Framework.Manager.TextureManager
    C_TextureManager.Release(self.textureWrapper)
  end
  if self.textureElementWrapper then
    local C_TextureManager = CS.Lens.Framework.Manager.TextureManager
    C_TextureManager.Release(self.textureElementWrapper)
  end
end

function this:ClearNestCoopPetGuid()
  self.curNestCoopCatchGuid = nil
end

function this:CheckOpenNestCoopPet()
  if self.curNestCoopCatchGuid then
    local petItem = L_PetStore:getPetItem(self.curNestCoopCatchGuid)
    if petItem == nil then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_kibo_can_not_get_info"))
      return
    end
    self:openPageGetPet({pet = petItem, ignoreNestCall = true}, nil, true)
  end
end

return this
