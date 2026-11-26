local this = class("loadingBehavior_saveFormation", require("ui.manager.loading.behavior.loadingBehavior"))

function this:bind()
  return {}
end

function this.methods()
  return {}
end

function this:open(options)
  this.super.open(self, options)
  self.fadeInTime = options.fadeInTime or 0
  self.fadeOutTime = options.fadeOutTime or 0
  L_PlayerManager:addListener(L_PlayerManager.event.setMainControl, self.updateProgressMax, self, nil, 0)
end

function this:start()
  this.super.start(self)
  self:playFade(true)
end

function this:updateProgressMax()
  if self.bindComponents ~= nil and self.bindComponents.anim ~= nil then
    self.bindComponents.anim:Play("anim_formation_loading_out")
  end
  self:playFade(false)
  local delay = math.max(0.233, self.fadeOutTime or 0)
  self.timerDic.max = Timer.once(delay, self.complete, self, self.gameObject)
end

function this:playFade(isIn)
  local cg = self.bindComponents and self.bindComponents.canvasGroup
  if cg == nil then
    return
  end
  self:killFade()
  local time = isIn and self.fadeInTime or self.fadeOutTime
  if time and 0 < time then
    cg.alpha = isIn and 0 or 1
    self._fadeTween = cg:DOFade(isIn and 1 or 0, time)
  else
    cg.alpha = 1
  end
end

function this:killFade()
  if self._fadeTween then
    self._fadeTween:Kill()
    self._fadeTween = nil
  end
end

function this:close()
  self:killFade()
  this.super.close(self)
  L_PlayerManager:removeListener(L_PlayerManager.event.setMainControl, self.updateProgressMax)
end

return this
