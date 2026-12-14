local UIAnimationController = CS.Z1Client.UIAnimationController
local MainShopMonthCardRewardView, Super = System.NewClass("MainShopMonthCardRewardView", BaseView)
MainShopMonthCardRewardView.uiResCls = UI_Recharge_Panel_Month_TipsResource

function MainShopMonthCardRewardView:ctor(expiredTimestamp, closeCallback)
  Super.ctor(self)
  self.expiredTimestamp = expiredTimestamp
  self.closeCallback = closeCallback
end

function MainShopMonthCardRewardView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Mask, function()
    self:_StopLoopAnimation()
    self.uiAnimController:PlayMultiState("UI_Recharge_Panel_Month_Tips_Receive", function()
      self:Close()
    end, 1, false)
  end)
end

function MainShopMonthCardRewardView:OnEnterView()
  Super.OnEnterView(self)
  self.uiAnimController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  self.uiAnimController:PlayMultiState("UI_Recharge_Panel_Month_Tips_Open,UI_Recharge_Panel_Month_Tips_Loop", function()
    self:_LoopAnimation()
  end, 1, false)
  self.monthCardCountdown = self.expiredTimestamp - TimeUtils.GetServerTime()
  self:_SetMonthCardCountdown(self.monthCardCountdown)
  self.timerID = self:BindTimer(0.033, -1, function()
    self.monthCardCountdown = self.monthCardCountdown - 0.033
    if self.monthCardCountdown <= 0 then
      self:_SetMonthCardCountdown(0)
      self:_ClearTimer()
      return
    end
    self:_SetMonthCardCountdown(self.monthCardCountdown)
  end)
end

function MainShopMonthCardRewardView:OnExitView()
  self:_ClearTimer()
  self:_StopLoopAnimation()
  Super.OnExitView(self)
end

function MainShopMonthCardRewardView:_LoopAnimation()
  if self.stopLoopAnimation then
    return
  end
  self.uiAnimController:PlayMultiState("UI_Recharge_Panel_Month_Tips_Loop", function()
    self:_LoopAnimation()
  end, 1, false)
end

function MainShopMonthCardRewardView:_StopLoopAnimation()
  self.stopLoopAnimation = true
end

function MainShopMonthCardRewardView:_SetMonthCardCountdown(countdown)
  local remainingDays = 0
  if countdown > 0 then
    remainingDays = TimeUtils.SecsToDays(countdown)
  end
  local code = DT.ColorConfig.MonthCard.Light
  local str = string.format("<color=%s>%s</color>", code, remainingDays)
  self:SetText(self.ui.Text_Effecting, LT.Textf("MonthCardLeftDaysText", str))
end

function MainShopMonthCardRewardView:Close()
  Super.Close(self)
  if self.closeCallback then
    self.closeCallback()
  end
  PopupQueManager.Instance:SetBusy(false)
end

function MainShopMonthCardRewardView:_ClearTimer()
  if self.timerID then
    self:StopTimer(self.timerID)
    self.timerID = nil
  end
end

return MainShopMonthCardRewardView
