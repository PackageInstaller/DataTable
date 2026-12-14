local PvpFriendGameTeamView, Super = System.NewClass("PvpFriendGameTeamView", PvpTeamBuildMainView)

function PvpFriendGameTeamView:ctor(friendUid)
  Super.ctor(self)
  self._friendUid = friendUid
  self._isReqCancelOnUnbind = true
end

function PvpFriendGameTeamView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:BindEvent(EventMgr.Instance.FriendMatchCancel, System.fn(self, self._OnMatchCancel))
end

function PvpFriendGameTeamView:OnExitView()
  Super.OnExitView(self)
  if self._isReqCancelOnUnbind then
    FriendMatchMgr.Instance:CancelFriendGame(self._friendUid)
    Alert.Show(100011)
  end
end

function PvpFriendGameTeamView:_OnClickChallengeBtn()
  local model = PvpTeamModel.Instance
  if not model:IsCanChallenge() then
    Alert.ShowStr(LT.Text("PvPTeamBuildChallengeNotFullTips"))
    return
  end
  self._isReqCancelOnUnbind = false
  PvpTeamController.Instance:ReqChooseTeamForMatch(model:GetCurTeamIdx(), function()
    self.closeWithoutAnim = true
    UIManager.Instance:Reopen(Urls.FriendMatchWaitFormation, self._friendUid)
  end)
end

function PvpFriendGameTeamView:_GetChallengeBtnState()
  if not PvpTeamModel.Instance:IsCanChallenge() then
    return CommonDefine.BtnType.Unclickable
  end
  return CommonDefine.BtnType.High
end

function PvpFriendGameTeamView:_OnMatchCancel(friendUid, reason)
  if self._friendUid == friendUid then
    self._isReqCancelOnUnbind = false
    FriendMatchMgr.Instance:ShowInviteCloseTips(reason)
    self:Close()
  end
end

return PvpFriendGameTeamView
