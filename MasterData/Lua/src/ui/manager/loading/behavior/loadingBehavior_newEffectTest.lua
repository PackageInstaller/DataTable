local this = class("loadingBehavior_newEffectTest", require("ui.manager.loading.behavior.loadingBehavior"))
local _effectHoldTime = 1.28
local _effectDuration = 2.5
local _effectTailTime = _effectDuration - _effectHoldTime

function this:bind()
  return {}
end

function this.methods()
  return {}
end

function this:open(options)
  this.super.open(self, options)
  self.loadingFinished = false
  self.holdPointReached = false
  self.effectPaused = false
  self.effectTailStarted = false
  self.particleSystems = nil
end

function this:start()
  this.super.start(self)
  self.timerDic.hold = Timer.once(_effectHoldTime, self.onEffectHoldPoint, self, self.gameObject)
end

function this:onEffectHoldPoint()
  self.holdPointReached = true
  if self.loadingFinished then
    self:playEffectTail()
    return
  end
  self.particleSystems = self.gameObject:GetComponentsInChildren(typeof(CS.UnityEngine.ParticleSystem), true)
  if self.particleSystems == nil then
    return
  end
  for i = 0, self.particleSystems.Length - 1 do
    local particleSystem = self.particleSystems[i]
    if L_CommonUtil.isValid(particleSystem) and particleSystem.isPlaying then
      particleSystem:Pause(true)
    end
  end
  self.effectPaused = true
end

function this:playEffectTail()
  if self.effectTailStarted then
    return
  end
  self.effectTailStarted = true
  if self.effectPaused and self.particleSystems ~= nil then
    for i = 0, self.particleSystems.Length - 1 do
      local particleSystem = self.particleSystems[i]
      if L_CommonUtil.isValid(particleSystem) and particleSystem.isPaused then
        particleSystem:Play(true)
      end
    end
    self.effectPaused = false
  end
  self.timerDic.max = Timer.once(_effectTailTime, self.complete, self, self.gameObject)
end

function this:updateProgressMax()
  self.loadingFinished = true
  if self.holdPointReached then
    self:playEffectTail()
  end
end

return this
