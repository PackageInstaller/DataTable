local PvpFriendController = NewClass("PvpFriendController", BaseController)

function PvpFriendController:OnInit()
end

function PvpFriendController:OnReset()
end

function PvpFriendController:OnOpenPvpFriendMatchListView()
  UIManager.Instance:Reopen(Urls.FriendMatchListPanel)
end

function PvpFriendController:OnOpenPvpFriendMatchPopTipView()
  UIManager.Instance:Reopen(Urls.FriendMatchPopTipPanel)
end

function PvpFriendController:OnOpenPvpFriendMatchWaitView(inviteData, playerName)
  UIManager.Instance:Reopen(Urls.FriendMatchWaitPanel, inviteData, playerName)
end

function PvpFriendController:OnOpenPvpFriendMatchWaitFormationView(friendUid)
  UIManager.Instance:Reopen(Urls.FriendMatchWaitFormation, friendUid)
end

return PvpFriendController
