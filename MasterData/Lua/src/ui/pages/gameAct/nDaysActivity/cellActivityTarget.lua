local this = class("cellActivityTarget", G_UIModuleBase)
local _GameEventTpl = L_GameTpl:getGameEventsTpl()
local _GameEventStore = L_GameEventStore

function this.bind()
  return {
    bgLock = false,
    targetDescribe_Lock = "",
    targetProgress_Lock = "",
    bgProgressing = false,
    targetDescribe_processing = "",
    targetProgress_processing = "",
    bgRewarding = false,
    targetDescribe_reward = "",
    targetProgress_reward = "",
    bgCompleteing = false,
    targetDescribe_complete = "",
    targetProgress_complete = "",
    rewardList = L_Const.ModuleInfo.CellIconBag,
    interactiveBtn = false,
    obj_go = false,
    obj_process = false,
    obj_Line = false,
    fx = false,
    showAnimPending = false
  }
end

function this.methods()
  return {
    onClick_View = function(self)
      self:emit("onClickReward", 0, self.bind.targetId)
    end,
    onClick_Jump = function(self)
      if self.bind.jumpId then
        L_JumpMgr:jumpTo(self.bind.jumpId)
      end
    end,
    onSelect_Gamepad = function(self)
      self:onSelectGamepadBtn()
    end,
    onDeselect_Gamepad = function(self)
      self:onDeselectGamepadBtn()
    end
  }
end

function this:ctor(...)
  this.super.ctor(self, ...)
  self.data = {id = 0}
end

function this:open()
  L_GameStore:listenCallFunc(L_GameStore.event.refreshDayChange, self.refreshEntranceReddot, self)
  L_GameStore:listenCallFunc(L_GameStore.event.nDayActivityRefreshAnimation, self.refreshAnimation, self)
end

function this:hideBeforeShowAnim()
  local animation = self.bindComponents.animation
  if animation ~= nil then
    animation:Stop()
  end
  local animRoot = self.gameObject.transform:Find("AnimRoot")
  if animRoot ~= nil then
    self.canvasGroup = animRoot:GetComponent(typeof(Unity.CanvasGroup))
    if self.canvasGroup ~= nil then
      self.canvasGroup.alpha = self.bind.showAnimPending and 0 or 1
    end
  end
  if not self.bind.showAnimPending then
    self:resetShowAnim()
  end
  if self.parent.bindComponents.tableView.FirstFrameLoader.enabled then
    self.bind.showAnimPending = false
  end
end

function this:resetAlpha()
  if self.canvasGroup then
    self.canvasGroup.alpha = 1
  end
end

function this:resetShowAnim()
  local animation = self.bindComponents.animation
  if animation ~= nil then
    local showAnimName = self.parent.bindComponents.tableView.FirstFrameLoader.showAnim
    local state = animation.get_Item and animation:get_Item(showAnimName)
    if state ~= nil then
      animation:Play(showAnimName)
      state.time = state.length
      animation:Sample()
      animation:Stop()
    end
  end
  self:resetAlpha()
end

function this:refresh()
  self:hideBeforeShowAnim()
  local state = C_NDaysActivityStore.GetInstance():GetTargetStateByTargetId(self.bind.targetId)
  local complete = state.state == C_ETargetState.Rewarded
  local results = {}
  local rewards = state.rewards
  for j = 0, rewards.Count - 1 do
    table.insert(results, {
      itemType = rewards[j].itemType,
      itemId = rewards[j].itemId,
      itemNum = rewards[j].itemNum,
      isReceived = complete
    })
  end
  self.bind.state = state.state
  self:setTargetReward(results)
end

function this:setTargetReward(rewardList)
  if rewardList ~= nil then
    self.bind.rewardList:clear()
    self.bind.rewardList:insert_array(rewardList)
    self._firstRewardCell = nil
    if rewardList and 0 < #rewardList then
      self._firstRewardCell = self.bind.rewardList:getItemCls(1)
    end
  end
end

function this:close()
  L_GameStore:unListenCallFunc(L_GameStore.event.refreshDayChange, self.refreshEntranceReddot, self)
  L_GameStore:unListenCallFunc(L_GameStore.event.nDayActivityRefreshAnimation, self.refreshAnimation, self)
  if self.isBind and self.bindComponents ~= nil and self.bindComponents.animation ~= nil then
    self.bindComponents.animation.enabled = true
  end
end

function this:refreshAnimation(animationState)
  if not self.isBind then
    return
  end
  self.bindComponents.animation.enabled = animationState[1]
end

function this:refreshEntranceReddot()
end

function this:onSelectGamepadBtn()
  self._isSelected = true
  self.bindComponents.UIInputActionBinding.enabled = true
  self.bindComponents.UINavigationBinding.enabled = true
  if self._firstRewardCell and self._firstRewardCell.bindComponents.UIInputActionBinding then
    self._firstRewardCell.bindComponents.UIInputActionBinding.enabled = true
  end
end

function this:onDeselectGamepadBtn()
  if C_UIPageAreaStateMachine.instance.isPushing then
    return
  end
  self._isSelected = false
  self.bindComponents.UIInputActionBinding.enabled = false
  self.bindComponents.UINavigationBinding.enabled = false
  if self._firstRewardCell and self._firstRewardCell.bindComponents.UIInputActionBinding then
    self._firstRewardCell.bindComponents.UIInputActionBinding.enabled = false
  end
end

return this
