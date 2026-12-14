local ChargeVoucherCostConfirmView, Super = NewClass("ChargeVoucherCostConfirmView", BaseView)
ChargeVoucherCostConfirmView.uiResCls = UI_Common_Popup_Tip_3Resource

function ChargeVoucherCostConfirmView:ctor(initData)
  Super.ctor(self)
  self._data = initData
end

function ChargeVoucherCostConfirmView:OnBuildView()
  Super.OnBuildView(self)
end

function ChargeVoucherCostConfirmView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
end

function ChargeVoucherCostConfirmView:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshVisible()
  self:_RefreshBtnAndContent()
  self:_RefreshCost()
end

function ChargeVoucherCostConfirmView:OnExitView()
  Super.OnExitView(self)
end

function ChargeVoucherCostConfirmView:_RefreshVisible()
  self.ui.UI_Common_Btn_Back1:SetActive(true)
  self.ui.Text_Bottom:SetActive(false)
  self.ui.Toggle_Screening:SetActive(false)
  self.ui.Group_Need:SetActive(true)
end

function ChargeVoucherCostConfirmView:_RefreshBtnAndContent()
  local tipsConfig = DT.TipsType[20098]
  local confirmBtnTipsData = {
    clickFunc = System.fn(self, self._OnClickRightBtn),
    text = LT.Text(tipsConfig.RightBtnDesc)
  }
  local cancelBtnTipsData = {
    clickFunc = System.fn(self, self._OnClickLeftBtn),
    text = LT.Text(tipsConfig.LeftBtnDesc)
  }
  local commonPopupConfirmTipsData = {
    sizeType = CommonDefine.ConfirmTipsType.S,
    confirmBtnTipsData = confirmBtnTipsData,
    cancelBtnTipsData = cancelBtnTipsData,
    textTitleCN = LT.Text(tipsConfig.Title),
    maskClickFunc = System.fn(self, self.Close)
  }
  self:AddViewComponent(self.ui.UI_Common_Popup_Tips_Confirm_S, UICompCommonPopupConfirmTips, commonPopupConfirmTipsData)
  local tipsText = LT.Textf(tipsConfig.Desc, self._data.voucherData.num)
  self:SetText(self.ui.Text_Tips, tipsText)
end

function ChargeVoucherCostConfirmView:_RefreshCost()
  if not self._data or not self._data.voucherData then
    return
  end
  local itemId = self._data.voucherData.tid
  local need = self._data.voucherData.num
  local itemIcon = ItemDataUtils.GetItemIcon(itemId)
  self:SetImage(self.ui.Image_icon_2, itemIcon)
  self:SetText(self.ui.Text_coin, need)
end

function ChargeVoucherCostConfirmView:_OnClickLeftBtn()
  if self._data and self._data.leftBtnFunc then
    self._data.leftBtnFunc()
  end
  self:Close()
end

function ChargeVoucherCostConfirmView:_OnClickRightBtn()
  if self._data and self._data.rightBtnFunc then
    self._data.rightBtnFunc()
  end
  self:Close()
end

function ChargeVoucherCostConfirmView:Close()
  Super.Close(self)
end

return ChargeVoucherCostConfirmView
