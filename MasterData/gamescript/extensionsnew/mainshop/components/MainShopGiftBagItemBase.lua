local MainShopGiftBagItemBase, Super = NewViewComponent("MainShopGiftBagItemBase")

function MainShopGiftBagItemBase:ctor(uiNode, view, data)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Recharge_Courtesy_ItemResource(uiNode)
  self.data = data
  self.shopConfig = ShopExtModel.Instance:GetShopConfig(self.data.tid)
end

function MainShopGiftBagItemBase:RegisterNotifications()
end

function MainShopGiftBagItemBase:RegisterEvents()
  self:AddButtonClickListener(self.ui.Image_Quality, System.fn(self, self._OnClick))
end

function MainShopGiftBagItemBase:OnEnterComponent()
  self:_Refresh()
end

function MainShopGiftBagItemBase:_Refresh()
  self:_RefreshNameAndIcon()
  self:_RefreshPrice()
  self:_RefreshLimitBuy()
  self:_RefreshLockState()
  self:_RefreshSoldOut()
  self:_RefreshAdditionalReward()
  self:_RefreshTimeUI()
end

function MainShopGiftBagItemBase:_RefreshNameAndIcon()
  local goodsTid = self:_GetGoodsTid()
  self:SetText(self.ui.Text_Name, ItemDataUtils.GetItemName(goodsTid))
  local currencyTid = self:_GetCurrencyTid()
  if currencyTid then
    self:SetActive(self.ui.Image_Currency_Icon, true)
    local currencyIcon = ItemDataUtils.GetIcon(currencyTid)
    self:SetImage(self.ui.Image_Currency_Icon, currencyIcon)
  else
    self:SetActive(self.ui.Image_Currency_Icon, false)
  end
  local quality = DT.Item[goodsTid].Quality
  local qualityImage = DT.ItemQuality[quality].GiftBagQualityRes or ""
  self:SetImage(self.ui.Image_Quality, qualityImage)
  local goodsIcon = ItemDataUtils.GetItemIcon(goodsTid)
  self:SetActive(self.ui.Image_Icon, true)
  self:SetActive(self.ui.Image_AwakerSkin, false)
  self:SetActive(self.ui.Image_SkinQuality, false)
  if not IsNil(self.ui.UI_Common_SkinStar) then
    self:SetActive(self.ui.UI_Common_SkinStar, false)
  end
  self:SetImage(self.ui.Image_Icon, goodsIcon)
end

function MainShopGiftBagItemBase:_RefreshPrice()
  self:SetText(self.ui.Text_Price, self.data.price)
  local ownCurrency = ItemDataUtils.GetItemNum(MainShopDataUtils.GetShopCurrency(self.data.tid)) or 0
  local colorType = CommonDefine.ColorType.Light
  if ownCurrency >= self.data.price then
    colorType = CommonDefine.ColorType.Dark
  end
  self:SetTextColorType(self.ui.Text_Price, colorType)
  local oriPriceText = self.shopConfig and self.shopConfig.OriginalPrice
  local showOriPrice = oriPriceText and oriPriceText > 0
  self.ui.Text_OriginalPrice:SetActive(showOriPrice)
  if not showOriPrice then
    oriPriceText = ""
  end
  self:SetText(self.ui.Text_OriginalPrice, oriPriceText or "")
  if showOriPrice then
    CS.Framework.UIUtilTool.RefreshLayout(self.ui.Text_OriginalPrice)
  end
end

function MainShopGiftBagItemBase:_RefreshLimitBuy()
  local buyLimitNum = MainShopDataUtils.GetLimitNum(self.data)
  local isLock = self:IsLock()
  local showLimitBuy = buyLimitNum and not isLock
  self.ui.Text_Remainder:SetActive(showLimitBuy)
  if showLimitBuy then
    local left = math.min(self.data.maxBuyCount, buyLimitNum) - self.data.buyCount
    if 0 ~= self.shopConfig.PricingModel then
      left = 1
    end
    local buyLimitText = LT.Textf("Shop_Buy_Str_BuyLimit", math.max(left, 0), 0)
    self:SetText(self.ui.Text_Remainder, buyLimitText)
  end
end

function MainShopGiftBagItemBase:_RefreshLockState()
  local isLock = self:IsLock()
  self.ui.Image_Mask_Lock:SetActive(isLock)
  if isLock then
    local lockStr = MainShopDataUtils.GetLockShopStr(self.data.tid)
    self:SetText(self.ui.Text_Lock_Desc, lockStr)
  end
end

function MainShopGiftBagItemBase:_RefreshSoldOut()
  local buyCount = self.data.buyCount
  local buyLimit = MainShopDataUtils.GetLimitNum(self.data)
  local isSoldOut = buyLimit and buyCount >= buyLimit
  local isHaved = DT.Item[self.data.itemTid].SubType == CommonDefine.ZoneFeature.AwakerSkin and AwakerSkinUtils.IsOwnSkin(self.data.tid)
  self.ui.Image_Mask_Sellout:SetActive(isSoldOut)
  self.ui.Image_Mask_Haved:SetActive(not isSoldOut and isHaved)
end

function MainShopGiftBagItemBase:_RefreshAdditionalReward()
  local goodsTid = self.data.itemList[1]
  local itemConfig = ItemDataUtils.GetItemConfig(goodsTid)
  if not itemConfig then
    self.ui.Image_Gradient:SetActive(false)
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
  self.ui.Image_Gradient:SetActive(hasDiamond)
end

function MainShopGiftBagItemBase:_RefreshTimeUI()
  local hasDeadline = MainShopDataUtils.CheckSHopItemHasDeadline(self.data)
  local hasRefreshTime = self.data.refreshTime and self.data.refreshTime > 0
  local isSoldOut = MainShopDataUtils.IsShopSellOut(self.data)
  local showCountdown = (hasDeadline or hasRefreshTime) and not isSoldOut
  self.ui.Image_Countdown_1:SetActive(showCountdown)
  self.ui.Image_Countdown_2:SetActive(showCountdown)
  self.ui.Image_Countdown_3:SetActive(showCountdown)
  self:_ClearTimer()
  if showCountdown then
    self.timer = self:BindTimer(1, -1, System.fn(self, self._TimerFixedUpdate))
    self:_TimerFixedUpdate()
  end
end

function MainShopGiftBagItemBase:_TimerFixedUpdate()
  local offSaleTime = self.shopConfig.OffSaleDate
  if self.data.expireTs and self.data.expireTs > 0 then
    offSaleTime = self.data.expireTs
  end
  local timeText = ""
  local now = TimeUtils.GetServerTime()
  if offSaleTime and offSaleTime > now then
    timeText = MainShopDataUtils.GetDeadline(offSaleTime)
  elseif self.data.refreshTime and now < self.data.refreshTime then
    timeText = MainShopDataUtils.GetNextFreshTime(self.data.refreshTime)
  else
    self:_ClearTimer()
  end
  self:SetText(self.ui.Text_Countdown_1, timeText)
  self:SetText(self.ui.Text_Countdown_2, timeText)
  self:SetText(self.ui.Text_Countdown_3, timeText)
end

function MainShopGiftBagItemBase:_ClearTimer()
  if self.timer then
    self:StopTimer(self.timer)
    self.timer = nil
  end
end

function MainShopGiftBagItemBase:IsLock()
  return MainShopDataUtils.GetShopItemLockedReason(self.data.tid)
end

function MainShopGiftBagItemBase:_OnClick()
  UIManager.Instance:Reopen(Urls.MainShopGiftBagBuyConfirmView, self.data, self.shopConfig.ShopType, {})
end

function MainShopGiftBagItemBase:_GetCurrencyTid()
  return self.shopConfig and self.shopConfig.Price and self.shopConfig.Price[1]
end

function MainShopGiftBagItemBase:_GetGoodsTid()
  return self.data.itemList[1]
end

function MainShopGiftBagItemBase:OnExitComponent()
  Super.OnExitComponent(self)
end

return MainShopGiftBagItemBase
