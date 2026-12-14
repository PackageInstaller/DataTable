local PvPOtherSelectInitCardPanel, Super = System.NewClass("PvPOtherSelectInitCardPanel", UIBasePanel)
PvPOtherSelectInitCardPanel.uiResCls = UI_Pvp_Popup_ReplacementResource

function PvPOtherSelectInitCardPanel:OnBind(binder)
  Super.OnBind(self, binder)
  self:SetRendered(false)
end

function PvPOtherSelectInitCardPanel:GetBattlePanel()
  return UIManager.Instance:GetWindow(Urls.PvPBattleOppsiteMainPanel)
end

return PvPOtherSelectInitCardPanel
