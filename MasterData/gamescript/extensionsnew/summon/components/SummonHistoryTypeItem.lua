local SummonHistoryTypeItem, Super = NewViewComponent("SummonHistoryTypeItem")

function SummonHistoryTypeItem:ctor(uiNode, view, data)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Btn_SuitResource(uiNode)
  self._summonType = data.summonType
  self._clickCb = data.clickCb
end

function SummonHistoryTypeItem:OnEnterComponent()
  self:AddButtonClickListener(self.ui.Btn_Mtrl_Type_1, System.fn(self, self._OnClick))
  self:SetText(self.ui.Text_Name, LT.Text("SummonTypeText_" .. self._summonType))
end

function SummonHistoryTypeItem:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonHistoryTypeItem:_OnClick()
  if self._clickCb then
    self._clickCb()
  end
end

return SummonHistoryTypeItem
