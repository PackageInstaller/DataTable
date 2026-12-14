local PvpReplayRoundView, Super = NewClass("PvpReplayRoundView", BaseView)
PvpReplayRoundView.uiResCls = UI_Pvp_Tip_PlaybackRoundResource
local T_Slider = typeof(CS.UnityEngine.UI.Slider)

function PvpReplayRoundView:ctor(replayPlayer)
  Super.ctor(self)
  self._replayPlayer = replayPlayer
  self._maxRound = 1
  self._roundIndex = 1
  if replayPlayer then
    local boutList = replayPlayer:GetSeekableBoutList()
    self._maxRound = boutList and boutList[#boutList] or 1
    self._roundIndex = math.max(1, math.min(replayPlayer:GetCurSeekBout() or 1, self._maxRound))
  end
end

function PvpReplayRoundView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Left, System.fn(self, self._OnBtnLeft))
  self:AddButtonClickListener(self.ui.Btn_Right, System.fn(self, self._OnBtnRight))
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self._OnBtnCancel))
  self:AddButtonClickListener(self.ui.Btn_Sure, System.fn(self, self._OnBtnSure))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self._OnBtnCancel))
  self:AddSliderListener(self.ui.Slider_PlaybackRound, System.fn(self, self._OnSliderValueChanged))
end

function PvpReplayRoundView:OnEnterView()
  Super.OnEnterView(self)
  local curBout = self._replayPlayer and self._replayPlayer:GetCurSeekBout() or nil
  if curBout and curBout > 0 then
    self._roundIndex = math.max(1, math.min(curBout, self._maxRound))
  end
  self:_RefreshSlider()
  self:_RefreshRoundIndex()
end

function PvpReplayRoundView:OnExitView()
  Super.OnExitView(self)
end

function PvpReplayRoundView:_SetRoundIndex(round)
  local newRound = math.max(1, math.min(round, self._maxRound))
  if newRound == self._roundIndex then
    return false
  end
  self._roundIndex = newRound
  return true
end

function PvpReplayRoundView:_RefreshSlider()
  local maxRound = self._maxRound
  local sliderNode = self.ui.Slider_PlaybackRound
  self:RemoveSliderListener(sliderNode)
  local sliderComp = sliderNode and sliderNode:GetComponent(T_Slider) or nil
  if sliderComp then
    sliderComp.wholeNumbers = true
    if 1 == maxRound then
      sliderComp.minValue = 0
      sliderComp.maxValue = 1
      sliderComp.interactable = false
    else
      sliderComp.minValue = 1
      sliderComp.maxValue = maxRound
      sliderComp.interactable = true
    end
  end
  self:SetText(self.ui.Text_PlaybackRoundMin, 1)
  self:SetText(self.ui.Text_PlaybackRoundMax, maxRound)
  self:_SyncSliderValue()
end

function PvpReplayRoundView:_SyncSliderValue()
  local sliderNode = self.ui.Slider_PlaybackRound
  if not sliderNode then
    return
  end
  self:RemoveSliderListener(sliderNode)
  self:SetSliderValue(sliderNode, self:_GetSliderWriteValue())
  self:AddSliderListener(sliderNode, System.fn(self, self._OnSliderValueChanged))
end

function PvpReplayRoundView:_GetSliderWriteValue()
  if 1 == self._maxRound then
    return 1
  end
  return self._roundIndex
end

function PvpReplayRoundView:_RefreshRoundIndex()
  self:SetText(self.ui.Text_PlaybackRound, self._roundIndex)
end

function PvpReplayRoundView:_OnBtnLeft()
  if self:_SetRoundIndex(self._roundIndex - 1) then
    self:_OnRoundIndexChanged()
  end
end

function PvpReplayRoundView:_OnBtnRight()
  if self:_SetRoundIndex(self._roundIndex + 1) then
    self:_OnRoundIndexChanged()
  end
end

function PvpReplayRoundView:_OnSliderValueChanged(value)
  if self:_SetRoundIndex(math.floor(value + 0.5)) then
    self:_RefreshRoundIndex()
  end
end

function PvpReplayRoundView:_OnRoundIndexChanged()
  self:_RefreshRoundIndex()
  self:_SyncSliderValue()
end

function PvpReplayRoundView:_OnBtnSure()
  if self._replayPlayer and self._replayPlayer:SeekToBout(self._roundIndex) then
    self:Close()
  end
end

function PvpReplayRoundView:_OnBtnCancel()
  self:Close()
end

return PvpReplayRoundView
