local module = class("cellHeroStarItem", G_UIModuleBase)
local STATE_LAYER_INDEX = 1
local STATE_UNLOCK = "anim_btn_cellStarItem_unlock"
local TRIGGER_NOT_UNLOCKED = "Notunlocked"
local TRIGGER_PENDING_UNLOCK = "Pending unlock"
local TRIGGER_UNLOCK = "unlock"
local TRIGGER_UNLOCKED = "Unlocked"
local BUTTON_UNLOCK_DELAY = 1
local BUTTON_UNLOCK_TIMER = "buttonUnlockDelay"

function module.bind()
  return {
    pos = 0,
    unLock = true,
    txt_name = ""
  }
end

function module.methods()
  return {
    onClick_btn = function(self)
      self:emit("showSkill", not self.bind.unLock, self.bind.skill, self.bind.index, self.bind.attr, self.bind.rwd)
    end,
    onClick_select = function(self)
      self:emit("onStarSelected", self.bind.index)
    end
  }
end

function module:open()
  self.bindComponents.anim_unlock.keepAnimatorStateOnDisable = true
  local heroId = self.bind.heroId
  local index = self.bind.index
  self.bindComponents.icon_cellFate:LoadSprite("Assets/ResourcesAssets/UI/Texture/HeroGrade/tex_hero_grade_icon_0" .. index .. "_illustration.png", false)
  self.bind.txt_name = self.bind.title
  Unity.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(self.bindComponents.rect_horizontal)
  self._pauseUpdate = true
  L_TimerManager:newOrResetTimer(self, "resumeUpdatePreopen", function()
    self._pauseUpdate = false
  end, 0.3)
  if self.bind.isPreview then
  else
    self:addUpdateHandle()
  end
  local btn = self.bindComponents.btn
  if btn then
    function self._onStarSelectedListener()
      self:emit("onStarSelected", self.bind.index)
    end
    
    btn.onSelected:AddListener(self._onStarSelectedListener)
  end
end

function module:resetStateTriggers()
  if not self.bindComponents.anim_unlock then
    return
  end
  self.bindComponents.anim_unlock:ResetTrigger(TRIGGER_NOT_UNLOCKED)
  self.bindComponents.anim_unlock:ResetTrigger(TRIGGER_PENDING_UNLOCK)
  self.bindComponents.anim_unlock:ResetTrigger(TRIGGER_UNLOCK)
  self.bindComponents.anim_unlock:ResetTrigger(TRIGGER_UNLOCKED)
end

function module:playUnlock()
  if not self.bindComponents.anim_unlock then
    return
  end
  self:resetStateTriggers()
  self.bindComponents.anim_unlock:SetTrigger(TRIGGER_UNLOCK)
  return BUTTON_UNLOCK_DELAY
end

function module:addUpdateHandle()
  if self._updateHandle then
    return
  end
  self._updateHandle = handler(self, self.update)
  C_UpdateSource.AddUpdateEventHandler(self._updateHandle, "cellHeroStarItem.update")
end

function module:removeUpdateHandle()
  if self._updateHandle then
    C_UpdateSource.RemoveUpdateEventHandler(self._updateHandle)
    self._updateHandle = nil
  end
end

function module:removeStarSelectedListener()
  if self._onStarSelectedListener then
    local btn = self.bindComponents.btn
    if btn then
      btn.onSelected:RemoveListener(self._onStarSelectedListener)
    end
    self._onStarSelectedListener = nil
  end
end

function module:setCloseReddot(pause)
  if pause then
    self._pauseUpdate = true
  else
    self._pauseUpdate = false
  end
end

function module:update()
  if self._pauseUpdate then
    return
  end
  if self.bind.isPreview then
    return
  end
  local heroId = self.bind.heroId
  local index = self.bind.index
end

function module:hasRedDot()
  local heroId = self.bind.heroId
  local index = self.bind.index
  if not heroId or not index then
    return false
  end
  local dotKey = string.format("HeroGradeItem_%s_%s", heroId, index)
  return AzurWorld.RedDotMgr:GetRedDotState(dotKey, false)
end

function module:setUnlockState(isUnlock, isPendingUnlock)
  if not self.bindComponents.anim_unlock then
    return
  end
  self:resetStateTriggers()
  if isUnlock then
    self.bindComponents.anim_unlock:SetTrigger(TRIGGER_UNLOCKED)
  elseif isPendingUnlock then
    self.bindComponents.anim_unlock:SetTrigger(TRIGGER_PENDING_UNLOCK)
  else
    self.bindComponents.anim_unlock:SetTrigger(TRIGGER_NOT_UNLOCKED)
  end
end

function module:hideVX()
  local animUnlock = self.bindComponents.anim_unlock
  if not animUnlock then
    return
  end
  self:resetStateTriggers()
  local state = self.bind.unLock and "state.anim_btn_cellStarItem_Notunlocked" or "state.anim_btn_cellStarItem_Unlocked"
  animUnlock:Play(state, STATE_LAYER_INDEX, 0)
  animUnlock:Update(0)
end

function module:close()
  L_TimerManager:stopTimer(self, "resumeUpdatePreopen")
  L_TimerManager:stopTimer(self, BUTTON_UNLOCK_TIMER)
  self:removeUpdateHandle()
  self:removeStarSelectedListener()
  self.bindComponents.anim_unlock = nil
end

return module
