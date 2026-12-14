local PvpSettleExpLimitTipsItem, Super = NewViewComponent("PvpSettleExpLimitTipsItem")

function PvpSettleExpLimitTipsItem:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Out_ManifestationResource(uiNode)
end

function PvpSettleExpLimitTipsItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self:SetText(self.ui.Text_Description, LT.Text("RoleDayExpLimit"))
  self.ui.Group_Icon:SetActive(true)
  ProtoBase.RegisterDispatcher(self, "Role", "OnSyncPlayerLevelExp", System.fn(self, self._OnSyncPlayerLevelExp))
  self:_RefreshExpText()
end

function PvpSettleExpLimitTipsItem:OnExitComponent()
  ProtoBase.UnRegisterDispatcher(self, "Role", "OnSyncPlayerLevelExp", System.fn(self, self._OnSyncPlayerLevelExp))
  Super.OnExitComponent(self)
end

function PvpSettleExpLimitTipsItem:RegisterEvents()
  Super.RegisterEvents(self)
  self:AddButtonClickListener(self.ui.Btn_Icon, System.fn(self, self._OnClickExpTips))
end

function PvpSettleExpLimitTipsItem:_RefreshExpText()
  local dayExp = PlayerDataUtils.GetRoleData().dayExp or 0
  local dayLimit = PlayerDataUtils.GetRoleDayExpLimit()
  self:SetText(self.ui.Text_Quantity, string.format("%s/%s", dayExp, dayLimit))
end

function PvpSettleExpLimitTipsItem:_OnSyncPlayerLevelExp()
  self:_RefreshExpText()
end

function PvpSettleExpLimitTipsItem:_OnClickExpTips()
  local title = LT.Text("RoleDayExpLimit")
  local content = LT.Textf("PVPandDailyChallengeExpTips", PlayerDataUtils.GetRoleDayExpLimit(), PlayerDataUtils.GetRoleData().dayExp or 0)
  UIManager.Instance:Reopen(Urls.CommonillustrateView, title, content)
end

return PvpSettleExpLimitTipsItem
