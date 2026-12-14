local AwakerCardAppearanceView, Super = System.NewClass("AwakerCardAppearanceView", BaseView)
AwakerCardAppearanceView.uiResCls = UI_Awaker_Popup_CardAppearanceResource

function AwakerCardAppearanceView:ctor(awakerTid)
  Super.ctor(self)
  self.awakerTid = awakerTid
end

function AwakerCardAppearanceView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.OnClose))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.OnClose))
end

function AwakerCardAppearanceView:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshAll()
end

function AwakerCardAppearanceView:OnExitView()
  Super.OnExitView(self)
end

function AwakerCardAppearanceView:_RefreshAll()
  local appearances = CardAppearanceDataUtils.GetAppearanceList(self.awakerTid)
  local parentTs = self.ui.Group_CardAppearances.transform
  local cnt = self:ReserveChildren(parentTs, #appearances)
  for i = 1, #appearances do
    local go = parentTs:GetChild(i - 1).gameObject
    go:SetActive(true)
    self:AddViewComponentOnce(go, CompCardAppearanceItem, self.awakerTid, appearances[i])
  end
  for i = #appearances + 1, cnt do
    parentTs:GetChild(i - 1).gameObject:SetActive(false)
  end
end

function AwakerCardAppearanceView:OnClose()
  self:Close()
end

return AwakerCardAppearanceView
