local PvpFriendMatchListView, Super = System.NewClass("PvpFriendMatchListView", BaseView)
PvpFriendMatchListView.uiResCls = UI_Social_Popup_FriendlyInviteResource

function PvpFriendMatchListView:ctor(playerList)
  Super.ctor(self)
  self.model = PvpFriendModel.Instance
end

function PvpFriendMatchListView:OnBuildView()
  Super.OnBuildView(self)
  self:_CreateInviteTable()
end

function PvpFriendMatchListView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.FriendMatchNew, System.fn(self, self._OnFriendMatchNew))
  self:BindEvent(EventMgr.Instance.FriendMatchFormation, System.fn(self, self._OnFriendMatchFormation))
end

function PvpFriendMatchListView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self._OnClickBack))
end

function PvpFriendMatchListView:OnEnterView()
  Super.OnEnterView(self)
  self.model:SetInviteList(table.clone(FriendMatchMgr.Instance:GetInviteList()))
  self._inviteTable:ReloadData()
end

function PvpFriendMatchListView:OnExitView()
  Super.OnExitView(self)
  FriendMatchMgr.Instance:OpenInvitePopBubble()
end

function PvpFriendMatchListView:_OnClickBack()
  self:Close()
end

function PvpFriendMatchListView:_OnFriendMatchNew(inviteData)
  self.model:InsertNewInvite(inviteData)
  self._inviteTable:ReloadData()
end

function PvpFriendMatchListView:_OnFriendMatchFormation()
  self:Close()
end

function PvpFriendMatchListView:_CreateInviteTable()
  local baseGameObj = self.ui.UI_Social_Item_FriendlyInvite
  local sizeDelta = baseGameObj.transform.sizeDelta
  local itemW, itemH = sizeDelta.x, sizeDelta.y
  self._inviteTable = self:CreateTableview(self.ui.Scroll_InviteList, function(_)
    return #self.model:GetInviteList()
  end, function(view, index)
    local inviteData = self.model:GetInviteList()[index]
    local cell = self:DequeueCell(view, baseGameObj)
    self:AddViewComponentOnce(cell.gameObject, PvpFriendMatchItem, inviteData)
    return cell
  end, function(_, _)
    return itemW, itemH
  end)
end

return PvpFriendMatchListView
