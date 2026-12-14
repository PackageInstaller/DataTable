local BattleTrackBackPanel, Super = System.NewClass("BattleTrackBackPanel", UIBasePanel)
BattleTrackBackPanel.uiResCls = "UI/UI_Battle/UI_Battle_Prefab/UI_Battle_Tip_Backtrack.prefab"
local TYPEOF_Slider = typeof(CS.UnityEngine.UI.Slider)

function BattleTrackBackPanel:ctor()
  Super.ctor(self)
  self._roundIndex = self:GetDefaultShowRound()
  self._isPreLocked = not BattleBackTrackUtils.CanUse()
end

function BattleTrackBackPanel:OnBind(binder)
  self.binder = binder
  self:BindButtonEvent()
  self:InitSlider()
  self:RefreshRoundIndex()
  self:RefreshUnlockState()
  self.binder:BindEvent(EventMgr.Instance.CloseUIPanel, System.fn(self, self.OnCloseUIPanel))
  self.binder:BindEvent(EventMgr.Instance.BpPrivilegeLevelChange, System.fn(self, self.RefreshUnlockState))
  self.binder:BindEvent(EventMgr.Instance.OnDayRefresh, System.fn(self, self.RefreshUnlockState))
end

function BattleTrackBackPanel:BindButtonEvent()
  self.binder:BindButtonClick(self.ui.Btn_Left, System.fn(self, self.OnBtnLeft))
  self.binder:BindButtonClick(self.ui.Btn_Right, System.fn(self, self.OnBtnRight))
  self.binder:BindButtonClick(self.ui.Btn_Cancel, System.fn(self, self.OnBtnCancel))
  self.binder:BindButtonClick(self.ui.Btn_Sure, System.fn(self, self.OnBtnSure))
  self.binder:BindButtonClick(self.ui.Btn_AddFreeCount, System.fn(self, self.OnBtnAddFreeCount))
  self.binder:BindButtonClick(self.ui.Btn_Mask, System.fn(self, self.Close))
end

function BattleTrackBackPanel:GetMaxRound()
  local maxRound = 1
  if bg.battleDataCenter then
    local playerRoleModel = bg.battleDataCenter:GetPlayerRoleDataModel()
    if playerRoleModel then
      maxRound = playerRoleModel:GetProperty("rewind_bout")
    end
  end
  local constantMax = DT.GetConstant("MaxBacktrackRounds", 100)
  if maxRound > constantMax then
    maxRound = constantMax
  end
  return math.max(1, maxRound)
end

function BattleTrackBackPanel:InitSlider()
  local slider = self.ui.Slider_BacktrackRound
  if not slider then
    return
  end
  local maxRound = self:GetMaxRound()
  if maxRound < self._roundIndex then
    self._roundIndex = maxRound
    self:RefreshRoundIndex()
  end
  local sliderComp = slider:GetComponent(TYPEOF_Slider)
  if sliderComp then
    sliderComp.wholeNumbers = true
    if 1 == maxRound then
      sliderComp.minValue = 0
      sliderComp.maxValue = 1
      sliderComp.value = 1
      sliderComp.interactable = false
    else
      sliderComp.minValue = 1
      sliderComp.maxValue = maxRound
      sliderComp.value = self._roundIndex
      sliderComp.interactable = true
    end
  end
  self.binder:BindToSliderValueChange(slider, System.fn(self, self.OnSliderValueChanged))
  self:RefreshSliderRangeText(maxRound)
end

function BattleTrackBackPanel:RefreshSliderRangeText(maxRound)
  self.binder:SetText(self.ui.Text_BacktrackMin, 1)
  self.binder:SetText(self.ui.Text_BacktrackMax, maxRound)
end

function BattleTrackBackPanel:OnSliderValueChanged(value)
  local maxRound = self:GetMaxRound()
  local newRound = math.floor(value + 0.5)
  newRound = math.max(1, math.min(newRound, maxRound))
  if newRound ~= self._roundIndex then
    self._roundIndex = newRound
    self:RefreshRoundIndex()
  end
end

function BattleTrackBackPanel:SyncSliderValue()
  local slider = self.ui.Slider_BacktrackRound
  if not slider then
    return
  end
  local maxRound = self:GetMaxRound()
  if 1 == maxRound then
    self.binder:SetSliderCurValue(slider, 1)
  else
    self.binder:SetSliderCurValue(slider, self._roundIndex)
  end
end

function BattleTrackBackPanel:RefreshUnlockState()
  local isCoreOpen = BattleBackTrackUtils.IsOpen()
  local isLocked = not BattleBackTrackUtils.IsFeatureUnlock() and not isCoreOpen
  local isFreeTrial = not isCoreOpen and BattleBackTrackUtils.HasDailyFreeChance()
  local showFreeCount = not isCoreOpen
  self.binder:SetActive(self.ui.Group_Lock, showFreeCount)
  self.binder:SetActive(self.ui.Group_FreeCount, showFreeCount)
  self.binder:SetActive(self.ui.Text_FreeCount, showFreeCount)
  if showFreeCount then
    self.binder:SetText(self.ui.Text_FreeCount, LT.Textf("BacktrackDailyFreeTimesTips", BattleBackTrackUtils.GetDailyFreeRemainTimes(), BattleBackTrackUtils.GetDailyFreeMaxTimes()))
  end
  self.binder:SetActive(self.ui.Btn_AddFreeCount, isFreeTrial)
  if isCoreOpen or isFreeTrial then
    self.binder:SetText(self.ui.Text_Sure, LT.Text("Common_Button_Confirm"))
  else
    self.binder:SetText(self.ui.Text_Sure, LT.Text("BacktrackMoreTimesBtn"))
  end
  local btnState = isLocked and CommonDefine.Z1ButtonState.Unclickable or CommonDefine.Z1ButtonState.High
  self.binder:SetButtonState(self.ui.Btn_Sure, btnState)
  self.binder:SetButtonState(self.ui.Btn_AddFreeCount, btnState)
  if (isCoreOpen or isFreeTrial) and self._isPreLocked then
    self._isPreLocked = false
    BattleBackTrackUtils.CheckShowBackTrackTutorial()
  end
end

function BattleTrackBackPanel:OnCloseUIPanel(url)
  if url == Urls.BpMainView then
    self:RefreshUnlockState()
  end
end

function BattleTrackBackPanel:OnBtnSure()
  if not BattleBackTrackUtils.IsFeatureUnlock() then
    BattleBackTrackUtils.TryShowCorePrivilegeLockedTip()
    return
  end
  if not BattleBackTrackUtils.IsOpen() then
    if not BattleBackTrackUtils.HasDailyFreeChance() then
      BattleBackTrackUtils.ShowJumpToPassportTips()
      return
    end
    Logger.Info("[BattleBackTrack] use daily free rewind, remain=%s", BattleBackTrackUtils.GetDailyFreeRemainTimes())
  end
  if BattleBackTrackUtils.TryShowRewindCurBoutNoActionTips(self._roundIndex, System.fn(self, self._DoRewind)) then
    return
  end
  self:_DoRewind()
end

function BattleTrackBackPanel:_DoRewind()
  EventMgr.Instance.ChooseRewindToBout:Dispatch(self._roundIndex)
  self.binder:BindTimer(0.1, 0, nil, function()
    if bg.battleScene then
      bg.battleScene:RestartBattle(nil, true)
    end
  end)
end

function BattleTrackBackPanel:OnBtnAddFreeCount()
  if not BattleBackTrackUtils.IsFeatureUnlock() then
    BattleBackTrackUtils.TryShowCorePrivilegeLockedTip()
    return
  end
  BattleBackTrackUtils.ShowJumpToPassportTips()
end

function BattleTrackBackPanel:OnBtnLeft()
  if self._roundIndex > 1 then
    self._roundIndex = self._roundIndex - 1
    self:RefreshRoundIndex()
    self:SyncSliderValue()
  end
end

function BattleTrackBackPanel:OnBtnRight()
  local maxRound = self:GetMaxRound()
  if maxRound > self._roundIndex then
    self._roundIndex = self._roundIndex + 1
    self:RefreshRoundIndex()
    self:SyncSliderValue()
  end
end

function BattleTrackBackPanel:GetDefaultShowRound()
  local defaultRound = 1
  if bg.battleDataCenter then
    defaultRound = bg.battleDataCenter:GetCurBout()
  end
  local maxRound = DT.GetConstant("MaxBacktrackRounds", 100)
  if defaultRound > maxRound then
    defaultRound = maxRound
  end
  return defaultRound
end

function BattleTrackBackPanel:RefreshRoundIndex()
  self.binder:SetText(self.ui.Text_BacktrackRound, self._roundIndex)
end

function BattleTrackBackPanel:OnBtnCancel()
  self:Close()
end

return BattleTrackBackPanel
