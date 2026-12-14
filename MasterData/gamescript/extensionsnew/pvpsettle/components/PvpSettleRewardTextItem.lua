local PvpSettleRewardTextItem, Super = NewViewComponent("PvpSettleRewardTextItem")

function PvpSettleRewardTextItem:ctor(uiNode, view, data)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Out_ManifestationResource(uiNode)
  self._name = data.name
  self._num = data.num
end

function PvpSettleRewardTextItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self:SetText(self.ui.Text_Description, LT.Text(self._name))
  self:SetText(self.ui.Text_Quantity, string.format("+%s", self._num))
end

return PvpSettleRewardTextItem
