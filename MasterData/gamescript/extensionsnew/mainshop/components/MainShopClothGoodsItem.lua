local MainShopClothGoodsItem, Super = NewViewComponent("MainShopClothGoodsItem")

function MainShopClothGoodsItem:ctor(uiNode, view, data, buyFunc)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Recharge_Courtesy_ItemResource(uiNode)
  self.data = data
  self.buyFunc = buyFunc
  self.shopConfig = ShopExtModel.Instance:GetShopConfig(self.data.tid)
end

function MainShopClothGoodsItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Image_Quality, System.fn(self, self._OnClick))
  self:BindEvent(EventMgr.Instance.UpdateBagEvent, System.fn(self, self._RefreshPrice))
end

function MainShopClothGoodsItem:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnMainShopUpdateShopGoodsList, System.fn(self, self._Refresh))
end

function MainShopClothGoodsItem:OnEnterComponent()
  self:_Refresh()
end

function MainShopClothGoodsItem:OnExitComponent()
  self:_ClearTimer()
  self:SetActive(self.ui.Image_Mask_Sellout, false)
  self:SetActive(self.ui.Image_Mask_Haved, false)
  self:SetActive(self.ui.Image_SkinQuality, false)
  self:SetActive(self.ui.UI_Common_SkinStar, false)
  self:SetActive(self.ui.Tag_Activity, false)
  self:SetActive(self.ui.Group_CoinNormal, false)
  if not IsNil(self.ui.Image_Time) then
    self:SetActive(self.ui.Image_Time, false)
  end
  self:RemoveViewComponentOnce(self.ui.Red_Dot, UICompRedDot)
  Super.OnExitComponent(self)
end

function MainShopClothGoodsItem:_Refresh()
  self.shopConfig = ShopExtModel.Instance:GetShopConfig(self.data.tid)
  self._lastInSpecialSale = self:_IsInSpecialTimeSale()
  self:_RefreshNameAndIcon()
  self:_RefreshPrice()
  self:_RefreshLimitBuy()
  self:_RefreshLockState()
  self:_RefreshSoldOut()
  self:_RefreshAdditionalReward()
  self:_RefreshTimeUI()
  self:_RefreshRedPoint()
  self:_RefreshPerGoodsNum()
end

function MainShopClothGoodsItem:_RefreshNameAndIcon()
  local goodsTid = self.data.itemList[1]
  self:SetText(self.ui.Text_Name, ItemDataUtils.GetItemName(goodsTid))
  self:SetActive(self.ui.Image_Icon, false)
  self:SetActive(self.ui.Image_AwakerSkin, true)
  self:SetActive(self.ui.Image_SkinQuality, true)
  if not IsNil(self.ui.UI_Common_SkinStar) then
    self:SetActive(self.ui.UI_Common_SkinStar, true)
  end
  local itemTid = ShopCfgUtils.GetShopSellingItemTid(self.data.tid)
  local skinTid = AwakerSkinUtils.GetSkinByItem(itemTid)
  self:_RefreshSkinStarGroup(skinTid)
  local itemCfg = ItemCfgUtils.GetCfg(goodsTid) or {}
  self:SetImage(self.ui.Image_AwakerSkin, itemCfg.SpIcon or itemCfg.Icon)
  local qualityImage = AwakerSkinCfgUtils.GetSkinShopQualityImage(skinTid)
  self:SetImage(self.ui.Image_Quality, qualityImage)
  local bottomImage = AwakerSkinCfgUtils.GetSkinShopQualityBottomImage(skinTid)
  self:SetImage(self.ui.Image_SkinQuality, bottomImage)
end

function MainShopClothGoodsItem:_RefreshSkinStarGroup(skinTid)
  local starUi = UI_Common_SkinStarResource(self.ui.UI_Common_SkinStar)
  local skinQuality = AwakerSkinCfgUtils.GetSkinQuality(skinTid)
  local starNum = AwakerSkinDefine.SkinQualityStarNum[skinQuality]
  for i = 1, 5 do
    self:SetActive(starUi["Star_" .. i], i <= starNum)
  end
end

function MainShopClothGoodsItem:_RefreshPrice()
  self:SetActive(self.ui.Tag_Activity, false)
  self:SetActive(self.ui.Group_CoinNormal, false)
  if not IsNil(self.ui.Image_Time) then
    self:SetActive(self.ui.Image_Time, false)
  end
  local isInSpecialSale = self:_IsInSpecialTimeSale()
  local price, currencyTid
  if isInSpecialSale then
    local specialSalePrice = self.shopConfig and self.shopConfig.SpecialSalesPrice
    if specialSalePrice then
      price = specialSalePrice[2]
      currencyTid = specialSalePrice[1]
      self:SetActive(self.ui.Tag_Activity, true)
      self:SetText(self.ui.Text_Tag_Activity, LT.Text("ShopLimitTimeActivity"))
    end
  end
  if not price then
    price = self.data.price
    currencyTid = self.shopConfig and self.shopConfig.Price and self.shopConfig.Price[1]
  end
  self:SetText(self.ui.Text_Price, price)
  local ownCurrency = ItemDataUtils.GetItemNum(currencyTid or 0) or 0
  local colorType = price <= ownCurrency and CommonDefine.ColorType.Dark or CommonDefine.ColorType.Light
  self:SetTextColorType(self.ui.Text_Price, colorType)
  if currencyTid then
    self:SetActive(self.ui.Image_Currency_Icon, true)
    self:SetImage(self.ui.Image_Currency_Icon, ItemDataUtils.GetIcon(currencyTid))
  else
    self:SetActive(self.ui.Image_Currency_Icon, false)
  end
  local oriPriceText = self.shopConfig and self.shopConfig.OriginalPrice
  local showOriPrice = oriPriceText and oriPriceText > 0 and isInSpecialSale
  self:SetActive(self.ui.Text_OriginalPrice, showOriPrice)
  if showOriPrice then
    self:SetText(self.ui.Text_OriginalPrice, oriPriceText)
    CS.Framework.UIUtilTool.RefreshLayout(self.ui.Text_OriginalPrice)
  end
end

function MainShopClothGoodsItem:_RefreshLimitBuy()
  local buyLimitNum = MainShopDataUtils.GetLimitNum(self.data)
  local isLock = self:IsLock()
  self:SetActive(self.ui.Text_Remainder, buyLimitNum and not isLock)
  if buyLimitNum and not isLock then
    local left = math.min(self.data.maxBuyCount, buyLimitNum) - self.data.buyCount
    if 0 ~= self.shopConfig.PricingModel then
      left = 1
    end
    local buyLimitText = LT.Textf("Shop_Buy_Str_BuyLimit", math.max(left, 0), 0)
    self:SetText(self.ui.Text_Remainder, buyLimitText)
  end
end

function MainShopClothGoodsItem:_RefreshLockState()
  local isLock = self:IsLock()
  self:SetActive(self.ui.Image_Mask_Lock, isLock)
  if isLock then
    self:SetText(self.ui.Text_Lock_Desc, MainShopDataUtils.GetLockShopStr(self.data.tid))
  end
end

function MainShopClothGoodsItem:IsLock()
  return MainShopDataUtils.GetShopItemLockedReason(self.data.tid)
end

function MainShopClothGoodsItem:_RefreshSoldOut()
  local isSoldOut = MainShopDataUtils.IsShopSellOut(self.data)
  local singleSellItemTid = ShopCfgUtils.GetShopSellingItemTid(self.data.tid)
  local isHaved = singleSellItemTid and AwakerSkinUtils.IsOwnSkin(singleSellItemTid) or false
  self:SetActive(self.ui.Image_Mask_Sellout, isSoldOut)
  self:SetActive(self.ui.Image_Mask_Haved, not isSoldOut and isHaved)
end

function MainShopClothGoodsItem:_RefreshAdditionalReward()
  local goodsTid = self.data.itemList[1]
  local itemConfig = ItemDataUtils.GetItemConfig(goodsTid)
  if not itemConfig then
    self:SetActive(self.ui.Image_Gradient, false)
    return
  end
  local hasDiamond = false
  local dropTid = itemConfig.SpParam and itemConfig.SpParam[1]
  local dropList = DT.Drop[dropTid] and DT.Drop[dropTid].data_list or {}
  for _, dropItem in pairs(dropList) do
    if dropItem.DropItem == DT.GetConstant("DiamondItemTid") then
      hasDiamond = true
      self:SetText(self.ui.Text_Additional, dropItem.DropNum)
      self:SetImage(self.ui.Image_Additional_Icon, ItemDataUtils.GetItemIcon(dropItem.DropItem))
      break
    end
  end
  self:SetActive(self.ui.Image_Gradient, hasDiamond)
end

function MainShopClothGoodsItem:_RefreshTimeUI()
  local isInSpecialSale = self:_IsInSpecialTimeSale()
  local hasDeadline = MainShopDataUtils.CheckSHopItemHasDeadline(self.data)
  local hasRefreshTime = self.data.refreshTime and self.data.refreshTime > 0
  local isSoldOut = MainShopDataUtils.IsShopSellOut(self.data)
  local showCountdown = (isInSpecialSale or hasDeadline or hasRefreshTime) and not isSoldOut
  self:SetActive(self.ui.Image_Countdown_1, showCountdown)
  self:SetActive(self.ui.Image_Countdown_2, showCountdown)
  self:SetActive(self.ui.Image_Countdown_3, showCountdown)
  self:_ClearTimer()
  if showCountdown then
    self.timer = self:BindTimer(1, -1, System.fn(self, self._TimerFixedUpdate))
    self:_TimerFixedUpdate()
  end
end

function MainShopClothGoodsItem:_IsInSpecialTimeSale()
  local specialSaleEndTime = self.shopConfig and self.shopConfig.SpecialSalesEndTime or 0
  local now = TimeUtils.GetServerTime()
  return specialSaleEndTime > now
end

function MainShopClothGoodsItem:_TimerFixedUpdate()
  local now = TimeUtils.GetServerTime()
  local specialSaleEndTime = self.shopConfig and self.shopConfig.SpecialSalesEndTime or 0
  if now < specialSaleEndTime then
    self:_SetCountdownText(MainShopDataUtils.GetSpecialSaleTimeText(specialSaleEndTime))
    return
  end
  if self._lastInSpecialSale then
    self._lastInSpecialSale = false
    self:_RefreshPrice()
    self:_RefreshTimeUI()
    return
  end
  local offSaleTime = self.shopConfig and self.shopConfig.OffSaleDate
  if self.data.expireTs and self.data.expireTs > 0 then
    offSaleTime = self.data.expireTs
  end
  if offSaleTime and now < offSaleTime then
    self:_SetCountdownText(MainShopDataUtils.GetDeadline(offSaleTime))
    return
  end
  if self.data.refreshTime and now < self.data.refreshTime then
    self:_SetCountdownText(MainShopDataUtils.GetNextFreshTime(self.data.refreshTime))
    return
  end
  self:_ClearTimer()
end

function MainShopClothGoodsItem:_SetCountdownText(timeText)
  self:SetText(self.ui.Text_Countdown_1, timeText)
  self:SetText(self.ui.Text_Countdown_2, timeText)
  self:SetText(self.ui.Text_Countdown_3, timeText)
end

function MainShopClothGoodsItem:_ClearTimer()
  if self.timer then
    self:StopTimer(self.timer)
    self.timer = nil
  end
end

function MainShopClothGoodsItem:_RefreshRedPoint()
  self:RemoveViewComponentOnce(self.ui.Red_Dot, UICompRedDot)
  self.redCom = nil
  self:_HideAllRedDotNodes()
  local shopTid = self.data.tid
  local goodsConfig = DT.Shop[shopTid]
  if not goodsConfig then
    return
  end
  local fn
  if goodsConfig.UnlockCondType == CommonDefine.ShopUnlockType.StageFirstClear then
    function fn()
      return RedPointDataUtils.IsStageFirstClearGoodFirstOpen(shopTid)
    end
  elseif goodsConfig.OnSaleDate then
    function fn()
      return RedPointDataUtils.IsLimitGoodFirstOpen(shopTid)
    end
  end
  if fn then
    self.redCom = self:AddViewComponentOnce(self.ui.Red_Dot, UICompRedDot, CommonDefine.RedDotType.TextNew, fn)
  end
end

function MainShopClothGoodsItem:_HideAllRedDotNodes()
  if IsNil(self.ui.Red_Dot) then
    return
  end
  local redDotUi = Com_RedDotResource(self.ui.Red_Dot)
  self:SetActive(redDotUi.Group_New, false)
  self:SetActive(redDotUi.Group_RedDot, false)
  self:SetActive(redDotUi.Group_RedDot_Num, false)
end

function MainShopClothGoodsItem:_RefreshPerGoodsNum()
  self:SetActive(self.ui.Text_PerGoods_num, false)
end

function MainShopClothGoodsItem:_OnClick()
  if self.buyFunc then
    self.buyFunc(self.data)
  end
  local shopTid = self.data.tid
  local goodsConfig = DT.Shop[shopTid]
  if goodsConfig then
    if goodsConfig.UnlockCondType == CommonDefine.ShopUnlockType.StageFirstClear then
      RedPointDataUtils.ClearStageFirstClearGoodFirstOpen(shopTid)
    elseif goodsConfig.OnSaleDate then
      RedPointDataUtils.ClearLimitGoodFirstOpen(shopTid)
    end
  end
  self:_RefreshRedPoint()
end

return MainShopClothGoodsItem
