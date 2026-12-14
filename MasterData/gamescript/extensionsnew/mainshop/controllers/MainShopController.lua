local MainShopController = NewClass("MainShopController", BaseController)

function MainShopController:OnInit()
end

function MainShopController:OnReset()
end

function MainShopController:OpenMainShopView(jumpShopType, closeCb)
  self:ReqMonthCardInfo(CommonDefine.MonthCardType.Energy)
  MainShopDataUtils.ReqShopData(function(_)
    UIManager.Instance:Reopen(Urls.MainShopView, jumpShopType, closeCb)
  end)
end

function MainShopController:OpenActivityShopView(activityTid)
  MainShopDataUtils.ReqShopData(function(_)
    UIManager.Instance:Reopen(Urls.ActivityShopView, activityTid)
  end)
end

function MainShopController:OpenShopOneKeyPurchaseView(tbl, shopTypeId)
  UIManager.Instance:Reopen(Urls.MainShopOneKeyPurchaseView, shopTypeId, tbl)
end

function MainShopController:ReqPurchaseMonthCard(monthCardType, callback)
  MainShopDataUtils.PurchaseMonthCard(callback, monthCardType)
end

function MainShopController:ReqMonthCardInfo(monthCardType, callback)
  MainShopDataUtils.RequestMonthCardInfo(function(svrData)
    ShopExtModel.Instance:UpdateMonthCardData(monthCardType, svrData)
    if callback then
      callback()
    end
  end, monthCardType)
end

function MainShopController:OnMonthCardDataChanged(monthCardType)
  self:LocalNotify(NotifyId.OnMainShopUpdateMonthCardData, monthCardType)
end

function MainShopController:ReqShopRefresh(shopType)
  MainShopDataUtils.ReqShopRefresh(shopType, function()
    self:LocalNotify(NotifyId.OnMainShopUpdateShopGoodsList, shopType)
  end)
end

local ShopBulkBuyConfirmThresholdKey = "ShopBulkBuyConfirmThreshold"
local ShopBulkBuyConfirmTipsKey = "ShopBulkBuyConfirm"
local CoinBulkBuyConfirmTipsKey = "CoinBulkBuyConfirm"

function MainShopController:GetBulkBuyThreshold(costItemId)
  local data = DT.GetOriginalConstant(ShopBulkBuyConfirmThresholdKey)
  if not data then
    return 0
  end
  for i = 1, #data do
    local pair = data[i]
    if pair and pair[1] == costItemId then
      return pair[2] or 0
    end
  end
  return 0
end

function MainShopController:NeedBulkBuyConfirm(costItemId, totalCost)
  local threshold = self:GetBulkBuyThreshold(costItemId)
  return threshold > 0 and totalCost >= threshold
end

function MainShopController:CheckBulkBuyConfirm(params, onConfirm)
  if not onConfirm then
    return
  end
  if not self:NeedBulkBuyConfirm(params.costItemId, params.totalCost) then
    onConfirm()
    return
  end
  local costItemName = ItemDataUtils.GetItemName(params.costItemId)
  local gainItemName = ItemDataUtils.GetItemName(params.gainItemTid)
  Alert.ShowWithParams(ShopBulkBuyConfirmTipsKey, {
    params.totalCost,
    costItemName,
    params.gainNum,
    gainItemName
  }, nil, onConfirm)
end

function MainShopController:CheckBulkBuyConfirmForMulti(params, onConfirm)
  if not onConfirm then
    return
  end
  if not self:NeedBulkBuyConfirm(params.costItemId, params.totalCost) then
    onConfirm()
    return
  end
  local costItemName = ItemDataUtils.GetItemName(params.costItemId)
  Alert.ShowWithParams(CoinBulkBuyConfirmTipsKey, {
    costItemName,
    params.totalCost
  }, nil, onConfirm)
end

return MainShopController
