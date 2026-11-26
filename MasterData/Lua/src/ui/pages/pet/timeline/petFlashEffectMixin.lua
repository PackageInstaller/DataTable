local this = {}
local DEFAULT_FLASH_KEY = "__default__"

function this:_setPetFlashEft(bShow, petObj, flashKey)
  flashKey = flashKey or DEFAULT_FLASH_KEY
  self.petFlashObjMap = self.petFlashObjMap or {}
  self._petFlashActiveJobMap = self._petFlashActiveJobMap or {}
  if self._petFlashActiveJobMap[flashKey] then
    co.stop(self._petFlashActiveJobMap[flashKey])
    self._petFlashActiveJobMap[flashKey] = nil
  end
  if not bShow then
    local flashObj = self.petFlashObjMap[flashKey]
    if L_CommonUtil.isValid(flashObj) then
      L_CommonUtil.setObjActive(flashObj, false)
    end
    return
  end
  local obj = L_PetManager:bindPetFlashEffect(self.petFlashObjMap[flashKey], petObj)
  self._petFlashActiveJobMap[flashKey] = co.start(function()
    co.step(5)
    if L_CommonUtil.isValid(obj) then
      L_CommonUtil.setObjActive(obj, true)
    end
    if self._petFlashActiveJobMap then
      self._petFlashActiveJobMap[flashKey] = nil
    end
  end)
  self.petFlashObjMap[flashKey] = obj
end

function this:_disposePetFlashEffects()
  if self._petFlashActiveJobMap then
    for key, job in pairs(self._petFlashActiveJobMap) do
      co.stop(job)
      self._petFlashActiveJobMap[key] = nil
    end
    self._petFlashActiveJobMap = nil
  end
  if self.petFlashObjMap then
    for key, flashObj in pairs(self.petFlashObjMap) do
      if L_CommonUtil.isValid(flashObj) then
        L_ResPool:destroyGo(flashObj)
      end
      self.petFlashObjMap[key] = nil
    end
    self.petFlashObjMap = nil
  end
end

return this
