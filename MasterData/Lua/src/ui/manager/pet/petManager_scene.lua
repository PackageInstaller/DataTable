local this = {}
local sConcat = string.concat
local _petTpl = L_GameTpl:getPetTpl()
local _unitTpl = L_GameTpl:getUnitTpl()
local PETSCENEPATH = "Program/UIScene/Pet/pre_pethouse_ui_01.prefab"
local PETGETBLACKPATH = "Program/UIScene/pre_KiboAddBlack.prefab"
local PET_SCENE_DEFAULT_PREFAB_DISPOSE_CACHE_DURATION = 10
local PET_MODEL_DEFAULT_PREFAB_DISPOSE_CACHE_DURATION = 10
local KIBO_DRESSUP_SWITCH_EFFECT_PATH_MAP = {
  [1] = "Effect/Battle/Common/pre_kibo_dressup_change_01.prefab",
  [2] = "Effect/Battle/Common/pre_kibo_dressup_change_02.prefab",
  [3] = "Effect/Battle/Common/pre_kibo_dressup_change_03.prefab"
}
local _NormalFaceIdx = 1

local function _getPetSkinSuffix(petSkinInfo, key)
  if petSkinInfo == nil then
    return nil
  end
  local suffix = petSkinInfo[key]
  if string.isEmpty(suffix) then
    return nil
  end
  return suffix
end

local function _resolvePreviewUnitId(petConfigId, petSkinInfo)
  local unitId = _petTpl:getUnitID(_petTpl:getTplById(petConfigId))
  local skinId = petSkinInfo and petSkinInfo.skinId
  if math.isEmpty(skinId) then
    return unitId
  end
  local petSkinTpl = L_GameTpl:getPetSkinTpl()
  local skinTpl = petSkinTpl:getTplById(skinId)
  if skinTpl == nil or skinTpl.isNormal then
    return unitId
  end
  local ownerTpl = _petTpl:getTplById(petSkinTpl:getKiboId(skinTpl))
  local mappedTpl = ownerTpl and not math.isEmpty(ownerTpl.petskin) and _petTpl:getTplById(ownerTpl.petskin)
  local targetTpl = mappedTpl or ownerTpl
  return targetTpl and _petTpl:getUnitID(targetTpl) or unitId
end

local function _appendAssetSuffix(path, suffix)
  if string.isEmpty(path) or string.isEmpty(suffix) then
    return path
  end
  local newPath, replaceCount = string.gsub(path, "(%.[^%.]+)$", "_" .. suffix .. "%1", 1)
  if replaceCount == 0 then
    newPath = path .. "_" .. suffix
  end
  return newPath
end

local function _getDressupSwitchEffectPath(bodyType)
  if bodyType == nil or bodyType <= 0 then
    return nil
  end
  if bodyType <= 3 then
    return KIBO_DRESSUP_SWITCH_EFFECT_PATH_MAP[1]
  end
  if bodyType <= 5 then
    return KIBO_DRESSUP_SWITCH_EFFECT_PATH_MAP[2]
  end
  if bodyType == 6 then
    return KIBO_DRESSUP_SWITCH_EFFECT_PATH_MAP[3]
  end
  return nil
end

local function _ensurePetHouseFilterController(sceneGo)
  if not L_CommonUtil.isValid(sceneGo) then
    return nil
  end
  local sceneTrans = sceneGo.transform
  if sceneTrans == nil or sceneTrans.childCount == 0 then
    return nil
  end
  local sceneRootGo = sceneTrans:GetChild(0).gameObject
  local petHouseFilterController = sceneRootGo:GetComponent(typeof(CS.PetHouseFilterController))
  petHouseFilterController = petHouseFilterController or sceneRootGo:AddComponent(typeof(CS.PetHouseFilterController))
  return petHouseFilterController
end

local function _getPetDetailScenePath(customSceneId)
  local scenePath = L_CommonUtil.getMultiPlatformScenePath(PETSCENEPATH)
  if customSceneId ~= nil and customSceneId ~= 0 then
    local suffix
    if customSceneId < 100 then
      suffix = string.format("%02d", customSceneId)
    else
      suffix = tostring(customSceneId)
    end
    scenePath = L_CommonUtil.getMultiPlatformScenePath(sConcat("Program/UIScene/Pet/pre_pethouse_ui_", suffix, ".prefab"))
  end
  return scenePath
end

function this:loadPetDetailScene(customSceneId, prefabDisposeCacheDuration)
  local scenePath = _getPetDetailScenePath(customSceneId)
  C_UIMgr.uiLoader:SetPrefabDisposeCacheDuration(scenePath, prefabDisposeCacheDuration or PET_SCENE_DEFAULT_PREFAB_DISPOSE_CACHE_DURATION)
  if self.runtimeData and self.runtimeData.petScene then
    if self._curCustomSceneId == customSceneId then
      C_UISceneManager.SetSceneVisible()
      self.runtimeData.petScene:ActiveTrans(true)
      _ensurePetHouseFilterController(self.runtimeData.petScene)
      return
    end
    self:removePetScene()
  end
  C_UISceneManager.SetSceneVisible()
  self._sceneLoadToken = (self._sceneLoadToken or 0) + 1
  self._curCustomSceneId = customSceneId
  self.runtimeData = require("ui.manager.pet.petSceneRuntimeData").new(L_ResPool:syncGameObject(scenePath))
  local sceneTrans = self.runtimeData.petScene.transform
  sceneTrans:SetParent(C_LuaUtility.GetRootNode())
  L_Vector3.setPos(sceneTrans, C_UIMgr.SceneLoadDefaultPosition)
  L_Vector3.setRot(sceneTrans, L_Vector3.zero)
  _ensurePetHouseFilterController(self.runtimeData.petScene)
end

function this:asyncLoadPetDetailScene(customSceneId, callback, prefabDisposeCacheDuration)
  local scenePath = _getPetDetailScenePath(customSceneId)
  C_UIMgr.uiLoader:SetPrefabDisposeCacheDuration(scenePath, prefabDisposeCacheDuration or PET_SCENE_DEFAULT_PREFAB_DISPOSE_CACHE_DURATION)
  if self.runtimeData and self.runtimeData.petScene then
    if self._curCustomSceneId == customSceneId then
      C_UISceneManager.SetSceneVisible()
      self.runtimeData.petScene:ActiveTrans(true)
      _ensurePetHouseFilterController(self.runtimeData.petScene)
      if callback then
        callback()
      end
      return
    end
    self:removePetScene()
  end
  C_UISceneManager.SetSceneVisible()
  self._sceneLoadToken = (self._sceneLoadToken or 0) + 1
  local loadToken = self._sceneLoadToken
  L_ResPool:asyncGameObject(scenePath, function(id, go)
    if loadToken ~= self._sceneLoadToken then
      if L_CommonUtil.isValid(go) then
        L_ResPool:destroyGo(go)
      end
      return
    end
    self._curCustomSceneId = customSceneId
    self.runtimeData = require("ui.manager.pet.petSceneRuntimeData").new(go)
    local sceneTrans = self.runtimeData.petScene.transform
    sceneTrans:SetParent(C_LuaUtility.GetRootNode())
    L_Vector3.setPos(sceneTrans, C_UIMgr.SceneLoadDefaultPosition)
    L_Vector3.setRot(sceneTrans, L_Vector3.zero)
    _ensurePetHouseFilterController(self.runtimeData.petScene)
    if callback then
      callback()
    end
  end)
end

function this:removePetScene()
  self._sceneLoadToken = (self._sceneLoadToken or 0) + 1
  L_TimerManager:clearTimer(self)
  if self._petTransMatJob then
    co.stop(self._petTransMatJob)
    self._petTransMatJob = nil
  end
  if self._petFlashActiveJob then
    co.stop(self._petFlashActiveJob)
    self._petFlashActiveJob = nil
  end
  self:removePetModel()
  if self.runtimeData then
    self.runtimeData:destroy()
    self.runtimeData = nil
  end
  self._curCustomSceneId = nil
  C_UISceneManager.SetSceneVisible()
  self:stopFlashSound()
end

function this:SetBiologyData(isFeed)
  if self.runtimeData ~= nil and L_CommonUtil.isValid(self.runtimeData.petScene) then
    local petHouseFilterController = _ensurePetHouseFilterController(self.runtimeData.petScene)
    if petHouseFilterController then
      petHouseFilterController:SetBiologyData()
      local curPlacePet = self:getInPlacePet()
      if table.isEmpty(curPlacePet) or math.isEmpty(curPlacePet.configId) then
        return
      end
      local tpl = _petTpl:getTplById(curPlacePet.configId)
      if not tpl then
        return
      end
      local curBodyType = _petTpl:getBodyType(tpl) or 1
      local cfgScale
      if isFeed then
        cfgScale = L_GameConstTpl:getData("KIBO_FRUIT_CAMERA_FOV_PARAM", L_Const.GameTplType.list_float)
      else
        cfgScale = L_GameConstTpl:getData("KIBO_SOUL_CAMERA_FOV_PARAM", L_Const.GameTplType.list_float)
      end
      petHouseFilterController:SetEndValue(cfgScale and cfgScale[curBodyType])
    end
  end
end

function this:_getPetPreviewVariantKey(petConfigId, isSpecial, petSkinInfo)
  local unitSuffix = _getPetSkinSuffix(petSkinInfo, "unitSuffix") or ""
  local animatorSuffix = _getPetSkinSuffix(petSkinInfo, "animatorSuffix") or ""
  return string.format("%s_%s_%s_%s", tostring(petConfigId), tostring(isSpecial or 0), unitSuffix, animatorSuffix)
end

function this:_getPetPreviewResInfo(petConfigId, isSpecial, petSkinInfo)
  local unitId = _resolvePreviewUnitId(petConfigId, petSkinInfo)
  local unitTpl = L_GameTpl:getUnitTpl()
  local unit = unitTpl:getTplById(unitId)
  local path = L_GameUtil.getAvatarModelPathByUnitId(unitId, L_Const.avatarModelIndex.UnitModel)
  if isSpecial and isSpecial ~= 0 then
    local specialParm = unitTpl:getSpecialParm(unit)
    local replaceStr = specialParm and specialParm[isSpecial]
    if replaceStr then
      path = _appendAssetSuffix(path, replaceStr)
    end
  end
  local unitSuffix = _getPetSkinSuffix(petSkinInfo, "unitSuffix")
  if unitSuffix then
    path = _appendAssetSuffix(path, unitSuffix)
  end
  local previewPetData
  local animatorSuffix = _getPetSkinSuffix(petSkinInfo, "animatorSuffix")
  local isUnitMapped = unitId ~= _petTpl:getUnitID(_petTpl:getTplById(petConfigId))
  if animatorSuffix or isUnitMapped then
    local animatorConfigPath = L_GameUtil.getAnimatorControllerPathByUnitId(unitId, L_Const.avatarAnimatorConfigIndex.uiPreview)
    animatorConfigPath = _appendAssetSuffix(animatorConfigPath, animatorSuffix)
    if not string.isEmpty(animatorConfigPath) then
      previewPetData = {id = petConfigId, animatorConfigPath = animatorConfigPath}
    end
  end
  return path, previewPetData, self:_getPetPreviewVariantKey(petConfigId, isSpecial, petSkinInfo)
end

local function _destroyCachedPetModel(obj)
  if L_CommonUtil.isValid(obj) then
    L_ResPool:destroyGo(obj)
  end
end

function this:_usePetModelCache(runtimeData, modelKey)
  if runtimeData == nil or runtimeData.petLfuCache == nil then
    return
  end
  runtimeData.petLfuCache:SetExcludes({
    [modelKey] = true
  })
  local evicted = runtimeData.petLfuCache:Use(modelKey)
  runtimeData.petLfuKeys[modelKey] = true
  if evicted ~= nil then
    runtimeData.petLfuKeys[evicted] = nil
    _destroyCachedPetModel(runtimeData.petCache[evicted])
    runtimeData.petCache[evicted] = nil
  end
end

function this:_takePetModelCache(runtimeData, modelKey)
  if runtimeData == nil then
    return nil
  end
  local obj = runtimeData.petCache[modelKey]
  runtimeData.petCache[modelKey] = nil
  if L_CommonUtil.isValid(obj) then
    return obj
  end
  return nil
end

function this:_cachePetModel(runtimeData, modelKey, obj)
  if not L_CommonUtil.isValid(obj) then
    return
  end
  if not (runtimeData ~= nil and runtimeData == self.runtimeData and runtimeData.petLfuCache ~= nil and runtimeData.petLfuKeys[modelKey]) or not L_CommonUtil.isValid(runtimeData.modelCache) then
    _destroyCachedPetModel(obj)
    return
  end
  if L_CommonUtil.isValid(runtimeData.petCache[modelKey]) then
    _destroyCachedPetModel(obj)
    return
  end
  obj:SetActive(false)
  obj.transform:SetParent(runtimeData.modelCache)
  L_Vector3.setLocalPos(obj.transform, L_Vector3.zero)
  L_Vector3.setLocalRot(obj.transform, L_Vector3.zero)
  runtimeData.petCache[modelKey] = obj
end

function this:loadPetModel(petConfigId, isSpecial, isFlash, moveLeft, petSkinInfo, prefabDisposeCacheDuration)
  self:stopFlashSound()
  if math.isEmpty(petConfigId) then
    self:removePetModel()
    return
  end
  local modelKey = self:_getPetPreviewVariantKey(petConfigId, isSpecial, petSkinInfo)
  local curPlacePet = self:getInPlacePet()
  if not table.isEmpty(curPlacePet) and curPlacePet.modelKey == modelKey then
    self:_setPetFlashEft(isFlash, curPlacePet.obj)
    return
  end
  self:removePetModel()
  self:_usePetModelCache(self.runtimeData, modelKey)
  local pointTrans = self.runtimeData.petPoints
  local tpl = _petTpl:getTplById(petConfigId)
  local posList = _petTpl:getUnitCameraPosition(tpl)
  if moveLeft == true then
    self:setCameraNodePos(L_Vector3.new(posList[1] - 1, posList[2], posList[3]))
  else
    self:setCameraNodePos(L_Vector3.new(posList[1], posList[2], posList[3]))
  end
  local petObj, entity
  if not table.isEmpty(self.runtimeData.placePets) then
    petObj = self.runtimeData.placePets.obj
    entity = self.runtimeData.placePets.entity
  else
    petObj, entity = self:_fetchPetModel(petConfigId, isSpecial, petSkinInfo, prefabDisposeCacheDuration)
  end
  self:processPetModel(petConfigId, isFlash, pointTrans, tpl, petObj, entity, modelKey)
end

function this:asyncLoadPetModel(petConfigId, isSpecial, isFlash, moveLeft, callback, petSkinInfo, petStarColorId, prefabDisposeCacheDuration)
  self:stopFlashSound()
  if math.isEmpty(petConfigId) then
    self:removePetModel()
    return
  end
  local modelKey = self:_getPetPreviewVariantKey(petConfigId, isSpecial, petSkinInfo)
  local curPlacePet = self:getInPlacePet()
  if not table.isEmpty(curPlacePet) and curPlacePet.modelKey == modelKey then
    self:_setPetFlashEft(isFlash, curPlacePet.obj)
    self:setPetModelStarColor(petStarColorId, curPlacePet.obj)
    if callback then
      callback()
    end
    return
  end
  if self._pendingModelKey == modelKey then
    if callback then
      callback()
    end
    return
  end
  self:removePetModel()
  self._pendingModelKey = modelKey
  self:setPetInfo(petConfigId, isSpecial, isFlash, moveLeft, callback, petSkinInfo, petStarColorId, prefabDisposeCacheDuration)
end

function this:setPetInfo(petConfigId, isSpecial, isFlash, moveLeft, callback, petSkinInfo, petStarColorId, prefabDisposeCacheDuration)
  if self.runtimeData ~= nil then
    local runtimeData = self.runtimeData
    local pointTrans = runtimeData.petPoints
    local tpl = _petTpl:getTplById(petConfigId)
    local modelKey = self:_getPetPreviewVariantKey(petConfigId, isSpecial, petSkinInfo)
    self:_usePetModelCache(runtimeData, modelKey)
    local posList = _petTpl:getUnitCameraPosition(tpl)
    if moveLeft == true then
      self:setCameraNodePos(L_Vector3.new(posList[1] - 1, posList[2], posList[3]))
    else
      self:setCameraNodePos(L_Vector3.new(posList[1], posList[2], posList[3]))
    end
    self:setStarSoulCamPos(tpl)
    local petObj, entity
    if not table.isEmpty(self.runtimeData.placePets) then
      petObj = self.runtimeData.placePets.obj
      entity = self.runtimeData.placePets.entity
      self:processPetModel(petConfigId, isFlash, pointTrans, tpl, petObj, entity, modelKey, petStarColorId)
      self.runtimeData:refreshBlend()
      self:applyCurCamMode()
      if callback then
        callback()
      end
    else
      self:_asyncFetchPetModel(petConfigId, isSpecial, petSkinInfo, runtimeData, prefabDisposeCacheDuration, function(petObj, entity)
        if self._pendingModelKey ~= modelKey or self.runtimeData ~= runtimeData then
          if entity then
            entity:onDestroy()
          end
          if L_CommonUtil.isValid(petObj) then
            self:_cachePetModel(runtimeData, modelKey, petObj)
          end
          return
        end
        self._pendingModelKey = nil
        self:processPetModel(petConfigId, isFlash, pointTrans, tpl, petObj, entity, modelKey, petStarColorId)
        self.runtimeData:refreshBlend()
        self:applyCurCamMode()
        if callback then
          callback()
        end
      end)
    end
  else
    self._pendingModelKey = nil
  end
end

function this:processPetModel(petConfigId, isFlash, pointTrans, tpl, petObj, entity, modelKey, petStarColorId)
  local rotationOffset = C_GameObject("RotationOffset")
  rotationOffset.transform:SetParent(pointTrans)
  L_Vector3.setLocalPos(rotationOffset.transform, L_Vector3.zero)
  L_Vector3.setLocalRot(rotationOffset.transform, L_Vector3.zero)
  L_Vector3.setSize(rotationOffset.transform, 1)
  petObj.transform:SetParent(rotationOffset.transform)
  local unitId = L_GameUtil.getUnitIdByRole(petConfigId, L_Const.roleType.pet)
  local all_stage_scale = _petTpl:getUnitScale(tpl) or 10000
  local unitTpl = _unitTpl:getTplById(unitId)
  local worldScale = _unitTpl:getModelScale(unitTpl)
  local scale = all_stage_scale / 10000
  L_Vector3.setSize(petObj.transform, scale * worldScale)
  local position = _petTpl:getUnitPosition(tpl)
  if table.isEmpty(position) then
    L_Vector3.setLocalPos(petObj.transform, L_Vector3.zero)
  else
    L_Vector3.setLocalPos(petObj.transform, L_Vector3.new(position[1], position[2], position[3]))
  end
  local rot = L_Vector3.zero
  L_Vector3.setLocalRot(petObj.transform, rot)
  petObj:ActiveTrans(true)
  local petTpl = _petTpl:getTplById(petConfigId)
  local rotationType = _petTpl:getUnitRotationType(petTpl)
  self.runtimeData.placePets = {
    obj = petObj,
    configId = petConfigId,
    modelKey = modelKey,
    entity = entity,
    unitId = unitId,
    rotationType = rotationType,
    rotationRoot = pointTrans
  }
  self:_setPetFlashEft(isFlash, petObj)
  self:setPetModelStarColor(petStarColorId, petObj)
  local hipBoneTrans = L_GameUtil.findTranByName(petObj, "Hips")
  local neckBoneTrans = L_GameUtil.findTranByName(petObj, "Neck")
  if hipBoneTrans and neckBoneTrans then
    local hipPos = hipBoneTrans.position
    local neckPos = neckBoneTrans.position
    local centerPos = (hipPos + neckPos) * 0.5
    rotationOffset.transform.position = centerPos
    local localPos = L_Vector3.getLocalPos(rotationOffset.transform)
    local newPos = L_Vector3.new(-localPos.x, 0, -localPos.z)
    L_Vector3.setLocalPos(rotationOffset.transform, newPos)
  end
  local disableShadowObjName = _petTpl:getNoShadow(petTpl)
  if self._petTransMatJob then
    co.stop(self._petTransMatJob)
    self._petTransMatJob = nil
  end
  self._petTransMatJob = co.start(function()
    co.step(2)
    local renderers = petObj:GetComponentsInChildren(typeof(CS.UnityEngine.SkinnedMeshRenderer))
    for i = 0, renderers.Length - 1 do
      local materials = renderers[i].sharedMaterials
      for j = 0, materials.Length - 1 do
        local material = materials[j]
        if material and material.shader then
          local shaderName = material.shader.name
          if string.find(shaderName, "Transparent") or string.find(shaderName, "Expression") or string.find(shaderName, "ImmuneBuff") then
            local targetQueue = material.shader.renderQueue + 1500
            if 4999 < targetQueue then
              material.renderQueue = 4999
            else
              material.renderQueue = targetQueue
            end
          end
        else
          print("Material: null")
        end
      end
    end
    co.step(2)
    for _, objName in ipairs(disableShadowObjName) do
      local targetObj = L_GameUtil.findTranByName(petObj, objName)
      if targetObj then
        local skinnedMeshRenderer = targetObj:GetComponent(typeof(CS.UnityEngine.SkinnedMeshRenderer))
        if skinnedMeshRenderer then
          local sharedMaterials = skinnedMeshRenderer.sharedMaterials
          for k = 0, sharedMaterials.Length - 1 do
            local mat = sharedMaterials[k]
            if mat then
              mat:EnableKeyword("_DISABLE_SHADOW_RECEIVE")
            end
          end
        end
      end
    end
  end)
end

function this:loadBlackPetModel(petConfigId)
  if math.isEmpty(petConfigId) then
    self:removePetModel()
    return
  end
  local curPlacePet = self:getInPlacePet()
  if not table.isEmpty(curPlacePet) and curPlacePet.configId == petConfigId then
    self:_setPetFlashEft(isFlash, curPlacePet.obj)
    return
  end
  self:removePetModel()
  local pointTrans = self.runtimeData.petPoints
  local tpl = _petTpl:getTplById(petConfigId)
  local posList = _petTpl:getUnitCameraPosition(tpl)
  self:setCameraNodePos(L_Vector3.new(posList[1], posList[2], posList[3]))
  local petObj, entity
  if not table.isEmpty(self.runtimeData.placePets) then
    petObj = self.runtimeData.placePets.obj
    entity = self.runtimeData.placePets.entity
  else
    petObj, entity = self:_fetchPetModel(petConfigId)
  end
  petObj.transform:SetParent(pointTrans)
  local unitId = L_GameUtil.getUnitIdByRole(petConfigId, L_Const.roleType.pet)
  local all_stage_scale = _petTpl:getUnitScale(tpl) or 10000
  local unitTpl = _unitTpl:getTplById(unitId)
  local worldScale = _unitTpl:getModelScale(unitTpl)
  local scale = all_stage_scale / 10000
  L_Vector3.setSize(petObj.transform, scale * worldScale)
  local position = _petTpl:getUnitPosition(tpl)
  if table.isEmpty(position) then
    L_Vector3.setLocalPos(petObj.transform, L_Vector3.zero)
  else
    L_Vector3.setLocalPos(petObj.transform, L_Vector3.new(position[1], position[2], position[3]))
  end
  local rot = L_Vector3.zero
  L_Vector3.setLocalRot(petObj.transform, rot)
  petObj:ActiveTrans(true)
  local petTpl = _petTpl:getTplById(petConfigId)
  local rotationType = _petTpl:getUnitRotationType(petTpl)
  self.runtimeData.placePets = {
    obj = petObj,
    configId = petConfigId,
    entity = entity,
    unitId = unitId,
    rotationType = rotationType,
    rotationRoot = pointTrans
  }
  local blackObj = L_ResPool:syncGameObject(PETGETBLACKPATH)
  blackObj.transform:Reset(petObj.transform)
  blackObj.transform.localScale = L_Vector3.one
  blackObj.transform.localPosition = L_Vector3.zero
  blackObj.name = "blackRoot"
  local EffectMaterialHelperCom = blackObj.transform:GetComponent(typeof(CS.EffectMaterialHelper))
  if EffectMaterialHelperCom then
    EffectMaterialHelperCom.characterRoot = petObj
  end
  local EffectAutoMultiColCom = blackObj.transform:GetComponent(typeof(CS.EffectAutoMultiCol))
  if EffectAutoMultiColCom then
    EffectAutoMultiColCom.characterRoot = petObj
  end
  self.runtimeData.blackObj = blackObj
  self:_setPetBlackColor(C_Color(0, 0, 0, 1))
  blackObj:SetActive(false)
  blackObj:SetActive(true)
end

function this:_setPetBlackColor(color)
  if table.isEmpty(self.runtimeData) or self.runtimeData.blackObj == nil then
    return
  end
  local blackObj = self.runtimeData.blackObj
  local effectMaterialHelper = blackObj.transform:GetComponent(typeof(CS.EffectMaterialHelper))
  local EffectAutoMultiColCom = blackObj.transform:GetComponent(typeof(CS.EffectAutoMultiCol))
  local material = effectMaterialHelper.insMaterial
  material:SetColor("_IB_Color", color)
  local percent = 1 - color.a
  EffectAutoMultiColCom.effectMultiColor = C_Color(percent, percent, percent, 1)
end

function this:removePetModel()
  self._pendingModelKey = nil
  if self._petTransMatJob then
    co.stop(self._petTransMatJob)
    self._petTransMatJob = nil
  end
  if self.runtimeData == nil or table.isEmpty(self.runtimeData.placePets) then
    return
  end
  self:_recyclePetModel(self.runtimeData.placePets.configId, self.runtimeData.placePets.obj, self.runtimeData.placePets.modelKey)
  self.runtimeData.placePets = nil
  self:_setPetFlashEft(false)
  self:stopFlashSound()
end

function this:getInPlacePet()
  if self.runtimeData == nil then
    return nil
  end
  return self.runtimeData.placePets
end

function this:_fetchPetModel(petConfigId, isSpecial, petSkinInfo, prefabDisposeCacheDuration)
  local path, previewPetData, modelKey = self:_getPetPreviewResInfo(petConfigId, isSpecial, petSkinInfo)
  local obj = self:_takePetModelCache(self.runtimeData, modelKey)
  if not obj then
    C_UIMgr.uiLoader:SetPrefabDisposeCacheDuration(path, prefabDisposeCacheDuration or PET_MODEL_DEFAULT_PREFAB_DISPOSE_CACHE_DURATION)
    obj = L_ResPool:syncGameObject(path)
  end
  local animator = L_CommonUtil.getModComponent(typeof(C_PlayableAnimator), obj)
  animator.cullingMode = C_AnimatorCullingMode.AlwaysAnimate
  animator.updateMode = C_PlayableAnimator.UpdateMode.LateUpdate
  animator.rootMotionController.selfApplyRootMotion = true
  obj.name = sConcat("pet_", petConfigId)
  local needAnimaList = {"Idle"}
  local entity = L_EntityManager:generatePreviewPet(petConfigId, obj, previewPetData, needAnimaList, nil, nil, C_EEntityEntranceType.PetDetail)
  entity.playableAnimator:Play("Idle")
  return obj, entity
end

function this:_asyncFetchPetModel(petConfigId, isSpecial, petSkinInfo, runtimeData, prefabDisposeCacheDuration, callback)
  local path, previewPetData, modelKey = self:_getPetPreviewResInfo(petConfigId, isSpecial, petSkinInfo)
  local obj = self:_takePetModelCache(runtimeData, modelKey)
  local needAnimaList = {"Idle"}
  if obj then
    local entity = L_EntityManager:generatePreviewPet(petConfigId, obj, previewPetData, needAnimaList, nil, nil, C_EEntityEntranceType.PetDetail)
    self:setPetAnim(petConfigId, obj, entity)
    if callback then
      callback(obj, entity)
    end
  else
    C_UIMgr.uiLoader:SetPrefabDisposeCacheDuration(path, prefabDisposeCacheDuration or PET_MODEL_DEFAULT_PREFAB_DISPOSE_CACHE_DURATION)
    L_ResPool:asyncGameObject(path, function(id, obj)
      local entity = L_EntityManager:generatePreviewPet(petConfigId, obj, previewPetData, needAnimaList, nil, nil, C_EEntityEntranceType.PetDetail)
      self:setPetAnim(petConfigId, obj, entity)
      if callback then
        callback(obj, entity)
      end
    end)
  end
end

function this:setPetAnim(petConfigId, obj, entity)
  local animator = L_CommonUtil.getModComponent(typeof(C_PlayableAnimator), obj)
  animator.cullingMode = C_AnimatorCullingMode.AlwaysAnimate
  animator.updateMode = C_PlayableAnimator.UpdateMode.LateUpdate
  animator.rootMotionController.selfApplyRootMotion = true
  obj.name = sConcat("pet_", petConfigId)
  entity.playableAnimator:Play("Idle")
end

function this:_recyclePetModel(petConfigId, petObj, modelKey)
  if self.runtimeData.placePets ~= nil and self.runtimeData.placePets.entity ~= nil then
    self.runtimeData.placePets.entity:onDestroy()
  end
  if petObj ~= nil then
    local rotationOffset = petObj.transform.parent
    petObj:SetActive(false)
    self:_cachePetModel(self.runtimeData, modelKey or petConfigId, petObj)
    if L_CommonUtil.isValid(rotationOffset) and rotationOffset.name == "RotationOffset" then
      C_GameObject.Destroy(rotationOffset.gameObject)
    end
  end
end

function this:bindPetFlashEffect(flashObj, petObj, hideBeforeBind)
  if not L_CommonUtil.isValid(flashObj) then
    local mediaPackTpl = L_GameTpl:getMediaPackTplTpl()
    local petFlashKey = L_GameTpl:getGameConstTpl():getData("PET_FLASH_EFFECT_PATH_PAGE", L_Const.GameTplType.string)
    local path = mediaPackTpl:getPath(mediaPackTpl:getTplByKey(petFlashKey))
    flashObj = L_ResPool:syncGameObject(path)
  end
  if hideBeforeBind then
    L_CommonUtil.setObjActive(flashObj, false)
  end
  local flashTrans = flashObj.transform
  local materialHelper = flashTrans:GetComponentInChildren(typeof(CS.EffectMaterialHelper))
  if materialHelper then
    materialHelper.characterRoot = petObj
  end
  local immuneBuffHelper = flashTrans:GetComponentInChildren(typeof(CS.ImmuneBuffHelper))
  if immuneBuffHelper then
    immuneBuffHelper.characterRoot = petObj
  end
  local bindMeshEffect = flashTrans:GetComponentInChildren(typeof(CS.Lens.Gameplay.Modules.BigWorld.BindMeshEffect))
  if bindMeshEffect then
    bindMeshEffect:BindMeshBody(petObj)
  end
  flashTrans:SetParent(petObj.transform)
  L_Vector3.setLocalPos(flashTrans, L_Vector3.zero)
  L_Vector3.setLocalRot(flashTrans, L_Vector3.zero)
  L_Vector3.setSize(flashTrans, 1)
  return flashObj
end

function this:_setPetFlashEft(bShow, petObj)
  if not bShow then
    if L_CommonUtil.isValid(self.runtimeData.petFlashObj) then
      L_CommonUtil.setObjActive(self.runtimeData.petFlashObj, false)
      self.runtimeData.petFlashObj.transform:SetParent(self.runtimeData.modelCache)
    end
    return
  end
  local obj = self:bindPetFlashEffect(self.runtimeData.petFlashObj, petObj, true)
  self._petFlashActiveJob = co.start(function()
    co.step(5)
    L_CommonUtil.setObjActive(obj, true)
  end)
  self:playFlashSound()
  self.runtimeData.petFlashObj = obj
end

function this:setPetModelStarColor(starColorId, petObj)
  local biologyData = L_CommonUtil.getModComponent(typeof(C_BiologyAvatar), petObj)
  if biologyData then
    biologyData:SetStarColor(starColorId and starColorId or 0)
  end
end

function this:setSceneArtActive(active)
  if self.runtimeData ~= nil and L_CommonUtil.isValid(self.runtimeData.petScene) then
    if active then
      C_UISceneManager.SetSceneVisible()
      self.runtimeData.petScene:SetActive(active)
    else
      self.runtimeData.petScene:SetActive(active)
      C_UISceneManager.SetSceneVisible()
    end
  end
end

function this:SetPetRotDisable(isDisable)
  self.isDisablePetRot = isDisable
end

function this:setScenePetRot(rot)
  if self.isDisablePetRot then
    return
  end
  if self.runtimeData == nil or table.isEmpty(self.runtimeData.placePets) then
    return
  end
  if self.runtimeData.placePets.rotationType == 1 then
    local newRot = L_Vector3.new(rot.x, rot.y - 45, rot.z)
    L_Vector3.setLocalRot(self.runtimeData.placePets.rotationRoot.transform, newRot)
  elseif self.runtimeData.placePets.rotationType == 2 then
    L_Vector3.setLocalRot(self.runtimeData.placePets.obj.transform, rot)
  end
end

function this:switchToFeed()
  self.curCamMode = L_PetConst.EnumCamName.Feed
  self:SetBiologyData(true)
  self:switchCam(L_PetConst.EnumCamName.Feed)
end

function this:switchToStarSoul()
  self.curCamMode = L_PetConst.EnumCamName.StarSoul
  self:SetBiologyData(false)
  self:switchCam(L_PetConst.EnumCamName.StarSoul)
end

function this:applyCurCamMode()
  if self.curCamMode == L_PetConst.EnumCamName.StarSoul then
    self:switchToStarSoul()
  else
    self:switchToFeed()
  end
end

function this:switchCam(camName)
  if not self.runtimeData or not self.runtimeData.cameraNodeData then
    return
  end
  if self.runtimeData.curCamName == camName then
    return
  end
  self.runtimeData:refreshBlend()
  for name, cameraData in pairs(self.runtimeData.cameraNodeData) do
    if cameraData.camera then
      cameraData.camera.enabled = true
      cameraData.camera.Priority = name == camName and 160 or 150
    end
  end
  self.runtimeData.curCamName = camName
end

function this:setStarSoulCamPos(tpl)
  if not tpl then
    return
  end
  if not self.runtimeData or not L_CommonUtil.isValid(self.runtimeData.starSoulCamNode) then
    return
  end
  local posList = _petTpl:getStaroulCamPos(tpl)
  local rotList = _petTpl:getStarsoulCamRot(tpl)
  if posList and #posList == 3 then
    L_Vector3.setLocalPos(self.runtimeData.starSoulCamNode.transform, L_Vector3.new(posList[1], posList[2], posList[3]))
  end
  if rotList and #rotList == 3 then
    L_Vector3.setLocalRot(self.runtimeData.starSoulCamNode.transform, L_Vector3.new(rotList[1], rotList[2], rotList[3]))
  end
end

function this:setCameraNodePos(pos)
  if L_CommonUtil.isValid(self.runtimeData.cameraNode) then
    L_Vector3.setLocalPos(self.runtimeData.cameraNode.transform, pos)
  end
end

function this:setCameraNodePosOffset(pos)
  if L_CommonUtil.isValid(self.runtimeData.cameraNode) then
    local oldPos = L_Vector3.getLocalPos(self.runtimeData.cameraNode.transform)
    local newPos = oldPos + pos
    L_Vector3.setLocalPos(self.runtimeData.cameraNode.transform, newPos)
  end
end

function this:setCameraNodeRotOffset(rot)
  if L_CommonUtil.isValid(self.runtimeData.cameraNode) then
    local oldRot = L_Vector3.getLocalRot(self.runtimeData.cameraNode.transform)
    local newRot = oldRot + rot
    L_Vector3.setLocalRot(self.runtimeData.cameraNode.transform, newRot)
  end
end

function this:playExpression(index)
  local curPlacePet = self:getInPlacePet()
  if table.isEmpty(curPlacePet) then
    return
  end
  local petObj = curPlacePet.obj
  local modelControl = petObj:GetComponent(typeof(C_ModelControl))
  if modelControl == nil then
    return
  end
  self.expression = modelControl:GetComponentByType(typeof(CS.KiboExpression))
  if not self.expression then
    error("奇波缺少KiboExpression组件")
    return
  end
  if index == nil then
    index = _NormalFaceIdx
  end
  self.expression.LockExpression = false
  self.expression:SetEye(index)
  self.expression:SetMouth(index)
  if index ~= _NormalFaceIdx then
    self.expression.LockExpression = true
  end
end

function this:playFlashSound()
  L_TimerManager:newOrResetTimer(self, "playFlashSound", function()
    if L_CommonUtil.isValid(self.flashSound) then
      C_AudioManager.FreeSource(self.flashSound)
      self.flashSound = nil
    end
    self.flashSound = C_AudioManager.Play("Play_SFX_CREAT_Common_FX_Shining_System")
  end, 0.5)
end

function this:stopFlashSound()
  L_TimerManager:stopTimer(self, "playFlashSound")
  if L_CommonUtil.isValid(self.flashSound) then
    C_AudioManager.FreeSource(self.flashSound)
    self.flashSound = nil
  end
end

function this:playDressupSwitchEffect(bodyType)
  if self.runtimeData == nil then
    return
  end
  local effectPath = _getDressupSwitchEffectPath(bodyType)
  if string.isEmpty(effectPath) then
    return
  end
  local curPlacePet = self:getInPlacePet()
  if table.isEmpty(curPlacePet) or not L_CommonUtil.isValid(curPlacePet.obj) then
    return
  end
  local targetTrans = L_CommonUtil.findTranByName("Global", curPlacePet.obj.transform) or curPlacePet.obj.transform
  if not L_CommonUtil.isValid(targetTrans) then
    return
  end
  if L_CommonUtil.isValid(self.runtimeData.dressupSwitchEffect) then
    L_ResPool:destroyGo(self.runtimeData.dressupSwitchEffect)
    self.runtimeData.dressupSwitchEffect = nil
  end
  local effectObj = L_ResPool:syncGameObject(effectPath)
  if not L_CommonUtil.isValid(effectObj) then
    return
  end
  effectObj.transform:SetParent(targetTrans)
  L_Vector3.setLocalPos(effectObj.transform, L_Vector3.zero)
  L_Vector3.setLocalRot(effectObj.transform, L_Vector3.zero)
  effectObj.transform.localScale = C_Vector3(effectObj.transform.localScale.x * 2, effectObj.transform.localScale.y * 2, effectObj.transform.localScale.z * 2)
  effectObj:ActiveTrans(true)
  self.runtimeData.dressupSwitchEffect = effectObj
end

local PetModelLoadUsage = {
  default = "default",
  petGet = "petGet",
  formation = "formation",
  formationAsync = "formationAsync",
  timeline = "timeline",
  catalog = "catalog"
}
this.PetModelLoadUsage = PetModelLoadUsage
local PET_MODEL_NEED_ANIMS = {"Idle"}
local _entranceTypeMap

local function _entranceType(key)
  if _entranceTypeMap == nil then
    _entranceTypeMap = {
      PetDetail = C_EEntityEntranceType.PetDetail,
      PetGet = C_EEntityEntranceType.PetGet,
      FormationPet = C_EEntityEntranceType.FormationPet,
      PetCatalog = C_EEntityEntranceType.PetCatalog
    }
  end
  return key and _entranceTypeMap[key] or C_EEntityEntranceType.None
end

local function _recycleSpawned(request)
  if L_CommonUtil.isValid(request.obj) then
    L_ResPool:destroyGo(request.obj)
  elseif request.handle ~= nil and not request.completed then
    L_ResPool:destroyGo(request.handle)
  end
end

local PetModelLoader = {
  resPool = {
    load = function(request, path, onLoaded)
      request.handle = L_ResPool:asyncGameObject(path, function(_, obj)
        onLoaded(obj)
      end)
    end,
    recycle = _recycleSpawned
  },
  resPoolSync = {
    load = function(_, path, onLoaded)
      onLoaded(L_ResPool:syncGameObject(path))
    end,
    recycle = _recycleSpawned
  },
  uiLoader = {
    load = function(request, path, onLoaded)
      request.handle = C_UIMgr.uiLoader:SpawnAsync(path, function(_, obj)
        if L_CommonUtil.isValid(obj) then
          obj:SetActive(false)
        end
        onLoaded(obj)
      end, nil, true, C_EAssetOperationModule.Lua, C_AssetLoadPriority.GetPriority(C_AssetLoadPriority.UI_Page))
    end,
    recycle = _recycleSpawned
  },
  instantiate = {
    load = function(request, path, onLoaded)
      request.handle = C_LuaUtility.InstantiateAsync(path, onLoaded)
    end,
    recycle = function(request)
      if request.handle ~= nil then
        C_LuaUtility.DestroyObject(request.handle)
      end
    end
  },
  provided = {
    load = function(request, _, onLoaded)
      onLoaded(request.providedObject)
    end,
    recycle = _recycleSpawned
  },
  uiPetEntity = {
    load = function(_, _, onLoaded)
      onLoaded(nil)
    end,
    recycle = function(request)
      if not request.hadEntity and request.handle ~= nil then
        C_EntityManager.RemoveEntityWithEntityId(request.handle)
      end
    end
  }
}
local PetModelEntityFactory = {
  none = function(_, _, done)
    done(nil)
  end,
  sync = function(request, previewPetData, done)
    local opts = request.opts
    done(L_EntityManager:generatePreviewPet(opts.entityId or request.configId, request.obj, previewPetData, PET_MODEL_NEED_ANIMS, nil, nil, _entranceType(request.preset.entrance)))
  end,
  async = function(request, previewPetData, done)
    L_EntityManager:generatePreviewPetAsync(request.opts.entityId or request.configId, request.obj, previewPetData, done, PET_MODEL_NEED_ANIMS, _entranceType(request.preset.entrance))
  end,
  uiPetEntity = function(request, _, done)
    local opts = request.opts
    request.handle = L_EntityManager:generateUIPetEntity(request.configId, function(entity)
      if not request.released then
        request.obj = entity and entity.gameObject or nil
      end
      done(entity)
    end, opts.isSpecial or 0, false, 0, opts.starColorId or 0, C_AnimatorControllerType.UIPreview, _entranceType(request.preset.entrance))
  end
}
local PetModelPresets = {
  [PetModelLoadUsage.default] = {
    loader = "resPool",
    entity = "sync",
    entrance = "PetDetail",
    animator = {lateUpdate = true, rootMotion = true},
    resetLocalTransform = true,
    idleAnim = true
  },
  [PetModelLoadUsage.petGet] = {
    loader = "uiPetEntity",
    entity = "uiPetEntity",
    entrance = "PetGet",
    objectFromEntity = true,
    resetLocalTransform = true,
    showAnim = "Personl_Show",
    showAnimUpdate = true
  },
  [PetModelLoadUsage.formation] = {
    loader = "resPool",
    entity = "sync",
    entrance = "FormationPet",
    animator = {lateUpdate = true, rootMotion = true},
    resetLocalTransform = true,
    idleAnim = true
  },
  [PetModelLoadUsage.formationAsync] = {
    loader = "uiLoader",
    entity = "async",
    entrance = "FormationPet",
    animator = {lateUpdate = true, rootMotion = true},
    resetLocalTransform = true,
    idleAnim = true
  },
  [PetModelLoadUsage.timeline] = {
    loader = "instantiate",
    entity = "none",
    animator = {applyRootMotion = false}
  },
  [PetModelLoadUsage.catalog] = {
    loader = "resPool",
    entity = "sync",
    entrance = "PetCatalog",
    animator = {
      enable = true,
      lateUpdate = true,
      rootMotion = true,
      skipWhenBanAnim = true
    },
    idleAnim = true
  }
}
local PetModelRequest = {}
PetModelRequest.__index = PetModelRequest

function PetModelRequest:isValid()
  if self.released or self.cancelled then
    return false
  end
  if self.slot ~= nil and self.slot[self.slotKey] ~= self then
    return false
  end
  return self.validity == nil or self.validity()
end

function PetModelRequest:_clearSlot()
  if self.slot ~= nil and self.slot[self.slotKey] == self then
    self.slot[self.slotKey] = nil
  end
end

function PetModelRequest:_dropRefs()
  self.handle = nil
  self.obj = nil
  self.entity = nil
  self.biologyData = nil
  self.providedObject = nil
  self.opts = nil
  self.validity = nil
  self.slot = nil
end

function PetModelRequest:_registerPartListeners()
  local opts = self.opts
  if opts == nil then
    return
  end
  if opts.onPartLoaded == nil and opts.onEffectPartLoaded == nil then
    return
  end
  if L_CommonUtil.isValid(self.biologyData) then
    if opts.onPartLoaded ~= nil then
      self.biologyData:AddAllPartUpdateListener(opts.onPartLoaded)
    end
    if opts.onEffectPartLoaded ~= nil then
      self.biologyData:AddAllPartUpdateListener(opts.onEffectPartLoaded)
    end
    return
  end
  if opts.onPartLoaded ~= nil then
    opts.onPartLoaded()
  end
  if opts.onEffectPartLoaded ~= nil then
    opts.onEffectPartLoaded()
  end
end

function PetModelRequest:_removePartListeners()
  local opts = self.opts
  if opts == nil or not L_CommonUtil.isValid(self.biologyData) then
    return
  end
  if opts.onPartLoaded ~= nil then
    self.biologyData:RemoveAllPartUpdateListener(opts.onPartLoaded)
  end
  if opts.onEffectPartLoaded ~= nil then
    self.biologyData:RemoveAllPartUpdateListener(opts.onEffectPartLoaded)
  end
end

function PetModelRequest:release()
  if self.released then
    return
  end
  self.released = true
  self:_clearSlot()
  self:_removePartListeners()
  self.hadEntity = self.entity ~= nil
  if self.entity ~= nil then
    self.entity:onDestroy()
    self.entity = nil
  end
  self.loader.recycle(self)
  self:_dropRefs()
end

function PetModelRequest:cancel()
  if self.released then
    return
  end
  self.cancelled = true
  self:release()
end

function PetModelRequest:disown()
  if self.released then
    return
  end
  self:_clearSlot()
  self.released = true
  self:_dropRefs()
end

function PetModelRequest:detachForCache()
  if self.released then
    return
  end
  self:_removePartListeners()
  if self.entity ~= nil then
    self.entity:onDestroy()
    self.entity = nil
  end
  self:disown()
end

function this:_newPetModelRequest(configId, opts)
  local preset = PetModelPresets[opts.usage or PetModelLoadUsage.default] or PetModelPresets[PetModelLoadUsage.default]
  local loaderName = preset.loader
  if opts.existingObject ~= nil then
    loaderName = "provided"
  elseif opts.sync and loaderName == "resPool" then
    loaderName = "resPoolSync"
  end
  local request = setmetatable({
    configId = configId,
    opts = opts,
    preset = preset,
    loader = PetModelLoader[loaderName],
    providedObject = opts.existingObject,
    validity = opts.validity,
    slot = opts.slotKey ~= nil and opts.slot or nil,
    slotKey = opts.slotKey,
    completed = false,
    cancelled = false,
    released = false
  }, PetModelRequest)
  if request.slot ~= nil then
    local pending = request.slot[request.slotKey]
    if pending ~= nil and pending ~= request and type(pending) == "table" and pending.cancel ~= nil and not pending.completed then
      pending:cancel()
    end
    request.slot[request.slotKey] = request
  end
  return request
end

function this:_setupPetModelCommon(request, entity)
  local obj = request.obj
  if not L_CommonUtil.isValid(obj) then
    return
  end
  local preset, opts = request.preset, request.opts
  obj.name = sConcat("pet_", opts.entityId or request.configId)
  local animCfg = preset.animator
  if animCfg ~= nil and (not animCfg.skipWhenBanAnim or not opts.banAnim) then
    local animator = L_CommonUtil.getModComponent(typeof(C_PlayableAnimator), obj)
    if animator then
      if animCfg.enable then
        animator.enabled = true
      end
      animator.cullingMode = C_AnimatorCullingMode.AlwaysAnimate
      if animCfg.lateUpdate then
        animator.updateMode = C_PlayableAnimator.UpdateMode.LateUpdate
      end
      if animCfg.rootMotion ~= nil and animator.rootMotionController then
        animator.rootMotionController.selfApplyRootMotion = animCfg.rootMotion
      end
      if animCfg.applyRootMotion ~= nil then
        animator.applyRootMotion = animCfg.applyRootMotion
      end
    end
  end
  if opts.parent ~= nil then
    obj.transform:SetParent(opts.parent)
    if preset.resetLocalTransform then
      L_Vector3.setLocalPos(obj.transform, L_Vector3.zero)
      L_Vector3.setLocalRot(obj.transform, L_Vector3.zero)
    end
  end
  local animName = preset.showAnim
  if animName == nil and preset.idleAnim and not opts.banAnim then
    animName = "Idle"
  end
  if animName ~= nil and entity ~= nil and entity.playableAnimator ~= nil then
    entity.playableAnimator:Play(animName)
    if preset.showAnimUpdate then
      entity.playableAnimator:Update(0)
    end
  end
  if opts.starColorId ~= nil then
    self:setPetModelStarColor(opts.starColorId, obj)
  end
end

function this:_resolvePetModelOptions(petData, opts)
  local resolved = {}
  for k, v in pairs(opts or {}) do
    resolved[k] = v
  end
  if resolved.isSpecial == nil then
    local isSpecial
    if type(petData.isSpecialPet) == "function" then
      isSpecial = petData:isSpecialPet()
    else
      isSpecial = petData.special
    end
    resolved.isSpecial = isSpecial or 0
  end
  if resolved.starColorId == nil then
    resolved.starColorId = petData.colorMatId or 0
  end
  if resolved.petSkinInfo == nil then
    if type(petData.getSkinInfo) == "function" then
      resolved.petSkinInfo = petData:getSkinInfo()
    elseif petData.wear_skin_id ~= nil and 0 < petData.wear_skin_id then
      local petSkinTpl = L_GameTpl:getPetSkinTpl()
      local skinTpl = petSkinTpl:getTplById(petData.wear_skin_id)
      if skinTpl then
        resolved.petSkinInfo = {
          skinId = petData.wear_skin_id,
          unitSuffix = petSkinTpl:getUnitSuffix(skinTpl),
          animatorSuffix = petSkinTpl:getAnimatorSuffix(skinTpl)
        }
      end
    end
  end
  return resolved
end

function this:asyncLoadPetModelByConfigId(configId, opts, callback)
  opts = opts or {}
  local request = self:_newPetModelRequest(configId, opts)
  local preset = request.preset
  local finished = false
  
  local function finish(obj, entity)
    if finished then
      return
    end
    finished = true
    request.completed = true
    if callback then
      callback(obj, entity, request)
    end
  end
  
  local function fail()
    request:release()
    finish(nil, nil)
  end
  
  if math.isEmpty(configId) then
    fail()
    return request
  end
  local path, previewPetData
  if not preset.objectFromEntity then
    if opts.resourcePath ~= nil then
      path = opts.resourcePath
    else
      path, previewPetData = self:_getPetPreviewResInfo(configId, opts.isSpecial or 0, opts.petSkinInfo)
    end
    if opts.existingObject == nil and string.isEmpty(path) then
      C_MJLog.LogError("asyncLoadPetModel: 模型路径为空, configId = " .. tostring(configId))
      fail()
      return request
    end
  end
  request.loader.load(request, path, function(obj)
    if request.released then
      finish(nil, nil)
      return
    end
    if not preset.objectFromEntity then
      request.obj = obj
      if not L_CommonUtil.isValid(obj) then
        C_MJLog.LogError("asyncLoadPetModel: 加载失败, configId = " .. tostring(configId) .. ", path = " .. tostring(path))
        fail()
        return
      end
      if not request:isValid() then
        fail()
        return
      end
    end
    PetModelEntityFactory[preset.entity](request, previewPetData, function(entity)
      if request.released then
        if entity ~= nil then
          entity:onDestroy()
        end
        finish(nil, nil)
        return
      end
      request.entity = entity
      request.biologyData = entity ~= nil and entity.biologyData or nil
      if entity == nil and preset.entity ~= "none" then
        C_MJLog.LogError("asyncLoadPetModel: entity 创建失败, configId = " .. tostring(configId))
        fail()
        return
      end
      if not request:isValid() or not L_CommonUtil.isValid(request.obj) then
        fail()
        return
      end
      request:_registerPartListeners()
      self:_setupPetModelCommon(request, entity)
      finish(request.obj, entity)
    end)
  end)
  return request
end

function this:asyncLoadPetModelByPetData(petData, opts, callback)
  if petData == nil then
    return self:asyncLoadPetModelByConfigId(nil, opts, callback)
  end
  return self:asyncLoadPetModelByConfigId(petData.id or petData.configId, self:_resolvePetModelOptions(petData, opts), callback)
end

function this:loadPetModelByConfigId(configId, opts)
  local syncOpts = {}
  for k, v in pairs(opts or {}) do
    syncOpts[k] = v
  end
  syncOpts.sync = true
  local obj, entity
  local request = self:asyncLoadPetModelByConfigId(configId, syncOpts, function(loadedObj, loadedEntity)
    obj, entity = loadedObj, loadedEntity
  end)
  if not request.completed then
    C_MJLog.LogError("loadPetModelByConfigId: usage " .. tostring(syncOpts.usage) .. " 的加载通道是异步的，不支持同步接口，请改用 asyncLoadPetModelByConfigId")
    request:cancel()
    return nil, nil, request
  end
  return obj, entity, request
end

function this:loadPetModelByPetData(petData, opts)
  if petData == nil then
    return nil, nil, nil
  end
  return self:loadPetModelByConfigId(petData.id or petData.configId, self:_resolvePetModelOptions(petData, opts))
end

function this:releaseKiboModel(requestOrObj, entity)
  if type(requestOrObj) == "table" and requestOrObj.release ~= nil then
    requestOrObj:release()
    return
  end
  if entity ~= nil then
    entity:onDestroy()
  end
  if L_CommonUtil.isValid(requestOrObj) then
    L_ResPool:destroyGo(requestOrObj)
  end
end

return this
