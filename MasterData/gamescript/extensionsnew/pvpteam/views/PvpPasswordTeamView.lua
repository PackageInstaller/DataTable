local PvpPasswordTeamView, Super = System.NewClass("PvpPasswordTeamView", PvpTeamBuildMainView)

function PvpPasswordTeamView:ctor(friendUid)
  Super.ctor(self)
  self._friendUid = friendUid
end

function PvpPasswordTeamView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:BindEvent(EventMgr.Instance.PvpRoomClose, System.fn(self, self._OnPvpRoomClose))
end

function PvpPasswordTeamView:OnEnterView()
  Super.OnEnterView(self)
  if PvpPasswordModel.Instance:GetSelfStatus() == PvpDefine.RoomPlayerStatus.SelectedTeam then
    self:_OpenWaitingPanel()
  end
end

function PvpPasswordTeamView:_OnClickCloseBtn()
  Alert.Show("PVP_PasswordBattle_QuitTips", nil, function()
    PvpPasswordController.Instance:ReqCancelMatching()
  end)
end

function PvpPasswordTeamView:_OnClickChallengeBtn()
  local model = PvpTeamModel.Instance
  if not model:IsCanChallenge() then
    Alert.ShowStr(LT.Text("PvPTeamBuildChallengeNotFullTips"))
    return
  end
  PvpTeamController.Instance:ReqChooseTeamForMatch(model:GetCurTeamIdx(), function()
    self:_OpenWaitingPanel()
  end)
end

function PvpPasswordTeamView:_GetChallengeBtnState()
  if not PvpTeamModel.Instance:IsCanChallenge() then
    return CommonDefine.BtnType.Unclickable
  end
  return CommonDefine.BtnType.High
end

function PvpPasswordTeamView:_OpenWaitingPanel()
  self.closeWithoutAnim = true
  UIManager.Instance:Reopen(Urls.PvpPasswordWaitFormation, self._friendUid)
end

function PvpPasswordTeamView:_OnPvpRoomClose()
  self:Close()
end

return PvpPasswordTeamView
