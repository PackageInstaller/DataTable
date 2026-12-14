local ChargeModel, Super = NewClass("ChargeModel", BaseModel)

function ChargeModel:OnInit()
  self:OnReset()
end

function ChargeModel:OnReset()
  self._showRechargeItemList = {}
  self._productList = {}
end

function ChargeModel:GetShowRechargeItemList()
  return self._showRechargeItemList
end

function ChargeModel:GetProductList()
  return self._productList
end

function ChargeModel:GetShowRechargeItemListCount()
  return #self._showRechargeItemList
end

function ChargeModel:SetShowRechargeItemList()
  self._showRechargeItemList = self:_InitShowRechargeItemListFunc()
end

function ChargeModel:SetProductList()
  self._productList = SdkMgr.Instance:GetProductList()
end

function ChargeModel:SetChargeModelData()
  self:SetShowRechargeItemList()
  self:SetProductList()
end

function ChargeModel:_InitShowRechargeItemListFunc()
  local ret = {}
  local chargeMap = MainShopDataUtils.GetChargeData()
  local chargeConfig = ShopDataUtils.GetChargeConfig()
  for _, config in pairs(chargeConfig) do
    if config.Type == CommonDefine.ChagreType.Recharge and config.Channel == SdkMgr.Instance.model.packageChannel and (not config.PCExclusive or 0 == config.PCExclusive or ApplicationUtils.IsWindowsOrEditor()) then
      local isDouble = false
      if config.PayCode then
        isDouble = chargeMap[config.ID] ~= false
      end
      table.insert(ret, {
        tid = config.ID,
        isDouble = isDouble
      })
    end
  end
  table.sort(ret, function(a, b)
    local chargeCfgA = ShopDataUtils.GetChargeCfgById(a.tid)
    local chargeCfgB = ShopDataUtils.GetChargeCfgById(b.tid)
    local aSort = chargeCfgA.BaseSortID
    local bSort = chargeCfgB.BaseSortID
    return aSort < bSort
  end)
  return ret
end

function ChargeModel:OnChargeDataChange()
  self:LocalNotify(NotifyId.OnChargeShopChargeDataChanged)
end

return ChargeModel
