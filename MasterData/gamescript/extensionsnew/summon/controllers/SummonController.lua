local SummonController = NewClass("SummonController", BaseController)

function SummonController:OnInit()
end

function SummonController:OnReset()
end

function SummonController:OnOpenSummonPriorityNotEnoughView(data)
  local tipsTid = "SummonPriorityNotEnoughTips"
  local tipsTypeCfg = DT.TipsType[tipsTid]
  if tipsTypeCfg and tipsTypeCfg.DonotRemind and UIPopTipsDataUtils.ShallTipRemind(tipsTid) then
    local record = UIPopTipsDataUtils.GetDontRemindSetting(tipsTid)
    if record and record.funcType then
      if 2 == record.funcType and data and data.confirmFunc then
        data.confirmFunc()
      end
      return
    end
  end
  UIManager.Instance:Reopen(Urls.SummonPriorityNotEnoughView, data)
end

function SummonController:ReqSingleSummon()
  local model = SummonPanelModel.Instance
  if not model:CheckCanSummon() then
    return
  end
  local poolId = model:GetCurPoolId()
  SummonDataUtils.SetSummonGainShowList({})
  
  local function ReqSummon()
    SummonDataUtils.ReqSummon(poolId, 1, CommonDefine.SummonType.Normal, function(summonResult)
      local function showRewardFunc()
        PopTipsManager.Instance:SetTutorialLock(false)
      end
      
      UIManager.Instance:CloseByUrl(Urls.SummonedAwakerPanel)
      UIManager.Instance:Reopen(Urls.SummonResultPanel, summonResult, poolId, true, showRewardFunc)
      if SummonDataUtils.IsLuckyBagPool(poolId) or SummonCfgUtils.IsTripleLuckyBagPool(poolId) then
        EventMgr.Instance.OnLuckyBagSummon:Dispatch()
      end
    end)
  end
  
  local costItemId, costItemNum = SummonDataUtils.GetSummonCostInfo(poolId)
  local ownedNum = ItemDataUtils.GetItemNum(costItemId)
  if costItemNum > ownedNum then
    local confirmFunc = ReqSummon
    local buyTicketItemId, buyTicketItemNum = SummonDataUtils.GetTicketCostInfo(poolId)
    local tipTid = DT.Summon[poolId].Type == CommonDefine.SummonPoolType.NormalWeapon and 20047 or 20048
    local desc = LT.Textf(DT.TipsType[tipTid].Desc, 1, ItemDataUtils.GetItemName(costItemId), buyTicketItemNum)
    if buyTicketItemNum > ItemDataUtils.GetItemNum(buyTicketItemId) then
      function confirmFunc()
        DiamondShopDataUtils.RechargeTips(buyTicketItemNum - ItemDataUtils.GetItemNum(buyTicketItemId))
      end
    end
    Alert.Show(tipTid, nil, confirmFunc, nil, desc)
    return
  end
  if ItemDataUtils.IsPayMoneyType(costItemId) then
    Alert.ShowPayMoneyBuyConfirm(costItemNum, ReqSummon)
  else
    ReqSummon()
  end
end

function SummonController:ReqMultiSummon(summonTimes, callback, targetPoolTid)
  local model = SummonPanelModel.Instance
  local poolId = targetPoolTid or model:GetCurPoolId()
  if not model:CheckCanMultiSummon(poolId) then
    return
  end
  SummonDataUtils.SetSummonGainShowList({})
  
  local function ReqSummon()
    SummonDataUtils.ReqSummon(poolId, summonTimes, CommonDefine.SummonType.Normal, SummonDataUtils.BuildSummonResultCallback(poolId, function()
      if summonTimes == CommonDefine.MultiSummonTimes then
        SummonDataUtils.UseFreeFiveSummon(poolId, 1)
      end
      if callback then
        callback()
      end
    end))
  end
  
  local function GetMultiSummonCost()
    local costItemId, costItemNum = SummonDataUtils.Get10TimesPrice(poolId)
    if SummonDataUtils.IsSummonPoolHaveFree(poolId) > 0 and summonTimes == CommonDefine.MultiSummonTimes then
      costItemNum = 0
    end
    return costItemId, costItemNum
  end
  
  local function HandleCurrencyNotEnough(costItemId, lackNum)
    if costItemId == CommonDefine.CurrencyType.PayMoney then
      DiamondShopDataUtils.ChargeNotEnoughTips()
      return
    end
    local ticketCostItemId, ticketCostItemNum = SummonDataUtils.GetTicketCostInfo(poolId)
    local costDiamondNum = ticketCostItemNum * lackNum - ItemDataUtils.GetItemNum(ticketCostItemId)
    if costItemId == CommonDefine.CurrencyType.SeniorMoney then
      DiamondShopDataUtils.RechargeTips(costDiamondNum)
    else
      local confirmFunc = ReqSummon
      local tipTid = 20048
      local desc = LT.Textf(DT.TipsType[tipTid].Desc, lackNum, ItemDataUtils.GetItemName(costItemId), ticketCostItemNum * lackNum)
      if ItemDataUtils.GetItemNum(ticketCostItemId) < ticketCostItemNum * lackNum then
        function confirmFunc()
          DiamondShopDataUtils.RechargeTips(costDiamondNum)
        end
      end
      Alert.Show(tipTid, nil, confirmFunc, nil, desc)
    end
  end
  
  local function TryOpenPriorityNotEnoughView(costItemId, lackNum)
    local poolCfg = SummonDataUtils.GetSummonConfig(poolId)
    local priorityConsumeTicket = poolCfg and poolCfg.PriorityConsumeTicket
    local consumeTicket = poolCfg and poolCfg.ConsumeTicket
    if not priorityConsumeTicket or costItemId ~= priorityConsumeTicket[1] then
      return false
    end
    local consumeTicketItemId = consumeTicket and consumeTicket[1]
    if consumeTicketItemId and consumeTicketItemId ~= costItemId then
      SummonController.Instance:OnOpenSummonPriorityNotEnoughView({
        lackNum = lackNum,
        confirmFunc = function()
          local haveNum = ItemDataUtils.GetItemNum(consumeTicketItemId)
          if haveNum >= lackNum then
            ReqSummon()
            return
          end
          HandleCurrencyNotEnough(consumeTicketItemId, lackNum - haveNum)
        end
      })
      return true
    end
    return false
  end
  
  local costMultiItemId, costMultiItemNum = GetMultiSummonCost()
  local ownedNum = ItemDataUtils.GetItemNum(costMultiItemId)
  if costMultiItemNum > ownedNum then
    local lackNum = costMultiItemNum - ownedNum
    if TryOpenPriorityNotEnoughView(costMultiItemId, lackNum) then
      return
    end
    HandleCurrencyNotEnough(costMultiItemId, lackNum)
    return
  end
  if ItemDataUtils.IsPayMoneyType(costMultiItemId) then
    Alert.ShowPayMoneyBuyConfirm(costMultiItemNum, ReqSummon)
  else
    ReqSummon()
  end
end

function SummonController:ReqCashDirectPurchase()
  local model = SummonPanelModel.Instance
  local poolId = model:GetCurPoolId()
  local chargeId, _ = SummonCfgUtils.GetCashDirectPurchaseChargeInfo(poolId)
  if not chargeId then
    Logger.Error("[SummonController] ReqCashDirectPurchase: 找不到充值项 poolId=%s", tostring(poolId))
    return
  end
  local chargeCfg = ShopDataUtils.GetChargeCfgById(chargeId)
  if not chargeCfg then
    Logger.Error("[SummonController] ReqCashDirectPurchase: chargeCfg 为空 chargeId=%s", tostring(chargeId))
    return
  end
  model:SetCashPurchasing(true)
  model:SetChargedPool(poolId, true)
  local callbackReceived = false
  local payTimeoutTimer = TimerManager.Instance:CreateTimer(60, 0, nil, function()
    if not callbackReceived then
      model:SetCashPurchasing(false)
    end
  end)
  SdkMgr.Instance:Pay(chargeCfg.PayCode, chargeId, function(payCode, id, isSuccess)
    callbackReceived = true
    if payTimeoutTimer then
      TimerManager.Instance:StopTimer(payTimeoutTimer)
      payTimeoutTimer = nil
    end
    model:SetCashPurchasing(false)
    if isSuccess then
      if UIManager.Instance:GetWindow(Urls.SummonPanel) then
        local autoResult = SummonDataUtils.TryAutoSummonByItemCount(poolId)
        if autoResult then
          model:SetChargedPool(poolId, nil)
        end
      end
    else
      model:SetChargedPool(poolId, nil)
    end
  end, true)
end

function SummonController:ReqDailySummon(poolId)
  SummonDataUtils.SetSummonGainShowList({})
  SummonDataUtils.ReqSummon(poolId, 1, CommonDefine.SummonType.Diamond, function(summonResult)
    local function showRewardFunc()
      PopTipsManager.Instance:SetTutorialLock(false)
    end
    
    UIManager.Instance:CloseByUrl(Urls.SummonedAwakerPanel)
    UIManager.Instance:Reopen(Urls.SummonResultPanel, summonResult, poolId, true, showRewardFunc)
  end)
end

return SummonController
