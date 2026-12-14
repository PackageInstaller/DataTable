local PvpFriendMatchWaitFormationView, Super = System.NewClass("PvpFriendMatchWaitFormationView", BaseView)
PvpFriendMatchWaitFormationView.uiResCls = UI_Social_Popup_MatchResource

function PvpFriendMatchWaitFormationView:ctor(friendUid)
  Super.ctor(self)
  self._friendUid = friendUid
end

function PvpFriendMatchWaitFormationView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.FriendMatchCancel, System.fn(self, self._OnMatchCancel))
end

function PvpFriendMatchWaitFormationView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self._OnClickCancel))
end

function PvpFriendMatchWaitFormationView:OnEnterView()
  Super.OnEnterView(self)
  self._isInView = true
  FriendMatchMgr.Instance:QueryFriendData(self._friendUid, function(friendInfo)
    if friendInfo and self._isInView then
      self:SetText(self.ui.Text_PlayerName, friendInfo.name)
    end
  end)
  self:SetText(self.ui.Text_Info, LT.Text("FriendGameWaitFormation"))
  self._waitSecond = 0
  self:SetText(self.ui.Text_Time, self._waitSecond .. " s")
  self:BindTimer(1, -1, function()
    self._waitSecond = self._waitSecond + 1
    self:SetText(self.ui.Text_Time, self._waitSecond .. " s")
  end)
end

function PvpFriendMatchWaitFormationView:OnExitView()
  self._isInView = false
  Super.OnExitView(self)
end

function PvpFriendMatchWaitFormationView:_OnClickCancel()
  UIManager.Instance:CloseByUrl(Urls.PvPFriendGameTeamPanel)
  FriendMatchMgr.Instance:CancelFriendGame(self._friendUid)
  Alert.Show(100011)
  self:Close()
end

function PvpFriendMatchWaitFormationView:_OnMatchCancel(friendUid, reason)
  if self._friendUid == friendUid then
    self:Close()
  end
end

return PvpFriendMatchWaitFormationView
