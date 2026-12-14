local ChargeView, Super = NewClass("ChargeView", BaseView)
ChargeView.uiResCls = UI_Recharge_Panel_ExtractResource

function ChargeView:ctor()
  Super.ctor(self)
  SdkMgr.Instance:ResetCountryCode()
  self:_InitUIResCls()
end

function ChargeView:OnBuildView()
  self._model = ChargeModel.Instance
  self._model:SetChargeModelData()
  self:_RefreshChargeGroup()
end

function ChargeView:OnEnterView()
  Super.OnEnterView(self)
  self:_UpdateChargeGroup()
  self:_RefreshCurrency()
  self:_RefreshBtnCloseItem()
end

function ChargeView:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnChargeShopChargeDataChanged, self._UpdateChargeGroup, self)
end

function ChargeView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Service, System.fn(self, self._OnCustomerService))
  if self.ui.Btn_Law1 then
    self:AddButtonClickListener(self.ui.Btn_Law1, System.fn(self, self._OnLaw1))
  end
  if self.ui.Btn_Law2 then
    self:AddButtonClickListener(self.ui.Btn_Law2, System.fn(self, self._OnLaw2))
  end
end

function ChargeView:OnExitView()
  Super.OnExitView(self)
end

function ChargeView:_RefreshCurrency()
  local currencyList = DT.GetOriginalConstant("ChargePanelCurrencies")
  self:AddViewComponent(self.ui.Group_Coin, UICompCommonCurrencyGroupItem, currencyList, false, true)
end

function ChargeView:_UpdateChargeGroup()
  self._model:SetChargeModelData()
  if self._chargeItemView then
    self._chargeItemView:ReloadData()
  end
end

function ChargeView:_RefreshChargeGroup()
  if SteamSdk.Instance:IsNativeSteamSdk() then
    self.ui.Btn_Service:SetActive(false)
  end
  self._chargeItemView = self:CreateTableview(self.ui.ScrollView_Reset, function()
    return self._model:GetShowRechargeItemListCount()
  end, function(view, index)
    return self:_ItemCellAtIndex(view, index)
  end)
  self._chargeItemView:ReloadData()
end

function ChargeView:_ItemCellAtIndex(view, index)
  local showRechargeItemList = self._model:GetShowRechargeItemList()
  local tid = showRechargeItemList[index].tid
  local isDouble = showRechargeItemList[index].isDouble
  local sdkData
  local productList = self._model:GetProductList()
  for _, data in pairs(productList) do
    if data.product_id == DT.Charge[tid].PayCode then
      sdkData = data
      break
    end
  end
  local itemData = {
    chargeId = tid,
    isDouble = isDouble,
    sdkData = sdkData,
    defaultPrice = DT.Constant.ChargePriceListShow.Data[index]
  }
  local cell = view:DequeueCell()
  cell = cell or view:AddChild(self.ui.UI_Recharge_Reset_Item)
  self:AddViewComponentOnce(cell.gameObject, MainShopChargeItem, itemData)
  return cell
end

function ChargeView:_OnCustomerService()
  SdkMgr.GetCustomerService()
end

function ChargeView:_RefreshBtnCloseItem()
  self:AddViewComponentOnce(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, function()
    self:Close()
  end)
end

function ChargeView:_InitUIResCls()
  local chargeConfig = ShopDataUtils.GetChargeConfig()
  local itemCount = 0
  for _, config in pairs(chargeConfig) do
    if config.Type == CommonDefine.ChagreType.Recharge and config.Channel == SdkMgr.Instance.model.packageChannel and (not config.PCExclusive or 0 == config.PCExclusive or ApplicationUtils.IsWindowsOrEditor()) then
      itemCount = itemCount + 1
    end
  end
  if itemCount > 6 then
    self.uiResCls = UI_Recharge_Panel_ExtractPCResource
  end
  return self.uiResCls
end

function ChargeView:_OnLaw1()
  SdkMgr.Instance:ShowUserAgreement(2)
end

function ChargeView:_OnLaw2()
  SdkMgr.Instance:ShowUserAgreement(3)
end

function ChargeView:StackTopUIAudioProcess(lastCloseUI)
  AudioManager.Instance:PostSoundEvent("Set_State_Aa_Interface_Store_Charge")
end

function ChargeView:_CheckOpenAgeVerificationView()
  if PlayerDataUtils.GetAgeAuthentication() ~= nil and PlayerDataUtils.GetAgeAuthentication() ~= "" then
    return
  end
  self:LoadHideLowerLayerPanelCb(function()
    UIManager.Instance:Reopen(Urls.AgeVerificationView)
  end)
end

return ChargeView
