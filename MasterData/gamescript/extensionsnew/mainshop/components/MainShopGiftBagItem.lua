local MainShopGiftBagItem, Super = NewViewComponent("MainShopGiftBagItem", MainShopGiftBagItemBase)

function MainShopGiftBagItem:ctor(uiNode, view, data, buyFunc)
  Super.ctor(self, uiNode, view, data)
  self.buyFunc = buyFunc
end

function MainShopGiftBagItem:RegisterEvents()
  Super.RegisterEvents(self)
  self:BindEvent(EventMgr.Instance.UpdateBagEvent, System.fn(self, self._RefreshPrice))
end

function MainShopGiftBagItem:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnMainShopUpdateShopGoodsList, System.fn(self, self._Refresh))
end

function MainShopGiftBagItem:OnEnterComponent()
  self:_Refresh()
end

function MainShopGiftBagItem:_Refresh()
  Super._Refresh(self)
  self:_RefreshTag()
  self:_RefreshSpecialTimeSale()
  self:_RefreshRedPoint()
  self:_RefreshPerGoodsNum()
end

function MainShopGiftBagItem:OnExitComponent()
  self:_ClearSpecialPriceTimer()
  self.ui.Image_Mask_Sellout:SetActive(false)
  self.ui.Image_Mask_Haved:SetActive(false)
  self:_HideAllRedDotNodes()
  self:RemoveViewComponentOnce(self.ui.Red_Dot, UICompRedDot)
  Super.OnExitComponent(self)
end

function MainShopGiftBagItem:_RefreshPrice()
  if self:IsInSpecialTimeSale() then
    self:_SetSpecialPrice()
  else
    self:_SetNormalPrice()
  end
  self:_RefreshOriginalPrice()
  CS.Framework.UIUtilTool.RefreshLayout(self.ui.Text_Price)
end

function MainShopGiftBagItem:_SetNormalPrice()
  self:SetText(self.ui.Text_Price, self.data.price)
  local costTid, _ = self:GetNormalCostAndNum()
  local ownCurrency = costTid and ItemDataUtils.GetItemNum(costTid) or 0
  local colorType = ownCurrency >= self.data.price and CommonDefine.ColorType.Dark or CommonDefine.ColorType.Light
  self:SetTextColorType(self.ui.Text_Price, colorType)
  self:SetActive(self.ui.Image_Currency_Icon, nil ~= costTid)
  self:SetImage(self.ui.Image_Currency_Icon, self:GetNormalCostIcon())
  self:SetActive(self.ui.Group_CoinNormal, false)
  local groupCoinTrams = self.ui.Group_Coin.transform
  CS.Framework.TransformUtil.SetLocalPos(groupCoinTrams, 0, groupCoinTrams.localPosition.y, groupCoinTrams.localPosition.z)
end

function MainShopGiftBagItem:_SetSpecialPrice()
  local costTid, costNum = self:GetSpecialSaleCostAndNum()
  self:SetText(self.ui.Text_Price, costNum)
  local ownCurrency = costTid and ItemDataUtils.GetItemNum(costTid) or 0
  local colorType = costNum <= ownCurrency and CommonDefine.ColorType.Dark or CommonDefine.ColorType.Light
  self:SetTextColorType(self.ui.Text_Price, colorType)
  self:SetActive(self.ui.Image_Currency_Icon, nil ~= costTid)
  self:SetImage(self.ui.Image_Currency_Icon, self:GetSpecialCostIcon())
  self:SetActive(self.ui.Group_CoinNormal, false)
  local groupCoinTrams = self.ui.Group_Coin.transform
  CS.Framework.TransformUtil.SetLocalPos(groupCoinTrams, 0, groupCoinTrams.localPosition.y, groupCoinTrams.localPosition.z)
  if not self.specialPriceTimer then
    self.specialPriceTimer = self:BindTimer(1, -1, function()
      if not self:IsInSpecialTimeSale() then
        self:_RefreshPrice()
        self:_ClearSpecialPriceTimer()
      end
    end)
  end
end

function MainShopGiftBagItem:_ClearSpecialPriceTimer()
  if self.specialPriceTimer then
    self:StopTimer(self.specialPriceTimer)
    self.specialPriceTimer = nil
  end
end

function MainShopGiftBagItem:_RefreshTag()
  local shopCfg = self.shopConfig
  local showTag = shopCfg and shopCfg.TagText ~= nil
  self:SetActive(self.ui.Group_Tag, showTag)
  if showTag then
    self:SetText(self.ui.Text_Tag, shopCfg.TagText)
  end
end

function MainShopGiftBagItem:_RefreshSpecialTimeSale()
  local sellout = MainShopDataUtils.IsShopSellOut(self.data)
  local isInSpecialTimeSale = self:IsInSpecialTimeSale()
  local show = isInSpecialTimeSale and not sellout
  self:SetActive(self.ui.Tag_Activity, show)
  if show then
    self:SetText(self.ui.Text_Tag_Activity, LT.Text("ShopLimitTimeActivity"))
  end
end

function MainShopGiftBagItem:IsInSpecialTimeSale()
  local specialSaleEndTime = self:GetSpecialSaleEndTime()
  local now = TimeUtils.GetServerTime()
  return specialSaleEndTime > now
end

function MainShopGiftBagItem:GetSpecialSaleEndTime()
  return self.shopConfig and self.shopConfig.SpecialSalesEndTime or 0
end

function MainShopGiftBagItem:GetSpecialSaleCostAndNum()
  local specialSalePrice = self.shopConfig and self.shopConfig.SpecialSalesPrice
  if specialSalePrice then
    local costTid, costNum = table.unpack(specialSalePrice)
    return costTid, costNum
  end
  return nil, nil
end

function MainShopGiftBagItem:GetSpecialCostIcon()
  local tid, _ = self:GetSpecialSaleCostAndNum()
  return tid and ItemDataUtils.GetIcon(tid) or ""
end

function MainShopGiftBagItem:GetNormalCostIcon()
  local tid, _ = self:GetNormalCostAndNum()
  return tid and ItemDataUtils.GetIcon(tid) or ""
end

function MainShopGiftBagItem:_RefreshOriginalPrice()
  local oriPriceText = self.shopConfig and self.shopConfig.OriginalPrice
  local showOriPrice = oriPriceText and oriPriceText > 0
  self:SetActive(self.ui.Text_OriginalPrice, showOriPrice)
  if showOriPrice then
    self:SetText(self.ui.Text_OriginalPrice, oriPriceText)
    CS.Framework.UIUtilTool.RefreshLayout(self.ui.Text_OriginalPrice)
  end
end

function MainShopGiftBagItem:GetNormalCostAndNum()
  local shopItemCfg = self.shopConfig
  local moneyTid = shopItemCfg and shopItemCfg.Price and shopItemCfg.Price[1]
  local price = self.data.price
  return moneyTid, price
end

function MainShopGiftBagItem:_RefreshRedPoint()
  self:RemoveViewComponentOnce(self.ui.Red_Dot, UICompRedDot)
  self.redCom = nil
  self:_HideAllRedDotNodes()
  local shopTid = self.data.tid
  local goodsConfig = DT.Shop[shopTid]
  local redType, fn
  if goodsConfig then
    if goodsConfig.UnlockCondType == CommonDefine.ShopUnlockType.StageFirstClear then
      redType = CommonDefine.RedDotType.TextNew
      
      function fn()
        return RedPointDataUtils.IsStageFirstClearGoodFirstOpen(shopTid)
      end
    elseif goodsConfig.OnSaleDate then
      redType = CommonDefine.RedDotType.TextNew
      
      function fn()
        return RedPointDataUtils.IsLimitGoodFirstOpen(shopTid)
      end
    elseif MainShopDataUtils.IsFreeShopItem(self.data) then
      redType = CommonDefine.RedDotType.Dot
      
      function fn()
        return true
      end
    end
  end
  if redType then
    self.redCom = self:AddViewComponentOnce(self.ui.Red_Dot, UICompRedDot, redType, fn)
  end
end

function MainShopGiftBagItem:_HideAllRedDotNodes()
  if IsNil(self.ui.Red_Dot) then
    return
  end
  local redDotUi = Com_RedDotResource(self.ui.Red_Dot)
  self:SetActive(redDotUi.Group_New, false)
  self:SetActive(redDotUi.Group_RedDot, false)
  self:SetActive(redDotUi.Group_RedDot_Num, false)
end

function MainShopGiftBagItem:_RefreshPerGoodsNum()
  self:SetActive(self.ui.Text_PerGoods_num, false)
end

function MainShopGiftBagItem:_OnClick()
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

function MainShopGiftBagItem:_RefreshTimeUI()
  local isInSpecialSale = self:IsInSpecialTimeSale()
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

function MainShopGiftBagItem:_TimerFixedUpdate()
  local now = TimeUtils.GetServerTime()
  local specialSaleEndTime = self:GetSpecialSaleEndTime()
  if now < specialSaleEndTime then
    self:_SetCountdownText(MainShopDataUtils.GetSpecialSaleTimeText(specialSaleEndTime))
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

function MainShopGiftBagItem:_SetCountdownText(timeText)
  self:SetText(self.ui.Text_Countdown_1, timeText)
  self:SetText(self.ui.Text_Countdown_2, timeText)
  self:SetText(self.ui.Text_Countdown_3, timeText)
end

return MainShopGiftBagItem
