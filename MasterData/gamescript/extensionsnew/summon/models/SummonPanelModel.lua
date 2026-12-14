local SummonPoolType = CommonDefine.SummonPoolType
local SummonIntroPage = CommonDefine.SummonIntroPage
local SummonPanelModel = NewClass("SummonPanelModel", BaseModel)

function SummonPanelModel:OnInit()
end

function SummonPanelModel:OnReset()
  self._curPoolId = 0
  self._poolTidList = {}
  self._leftTimeText = ""
  self._isCashPurchasing = false
  self._chargedPoolIds = {}
  self._isMainBanner = false
  self._poolCfg = {}
  self._introCurrPage = SummonIntroPage.DETAIL
  self._introSchoolEn = nil
  self._introPoolId = nil
  self._historyCurSummonType = nil
  self._historyCurPageNum = 1
  self._historyCurShowItemGroup = {}
  self._historyShowTypeList = false
  self._targetedSelectPoolTypes = DT.GetOriginalConstant("SelectSSRUPSummonType")
end

function SummonPanelModel:GetCurPoolId()
  return self._curPoolId
end

function SummonPanelModel:SetCurPoolId(poolId)
  self._curPoolId = poolId
  self._poolCfg = DT.Summon[poolId] or {}
  self:LocalNotify(NotifyId.OnSummonPoolIdChanged, poolId)
end

function SummonPanelModel:GetPoolTidList()
  return self._poolTidList
end

function SummonPanelModel:SetPoolTidList(list)
  self._poolTidList = list
  self:LocalNotify(NotifyId.OnSummonPoolListChanged, list)
end

function SummonPanelModel:GetPoolCfg()
  return self._poolCfg
end

function SummonPanelModel:GetLeftTimeText()
  return self._leftTimeText
end

function SummonPanelModel:SetLeftTimeText(strVal)
  if not strVal then
    Logger.Error("Error Val")
    return
  end
  self._leftTimeText = strVal
  self:LocalNotify(NotifyId.OnSummonLeftTimeChanged, strVal)
end

function SummonPanelModel:IsMainBanner()
  return self._isMainBanner
end

function SummonPanelModel:SetMainBanner(val)
  self._isMainBanner = val
end

function SummonPanelModel:GetChooseItemTid()
  return SummonDataUtils.GetChooseUpMapByType(self._poolCfg.Type)
end

function SummonPanelModel:GetShowCareerList()
  return DT.Constant.SummonCareerSelectList.Data
end

function SummonPanelModel:GetCostNumText(costNum, isEnough)
  local numText = ItemNumUtils.GetStr(costNum)
  if not isEnough then
    numText = string.format("<Color4:%s>", numText)
  end
  return numText
end

function SummonPanelModel:IsTenSummonDiscount()
  if SummonCfgUtils.IsCashDirectPurchasePool(self._curPoolId) then
    return false
  end
  local poolId = self._curPoolId
  local poolCfg = SummonDataUtils.GetSummonConfig(poolId)
  if not poolCfg then
    return false
  end
  local _, costItemNum = SummonDataUtils.Get10TimesPrice(poolId)
  if poolCfg.Type == SummonPoolType.Begin then
    return 0 ~= costItemNum
  end
  if poolCfg.TenTimesConsumeTicket then
    local discountedNum = poolCfg.TenTimesConsumeTicket[2]
    return discountedNum < CommonDefine.MultiSummonTimes
  end
  return false
end

function SummonPanelModel:IsCashPurchasing()
  return self._isCashPurchasing
end

function SummonPanelModel:SetCashPurchasing(flag)
  self._isCashPurchasing = flag
end

function SummonPanelModel:HasChargedPool(targetPoolId)
  local poolId = targetPoolId or self._curPoolId
  return self._chargedPoolIds and self._chargedPoolIds[poolId] == true
end

function SummonPanelModel:SetChargedPool(poolId, flag)
  if not poolId then
    return
  end
  if not self._chargedPoolIds then
    self._chargedPoolIds = {}
  end
  self._chargedPoolIds[poolId] = flag
end

function SummonPanelModel:WeaponCntMaxCheck()
  local _, cnt = ItemDataUtils.GetWeaponCountInfo()
  local limitList = DT.GetOriginalConstant("BagCapacity")
  local maxCnt = limitList[1]
  if cnt >= maxCnt then
    local function confirmFunc()
      UIManager.Instance:Reopen(Urls.AlchemyMainPanel, AlchemyDefine.AlchemyType.Decompose)
    end
    
    Alert.Show(20090, nil, confirmFunc)
    return true
  end
  return false
end

function SummonPanelModel:CheckIsTargetedPool(targetPoolTid)
  local targetPoolType = self._poolCfg.Type
  if targetPoolTid then
    local cfgPoolType = SummonCfgUtils.GetCfgField("Type", targetPoolTid)
    if cfgPoolType then
      targetPoolType = cfgPoolType
    end
  end
  return table.contains(self._targetedSelectPoolTypes, targetPoolType)
end

function SummonPanelModel:CheckTargetedPoolNotSelect(targetPoolTid)
  return self:CheckIsTargetedPool(targetPoolTid) and not self:GetChooseItemTid()
end

function SummonPanelModel:CheckCanSummon(targetPoolTid)
  if self:WeaponCntMaxCheck() then
    return false
  end
  if self:CheckTargetedPoolNotSelect(targetPoolTid) then
    Alert.ShowStr(LT.Text("SummonTargetPoolNotSelectTips"))
    return false
  end
  return true
end

function SummonPanelModel:CheckCanMultiSummon(targetPoolTid)
  local poolId = targetPoolTid or self._curPoolId
  if not self:CheckCanSummon(poolId) then
    return false
  end
  if not SummonDataUtils.IsLeftSummonTimes(poolId) then
    ErrorMsg.ShowErrCodeTips({code = 13628})
    return false
  end
  return true
end

function SummonPanelModel:GetIntroCurrPage()
  return self._introCurrPage
end

function SummonPanelModel:InitCurrPage()
  self._introCurrPage = SummonIntroPage.DETAIL
end

function SummonPanelModel:SetIntroCurrPage(page)
  self._introCurrPage = page
  self:LocalNotify(NotifyId.OnSummonIntroPageChanged, page)
end

function SummonPanelModel:GetIntroSchoolEn()
  return self._introSchoolEn
end

function SummonPanelModel:SetIntroSchoolEn(val)
  self._introSchoolEn = val
end

function SummonPanelModel:GetIntroPoolId()
  return self._introPoolId
end

function SummonPanelModel:SetIntroPoolId(val)
  self._introPoolId = val
end

function SummonPanelModel:GetIntroPoolCfg()
  return DT.Summon[self._introPoolId]
end

function SummonPanelModel:GetUpPageActiveState()
  return false
end

function SummonPanelModel:GetUpPageInfoList()
  local poolCfg = self:GetIntroPoolCfg()
  if not poolCfg then
    return {}
  end
  local infoList = {}
  if poolCfg.ShowCorrect then
    self:_TryInsertUpInfo(infoList, "Summon_LongDesc_Text2", poolCfg.ShowCorrect[1], poolCfg.CorrectedAwardSSR)
    self:_TryInsertUpInfo(infoList, "Summon_LongDesc_Text3", poolCfg.ShowCorrect[2], poolCfg.CorrectedAwardSR)
  end
  return infoList
end

function SummonPanelModel:_TryInsertUpInfo(infoList, titleID, show, dropID)
  if 1 ~= show then
    return
  end
  local tidList = {}
  local dropCfg = DT.Drop[dropID]
  if dropCfg then
    for _, drop in ipairs(dropCfg.data_list) do
      table.insert(tidList, drop.DropItem)
    end
  end
  table.insert(infoList, {
    title = LT.Text(titleID),
    tidList = tidList
  })
end

function SummonPanelModel:GetIntroDetail()
  local poolCfg = self:GetIntroPoolCfg()
  if not poolCfg then
    return {}
  end
  return {
    title_1 = poolCfg.Title,
    name_1 = poolCfg.Name,
    desc_1 = poolCfg.LongDesc1,
    title_2 = "SummonRulesTitle",
    desc_2 = poolCfg.LongDesc2,
    SummonType = poolCfg.Type
  }
end

function SummonPanelModel:GetIntroInventoryDict()
  local poolCfg = self:GetIntroPoolCfg()
  if not poolCfg then
    return {}
  end
  local inventoryDict = {}
  local rateMap = self:_GetIntroDropRateMap(poolCfg)
  if poolCfg.SSRAward then
    inventoryDict.SSR = {
      title = LT.Text(poolCfg.RateListTextSSR),
      desc = LT.Text("Summon_RateList_Text2"),
      cells = self:_TryInsertInventory(poolCfg.SSRAward, rateMap, poolCfg)
    }
  end
  if poolCfg.SRAward then
    inventoryDict.SR = {
      title = LT.Text(poolCfg.RateListTextSR),
      desc = LT.Text("Summon_RateList_Text2"),
      cells = self:_TryInsertInventory(poolCfg.SRAward, rateMap, poolCfg)
    }
  end
  if poolCfg.RAward then
    inventoryDict.R = {
      title = LT.Text(poolCfg.RateListTextR),
      desc = LT.Text("Summon_RateList_Text2"),
      cells = self:_TryInsertInventory(poolCfg.RAward, rateMap, poolCfg)
    }
  end
  return inventoryDict
end

function SummonPanelModel:_GetIntroDropRateMap(poolCfg)
  local rateMap = {}
  local poolType = poolCfg.Type
  if poolType == cd.SummonPoolType.LuckyBag or poolType == cd.SummonPoolType.TripleLuckyBag then
    return SummonDataUtils.GetLuckyBagPoolRateMap(poolCfg.ID)
  end
  if poolType == cd.SummonPoolType.CategorySelect then
    return SummonCategorySelectDataUtils.GetDropRateMap(poolCfg.ID)
  end
  local rateList = self:_GetIntroPoolRateList(poolCfg)
  if not rateList then
    Logger.Error("SummonPanelModel _GetIntroDropRateMap missing rate config, poolId:", poolCfg.ID)
    return rateMap
  end
  local upItemList, normalItemList
  local cells = self:_TryInsertInventory(poolCfg.SSRAward, {}, poolCfg)
  if cells then
    upItemList, normalItemList = {}, {}
    for _, cellInfo in ipairs(cells) do
      if cellInfo.tid then
        if not cellInfo.showTagType or 0 == cellInfo.showTagType then
          table.insert(normalItemList, cellInfo.tid)
        elseif cellInfo.showTagType then
          if poolType == cd.SummonPoolType.NormalWeapon or poolType == cd.SummonPoolType.NormalAwaker then
            if 2 == cellInfo.showTagType then
              table.insert(upItemList, cellInfo.tid)
            end
          elseif 1 == cellInfo.showTagType then
            table.insert(upItemList, cellInfo.tid)
          end
        end
      end
    end
  else
    upItemList, normalItemList = SummonDataUtils.GetUpAndNormalList(poolCfg.ID)
  end
  if not upItemList or not normalItemList then
    return rateMap
  end
  if poolCfg.Type == cd.SummonPoolType.MixPool or poolCfg.Type == cd.SummonPoolType.MultiAwakerWeapon then
    local awakerList, weaponList = {}, {}
    for _, tid in ipairs(normalItemList) do
      if ItemDataUtils.GetItemType(tid) == cd.ItemType.AwakerItem then
        table.insert(awakerList, tid)
      else
        table.insert(weaponList, tid)
      end
    end
    upItemList, normalItemList = awakerList, weaponList
  end
  if poolType == cd.SummonPoolType.NormalWeapon then
    return self:_GetNormalWeaponDropRateMap(rateList, upItemList, normalItemList, poolCfg)
  end
  local rateIndex = 1
  local rateSkip = 0
  local upRate = #upItemList > 0 and (rateList[rateIndex] + rateSkip) / #upItemList or 0
  if 0 == #upItemList then
    rateSkip = rateList[rateIndex] + rateSkip
  else
    rateSkip = 0
  end
  for _, tid in ipairs(upItemList) do
    rateMap[tid] = upRate
  end
  rateIndex = rateIndex + 1
  local normalRate = (rateList[rateIndex] + rateSkip) / #normalItemList
  for _, tid in ipairs(normalItemList) do
    rateMap[tid] = normalRate
  end
  rateIndex = rateIndex + 1
  local srWeaponRateDict = {}
  DropCfgUtils.GetProbabilityPercentInfoList(poolCfg.SRAward, rateList[rateIndex], srWeaponRateDict)
  for tid, srRate in pairs(srWeaponRateDict) do
    rateMap[tid] = srRate
  end
  rateIndex = rateIndex + 1
  local rWeaponRateDict = {}
  DropCfgUtils.GetProbabilityPercentInfoList(poolCfg.RAward, rateList[rateIndex], rWeaponRateDict)
  for tid, rRate in pairs(rWeaponRateDict) do
    rateMap[tid] = rRate
  end
  return rateMap
end

function SummonPanelModel:_GetNormalWeaponDropRateMap(rateList, upItemList, normalItemList, poolCfg)
  local rateMap = {}
  if 0 == #upItemList then
    return self:_GetNormalWeaponNoLimitDropRateMap(normalItemList, poolCfg)
  end
  local selectWeaponTid = SummonDataUtils.GetChooseUpMapByType(poolCfg.Type)
  local selectWeaponRate = rateList[1]
  local rateSkip = selectWeaponTid and 0 or selectWeaponRate
  local upRate = rateList[2] / #upItemList
  for _, tid in ipairs(upItemList) do
    rateMap[tid] = upRate
  end
  local normalRate = #normalItemList > 0 and (rateList[3] + rateSkip) / #normalItemList or 0
  for _, tid in ipairs(normalItemList) do
    rateMap[tid] = normalRate
  end
  local srWeaponRateDict = {}
  DropCfgUtils.GetProbabilityPercentInfoList(poolCfg.SRAward, rateList[4], srWeaponRateDict)
  for tid, srRate in pairs(srWeaponRateDict) do
    rateMap[tid] = srRate
  end
  local rWeaponRateDict = {}
  DropCfgUtils.GetProbabilityPercentInfoList(poolCfg.RAward, rateList[5], rWeaponRateDict)
  for tid, rRate in pairs(rWeaponRateDict) do
    rateMap[tid] = rRate
  end
  if selectWeaponTid then
    rateMap[selectWeaponTid] = selectWeaponRate + (rateMap[selectWeaponTid] or 0)
  end
  return rateMap
end

function SummonPanelModel:_GetNormalWeaponNoLimitDropRateMap(normalList, poolCfg)
  local rateMap = {}
  local rateList = DT.GetOriginalConstant("CommonSummonWeaponProbability2", {})
  if #rateList < 4 then
    Logger.Error("SummonPanelModel _GetNormalWeaponNoLimitDropRateMap missing rate config, poolId:", poolCfg.ID)
    return rateMap
  end
  local selectWeaponTid = SummonDataUtils.GetChooseUpMapByType(poolCfg.Type)
  local selectRate = rateList[1]
  local normalRate = rateList[2]
  local totalSRRate = rateList[3]
  local totalRRate = rateList[4]
  if selectWeaponTid then
    rateMap[selectWeaponTid] = selectRate
  else
    normalRate = normalRate + selectRate
  end
  local singleNormalRate = #normalList > 0 and normalRate / #normalList or 0
  for _, tid in ipairs(normalList) do
    rateMap[tid] = singleNormalRate
  end
  local srWeaponRateDict = {}
  DropCfgUtils.GetProbabilityPercentInfoList(poolCfg.SRAward, totalSRRate, srWeaponRateDict)
  for tid, srRate in pairs(srWeaponRateDict) do
    rateMap[tid] = srRate
  end
  local rWeaponRateDict = {}
  DropCfgUtils.GetProbabilityPercentInfoList(poolCfg.RAward, totalRRate, rWeaponRateDict)
  for tid, rRate in pairs(rWeaponRateDict) do
    rateMap[tid] = rRate
  end
  return rateMap
end

function SummonPanelModel:_GetIntroPoolRateList(poolCfg)
  if table.contains({
    cd.SummonPoolType.OpenServerPool,
    cd.SummonPoolType.NewbiePool
  }, poolCfg.Type) then
    return {
      0,
      100,
      100,
      100
    }
  end
  local dropRateKey = SummonCfgUtils.GetSummonDropRateKey(poolCfg.ID, self._introSchoolEn)
  local dropRateList = DT.GetOriginalConstant(dropRateKey, {})
  local rateListKey = dropRateList[1]
  local rateList = DT.GetOriginalConstant(rateListKey)
  return rateList
end

function SummonPanelModel:_TryInsertInventory(dropID, rateMap, poolCfg)
  if not dropID then
    return
  end
  if SummonDataUtils.IsCategorySelectPool(poolCfg.ID) and dropID == poolCfg.SSRAward then
    return self:_TryInsertCategorySelectInventory(dropID, rateMap, poolCfg)
  end
  local itemTidList = {}
  self:_GatherItemTids(itemTidList, dropID)
  local chooseUpSSRItemTid = SummonDataUtils.GetChooseUpSSRItemTid(poolCfg.Type, poolCfg.ID) or 0
  local chooseUpWeaponTid = SummonDataUtils.GetChooseUpSSRWeaponTid(poolCfg.Type, poolCfg.ID) or 0
  local targetDropTid = self:_GetLimitDropItemList(dropID)
  local limitItemTidList = targetDropTid and DropDataUtils.GetDropItemTids(targetDropTid) or {}
  local limitItemMap = table.reverseKV(limitItemTidList)
  local cells = {}
  local isFilterChooseUpPool = poolCfg.Type == cd.SummonPoolType.ChooseUp and 0 ~= (chooseUpSSRItemTid or 0)
  for _, tid in ipairs(itemTidList) do
    local showTagType = self:_GetItemShowTag(tid, limitItemMap, poolCfg)
    local isUp = 1 == showTagType
    if isFilterChooseUpPool and limitItemMap[tid] and tid ~= chooseUpSSRItemTid and tid ~= chooseUpWeaponTid then
    elseif isUp and SummonDataUtils.IsExcludeFromWishList(poolCfg.ID, tid) then
    else
      local rate = (rateMap[tid] or 0) + 1.0E-4
      if isUp then
        local insertPos = 1
        if tid == chooseUpSSRItemTid then
          chooseUpSSRItemTid = -1
        elseif tid == chooseUpWeaponTid and -1 == chooseUpSSRItemTid then
          insertPos = 2
        end
        table.insert(cells, insertPos, {
          text = string.format("%.2f%%", rate),
          showTagType = showTagType,
          tid = tid
        })
      else
        table.insert(cells, {
          text = string.format("%.2f%%", rate),
          showTagType = showTagType,
          tid = tid
        })
      end
    end
  end
  return cells
end

function SummonPanelModel:_TryInsertCategorySelectInventory(dropID, rateMap, poolCfg)
  local itemTidList = SummonCategorySelectDataUtils.GetSsrRateDisplayItemTidList(poolCfg.ID)
  local showTagType = 0
  if SummonCategorySelectDataUtils.IsSelectionConfirmed(poolCfg.ID) then
    showTagType = 1
  end
  local cells = {}
  for i = 1, #itemTidList do
    local tid = SummonCategorySelectDataUtils.GetListItemTid(itemTidList, i)
    local itemRate = rateMap[tid]
    if itemRate and itemRate > 0 then
      table.insert(cells, {
        text = string.format("%.2f%%", itemRate + 1.0E-4),
        showTagType = showTagType,
        tid = tid
      })
    end
  end
  return cells
end

function SummonPanelModel:_GetItemShowTag(tid, limitMap, poolCfg)
  if not tid then
    return
  end
  if poolCfg.Type == cd.SummonPoolType.ChooseUp then
    local upItemTidList = {
      SummonDataUtils.GetChooseUpSSRItemTid(poolCfg.Type, poolCfg.ID),
      SummonDataUtils.GetChooseUpSSRWeaponTid(poolCfg.Type, poolCfg.ID)
    }
    if table.contains(upItemTidList, tid) then
      return 1
    end
    if limitMap and limitMap[tid] then
      return 1
    end
  end
  local selectWeaponTid = SummonDataUtils.GetChooseUpMapByType(poolCfg.Type)
  if selectWeaponTid == tid then
    return 1
  end
  if SummonDataUtils.IsWishPool(poolCfg.ID) and SummonDataUtils.IsInWishConfigList(poolCfg.ID, tid) then
    return 1
  end
  if SummonDataUtils.IsCategorySelectPool(poolCfg.ID) then
    if SummonCategorySelectDataUtils.IsInConfirmedDropList(poolCfg.ID, tid) then
      return 1
    end
    return 0
  end
  if poolCfg and poolCfg.ShowCorrect and table.contains(poolCfg.ShowCorrect, tid) then
    return poolCfg.ShowCorrect[1]
  end
  return 0
end

function SummonPanelModel:_GetLimitDropItemList(dropID)
  local dropCfgs = DT.Drop[dropID]
  if not dropCfgs then
    return nil
  end
  local targetDropTid
  local minRate = math.maxinteger
  for _, dropCfg in ipairs(dropCfgs.data_list) do
    if dropCfg.DropType ~= CommonDefine.DropType.Drop then
    elseif minRate > dropCfg.WeightOrRate then
      targetDropTid = dropCfg.DropItem
      minRate = dropCfg.WeightOrRate
    end
  end
  return targetDropTid
end

function SummonPanelModel:_GatherItemTids(tidList, dropID)
  local dropCfg = DT.Drop[dropID]
  local serverTime = TimeUtils.GetServerTime()
  if dropCfg then
    for _, drop in ipairs(dropCfg.data_list) do
      if drop.DropType == CommonDefine.DropType.Item then
        if not drop.StartDropTime or serverTime >= drop.StartDropTime then
          table.insert(tidList, drop.DropItem)
        end
      elseif drop.DropType == CommonDefine.DropType.Drop then
        self:_GatherItemTids(tidList, drop.DropItem)
      end
    end
  end
end

function SummonPanelModel:GetHistoryCurSummonType()
  return self._historyCurSummonType
end

function SummonPanelModel:SetHistoryCurSummonType(numVal)
  if not numVal then
    Logger.Error("Error numVal ", numVal)
    return
  end
  self._historyCurSummonType = numVal
  self:SetHistoryCurPageNum(1)
  self:LocalNotify(NotifyId.OnSummonHistoryPageChanged, numVal)
end

function SummonPanelModel:GetHistoryCurPageNum()
  return self._historyCurPageNum
end

function SummonPanelModel:GetHistoryMinPageNum()
  return 1
end

function SummonPanelModel:GetHistoryMaxPageNum()
  local rst = SummonDataUtils.GetSummonHistoryCount(self._historyCurSummonType)
  if not rst or 0 == rst then
    return 1
  end
  return math.ceil(rst / self:GetHistoryOnePageShowNum())
end

function SummonPanelModel:SetHistoryCurPageNum(numVal)
  if not numVal then
    Logger.Error("Error numVal ", numVal)
    return
  end
  numVal = math.min(numVal, self:GetHistoryMaxPageNum())
  numVal = math.max(numVal, self:GetHistoryMinPageNum())
  self._historyCurPageNum = numVal
end

function SummonPanelModel:GetHistoryOnePageShowNum()
  return 5
end

function SummonPanelModel:GetHistoryCurShowItemGroup()
  return self._historyCurShowItemGroup
end

function SummonPanelModel:SetHistoryCurShowItemGroup(tblVal)
  if not tblVal then
    Logger.Error("Error tblVal ", tblVal)
    return
  end
  self._historyCurShowItemGroup = tblVal
end

function SummonPanelModel:IsHistoryShowTypeList()
  return self._historyShowTypeList
end

function SummonPanelModel:SetHistoryShowTypeList(boolVal)
  if nil == boolVal then
    Logger.Error("Error boolVal ", boolVal)
    return
  end
  self._historyShowTypeList = boolVal
end

function SummonPanelModel:GetHistorySummonTypeList()
  return DT.Constant.SummonRecordTypeSelectList.Data
end

function SummonPanelModel:GetHistoryDefaultSummonType()
  local poolCfg = self:GetIntroPoolCfg()
  local poolType = poolCfg and poolCfg.Type
  local typeList = self:GetHistorySummonTypeList()
  if poolType and typeList and table.contains(typeList, poolType) then
    return poolType
  end
  return SummonDataUtils.GetLastSummonType()
end

return SummonPanelModel
