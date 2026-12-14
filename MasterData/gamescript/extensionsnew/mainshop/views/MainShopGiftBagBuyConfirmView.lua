local MainShopGiftBagBuyConfirmView, Super = NewClass("MainShopGiftBagBuyConfirmView", BaseView)
MainShopGiftBagBuyConfirmView.uiResCls = UI_Recharge_Exchange_TipsResource

function MainShopGiftBagBuyConfirmView:ctor(shopItemData, shopType, currencyList)
  self._shopItemData = shopItemData
  self._shopType = shopType
  self._currencyList = currencyList
  Super.ctor(self)
end

function MainShopGiftBagBuyConfirmView:OnBuildView()
  Super.OnBuildView(self)
end

function MainShopGiftBagBuyConfirmView:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshText()
  self:_RefreshImage()
  self:_RefreshVisible()
  self:_InitItemList()
  self:_RefreshCurrency()
  self:_RefreshButton()
end

function MainShopGiftBagBuyConfirmView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Confirm, System.fn(self, self.OnConfirmClick))
end

function MainShopGiftBagBuyConfirmView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:RegisterNotify(NotifyId.OnBagItemDataChanged, self._OnBagItemDataChanged, self)
end

function MainShopGiftBagBuyConfirmView:_OnBagItemDataChanged(uid, tid)
  local currencyTid = MainShopDataUtils.GetShopCurrency(self._shopItemData.tid)
  if tid == currencyTid then
    self:_RefreshText()
    self:_RefreshImage()
    self:_RefreshVisible()
    self:_RefreshButton()
  end
end

function MainShopGiftBagBuyConfirmView:OnExitView()
  Super.OnExitView(self)
end

function MainShopGiftBagBuyConfirmView:_RefreshText()
  local itemTid = self._shopItemData.itemList[1]
  local itemName = ItemDataUtils.GetItemName(itemTid)
  self:SetText(self.ui.Text_Name, itemName)
  local itemDesc = ItemDataUtils.GetItemDesc(itemTid)
  self:SetText(self.ui.Text_Description, itemDesc)
  self:SetText(self.ui.Text_Price, self._shopItemData.price)
  CS.Framework.UIUtilTool.RefreshLayout(self.ui.Text_Price)
  local quantityText = self:GetQuantityText()
  self:SetText(self.ui.Text_Quantity, quantityText)
  self:SetText(self.ui.Text_C_Sellout, LT.Text("Event_Shop_String_5"))
end

function MainShopGiftBagBuyConfirmView:_RefreshImage()
  local itemTid = self._shopItemData.itemList[1]
  local itemIcon = ItemDataUtils.GetItemIcon(itemTid)
  self:SetImage(self.ui.Image_Icon, itemIcon)
  local quality = DT.Item[itemTid].Quality
  local qualityIcon = DT.ItemQuality[quality].GiftBagBuyQualityRes or ""
  self:SetImage(self.ui.Image_Quality, qualityIcon)
  local tid = self._shopItemData.tid
  local shopItemCfg = DT.Shop[tid]
  local moneyTid = shopItemCfg.Price[1]
  local currencyIcon = ItemDataUtils.GetIcon(moneyTid)
  self:SetImage(self.ui.Image_Currency_Icon, currencyIcon, false)
  self:SetTextColorType(self.ui.Text_Price, self:IsCurrencyEnough() and CommonDefine.ColorType.Normal or CommonDefine.ColorType.Dark)
end

function MainShopGiftBagBuyConfirmView:_RefreshVisible()
  local isCurrencyEnough = self:IsCurrencyEnough()
  self.ui.Image_Not:SetActive(not isCurrencyEnough)
  local isLock = self:IsLock()
  self:SetActive(self.ui.Text_Lock_Desc, isLock)
  if isLock then
    self:SetText(self.ui.Text_Lock_Desc, MainShopDataUtils.GetLockShopStr(self._shopItemData.tid))
  end
  local isShowRemainingNum = self:GetBuyLimitNum() ~= nil and not isLock
  self.ui.Image_Frame:SetActive(isShowRemainingNum)
  local isSellOut = self:IsSellOut()
  self.ui.Image_Sellout:SetActive(isSellOut)
  self.ui.UI_Common_Btn_Question:SetActive(false)
end

function MainShopGiftBagBuyConfirmView:_InitItemList()
  local itemTid = self:GetItemTid()
  local dropID = DT.Item[itemTid].SpParam[1]
  local dropList = DT.Drop[dropID].data_list
  local sizeDelta = self.ui.UI_Recharge_Goods_Item.transform.sizeDelta
  local w, h = sizeDelta.x, sizeDelta.y
  self._itemList = self:CreateTableview(self.ui.ScrollView, function()
    return #dropList
  end, function(view, index)
    local cell = view:DequeueCell()
    cell = cell or view:AddChild(self.ui.UI_Recharge_Goods_Item)
    local drop = dropList[index]
    local isDiamond = drop.DropItem == DT.GetConstant("DiamondItemTid")
    local itemData = {
      itemTid = drop.DropItem,
      itemCount = drop.DropNum,
      bgType = isDiamond and CommonDefine.MainShopContentItemDescBgType.Blue or nil,
      desc = isDiamond and LT.Text("ExtraGift") or nil
    }
    self:AddViewComponent(cell.gameObject, MainShopGiftBagContentItem, itemData)
    return cell
  end, function()
    return w, h
  end)
  self._itemList:ReloadData()
end

function MainShopGiftBagBuyConfirmView:_RefreshCurrency()
  local currencyList = self._currencyList
  self:AddViewComponent(self.ui.Group_Coin, UICompCommonCurrencyGroupItem, currencyList, true, true)
end

function MainShopGiftBagBuyConfirmView:_RefreshButton()
  local cancelState = CommonDefine.BtnType.High
  self:SetButtonState(self.ui.Btn_Cancel, cancelState)
  self:SetButtonText(self.ui.Btn_Cancel, LT.Text("Shop_Confirm_Buy_Btn_Back"))
  
  local function confirmStateFun()
    if self:IsLock() or self:IsSellOut() or not self:IsCurrencyEnough() then
      return CommonDefine.BtnType.Unclickable
    else
      return CommonDefine.BtnType.High
    end
  end
  
  local confirmState = confirmStateFun()
  self:SetButtonState(self.ui.Btn_Confirm, confirmState)
  self:SetButtonText(self.ui.Btn_Confirm, LT.Text("Shop_Buy_Btn"))
end

function MainShopGiftBagBuyConfirmView:OnConfirmClick()
  if self:IsLock() then
    Alert.Show(10711)
    return
  end
  if self:IsSellOut() then
    Alert.Show(10710)
    return
  end
  if not self:IsCurrencyEnough() then
    Alert.Show(10635, nil, function()
      self:Close()
      ChargeController.Instance:OpenChargeView()
    end)
    return
  end
  local shopItemData = self._shopItemData
  local shopType = self._shopType
  local uid = shopItemData.uid
  EventMgr.Instance.OpenReqMask:Dispatch()
  ProtoManager.Instance:ReqServer("GameRequest", "OnShopBuyGoods", function(data)
    self:Close()
    MainShopDataUtils.OnUpdateShopGoods(data)
    ShopExtModel.Instance:LocalNotify(NotifyId.OnMainShopUpdateShopGoodsList, data.shopType)
  end, nil, uid, shopType, 1)
end

function MainShopGiftBagBuyConfirmView:GetItemTid()
  return self._shopItemData.itemList[1]
end

function MainShopGiftBagBuyConfirmView:GetBuyLimitNum()
  return MainShopDataUtils.GetLimitNum(self._shopItemData)
end

function MainShopGiftBagBuyConfirmView:IsLock()
  return MainShopDataUtils.GetShopItemLockedReason(self._shopItemData.tid)
end

function MainShopGiftBagBuyConfirmView:IsSellOut()
  local data = self._shopItemData
  local BuyLimit = MainShopDataUtils.GetLimitNum(data)
  return BuyLimit and BuyLimit <= data.buyCount or false
end

function MainShopGiftBagBuyConfirmView:IsCurrencyEnough()
  local totalCurrency = ItemDataUtils.GetItemNum(MainShopDataUtils.GetShopCurrency(self._shopItemData.tid)) or 0
  return totalCurrency >= self._shopItemData.price
end

function MainShopGiftBagBuyConfirmView:GetQuantityText()
  if self:IsSellOut() then
    return ""
  end
  local buyLimitNum = self:GetBuyLimitNum()
  if not buyLimitNum then
    return ""
  end
  local shopCfgId = self._shopItemData.tid
  local shopItemCfg = DT.Shop[shopCfgId]
  local left = math.min(self._shopItemData.maxBuyCount, buyLimitNum) - self._shopItemData.buyCount
  if shopItemCfg and 0 ~= shopItemCfg.PricingModel then
    left = 1
  end
  return LT.Textf("Shop_Buy_Str_BuyLimit", math.max(left, 0), 0)
end

return MainShopGiftBagBuyConfirmView
