local SkeletonGraphic = CS.Spine.Unity.SkeletonGraphic
local UIAnimationController = CS.Z1Client.UIAnimationController
local SEARCH_LOOP_SPINE_ANIM = "Searching_1"
local SEARCH_SUCCESS_SPINE_ANIM = "Searching_2"
local UI_MOVE_DOWN_ANIM = "UI_Pvp_Panel_Match_Open"
local PvpLobbyMatchingView, Super = System.NewClass("PvpLobbyMatchingView", BaseView)
PvpLobbyMatchingView.uiResCls = UI_Pvp_Panel_MatchResource

function PvpLobbyMatchingView:ctor()
  Super.ctor(self)
  self.animState = CommonDefine.PvpMatchingAnimState.None
  self.isCanceling = false
  self.isMatchSuccess = false
  self.isPlayMatchEndEffect = false
  self._isExited = false
  self._tickNum = 0
end

function PvpLobbyMatchingView:OnBuildView()
  Super.OnBuildView(self)
  self.uiAnimController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  if self.ui.UI_Pvp_Vx_Spine_Searching then
    self.spineAnimGraphic = self.ui.UI_Pvp_Vx_Spine_Searching:GetComponent(typeof(SkeletonGraphic))
  end
  if self.spineAnimGraphic then
    self.spineAnimState = self.spineAnimGraphic.AnimationState
  end
  if not self.spineAnimState then
    self.ui.UI_Pvp_Vx_Spine_Searching:SetActive(false)
  end
  self:SetButtonState(self.ui.UI_ComBtn2_Match, CommonDefine.BtnType.High)
  self:_RefreshCancelBtnText()
  self:_RefreshMatchingTipsByTickNum(self._tickNum)
  self:BindTimer(1, -1, function()
    self._tickNum = self._tickNum + 1
    self:_RefreshMatchingTipsByTickNum(self._tickNum)
  end)
  self:PrepareVideo()
  self:PlaySpineAnimSearchingLoop()
end

function PvpLobbyMatchingView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.PvPMatchEnded, System.fn(self, self._MatchEndedFunc))
  self:BindEvent(EventMgr.Instance.PvpDraftDataUpdate, System.fn(self, self._MatchEndedFunc))
end

function PvpLobbyMatchingView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_ComBtn2_Match, System.fn(self, self._OnClickCancel))
end

function PvpLobbyMatchingView:OnExitView()
  self._isExited = true
  if self.videoPlayer then
    self.videoPlayer:Dispose()
    self.videoPlayer = nil
  end
  Super.OnExitView(self)
  if self.isMatchSuccess and not self.isPlayMatchEndEffect then
    self:OnMatchPlayEnd()
  end
end

function PvpLobbyMatchingView:_RefreshMatchingTipsByTickNum(tickNum)
  self:SetText(self.ui.Text_Time, tickNum)
  PvpLobbyController.Instance:ReqMatchQueueCount(function(data)
    if self._isExited or IsNil(self.ui.Text_Matching) then
      return
    end
    if not data then
      return
    end
    if data.roleState == "InGame" then
      Alert.Show("PvpMatchingInterruptTips")
      self:Close()
      return
    end
    local waitstr = self:_GetMatchingTipByTickNum(tickNum)
    local content = LT.Textf("PvPMatchinging", data.count, waitstr)
    self:SetText(self.ui.Text_Matching, content)
  end)
end

function PvpLobbyMatchingView:_MatchEndedFunc(data)
  self.isMatchSuccess = true
  self:PlayAnimSearchingSuccess()
end

function PvpLobbyMatchingView:OnMatchPlayEnd()
  self.isPlayMatchEndEffect = true
  self:UpdateAnimState(CommonDefine.PvpMatchingAnimState.End)
  self:Close()
  UIManager.Instance:CloseAllExcept()
  PvPMatchDataUtils.SetIsMatching(false, true)
  if PvpDraftModel.Instance:IsInDraftPvp() then
    PvpController.Instance:OpenPvpDraftView()
  else
    PvPMatchDataUtils.OpenPvPMatchRstPanel()
  end
end

function PvpLobbyMatchingView:_GetMatchingTipByTickNum(tickNum)
  local dotNum = tickNum % 3 + 1
  local matchingText = ""
  for i = 1, dotNum do
    matchingText = matchingText .. "."
  end
  return matchingText
end

function PvpLobbyMatchingView:UpdateAnimState(state)
  self.animState = state
end

function PvpLobbyMatchingView:PlaySpineAnimSearchingLoop()
  AudioManager.Instance:PostSoundEvent("Play_Anim_PVP_Matching_Machine_Loop1")
  self:UpdateAnimState(CommonDefine.PvpMatchingAnimState.SearchingLoop)
  if self.spineAnimState then
    self.spineAnimState:SetAnimation(0, SEARCH_LOOP_SPINE_ANIM, true)
  end
end

function PvpLobbyMatchingView:PlayAnimSearchingSuccess()
  AudioManager.Instance:PostSoundEvent("Stop_Anim_PVP_Matching_Machine_Loop1")
  AudioManager.Instance:PostSoundEvent("Play_Anim_PVP_Matching_Machine_Loop2")
  GyroscopeManager.Instance:DisableGyroscope()
  self:UpdateAnimState(CommonDefine.PvpMatchingAnimState.SearchingSuccess)
  if self.spineAnimState then
    self.spineAnimState:SetAnimation(0, SEARCH_SUCCESS_SPINE_ANIM, false)
  end
  local animClip = self.uiAnimController:GetClip(UI_MOVE_DOWN_ANIM).clip
  self.uiAnimController:RemoveAnimationEvent(animClip)
  CS.AMTimeline.AMTimelineUtils.AddAnimationEvent(animClip, 88 / animClip.frameRate, "PlayTransformVideo", "SendLuaEvent")
  self.uiAnimController:RegisterAniamtionEventHander(self.OnCSAnimEvent, self)
  self.uiAnimController:PlayState(UI_MOVE_DOWN_ANIM)
  self:BindTimer(1.5, 0, nil, function()
    if not self._isExited and self.animState == CommonDefine.PvpMatchingAnimState.SearchingSuccess then
      self:PlayTransformVideo()
    end
  end)
end

function PvpLobbyMatchingView:OnCSAnimEvent(eventName)
  if "PlayTransformVideo" == eventName and self.animState == CommonDefine.PvpMatchingAnimState.SearchingSuccess then
    self:PlayTransformVideo()
  end
end

function PvpLobbyMatchingView:PrepareVideo()
  self.videoPlayer = GameVideoPlayer(self.ui.VideoPlayer, self.ui.VideoPlayerBak)
  self.ui.VideoPlayer:SetActive(true)
  
  local function onPrepareCompleted()
    self.videoPlayer:Pause()
  end
  
  self.videoPlayer:SetLooping(false)
  self.videoPlayer.preparedCallback = onPrepareCompleted
  self.videoPlayer:OpenMedia("Pvp_In.mp4")
end

function PvpLobbyMatchingView:PlayTransformVideo()
  AudioManager.Instance:PostSoundEvent("Play_Trans_PVP_Matching_Exit")
  self:UpdateAnimState(CommonDefine.PvpMatchingAnimState.TransformVideo)
  
  function self.videoPlayer.finishedCallback()
    self:OnMatchPlayEnd()
  end
  
  self.videoPlayer:Play()
  self:BindTimer(2, 0, nil, function()
    if not self._isExited and self.animState == CommonDefine.PvpMatchingAnimState.TransformVideo then
      self:OnMatchPlayEnd()
    end
  end)
end

function PvpLobbyMatchingView:_OnClickCancel()
  self.isCanceling = true
  self:_RefreshCancelBtnText()
  PvpController.Instance:ReqOnCancel(System.fn(self, self.Close))
end

function PvpLobbyMatchingView:_RefreshCancelBtnText()
  if self.isCanceling then
    self:SetButtonText(self.ui.UI_ComBtn2_Match, LT.Text("PvpMatchCanceling"))
  else
    self:SetButtonText(self.ui.UI_ComBtn2_Match, LT.Text("UniversalCancelButton"))
  end
end

function PvpLobbyMatchingView:Close()
  AudioManager.Instance:PostSoundEvent("Stop_Anim_PVP_Matching_Machine_Loop1")
  Super.Close(self)
end

return PvpLobbyMatchingView
