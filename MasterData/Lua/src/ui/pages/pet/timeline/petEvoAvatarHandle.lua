local this = class("petEvoAvatarHandle")
table.merge(this, require("ui.pages.pet.timeline.petFlashEffectMixin"))
local petInfoTpl = L_GameTpl:getPetTpl()

function this:ctor(_timelinePrefabHandle)
  self._timelinePrefabHandle = _timelinePrefabHandle
  self._unitPrefabMap = {}
  self._loadStatusMap = {}
  self._pendingCallbackMap = {}
  self._isAvatarVisible = false
  self.petFlashObjMap = nil
  self._petFlashActiveJobMap = nil
  self._handleList = {}
  self._isDispose = false
end

function this:dispose()
  self._isDispose = true
  self:_disposePetFlashEffects()
  for i, request in pairs(self._handleList) do
    L_PetManager:releaseKiboModel(request)
    self._handleList[i] = nil
  end
  self._handleList = nil
  for i, v in pairs(self._unitPrefabMap) do
    self._unitPrefabMap[i] = nil
  end
  self._unitPrefabMap = nil
  self._loadStatusMap = nil
  self._pendingCallbackMap = nil
end

function this:getAvatar(avatarId)
  return self._unitPrefabMap and self._unitPrefabMap[avatarId]
end

function this:getLoadStatus(avatarId)
  return self._loadStatusMap and self._loadStatusMap[avatarId]
end

function this:_applyAvatarVisible(go)
  if not L_CommonUtil.isValid(go) then
    return
  end
  L_CommonUtil.setObjActive(go, self._isAvatarVisible)
end

function this:setAvatarVisible(isVisible)
  self._isAvatarVisible = isVisible
  if self._unitPrefabMap == nil then
    return
  end
  for _, actorInfo in pairs(self._unitPrefabMap) do
    local go = actorInfo and actorInfo:getGameObject()
    self:_applyAvatarVisible(go)
  end
end

function this:_addPendingCallback(petId, callback)
  if callback == nil then
    return
  end
  self._pendingCallbackMap[petId] = self._pendingCallbackMap[petId] or {}
  table.insert(self._pendingCallbackMap[petId], callback)
end

function this:_invokePendingCallbacks(petId, isSuccess)
  local callbackList = self._pendingCallbackMap[petId]
  if callbackList == nil then
    return
  end
  self._pendingCallbackMap[petId] = nil
  for _, callback in ipairs(callbackList) do
    callback(petId, isSuccess)
  end
end

function this:loadUnitPrefab(petId, rot, scale, callback, isSpecial, isFlash, starColorId)
  if self._isDispose then
    return
  end
  self:_addPendingCallback(petId, callback)
  local loadStatus = self._loadStatusMap[petId]
  if loadStatus == "loaded" and self._unitPrefabMap[petId] then
    local obj = self._unitPrefabMap[petId]:getGameObject()
    self:_setPetFlashEft(isFlash, obj, petId)
    L_PetManager:setPetModelStarColor(starColorId or 0, obj)
    self:_applyAvatarVisible(obj)
    self:_invokePendingCallbacks(petId, true)
    return
  elseif loadStatus == "loading" then
    return
  elseif loadStatus == "failed" then
    self:_invokePendingCallbacks(petId, false)
    return
  end
  local tpl = petInfoTpl:getTplById(petId)
  local unitID = tpl and petInfoTpl:getUnitID(tpl)
  if not unitID then
    self._loadStatusMap[petId] = "failed"
    errorf("pagePetEvo load pet prefab failed, unit id is nil, petId = " .. tostring(petId))
    self:_invokePendingCallbacks(petId, false)
    return
  end
  self._loadStatusMap[petId] = "loading"
  local unitTpl = L_GameTpl:getUnitTpl()
  local path = unitTpl:getModel(unitTpl:getTplById(unitID), 1, isSpecial)
  if string.isEmpty(path) then
    self._loadStatusMap[petId] = "failed"
    errorf("pagePetEvo load pet prefab failed, model path is empty, petId = " .. tostring(petId))
    self:_invokePendingCallbacks(petId, false)
    return
  end
  L_PetManager:asyncLoadPetModelByConfigId(petId, {
    usage = L_PetManager.PetModelLoadUsage.timeline,
    resourcePath = path,
    parent = self._timelinePrefabHandle:getRoot().transform,
    isSpecial = isSpecial,
    starColorId = starColorId or 0,
    slot = self._handleList,
    slotKey = petId,
    validity = function()
      return not self._isDispose
    end
  }, function(obj)
    if self._isDispose then
      return
    end
    if obj == nil then
      self._loadStatusMap[petId] = "failed"
      self:_invokePendingCallbacks(petId, false)
      return
    end
    local modelCtrl1 = obj:GetComponent(typeof(C_ModelControl))
    local biodata = modelCtrl1.transform:GetChild(0):GetComponent(typeof(C_BiologyAvatar))
    biodata.isSync = true
    L_Vector3.setLocalPos(obj.transform, L_Vector3.getTemp())
    L_Vector3.setLocalRot(obj.transform, L_Vector3.getTemp(rot[1], rot[2], rot[3]))
    L_Vector3.setScale(obj.transform, L_Vector3.getTemp(scale / 10000, scale / 10000, scale / 10000))
    local biologyData = L_CommonUtil.getModComponent(typeof(C_BiologyAvatar), obj)
    if biologyData then
      biologyData:UsePreviewLodLevelByInt(0)
    end
    local actorInfo = require("ui.manager.hero.timeline.petTimelineDynamicBindInfo").new()
    actorInfo:setGameObject(obj)
    actorInfo:setPetID(petId)
    self._unitPrefabMap[petId] = actorInfo
    self._loadStatusMap[petId] = "loaded"
    self:_setPetFlashEft(isFlash, obj, petId)
    self:_applyAvatarVisible(obj)
    self:_invokePendingCallbacks(petId, true)
  end)
end

return this
