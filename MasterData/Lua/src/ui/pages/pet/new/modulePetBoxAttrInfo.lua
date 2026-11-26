local module = class("modulePetBoxAttrInfo", G_UIModuleBase)
local petLearningEnumTpl = L_GameTpl:getPetLearingEnumTpl()
local battleInfoTpl = L_GameTpl:getBattleInfoTpl()
local RADAR_OFFSET_KEY_PREFIX = {
  "_InnerOffset",
  "_MiddleOffset"
}
local DEFAULT_INNER_COLOR = C_Color(0.7098039215686275, 0.8196078431372549, 1.0, 1)
local PREVIEW_MIDDLE_COLOR = C_Color(1.0, 0.8392156862745098, 0.4117647058823529, 1)
local _PreviewRadarTweenDuration = 0.4
local _BaseRadarTweenDuration = 0.5
local RADAR_SLOT_BY_ENUM_INDEX = {
  0,
  1,
  2,
  3,
  4,
  5
}
local ROT_BASE_X = 3.9
local ROT_BASE_Y = -14.5
local ROT_BASE_Z = -9.5
local ROT_PITCH_STRENGTH = 1.275
local ROT_YAW_STRENGTH = 0.942

local function clamp01(value)
  if value == nil then
    return 0
  end
  if value < 0 then
    return 0
  end
  if 1 < value then
    return 1
  end
  return value
end

local function applyAttrModuleData(attrModule, data, abilityLimit, petConfigId)
  if attrModule == nil or attrModule.bind == nil then
    return
  end
  if attrModule.setData then
    attrModule:setData(data, abilityLimit, petConfigId)
  end
end

local function resolveAddModuleHost(start)
  local cur = start
  while cur do
    if cur.csharpPage then
      return cur.csharpPage
    end
    if type(cur) == "userdata" then
      return cur
    end
    cur = cur.parent
  end
  return nil
end

function module:ctor(...)
  module.super.ctor(self, ...)
end

function module.bind()
  return {
    moduleAttr1 = {
      moduleName = "pages/pet/new/cellAttrItemPetTalent"
    },
    moduleAttr2 = {
      moduleName = "pages/pet/new/cellAttrItemPetTalent"
    },
    moduleAttr3 = {
      moduleName = "pages/pet/new/cellAttrItemPetTalent"
    },
    moduleAttr4 = {
      moduleName = "pages/pet/new/cellAttrItemPetTalent"
    },
    moduleAttr5 = {
      moduleName = "pages/pet/new/cellAttrItemPetTalent"
    },
    moduleAttr6 = {
      moduleName = "pages/pet/new/cellAttrItemPetTalent"
    },
    go_btnClick = false
  }
end

function module.methods()
  return {
    onClick_attrDetail = function(self)
      self:showAttrDetail()
    end,
    onClick_btnClick = function(self)
      self:showAttrDetail()
    end
  }
end

function module:created(...)
  module.super.created(self, ...)
  self:_initRadarMaterial()
  self:_bindRotationEnableCallback()
end

function module:open()
  self:_bindModulePetTrainPlanSelect()
  self:refreshRotationByScreenPos()
end

function module:show()
  self:refreshRotationByScreenPos()
  self:restoreBigRadarOnShow()
end

function module:restoreBigRadarOnShow()
  if not self:isRadarSizeBig() then
    return
  end
  self:setRadarSizeBig(true)
  local animator = self.bindComponents and self.bindComponents.animator
  if L_CommonUtil.isValid(animator) then
    animator:Play("biginit", 1, 0)
  end
end

function module:close()
  self:_cancelRotationAfterLayout()
  self:_killPreviewRadarTween()
  self:_killBaseRadarTween()
  self:setRadarSizeBig(false)
end

function module:destroy()
  self:_cancelRotationAfterLayout()
  self:_unbindRotationEnableCallback()
  self:_destroyRadarMaterial()
  self._isRadarBig = nil
  self.modulePetTrainPlanSelect = nil
  self._modulePetTrainPlanSelectObjectId = nil
end

function module:_bindModulePetTrainPlanSelect()
  local rt = self.bindComponents and self.bindComponents.ModulePetTrainPlanSelect
  if not L_CommonUtil.isValid(rt) then
    return
  end
  local objectId = rt.gameObject:GetInstanceID()
  if self.modulePetTrainPlanSelect ~= nil and self._modulePetTrainPlanSelectObjectId == objectId then
    return
  end
  self.modulePetTrainPlanSelect = nil
  local csharpPage = resolveAddModuleHost(self.parent)
  if csharpPage == nil then
    return
  end
  local addModuleGeneric = xlua.get_generic_method(csharpPage:GetType(), "AddModuleMulti")
  local addModule = addModuleGeneric(CS.Lens.Gameplay.UI.ModulePetTrainPlanSelect, CS.UnityEngine.GameObject)
  local modulePetTrainPlanSelect = addModule(csharpPage, csharpPage, rt.gameObject)
  if modulePetTrainPlanSelect ~= nil then
    self.modulePetTrainPlanSelect = modulePetTrainPlanSelect
    self._modulePetTrainPlanSelectObjectId = objectId
  end
end

function module:getModulePetTrainPlanSelect()
  if self.modulePetTrainPlanSelect == nil then
    self:_bindModulePetTrainPlanSelect()
  end
  return self.modulePetTrainPlanSelect
end

function module:setRadarSizeBig(isBig)
  local big = isBig == true
  local wasBig = self._isRadarBig == true
  self._isRadarBig = big
  local driver = self.bindComponents and self.bindComponents.mousePosDriver
  if L_CommonUtil.isValid(driver) then
    driver:SetGamepadFollowEnabled(true)
  end
  local animator = self.bindComponents and self.bindComponents.animator
  if L_CommonUtil.isValid(animator) then
    animator:SetBool("Big", big)
  end
  local stateName = big and "normal_bigRadar" or "normal_smallRadar"
  for i = 1, 6 do
    local attrModule = self.modules and self.modules["moduleAttr" .. tostring(i)]
    local stateController = attrModule and attrModule.bindComponents and attrModule.bindComponents.stateController
    if L_CommonUtil.isValid(stateController) then
      stateController:SetToUIState(stateName)
    end
  end
  if wasBig and not big then
    self:_releaseTrainOptionRadarLock()
  end
end

function module:_releaseTrainOptionRadarLock()
  if self.modulePetTrainPlanSelect and self.modulePetTrainPlanSelect.ClearSelection then
    self.modulePetTrainPlanSelect:ClearSelection()
  end
  local driver = self.bindComponents and self.bindComponents.mousePosDriver
  if L_CommonUtil.isValid(driver) and driver.RestoreDefaultOutsideBlend then
    driver:RestoreDefaultOutsideBlend()
  end
end

function module:isRadarSizeBig()
  return self._isRadarBig == true
end

function module:setMouseFollowEnabled(enabled)
  local driver = self.bindComponents and self.bindComponents.mousePosDriver
  if not L_CommonUtil.isValid(driver) then
    return
  end
  if driver.SetEnableFollow then
    driver:SetEnableFollow(enabled == true)
  else
    driver.enableFollow = enabled == true
  end
end

function module:isMouseFollowEnabled()
  local driver = self.bindComponents and self.bindComponents.mousePosDriver
  if not L_CommonUtil.isValid(driver) then
    return false
  end
  return driver.enableFollow == true
end

function module:_bindRotationEnableCallback()
  local driver = self.bindComponents and self.bindComponents.mousePosDriver
  if not L_CommonUtil.isValid(driver) then
    return
  end
  self._rotationEnableCallback = handler(self, self.refreshRotationByScreenPos)
  driver.enableCallback = self._rotationEnableCallback
end

function module:_unbindRotationEnableCallback()
  local driver = self.bindComponents and self.bindComponents.mousePosDriver
  if L_CommonUtil.isValid(driver) then
    driver.enableCallback = nil
  end
  self._rotationEnableCallback = nil
end

function module:refreshRotationByScreenPos()
  self:_scheduleRotationAfterLayout()
end

function module:_scheduleRotationAfterLayout()
  self:_cancelRotationAfterLayout()
  self._rotationAfterLayoutHandle = handler(self, self._applyRotationAfterLayout)
  C_UpdateSource.AddAfterLateUpdateEventHandler(self._rotationAfterLayoutHandle, "modulePetBoxAttrInfo.applyRotationAfterLayout")
end

function module:_cancelRotationAfterLayout()
  if self._rotationAfterLayoutHandle == nil then
    return
  end
  C_UpdateSource.RemoveAfterLateUpdateEventHandler(self._rotationAfterLayoutHandle)
  self._rotationAfterLayoutHandle = nil
end

function module:_applyRotationAfterLayout()
  self:_cancelRotationAfterLayout()
  self:_updateRotationByScreenPos()
end

function module:_updateRotationByScreenPos()
  local rotation = self.bindComponents and self.bindComponents.rotation
  if not L_CommonUtil.isValid(rotation) then
    return
  end
  local uiCamera = C_CameraManager.uiCamera
  if not L_CommonUtil.isValid(uiCamera) then
    return
  end
  local screenW = C_Screen.width
  local screenH = C_Screen.height
  if screenW == nil or screenH == nil or screenW <= 0 or screenH <= 0 then
    return
  end
  local eventCamera = uiCamera
  local canvas = rotation.gameObject:GetComponentInParent(typeof(C_Canvas))
  if L_CommonUtil.isValid(canvas) then
    canvas = canvas.rootCanvas
    if canvas.renderMode == CS.UnityEngine.RenderMode.ScreenSpaceOverlay then
      eventCamera = nil
    elseif L_CommonUtil.isValid(canvas.worldCamera) then
      eventCamera = canvas.worldCamera
    end
  end
  local screenPos = C_RectTransformUtility.WorldToScreenPoint(eventCamera, rotation.position)
  local halfH = screenH * 0.5
  local tanHalfFov = Mathf.Tan(uiCamera.fieldOfView * 0.5 * Mathf.Deg2Rad)
  local projectionX = (screenPos.x - screenW * 0.5) / halfH * tanHalfFov
  local projectionY = (screenPos.y - screenH * 0.5) / halfH * tanHalfFov
  local pitch = -Mathf.Atan2(projectionY, 1) * Mathf.Rad2Deg
  local yaw = Mathf.Atan2(projectionX, 1) * Mathf.Rad2Deg
  local rotX = ROT_BASE_X + pitch * ROT_PITCH_STRENGTH
  local rotY = ROT_BASE_Y + yaw * ROT_YAW_STRENGTH
  rotation.localEulerAngles = C_Vector3(rotX, rotY, ROT_BASE_Z)
end

function module:setGuid(petGuid, isKiboArena)
  self:_refreshRotationIfShowing()
  local pet = L_PetStore:getPetItem(petGuid)
  self.pet = pet
  local hadPreviewRadar = false
  if not table.isEmpty(self._baseRadarOffsets) then
    local _, _, hasPreview = self:_buildPreviewRadarTargetOffsets()
    hadPreviewRadar = hasPreview
  end
  self._previewAttrMap = {}
  self._previewDisplayMiddle = nil
  self:_killPreviewRadarTween()
  if math.isEmpty(pet) then
    self._propertyData = nil
    self._abilityLimit = false
    self._petConfigId = nil
    self._baseRadarOffsets = nil
    self._curPetGuid = nil
    self:_killBaseRadarTween()
    for i = 1, 6 do
      applyAttrModuleData(self.modules["moduleAttr" .. tostring(i)], nil, false, nil)
    end
    self:_setHexagonRadar({
      inner = {},
      middle = {}
    })
    return
  end
  local sixDimList = L_PetStore:getPetComprehensionSixDimLevel(pet)
  local innateRatioMap = {}
  local currentRatioMap = {}
  for _, dim in ipairs(sixDimList) do
    innateRatioMap[dim.enumId] = clamp01((dim.initLevel or 0) / 9)
    currentRatioMap[dim.enumId] = clamp01((dim.currentLevel or 0) / 9)
  end
  local radarOffsets = {
    inner = {},
    middle = {}
  }
  for _, dim in ipairs(sixDimList) do
    local enumId = dim.enumId
    if enumId ~= nil then
      radarOffsets.inner[enumId] = innateRatioMap[enumId] or 0
      radarOffsets.middle[enumId] = currentRatioMap[enumId] or 0
    end
  end
  local property
  local isTrialPet = pet.getIsTrial and pet:getIsTrial()
  if (isTrialPet or not math.isEmpty(pet.hero_id)) and not isKiboArena then
    property = L_PetStore:getPetProperty(pet, nil, nil, nil)
  else
    property = L_PetStore:getPetOriginalProperty(pet, nil, nil, isKiboArena)
  end
  local petGuid = pet.guid
  local propertyData = {}
  local all_Attribute = petLearningEnumTpl:getAllEnum(true)
  for i, v in ipairs(all_Attribute) do
    local enumId = petLearningEnumTpl:getEnumNum(v)
    local enumDetailTpl = petLearningEnumTpl:getTplByEnumId(enumId)
    local dim = sixDimList[i]
    local comprehensionValue = dim and dim.comprehensionValue or 0
    local currentLevel = dim and dim.currentLevel or 0
    local initLevel = dim and dim.initLevel or 0
    local totalVal
    if isTrialPet and not isKiboArena then
      local baseVal, addVal = L_PetStore:getPetAttSplitValue(property, enumId, petGuid)
      totalVal = math.round((tonumber(baseVal) or 0) + (tonumber(addVal) or 0))
    else
      totalVal = L_PetStore:getPetAttFinalValue(property, enumId, petGuid, not isKiboArena)
    end
    local valueText = battleInfoTpl:getShowTxtComma(enumId, totalVal)
    table.insert(propertyData, {
      attrIcon = enumDetailTpl and petLearningEnumTpl:getNewIcon(enumDetailTpl) or "",
      colorIcon = enumDetailTpl and petLearningEnumTpl:getIconColor(enumDetailTpl) or "",
      value = valueText,
      name = enumDetailTpl and petLearningEnumTpl:getName(enumDetailTpl) or "",
      attrEnumId = enumId,
      attrEnumTplId = petLearningEnumTpl:getId(v),
      rawValue = totalVal,
      comprehensionValue = comprehensionValue,
      currentLevel = currentLevel,
      initLevel = initLevel
    })
  end
  local abilityLimit = not isKiboArena and pet:getPetAbilityLimited()
  self._propertyData = propertyData
  self._abilityLimit = abilityLimit
  self._petConfigId = pet.id
  local oldOffsets = self._baseRadarOffsets
  local oldPetGuid = self._curPetGuid
  self._curPetGuid = petGuid
  self._baseRadarOffsets = radarOffsets
  self:_applyPropertyDataToCells()
  local needsTween = false
  if oldPetGuid == petGuid and oldOffsets and oldOffsets.middle then
    for enumId, newVal in pairs(radarOffsets.middle) do
      local oldVal = oldOffsets.middle[enumId] or 0
      if newVal > oldVal + 1.0E-4 then
        needsTween = true
        break
      end
    end
  end
  if needsTween then
    self:_killPreviewRadarTween()
    self._previewDisplayMiddle = nil
    self:_playRadarTween(true, radarOffsets.inner, oldOffsets.middle, radarOffsets.middle, hadPreviewRadar)
  else
    self:_killBaseRadarTween()
    self:_setHexagonRadar(self._baseRadarOffsets)
  end
  self:_applyPreviewRadarOffsets()
end

function module:_refreshRotationIfShowing()
  if not self.isBind then
    return
  end
  local go = self.gameObject
  if not L_CommonUtil.isValid(go) or not go.activeInHierarchy then
    return
  end
  self:refreshRotationByScreenPos()
end

function module:setPreviewPropertyDeltaMap(previewMap, playTransition)
  self._previewAttrMap = previewMap or {}
  self:_applyPropertyDataToCells(playTransition)
  self:_applyPreviewRadarOffsets(playTransition)
end

function module:getAttributeFinalValue(attrEnumId)
  if table.isEmpty(self._propertyData) then
    return 0
  end
  for _, data in ipairs(self._propertyData) do
    if data.attrEnumId == attrEnumId then
      return math.round(data.previewFinalValue or data.rawValue or 0)
    end
  end
  return 0
end

function module:setTrainResultPreview(attrEnumId, delta, previousLevel, currentLevel)
  if table.isEmpty(self._baseRadarOffsets) or table.isEmpty(self._propertyData) then
    return
  end
  if attrEnumId == nil or previousLevel == nil or currentLevel == nil or currentLevel <= previousLevel then
    self:setPreviewPropertyDeltaMap(nil)
    return
  end
  if self._baseRadarOffsets.middle[attrEnumId] == nil then
    self:setPreviewPropertyDeltaMap(nil)
    return
  end
  local targetData
  for _, data in ipairs(self._propertyData) do
    if data.attrEnumId == attrEnumId then
      targetData = data
      break
    end
  end
  if targetData == nil then
    self:setPreviewPropertyDeltaMap(nil)
    return
  end
  local previewDelta = math.max(tonumber(delta) or 0, 0)
  targetData.currentLevel = previousLevel
  if targetData.rawValue ~= nil then
    local previousValue = math.max(targetData.rawValue - previewDelta, 0)
    targetData.previewBaseValue = previousValue
    targetData.value = battleInfoTpl:getShowTxtComma(attrEnumId, previousValue)
  end
  self:_killBaseRadarTween()
  self._baseRadarOffsets.middle[attrEnumId] = clamp01(previousLevel / 9)
  self:_setHexagonRadar(self._baseRadarOffsets)
  self:setPreviewPropertyDeltaMap({
    [attrEnumId] = {delta = previewDelta, targetLevel = currentLevel}
  })
end

function module:setBtnActive(active)
  self.bind.go_btnClick = active
end

function module:_buildPreviewRadarTargetOffsets()
  local inner = {}
  local middle = {}
  local hasPreview = false
  for enumId, value in pairs(self._baseRadarOffsets.middle or {}) do
    inner[enumId] = value
    middle[enumId] = value
  end
  if not table.isEmpty(self._propertyData) then
    for _, data in ipairs(self._propertyData) do
      local enumId = data.attrEnumId
      local previewInfo = self._previewAttrMap and self._previewAttrMap[enumId]
      local targetLevel = previewInfo and previewInfo.targetLevel
      local curLevel = data.currentLevel or 0
      if targetLevel and targetLevel > curLevel then
        hasPreview = true
        middle[enumId] = clamp01(targetLevel / 9)
      end
    end
  end
  return inner, middle, hasPreview
end

function module:_applyPreviewRadarOffsets(playTransition)
  if table.isEmpty(self._baseRadarOffsets) then
    self:_killPreviewRadarTween()
    self._previewDisplayMiddle = nil
    return
  end
  local inner, middle, hasPreview = self:_buildPreviewRadarTargetOffsets()
  if not hasPreview then
    self:_killPreviewRadarTween()
    self._previewDisplayMiddle = nil
    if self._baseRadarTween then
      return
    end
    self:_setHexagonRadar(self._baseRadarOffsets)
    return
  end
  self:_initRadarMaterial()
  if self.radarMaterial == nil then
    return
  end
  local fromMiddle = {}
  for enumId, toVal in pairs(middle) do
    local displayed = self._previewDisplayMiddle and self._previewDisplayMiddle[enumId]
    fromMiddle[enumId] = displayed or inner[enumId] or toVal
  end
  if playTransition == false then
    self:_killPreviewRadarTween()
    self:_applyPreviewRadarMaterial(inner, middle)
    self:_syncPreviewDisplayMiddle(middle)
    return
  end
  local needsTween = false
  for enumId, toVal in pairs(middle) do
    if toVal > (fromMiddle[enumId] or 0) + 1.0E-4 then
      needsTween = true
      break
    end
  end
  if needsTween then
    self:_playRadarTween(false, inner, fromMiddle, middle)
  else
    self:_killPreviewRadarTween()
    self:_applyPreviewRadarMaterial(inner, middle)
    self:_syncPreviewDisplayMiddle(middle)
  end
end

function module:_applyPropertyDataToCells(playTransition)
  if table.isEmpty(self._propertyData) then
    return
  end
  for i = 1, 6 do
    local data = self._propertyData[i]
    if data then
      local previewInfo = self._previewAttrMap and self._previewAttrMap[data.attrEnumId]
      local previewDelta = previewInfo and previewInfo.delta
      data.previewDelta = previewDelta and 0 < previewDelta and previewDelta or nil
      data.previewFinalValue = nil
      if data.previewDelta and data.previewBaseValue ~= nil then
        data.previewFinalValue = data.previewBaseValue + data.previewDelta
      end
      local targetLevel = previewInfo and previewInfo.targetLevel
      local curLevel = data.currentLevel or 0
      data.previewTargetLevel = targetLevel and targetLevel > curLevel and targetLevel or nil
      data.playPreviewLevelUpFx = playTransition ~= false
    end
    local attrModule = self.modules["moduleAttr" .. tostring(i)]
    applyAttrModuleData(attrModule, data, self._abilityLimit, self._petConfigId)
  end
end

function module:getAttrUpEnumIds()
  local result = {}
  local curLevelMap = {}
  for i = 1, 6 do
    local data = self._propertyData and self._propertyData[i]
    if data and data.attrEnumId then
      curLevelMap[data.attrEnumId] = data.currentLevel or 0
    end
  end
  for enumId, info in pairs(self._previewAttrMap or {}) do
    local targetLevel = info and info.targetLevel
    local curLevel = curLevelMap[enumId] or 0
    if not math.isEmpty(enumId) and targetLevel and targetLevel > curLevel then
      table.insert(result, enumId)
    end
  end
  return result
end

function module:playAttrTalentUpAnim(attrEnumId)
  if math.isEmpty(attrEnumId) or table.isEmpty(self._propertyData) then
    return
  end
  for i = 1, 6 do
    local data = self._propertyData[i]
    if data and data.attrEnumId == attrEnumId then
      local attrModule = self.modules["moduleAttr" .. tostring(i)]
      if attrModule and attrModule.playLevelUpAnim then
        attrModule:playLevelUpAnim()
      end
      return
    end
  end
end

function module:isRecommendAttr(attrEnumId)
  if math.isEmpty(attrEnumId) or table.isEmpty(self._propertyData) then
    return false
  end
  for i, data in ipairs(self._propertyData) do
    if data.attrEnumId == attrEnumId then
      local attrModule = self.modules["moduleAttr" .. tostring(i)]
      return attrModule ~= nil and attrModule.bind ~= nil and attrModule.bind.imgRecommend == true
    end
  end
  return false
end

function module:showAttrDetail()
  if self:isRadarSizeBig() then
    return
  end
  local pet = self.pet
  if math.isEmpty(pet) then
    return
  end
  L_UI:open("pageProperty", {
    petData = pet,
    detailId = L_Const.propertyDetail.kiBo
  })
end

function module:_initRadarMaterial()
  if self.radarImage == nil and self.bindComponents then
    self.radarImage = self.bindComponents.imgRadarRenderer
  end
  if self.radarImage == nil then
    return
  end
  if self._originalRadarMaterial == nil then
    self._originalRadarMaterial = self.radarImage.sharedMaterial or self.radarImage.material
  end
  if self._originalRadarMaterial == nil then
    return
  end
  if self.radarMaterial ~= nil then
    return
  end
  self.radarMaterial = C_UnityObject.Instantiate(self._originalRadarMaterial)
  self.radarImage.material = self.radarMaterial
end

function module:_destroyRadarMaterial()
  self:_killPreviewRadarTween()
  self:_killBaseRadarTween()
  if self.radarMaterial then
    if self.radarImage and self._originalRadarMaterial then
      self.radarImage.material = self._originalRadarMaterial
    end
    C_UnityObject.Destroy(self.radarMaterial)
    self.radarMaterial = nil
  end
end

function module:_setHexagonRadarOnMaterial(material, offsets)
  if material == nil then
    return
  end
  material:DisableKeyword("_GROWTH_ON")
  local innerOffsets = offsets and offsets.inner or {}
  local middleOffsets = offsets and offsets.middle or {}
  local allEnum = petLearningEnumTpl:getAllEnum(true)
  for i = 1, 6 do
    local enumTpl = allEnum[i]
    local enumId = enumTpl and petLearningEnumTpl:getEnumNum(enumTpl)
    local innerOffsetValue = enumId and innerOffsets[enumId] or 0
    local middleOffsetValue = enumId and middleOffsets[enumId] or 0
    local slotIndex = RADAR_SLOT_BY_ENUM_INDEX[i] or i - 1
    local innerKey = RADAR_OFFSET_KEY_PREFIX[1] .. tostring(slotIndex)
    local middleKey = RADAR_OFFSET_KEY_PREFIX[2] .. tostring(slotIndex)
    material:SetFloat(innerKey, clamp01(innerOffsetValue))
    material:SetFloat(middleKey, clamp01(middleOffsetValue))
  end
  self.radarMaterial:SetColor("_MiddleColor", PREVIEW_MIDDLE_COLOR)
  self.radarMaterial:SetColor("_InnerColor", DEFAULT_INNER_COLOR)
end

function module:_setHexagonRadar(offsets)
  self:_initRadarMaterial()
  if self.radarMaterial == nil then
    return
  end
  self:_setHexagonRadarOnMaterial(self.radarMaterial, {
    inner = offsets and offsets.middle or {},
    middle = {}
  })
end

function module:_applyPreviewRadarMaterial(inner, middle)
  self:_initRadarMaterial()
  if self.radarMaterial == nil then
    return
  end
  self:_setHexagonRadarOnMaterial(self.radarMaterial, {inner = inner, middle = middle})
end

function module:_syncPreviewDisplayMiddle(middle)
  self._previewDisplayMiddle = {}
  for enumId, value in pairs(middle or {}) do
    self._previewDisplayMiddle[enumId] = value
  end
end

function module:_getPreviewRadarTweenCurve()
  local curveHolder = self.bindComponents and self.bindComponents.previewRadarCurveHolder
  if curveHolder ~= nil and curveHolder.curves ~= nil and curveHolder.curves.Count > 0 then
    return curveHolder.curves[0]
  end
  return nil
end

function module:_killPreviewRadarTween()
  if self._previewRadarTween then
    self._previewRadarTween:Kill()
    self._previewRadarTween = nil
  end
end

function module:_killBaseRadarTween()
  if self._baseRadarTween then
    self._baseRadarTween:Kill()
    self._baseRadarTween = nil
  end
end

function module:_playRadarTween(isBase, inner, fromMiddle, toMiddle, keepPreviewUntilDone)
  self:_initRadarMaterial()
  if self.radarMaterial == nil then
    return
  end
  local retainPreviewMiddle = isBase and keepPreviewUntilDone == true
  if isBase then
    self:_killBaseRadarTween()
  else
    self:_killPreviewRadarTween()
  end
  local duration = isBase and _BaseRadarTweenDuration or _PreviewRadarTweenDuration
  
  local function getter()
    return 0
  end
  
  local function setter(t)
    local animated = {}
    for enumId, toVal in pairs(toMiddle) do
      local fromVal = fromMiddle[enumId]
      if fromVal == nil then
        fromVal = not isBase and inner[enumId] or 0
      end
      if toVal > fromVal then
        animated[enumId] = fromVal + (toVal - fromVal) * t
      else
        animated[enumId] = toVal
      end
    end
    if isBase then
      self:_setHexagonRadarOnMaterial(self.radarMaterial, {
        inner = animated,
        middle = retainPreviewMiddle and toMiddle or {}
      })
    else
      self:_setHexagonRadarOnMaterial(self.radarMaterial, {inner = inner, middle = animated})
      self:_syncPreviewDisplayMiddle(animated)
    end
  end
  
  local tween = DOTween.To(getter, setter, 1, duration)
  local curve = self:_getPreviewRadarTweenCurve()
  if curve ~= nil then
    tween:SetEase(curve)
  else
    tween:SetEase(Tweening.Ease.OutQuad)
  end
  tween:OnComplete(function()
    if isBase then
      self._baseRadarTween = nil
      self:_setHexagonRadar(self._baseRadarOffsets)
    else
      self._previewRadarTween = nil
      self:_applyPreviewRadarMaterial(inner, toMiddle)
      self:_syncPreviewDisplayMiddle(toMiddle)
    end
  end)
  if isBase then
    self._baseRadarTween = tween
  else
    self._previewRadarTween = tween
  end
end

return module
