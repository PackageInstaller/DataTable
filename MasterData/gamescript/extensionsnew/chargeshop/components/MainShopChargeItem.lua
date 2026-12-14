local MainShopChargeItem, Super = NewViewComponent("MainShopChargeItem")

function MainShopChargeItem:ctor(uiNode, view, data)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Recharge_Reset_ItemResource(uiNode)
  self._chargeId = data.chargeId
  self._seniorMoneyId = CommonDefine.CurrencyType.SeniorMoney
  self._config = DT.Charge[self._chargeId]
  self._isDouble = data.isDouble
  self._sdkData = data.sdkData
  self._defaultPrice = data.defaultPrice
end

function MainShopChargeItem:OnEnterComponent()
  self:_RefreshText()
  self:_RefreshImage()
  self:_RefreshVisible()
  self:_RefreshShowPrice()
end

function MainShopChargeItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, function()
    if SteamSdk.Instance:IsNativeSteamSdk() then
      SteamSdk.Instance:CreateOrder(self._config.ID)
      return
    end
    SdkMgr.Instance:Pay(self._config.PayCode, self._config.ID)
  end)
end

function MainShopChargeItem:OnExitComponent()
  Super.OnExitComponent(self)
end

function MainShopChargeItem:_RefreshText()
  local itemGetNum = self._config.ItemGet and table.values(self._config.ItemGet)[1] or 0
  local firstPayGet = self._config.FirstPayGet and table.values(self._config.FirstPayGet)[1] or 0
  local nonFirstPayGet = self._config.nonFirstPayGet and table.values(self._config.nonFirstPayGet)[1] or 0
  self:SetText(self.ui.Text_Double_Num, string.format("+%s", firstPayGet))
  self:SetText(self.ui.Text_Extra_Num, string.format("+%s", nonFirstPayGet))
  self:SetText(self.ui.Text_Get_Tips, LT.Textf("ShopChargeDesc", itemGetNum, LT.Text(DT.Item[CommonDefine.CurrencyType.PayMoney].Name)))
end

function MainShopChargeItem:_RefreshImage()
  local icon = self._config.Icon or ""
  self:SetImage(self.ui.Image_Reset_Icon, icon)
  local doubleIcon = self:_GetDoubleIcon()
  self:SetImage(self.ui.Image_Double_Icon, doubleIcon)
  local extraIcon = self:_GetExtraIcon()
  self:SetImage(self.ui.Image_Extra_Icon, extraIcon)
end

function MainShopChargeItem:_RefreshVisible()
  local isNotDouble = self:_IsNotDouble()
  self.ui.Group_Nor:SetActive(isNotDouble)
  self.ui.Group_Double:SetActive(self._isDouble)
end

function MainShopChargeItem:_RefreshShowPrice()
  local showCountryCode = self:GetShowCountryCode()
  local symbol = self._config.RegionPriceSymbol[showCountryCode] or ""
  local price = self._config.RegionPrice[showCountryCode]
  price = price and tostring(price) or ""
  local haveDot = string.find(price, "%.") ~= nil
  local showPrice = self:_GetShowPrice(price, haveDot)
  self:SetText(self.ui.Text_Cost_Tips, showPrice)
  local costNun = self:_GetCostNun(price, haveDot)
  self:SetText(self.ui.Text_CostNun, costNun)
  self:SetText(self.ui.Text_Cost_Symbol, LT.Text(symbol))
end

function MainShopChargeItem:_IsNotDouble()
  local nonFirstPayGet = self._config.nonFirstPayGet and table.values(self._config.nonFirstPayGet)[1] or 0
  if 0 == nonFirstPayGet then
    return false
  end
  return not self._isDouble
end

function MainShopChargeItem:_GetDoubleIcon()
  local itemTid = ChargeCfgUtils.GetFirstPayGetItemTid(self._chargeId)
  if not itemTid then
    return ""
  end
  return ItemDataUtils.GetItemIcon(itemTid)
end

function MainShopChargeItem:_GetExtraIcon()
  local itemTid = ChargeCfgUtils.GetNonFirstPayGetGetItemTid(self._chargeId)
  if not itemTid then
    return ""
  end
  return ItemDataUtils.GetItemIcon(itemTid)
end

function MainShopChargeItem:_GetShowPrice(price, haveDot)
  local showPrice = price
  if "" ~= price and haveDot then
    local beforeStr, _ = self:ParseStrDot(price)
    showPrice = beforeStr
  end
  return showPrice
end

function MainShopChargeItem:_GetCostNun(price, haveDot)
  if "" ~= price and haveDot then
    local _, afterStr = self:ParseStrDot(price)
    return afterStr
  end
  return ""
end

function MainShopChargeItem:ParseStrDot(str)
  local dotIndex = string.find(str, "%.")
  local beforeDot, afterDot
  if dotIndex then
    beforeDot = string.sub(str, 1, dotIndex - 1)
    afterDot = string.sub(str, dotIndex)
  end
  return beforeDot, afterDot
end

function MainShopChargeItem:GetShowCountryCode()
  local showCountryCode = SdkMgr.Instance.model.countryCode
  if SdkMgr.Instance:CheckIsGWPackage() or SdkMgr.Instance.model.countryCode == CommonDefine.CountryCode.CN then
    showCountryCode = CommonDefine.CountryCode.US
  end
  return showCountryCode
end

return MainShopChargeItem
