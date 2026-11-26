local this = class("previewNpcEntity", require(L_EcsConst.aliveType.preview))
local StateNotifyType = CS.Lens.Gameplay.Modules.BigWorld.PlayableAnimator.StateNotifyType

function this:ctor(...)
  this.super.ctor(self, ...)
end

function this:getUnitId()
  local unitId = self.entityId
  return unitId
end

function this:setAnimatorController(playableAnimator, animatorConfig, needLoadedAnimaNameList)
  local unitTpl = L_GameTpl:getUnitTpl()
  local unit = unitTpl:getTplById(self.unitId)
  local loadNames
  if needLoadedAnimaNameList then
    loadNames = CS.System.Array.CreateInstance(typeof(CS.System.String), #needLoadedAnimaNameList)
    for i = 1, #needLoadedAnimaNameList do
      local animaName = needLoadedAnimaNameList[i]
      loadNames[i - 1] = animaName
    end
  end
  local key = unitTpl:getAnimatorConfig(unit, L_Const.avatarAnimatorConfigIndex.uiPreview)
  self.controllerAssetHandle = C_LuaUtility.LoadPlayableController(key, loadNames)
  playableAnimator.defaultAnimatorController = self.controllerAssetHandle.config
end

function this:play(anim)
  self.playableAnimator:Play(anim)
end

function this:playWithComplete(anim, callback)
  self:clearPlayCompleteCallback()
  if not self.playableAnimator or self.playableAnimator:IsNull() then
    if callback then
      callback(false)
    end
    return
  end
  self.playCompleteAnim = anim
  self.playCompleteCallback = callback
  self.playCompleteEntered = false
  
  function self.playCompleteHandler(layerIndex, notifyType, stateName)
    if layerIndex ~= 0 or stateName ~= self.playCompleteAnim then
      return
    end
    if notifyType == StateNotifyType.Enter then
      self.playCompleteEntered = true
      return
    end
    if not self.playCompleteEntered then
      return
    end
    if notifyType == StateNotifyType.Complete then
      self:finishPlayCompleteCallback(true)
    elseif notifyType == StateNotifyType.Exit then
      self:finishPlayCompleteCallback(false)
    end
  end
  
  self.playableAnimator.stateNotify:Add(self.playCompleteHandler)
  self.playableAnimator:Play(anim)
end

function this:clearPlayCompleteCallback()
  if self.playCompleteHandler and self.playableAnimator and not self.playableAnimator:IsNull() then
    self.playableAnimator.stateNotify:Remove(self.playCompleteHandler)
  end
  self.playCompleteAnim = nil
  self.playCompleteCallback = nil
  self.playCompleteEntered = false
  self.playCompleteHandler = nil
end

function this:finishPlayCompleteCallback(isCompleted)
  local callback = self.playCompleteCallback
  self:clearPlayCompleteCallback()
  if callback then
    callback(isCompleted)
  end
end

function this:ChangeSkinPlayableAnimatorByAnimatorSuffix(animatorSuffix)
  local unitTpl = L_GameTpl:getUnitTpl()
  local unit = unitTpl:getTplById(self.unitId)
  local key = unitTpl:getAnimatorConfig(unit, L_Const.avatarAnimatorConfigIndex.uiPreview)
  local skinSuffix = string.format("_%s.asset", animatorSuffix)
  local skinKey = string.gsub(key, ".asset", skinSuffix)
  if self.controllerAssetHandle then
    C_LuaUtility.ReleasePlayableController(self.controllerAssetHandle)
  end
  self.controllerAssetHandle = C_LuaUtility.LoadPlayableController(skinKey)
  self.playableAnimator.defaultAnimatorController = self.controllerAssetHandle.config
end

function this:getCurrentAnimatorStateInfo(index)
  local info = self.playableAnimator:GetCurrentAnimatorStateInfo(index)
  return info.name
end

function this:getCurrentAnimatorIsLooping(index)
  local info = self.playableAnimator:GetCurrentAnimatorStateInfo(index)
  return info.isLooping
end

function this:getCurrentAnimatorStateLength(index)
  local info = self.playableAnimator:GetCurrentAnimatorStateInfo(index)
  return info.length
end

function this:onDestroy()
  self:clearPlayCompleteCallback()
  if self.controllerAssetHandle then
    C_LuaUtility.ReleasePlayableController(self.controllerAssetHandle)
    self.controllerAssetHandle = nil
  end
  this.super.onDestroy(self)
end

return this
