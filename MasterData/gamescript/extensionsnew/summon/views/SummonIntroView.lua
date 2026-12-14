local SummonIntroView, Super = NewClass("SummonIntroView", BaseView)
SummonIntroView.uiResCls = UI_Summon_Popup_Detail_TipResource
local SummonIntroPage = CommonDefine.SummonIntroPage
local UIAnimationController = CS.Z1Client.UIAnimationController

function SummonIntroView:ctor()
  Super.ctor(self)
  SummonPanelModel.Instance:InitCurrPage()
end

function SummonIntroView:OnBuildView()
end

function SummonIntroView:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnSummonIntroPageChanged, self._OnPageChanged, self)
end

function SummonIntroView:RegisterEvents()
  self.ui.Btn_Up:SetActive(SummonPanelModel.Instance:GetUpPageActiveState())
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  self:AddZ1ToggleValueChangedListener(self.ui.Btn_Up, function(isOn)
    if isOn then
      self:_OnClickTab(SummonIntroPage.UP, self.ui.Btn_Up)
    end
  end)
  self:AddZ1ToggleValueChangedListener(self.ui.Btn_Detail, function(isOn)
    if isOn then
      self:_OnClickTab(SummonIntroPage.DETAIL, self.ui.Btn_Detail)
    end
  end)
  self:AddZ1ToggleValueChangedListener(self.ui.Btn_Inventory, function(isOn)
    if isOn then
      self:_OnClickTab(SummonIntroPage.INVENTORY, self.ui.Btn_Inventory)
    end
  end)
  self:AddZ1ToggleValueChangedListener(self.ui.Btn_Recording, function(isOn)
    if isOn then
      self:_OnClickTabRecording()
    end
  end)
end

function SummonIntroView:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshPages()
end

function SummonIntroView:OnExitView()
  Super.OnExitView(self)
end

function SummonIntroView:_OnPageChanged(page)
  self:_RefreshPages()
end

function SummonIntroView:_OnClickTab(page, toggleGO)
  SummonPanelModel.Instance:SetIntroCurrPage(page)
  self:_PlayToggleAnim(toggleGO)
end

function SummonIntroView:_OnClickTabRecording()
  local model = SummonPanelModel.Instance
  local summonType = model:GetHistoryDefaultSummonType()
  SummonDataUtils.ReqSummonHistory(summonType, 1, function()
    if not self.ui then
      return
    end
    model:SetHistoryCurSummonType(summonType)
    model:SetIntroCurrPage(SummonIntroPage.HISTORY)
    self:_PlayToggleAnim(self.ui.Btn_Recording)
  end)
end

function SummonIntroView:_RefreshPages()
  local page = SummonPanelModel.Instance:GetIntroCurrPage()
  self:SetZ1Toggle(self.ui.Btn_Up, page == SummonIntroPage.UP)
  self:SetZ1Toggle(self.ui.Btn_Detail, page == SummonIntroPage.DETAIL)
  self:SetZ1Toggle(self.ui.Btn_Inventory, page == SummonIntroPage.INVENTORY)
  self:SetZ1Toggle(self.ui.Btn_Recording, page == SummonIntroPage.HISTORY)
  self.ui.Group_Up:SetActive(page == SummonIntroPage.UP)
  self.ui.Group_Detail:SetActive(page == SummonIntroPage.DETAIL)
  self.ui.Group_Inventory:SetActive(page == SummonIntroPage.INVENTORY)
  self.ui.Group_Recording:SetActive(page == SummonIntroPage.HISTORY)
  if page == SummonIntroPage.UP then
    self:AddViewComponent(self.ui.uiNode, SummonIntroUpPage)
  elseif page == SummonIntroPage.DETAIL then
    self:AddViewComponent(self.ui.uiNode, SummonIntroDetailPage)
  elseif page == SummonIntroPage.HISTORY then
    self:AddViewComponent(self.ui.uiNode, SummonHistoryPage)
  end
end

function SummonIntroView:_PlayToggleAnim(toggleGO)
  if not toggleGO then
    return
  end
  local animController = toggleGO:GetComponent(typeof(UIAnimationController))
  if animController then
    animController:PlayState("UI_Summon_Popup_Detail_Tip_Btn_Select")
  end
end

return SummonIntroView
