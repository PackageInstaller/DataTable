local PvpLobbySpectatorPopupView, Super = System.NewClass("PvpLobbySpectatorPopupView", BaseView)
PvpLobbySpectatorPopupView.uiResCls = UI_Pvp_Popup_SpectatorsResource
local PvpLobbySpectatorPopupItem, Super2 = NewViewComponent("PvpLobbySpectatorPopupItem")

function PvpLobbySpectatorPopupItem:ctor(uiNode, view, data)
  Super2.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Item_SpectatorsResource(uiNode)
  self._data = data
end

function PvpLobbySpectatorPopupItem:OnEnterComponent()
  Super2.OnEnterComponent(self)
  local data = self._data or {}
  if self.ui.UI_Social_Item_Avatar then
    local avatarUiRes = UI_Social_Item_AvatarResource(self.ui.UI_Social_Item_Avatar)
    self:AddViewComponentOnce(avatarUiRes.UI_Common_Head, CompHeadItem, {
      headIcon = ItemDataUtils.GetAvatarIcon(data.icon),
      frameIcon = ItemDataUtils.GetItemIcon(data.avatarFrame),
      clickCb = System.fn(self, self._OnClickHead)
    })
  end
  self:SetText(self.ui.Text_Name, data.name or "")
  self:SetText(self.ui.Text_Lv, string.format("（Lv.%s）", data.level or 0))
  local pvpData = data.pvpData or {}
  self:SetText(self.ui.Text_Pvp_Score, tostring(tonumber(pvpData.prebuildScore) or 0))
  self:SetText(self.ui.Text_RotationMode_Score, tostring(tonumber(pvpData.draftScore) or 0))
  self:SetText(self.ui.Text_State, LT.Text(SocialDataUtils.GetPlayerStateDesc(data.state)))
  if SocialDataUtils.CheckOffLineState(data.state) then
    self:SetImage(self.ui.Image_StateIcon, SocialDefine.SocialOnlineStateIconPath.OutLineIcon)
  else
    self:SetImage(self.ui.Image_StateIcon, SocialDataUtils.GetPlayerStateIcon(data.state))
  end
  self:AddButtonClickListener(self.ui.Btn_Spectators, System.fn(self, self._OnClickSpectate))
end

function PvpLobbySpectatorPopupItem:_OnClickHead()
  SocialDataUtils.OpenPlayerInfoPanel(SocialDefine.PlayerInfoPage.Overview, self._data and self._data.uid)
end

function PvpLobbySpectatorPopupItem:_OnClickSpectate()
  local uid = self._data and self._data.uid
  if not uid then
    return
  end
  PvpSpectateDataUtils.RequestEnterSpectate(uid, {
    url = Urls.MainPanelPVP
  }, true)
end

function PvpLobbySpectatorPopupView:OnBuildView()
  Super.OnBuildView(self)
  if self.ui.Group_Null_Black then
    self.ui.Group_Null_Black:SetActive(true)
  end
  self:_BindList()
end

function PvpLobbySpectatorPopupView:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshList()
  self:_OnClickRefresh()
end

function PvpLobbySpectatorPopupView:OnExitView()
  self._tableView = nil
  Super.OnExitView(self)
end

function PvpLobbySpectatorPopupView:RegisterEvents()
  Super.RegisterEvents(self)
  self:AddButtonClickListener(self.ui.Btn_Close, System.fn(self, self._OnClickClose))
  self:AddButtonClickListener(self.ui.Btn_Refresh, System.fn(self, self._OnClickRefresh))
end

function PvpLobbySpectatorPopupView:_BindList()
  if not (not self._tableView and self.ui.ScrollView_Spectators) or not self.ui.UI_Pvp_Item_Spectators then
    return
  end
  local sizeDelta = self.ui.UI_Pvp_Item_Spectators.transform.sizeDelta
  self._tableView = self:CreateTableview(self.ui.ScrollView_Spectators, function()
    return #PvpSpectateDataUtils.GetSpectateList()
  end, function(view, idx)
    return self:_CreateCell(view, idx)
  end, function()
    return sizeDelta.x, sizeDelta.y
  end)
end

function PvpLobbySpectatorPopupView:_CreateCell(view, idx)
  local cell = self:DequeueCell(view, self.ui.UI_Pvp_Item_Spectators)
  local data = PvpSpectateDataUtils.GetSpectateList()[idx]
  self:AddViewComponentOnce(cell.gameObject, PvpLobbySpectatorPopupItem, data)
  return cell
end

function PvpLobbySpectatorPopupView:_RefreshList()
  if self._tableView then
    self._tableView:ReloadData()
  end
  if self.ui.Group_Null_Black then
    self.ui.Group_Null_Black:SetActive(0 == #PvpSpectateDataUtils.GetSpectateList())
  end
end

function PvpLobbySpectatorPopupView:_OnClickRefresh()
  PvpSpectateDataUtils.ReqSpectateList(function()
    self:_RefreshList()
  end)
end

function PvpLobbySpectatorPopupView:_OnClickClose()
  self:Close()
end

return PvpLobbySpectatorPopupView
