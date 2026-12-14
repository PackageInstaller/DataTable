local ChargeController, Super = NewClass("ChargeController", BaseController)

function ChargeController:OnInit()
end

function ChargeController:OnReset()
end

function ChargeController:OpenChargeView()
  if self:_IsChargeDataEmpty() then
    self:_ReqIsDoubleSign(function()
      UIManager.Instance:Reopen(Urls.ChargeView)
    end)
    return
  end
  UIManager.Instance:Reopen(Urls.ChargeView)
end

function ChargeController:_ReqIsDoubleSign(callback)
  ProtoManager.Instance:ReqServer("GameRequest", "GetIsDoubleSign", function(data)
    if data then
      MainShopDataUtils.OnRefreshChargeData(data)
    end
    if callback then
      callback()
    end
  end, function()
    if callback then
      callback()
    end
  end)
end

function ChargeController:_IsChargeDataEmpty()
  local chargeData = MainShopDataUtils.GetChargeData()
  if nil == chargeData then
    return true
  end
  for _ in pairs(chargeData) do
    return false
  end
  return true
end

function ChargeController:CloseChargeView()
  UIManager.Instance:CloseByUrl(Urls.ChargeView)
end

function ChargeController:OpenChargeVoucherCostConfirmView(data)
  UIManager.Instance:Reopen(Urls.ChargeVoucherCostConfirmView, data)
end

function ChargeController:CloseChargeVoucherCostConfirmView()
  UIManager.Instance:CloseByUrl(Urls.ChargeVoucherCostConfirmView)
end

return ChargeController
