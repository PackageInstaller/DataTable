local PvpFriendMatchWaitView, Super = System.NewClass("PvpFriendMatchWaitView", BaseView)
PvpFriendMatchWaitView.uiResCls = UI_Social_Popup_MatchResource

function PvpFriendMatchWaitView:ctor(inviteData, playerName)
  Super.ctor(self)
  self._inviteData = inviteData
  self._playerName = playerName
end

function PvpFriendMatchWaitView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.FriendMatchCancel, System.fn(self, self._OnMatchCancel))
end

function PvpFriendMatchWaitView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self._OnClickCancel))
end

function PvpFriendMatchWaitView:OnEnterView()
  Super.OnEnterView(self)
  self:LoadAllLangFont(self.ui.Text_PlayerName)
  self:SetText(self.ui.Text_PlayerName, self._playerName)
  self:SetText(self.ui.Text_Info, LT.Text("FriendGameWaitAccept"))
  local curTime = TimeUtils.GetServerTime()
  local dura = DT.GetConstant("FriendlyMatchInvitationCountdown", 60)
  local endTime = self._inviteData.ts + dura
  local countDown = math.floor(endTime - curTime)
  if countDown <= 0 then
    self:Close()
    return
  end
  self._countTimer = TimerManager.Instance:CreateCountDown(countDown, function(leftSecond)
    self:SetText(self.ui.Text_Time, leftSecond .. " s")
    if leftSecond <= 0 then
      Alert.Show(100010)
      self:Close()
    end
  end)
end

function PvpFriendMatchWaitView:OnExitView()
  if self._countTimer then
    TimerManager.Instance:StopTimer(self._countTimer)
    self._countTimer = nil
  end
  Super.OnExitView(self)
end

function PvpFriendMatchWaitView:_OnClickCancel()
  self._reqCanceled = true
  Alert.Show(100011)
  self:Close()
  FriendMatchMgr.Instance:CancelMyInvite()
end

function PvpFriendMatchWaitView:_OnMatchCancel(friendUid, reason)
  if self._reqCanceled then
    return
  end
  if self._inviteData.friendRelateUid == friendUid then
    FriendMatchMgr.Instance:ShowInviteCloseTips(reason)
    self:Close()
  end
end

return PvpFriendMatchWaitView
