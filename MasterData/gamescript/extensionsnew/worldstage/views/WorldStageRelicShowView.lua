local WorldStageRelicShowView, Super = NewClass("WorldStageRelicShowView", WorldStageShopConfirmView)

function WorldStageRelicShowView:ctor(relic, ...)
  Super.ctor(self, relic, ...)
end

function WorldStageRelicShowView:OnEnterView()
  Super.OnEnterView(self)
  self:SetActive(self.ui.Btn_Cancel, false)
  self:SetActive(self.ui.Btn_Sure, false)
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  self:BindTimer(3, 0, nil, function()
    self:Close()
  end)
end

return WorldStageRelicShowView
