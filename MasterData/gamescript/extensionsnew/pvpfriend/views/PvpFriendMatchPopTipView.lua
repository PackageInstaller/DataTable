local PvpFriendMatchPopTipView, Super = System.NewClass("PvpFriendMatchPopTipView", BaseView)
PvpFriendMatchPopTipView.uiResCls = UI_Social_Tips_InviteBubbleResource

function PvpFriendMatchPopTipView:ctor(playerName)
  Super.ctor(self)
  self._playerName = playerName
end

function PvpFriendMatchPopTipView:OnBuildView()
  Super.OnBuildView(self)
  self._bubbleRes = UI_Socia_Invite_BubbleItemResource(self.ui.UI_Socia_Invite_BubbleItem1)
end

function PvpFriendMatchPopTipView:RegisterEvents()
  self:AddButtonClickListener(self._bubbleRes.Button, System.fn(self, self._OnClickBubble))
end

function PvpFriendMatchPopTipView:OnEnterView()
  Super.OnEnterView(self)
  self._closeTime = nil
  self:SetText(self._bubbleRes.Text_Name, LT.Textf("FriendGameCount", FriendMatchMgr.Instance:GetAvailInviteCount()))
  self:BindTimer(1, -1, function()
    self:_CheckInviteCount()
  end)
end

function PvpFriendMatchPopTipView:_CheckInviteCount()
  local availCount = FriendMatchMgr.Instance:GetAvailInviteCount()
  if availCount > 0 then
    self._closeTime = nil
    self:SetText(self._bubbleRes.Text_Name, LT.Textf("FriendGameCount", availCount))
  else
    self._closeTime = self._closeTime or TimerManager.totalTime + 2
    self:SetText(self._bubbleRes.Text_Name, LT.Text("FriendGameNull"))
  end
  if self._closeTime and TimerManager.totalTime > self._closeTime then
    self:Close()
  end
end

function PvpFriendMatchPopTipView:_OnClickBubble()
  local availCount = FriendMatchMgr.Instance:GetAvailInviteCount()
  if availCount <= 0 then
    Logger.Warn("没有邀请信息")
    return
  end
  FriendMatchMgr.Instance:OpenMatchListPanel()
  PVPBattleReplayUtils.CloseReplay()
end

return PvpFriendMatchPopTipView
