local this = class("petAvatarHandle")
table.merge(this, require("ui.pages.pet.timeline.petFlashEffectMixin"))
local petInfoTpl = L_GameTpl:getPetTpl()

function this:ctor(_timelinePrefabHandle)
  self._timelinePrefabHandle = _timelinePrefabHandle
  self._unitPrefabMap = {}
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
end

function this:getAvatar(avatarId)
  return self._unitPrefabMap and self._unitPrefabMap[avatarId]
end

function this:loadUnitPrefab(petId, rot, scale, callback, isSpecial, isFlash)
  if self._isDispose then
    return
  end
  if self._handleList[petId] then
    if self._unitPrefabMap[petId] then
      self:_setPetFlashEft(isFlash, self._unitPrefabMap[petId]:getGameObject())
      if callback then
        callback()
      end
    end
    return
  end
  local tpl = petInfoTpl:getTplById(petId)
  local unitID = tpl and petInfoTpl:getUnitID(tpl)
  if not unitID then
    if callback then
      callback()
    end
    return
  end
  local unitTpl = L_GameTpl:getUnitTpl()
  local path = unitTpl:getModel(unitTpl:getTplById(unitID), 1, isSpecial)
  if string.isEmpty(path) then
    if callback then
      callback()
    end
    return
  end
  L_PetManager:asyncLoadPetModelByConfigId(petId, {
    usage = L_PetManager.PetModelLoadUsage.timeline,
    resourcePath = path,
    parent = self._timelinePrefabHandle:getRoot().transform,
    isSpecial = isSpecial,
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
      if callback then
        callback()
      end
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
      biologyData:UsePreviewLodLevelByInt()
    end
    local actorInfo = require("ui.manager.hero.timeline.petTimelineDynamicBindInfo").new()
    actorInfo:setGameObject(obj)
    actorInfo:setPetID(petId)
    self._unitPrefabMap[petId] = actorInfo
    self:_setPetFlashEft(isFlash, obj)
    if callback then
      callback()
    end
  end)
end

return this
