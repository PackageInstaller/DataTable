local MainShopEnergyMonthCardTips, Super = System.NewClass("MainShopEnergyMonthCardTips", BaseView)
MainShopEnergyMonthCardTips.uiResCls = UI_Recharge_Exchange_TipsResource

function MainShopEnergyMonthCardTips:ctor()
  Super.ctor(self)
  self._itemTid = DT.GetConstant("EnergyMonthlyCardDropItemId")
  self._itemCfg = DT.Item[self._itemTid]
  self._costItemTid = DT.GetOriginalConstant("EnergyMonthlyCardPrice")[1]
  self._price = DT.GetOriginalConstant("EnergyMonthlyCardPrice")[2]
end

function MainShopEnergyMonthCardTips:OnEnterView()
  Super.OnEnterView(self)
  self:_InitPopupButtons()
  self:_InitCurrencyGroup()
  self:_InitRewardList()
  self:_RefreshText()
  self:_RefreshImage()
  self:_RefreshVisible()
  self:_RefreshButton()
end

function MainShopEnergyMonthCardTips:RegisterNotifications()
  self:RegisterNotify(NotifyId.OnBagItemDataChanged, self._OnBagItemDataChanged, self)
  self:RegisterLocalNotify(NotifyId.OnMainShopUpdateMonthCardData, self._OnMonthCardDataChanged, self)
end

function MainShopEnergyMonthCardTips:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Question, System.fn(self, self._OnClickQuestionButton))
end

function MainShopEnergyMonthCardTips:_OnBagItemDataChanged(uid, tid)
  if tid == self._costItemTid then
    self:_RefreshImage()
    self:_RefreshButton()
  end
end

function MainShopEnergyMonthCardTips:_OnMonthCardDataChanged(monthCardType)
  if monthCardType == CommonDefine.MonthCardType.Energy then
    self:_RefreshVisible()
    self:_RefreshButton()
  end
end

function MainShopEnergyMonthCardTips:_InitPopupButtons()
  local confirmBtnTipsData = {
    clickFunc = System.fn(self, self.OnClickConfirm),
    text = "Shop_Buy_Btn",
    stateFunc = System.fn(self, self.ConfirmBtnStateFunc)
  }
  local cancelBtnTipsData = {
    clickFunc = System.fn(self, self.OnClickCancel)
  }
  local popupData = {
    sizeType = CommonDefine.ConfirmTipsType.M,
    confirmBtnTipsData = confirmBtnTipsData,
    cancelBtnTipsData = cancelBtnTipsData,
    maskClickFunc = System.fn(self, self.Close)
  }
  self:AddViewComponent(self.ui.UI_Common_Popup_Tips_Confirm_M, UICompCommonPopupConfirmTips, popupData)
  self._popupUI = UI_Common_Popup_Tips_Confirm_MResource(self.ui.UI_Common_Popup_Tips_Confirm_M)
end

function MainShopEnergyMonthCardTips:_InitCurrencyGroup()
  local coinList = DT.Constant.GiftBagCurrencies.Data
  self:AddViewComponent(self.ui.Group_Coin, UICompCommonCurrencyGroupItem, coinList, true)
end

function MainShopEnergyMonthCardTips:_InitRewardList()
  local rewardList = self:_GetShowRewardGroup()
  local sizeDelta = self.ui.UI_Recharge_Goods_Item.transform.sizeDelta
  local w, h = sizeDelta.x, sizeDelta.y
  self._rewardList = self:CreateTableview(self.ui.ScrollView, function()
    return #rewardList
  end, function(view, index)
    local cell = view:DequeueCell()
    cell = cell or view:AddChild(self.ui.UI_Recharge_Goods_Item)
    local itemData = rewardList[index]
    self:AddViewComponent(cell.gameObject, MainShopGiftBagContentItem, itemData)
    return cell
  end, function()
    return w, h
  end)
  self._rewardList:ReloadData()
end

function MainShopEnergyMonthCardTips:_OnClickQuestionButton()
  UIManager.Instance:Reopen(Urls.CommonillustrateView, LT.Text("EnergyMonthCardRuleTitle"), LT.Text("EnergyMonthCardRuleContent"))
end

function MainShopEnergyMonthCardTips:_RefreshText()
  self:SetText(self.ui.Text_Name, LT.Text(self._itemCfg.Name))
  self:SetText(self.ui.Text_Description, LT.Text(self._itemCfg.Desc))
  self:SetText(self.ui.Text_Price, self._price)
  local endTs = MainShopDataUtils.GetEnergyMonthCardTs()
  self:SetText(self.ui.Text_Quantity, LT.Textf("EnergyMonthCardCountDownDesc", MainShopDataUtils.GetMonthCardRemainDays(endTs)))
end

function MainShopEnergyMonthCardTips:_RefreshImage()
  self:SetImage(self.ui.Image_Icon, self._itemCfg.Icon)
  self:SetImage(self.ui.Image_Currency_Icon, ItemDataUtils.GetIcon(self._costItemTid))
  local totalCurrency = ItemDataUtils.GetItemNum(self._costItemTid) or 0
  local colorType = totalCurrency < self._price and CommonDefine.ColorType.Dark or CommonDefine.ColorType.Normal
  self:SetTextColorType(self.ui.Text_Price, colorType)
end

function MainShopEnergyMonthCardTips:_RefreshVisible()
  local state = MainShopDataUtils.GetEnergyMonthCardState()
  local isInEffect = state == CommonDefine.MonthCardState.InEffect
  self:SetActive(self.ui.Text_Quantity, isInEffect)
  self:SetActive(self.ui.Image_Frame, isInEffect)
  self:SetActive(self.ui.UI_Common_Btn_Question, true)
end

function MainShopEnergyMonthCardTips:_RefreshButton()
  if not self._popupUI then
    return
  end
  self:SetButtonState(self._popupUI.Btn_Confirm, self:ConfirmBtnStateFunc())
end

function MainShopEnergyMonthCardTips:_GetShowRewardGroup()
  local rst = {}
  local diamondItemShowData = {
    itemTid = DT.GetOriginalConstant("EnergyMonthlyCardReward")[1],
    itemCount = DT.GetOriginalConstant("EnergyMonthlyCardReward")[2],
    bgType = CommonDefine.MainShopContentItemDescBgType.Blue,
    desc = LT.Text("EnergyMonthCardImmediateRewardDesc")
  }
  table.insert(rst, diamondItemShowData)
  local cfgEnergyMonthlyCardDailyReward = DT.GetOriginalConstant("EnergyMonthlyCardDailyReward")
  for i = 1, #cfgEnergyMonthlyCardDailyReward, 2 do
    table.insert(rst, {
      itemTid = cfgEnergyMonthlyCardDailyReward[i],
      itemCount = cfgEnergyMonthlyCardDailyReward[i + 1],
      bgType = CommonDefine.MainShopContentItemDescBgType.Yellow,
      desc = LT.Text("EnergyMonthCardDailyRewardDesc")
    })
  end
  return rst
end

function MainShopEnergyMonthCardTips:OnClickConfirm()
  if self:RemainTimeOutLimit() then
    Alert.ShowStr(LT.Textf("EnergyMonthCardOutLimitDayTips", LT.Text(self._itemCfg.Name), DT.GetConstant("EnergyMonthlyCardBuyLimit")))
    return
  end
  if self:NotEnoughMoney() then
    DiamondShopDataUtils.ChargeNotEnoughTips(System.fn(self, self.Close))
    return
  end
  MainShopDataUtils.PurchaseMonthCard(System.fn(self, self.PurchaseCallBack), CommonDefine.MonthCardType.Energy)
end

function MainShopEnergyMonthCardTips:OnClickCancel()
  self:Close()
end

function MainShopEnergyMonthCardTips:ConfirmBtnStateFunc()
  if self:RemainTimeOutLimit() then
    return CommonDefine.BtnType.Unclickable
  end
  if self:NotEnoughMoney() then
    return CommonDefine.BtnType.Unclickable
  end
  return CommonDefine.BtnType.High
end

function MainShopEnergyMonthCardTips:RemainTimeOutLimit()
  local endTs = MainShopDataUtils.GetEnergyMonthCardTs()
  local remainDays = MainShopDataUtils.GetMonthCardRemainDays(endTs)
  return remainDays > DT.GetConstant("EnergyMonthlyCardBuyLimit")
end

function MainShopEnergyMonthCardTips:NotEnoughMoney()
  local totalCurrency = ItemDataUtils.GetItemNum(self._costItemTid) or 0
  return totalCurrency < self._price
end

function MainShopEnergyMonthCardTips:PurchaseCallBack()
  MainShopDataUtils.RequestMonthCardInfo(function(svrData)
    MainShopDataUtils.UpdateEnergyMonthBySvrData(svrData)
  end, CommonDefine.MonthCardType.Energy)
  self:Close()
end

return MainShopEnergyMonthCardTips
