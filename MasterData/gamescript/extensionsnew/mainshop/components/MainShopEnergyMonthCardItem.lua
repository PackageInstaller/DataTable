local MainShopEnergyMonthCardItem, Super = NewViewComponent("MainShopEnergyMonthCardItem")

function MainShopEnergyMonthCardItem:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Recharge_Courtesy_ItemResource(uiNode)
  self.itemTid = DT.GetConstant("EnergyMonthlyCardDropItemId")
  self.itemCfg = DT.Item[self.itemTid]
  local priceData = DT.GetOriginalConstant("EnergyMonthlyCardPrice")
  self.costItemTid = priceData[1]
  self.price = priceData[2]
end

function MainShopEnergyMonthCardItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Image_Quality, System.fn(self, self._OnClick))
  self:BindEvent(EventMgr.Instance.UpdateBagEvent, System.fn(self, self._RefreshPrice))
end

function MainShopEnergyMonthCardItem:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnMainShopUpdateMonthCardData, System.fn(self, self._Refresh))
end

function MainShopEnergyMonthCardItem:OnEnterComponent()
  self:_Refresh()
end

function MainShopEnergyMonthCardItem:OnExitComponent()
  self:_ClearTimer()
  self:SetActive(self.ui.Image_Mask_Sellout, false)
  self:SetActive(self.ui.Image_Mask_Haved, false)
  self:SetActive(self.ui.Image_Icon, true)
  self:SetActive(self.ui.Image_AwakerSkin, false)
  self:SetActive(self.ui.Image_SkinQuality, false)
  if not IsNil(self.ui.UI_Common_SkinStar) then
    self:SetActive(self.ui.UI_Common_SkinStar, false)
  end
  self:RemoveViewComponentOnce(self.ui.Red_Dot, UICompRedDot)
  Super.OnExitComponent(self)
end

function MainShopEnergyMonthCardItem:_Refresh()
  self:_RefreshIconAndQuality()
  self:_RefreshName()
  self:_RefreshPrice()
  self:_RefreshCountdown()
  self:_RefreshAdditionalReward()
  self:_RefreshRedPoint()
  self:_RefreshRemainder()
  self:_RefreshOriginalPrice()
  self:SetActive(self.ui.Image_Mask_Lock, false)
  self:SetActive(self.ui.Image_Mask_Sellout, false)
  self:SetActive(self.ui.Image_Mask_Haved, false)
  self:SetActive(self.ui.Group_CoinNormal, false)
end

function MainShopEnergyMonthCardItem:_RefreshIconAndQuality()
  self:SetActive(self.ui.Image_Icon, true)
  self:SetActive(self.ui.Image_AwakerSkin, false)
  self:SetActive(self.ui.Image_SkinQuality, false)
  if not IsNil(self.ui.UI_Common_SkinStar) then
    self:SetActive(self.ui.UI_Common_SkinStar, false)
  end
  self:SetImage(self.ui.Image_Icon, self.itemCfg.Icon)
  local quality = self.itemCfg.Quality
  self:SetImage(self.ui.Image_Quality, DT.ItemQuality[quality].GiftBagQualityRes or "")
end

function MainShopEnergyMonthCardItem:_RefreshName()
  self:SetText(self.ui.Text_Name, LT.Text(self.itemCfg.Name))
end

function MainShopEnergyMonthCardItem:_RefreshPrice()
  self:SetText(self.ui.Text_Price, self.price)
  local totalCurrency = ItemDataUtils.GetItemNum(self.costItemTid) or 0
  local colorType = totalCurrency < self.price and CommonDefine.ColorType.Light or CommonDefine.ColorType.Dark
  self:SetTextColorType(self.ui.Text_Price, colorType)
  self:SetActive(self.ui.Image_Currency_Icon, true)
  self:SetImage(self.ui.Image_Currency_Icon, ItemDataUtils.GetIcon(self.costItemTid), false)
end

function MainShopEnergyMonthCardItem:_RefreshCountdown()
  local state = MainShopDataUtils.GetEnergyMonthCardState()
  local isInEffect = state == CommonDefine.MonthCardState.InEffect
  self:SetActive(self.ui.Image_Countdown_1, isInEffect)
  self:SetActive(self.ui.Image_Countdown_2, false)
  self:SetActive(self.ui.Image_Countdown_3, false)
  self:_ClearTimer()
  if isInEffect then
    local endTs = MainShopDataUtils.GetEnergyMonthCardTs()
    self.timer = self:BindTimer(1, -1, function()
      self:_UpdateCountdownText(endTs)
    end)
    self:_UpdateCountdownText(endTs)
  end
end

function MainShopEnergyMonthCardItem:_UpdateCountdownText(endTs)
  self:SetText(self.ui.Text_Countdown_1, LT.Textf("EnergyMonthCardCountDownDesc", MainShopDataUtils.GetMonthCardRemainDays(endTs)))
end

function MainShopEnergyMonthCardItem:_ClearTimer()
  if self.timer then
    self:StopTimer(self.timer)
    self.timer = nil
  end
end

function MainShopEnergyMonthCardItem:_RefreshAdditionalReward()
  local diamondData = DT.GetOriginalConstant("EnergyMonthlyCardReward")
  local tid = diamondData[1]
  local num = diamondData[2]
  if not tid or tid ~= DT.GetConstant("DiamondItemTid") then
    self:SetActive(self.ui.Image_Gradient, false)
    return
  end
  self:SetActive(self.ui.Image_Gradient, true)
  self:SetText(self.ui.Text_Additional, num)
  self:SetImage(self.ui.Image_Additional_Icon, ItemDataUtils.GetItemIcon(tid))
end

function MainShopEnergyMonthCardItem:_RefreshRedPoint()
  self:RemoveViewComponentOnce(self.ui.Red_Dot, UICompRedDot)
  self.redCom = nil
  
  local function fn()
    local state = RedPointDataUtils.GetRedPointState(RedPointDataUtils.RedType.EnergyCardExpire)
    return true == state or state == RedPointDataUtils.RedAttrType.IsNew
  end
  
  if fn() then
    self.redCom = self:AddViewComponentOnce(self.ui.Red_Dot, UICompRedDot, CommonDefine.RedDotType.TextNew, fn)
  end
end

function MainShopEnergyMonthCardItem:_RefreshRemainder()
  self:SetActive(self.ui.Text_Remainder, false)
end

function MainShopEnergyMonthCardItem:_RefreshOriginalPrice()
  self:SetActive(self.ui.Text_OriginalPrice, false)
end

function MainShopEnergyMonthCardItem:_OnClick()
  MainShopDataUtils.OpenEnergyMonthCardExchangePanel()
  RedPointDataUtils.ReqRemoveData(RedPointDataUtils.RedType.EnergyCardExpire, RedPointDataUtils.RedAttrType.IsNew)
  self:_RefreshRedPoint()
end

return MainShopEnergyMonthCardItem
