local this = class("productManager")
local _productsTpl = L_GameTpl:getProductsTpl()
local _accessoryProductTpl = L_GameTpl:getAccessoryProductTpl()
local _foodTpl = L_GameTpl:getFoodTpl()
local _homeBuildingTpl = L_GameTpl:getHomeBuildingTpl()
local _homeBuildingProductionTpl = L_GameTpl:getHomeBuildingProductionTpl()
local _productsMultiQualityTpl = L_GameTpl:getProductsMultiQualityTpl()
local _commonItemTpl = L_GameTpl:getCommonItemTpl()
local _SystemVoiceUnitruleTpl = L_GameTpl:getSystemVoiceUnitruleTpl()
local _foodMaterialTpl = L_GameTpl:getFoodMaterialGroupTpl()
local _productsMaterialGroupTpl = L_GameTpl:getProductsMaterialGroupTpl()

local function getCsHomeStore()
  return L_HomeStore:getCsHomeStore()
end

local ProductItemType2InsertEndCheckFuncName = {
  [L_Const.resType.mountSaddle] = "checkIsNeedInsertEndSaddleType"
}

function this:initialize()
  self:addEventListener()
  self:initialCachedData()
end

function this:initialCachedData()
  self.cachedProduceOnceTime = {}
  self.curBuildingIdList = {}
  self.cachedBuildingIdAndTabId2ProductConfigDataList = {}
  self.cachedQuickProductConfigDataList = {}
  self.cachedProductRewardItemData = {}
end

function this:resetCachedData()
  table.clear(self.cachedProduceOnceTime)
end

function this:addEventListener()
  L_UI:addListener(L_UI.pageEvent.showed, self.onEventMessageUIShowed, self)
  
  function self.onHomeBuildSync()
    self:resetCachedData()
    self:preloadAllProductConfigDataForBuildingByCurHomeBuildingIdList()
  end
  
  C_HomeStoreEvent.instance:Listen(C_EHomeStoreEvent.HomeBuildAdd, self.onHomeBuildSync)
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPetDatas, self.onRefreshPetDatas, self)
  L_TechnologyStore:listenCallFunc(L_TechnologyStore.event.refresh, self.onRefreshTechnology, self)
end

function this:dispose()
  L_UI:removeListener(L_UI.pageEvent.showed, self.onEventMessageUIShowed, self)
  C_HomeStoreEvent.instance:Cancel(C_EHomeStoreEvent.HomeBuildAdd, self.onHomeBuildSync)
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPetDatas, self.onRefreshPetDatas, self)
  L_TechnologyStore:unListenCallFunc(L_TechnologyStore.event.refresh, self.onRefreshTechnology, self)
  self:resetCachedData()
end

function this:onRefreshPetDatas()
  self:resetCachedData()
end

function this:onRefreshTechnology()
  self:resetCachedData()
end

function this:onEventMessageUIShowed(pageName)
end

function this:getMaxCanProductNum(productId)
  return getCsHomeStore().ProductModule:GetMaxCanProductNum(productId)
end

function this:reqCancelProduct(buildingGuid, productGuid, callback)
  getCsHomeStore().ProductModule:ReqCancelProduct(buildingGuid, productGuid, callback)
  return
end

function this:reqCollectProduct(buildingGuid, callback, ignoreShowReward, tipCallBack)
  local checkCurrencyExceed = true
  if checkCurrencyExceed then
    local queueDataList = L_ProductManager:getProduceQueueForBuilding(buildingGuid)
    if queueDataList and next(queueDataList) ~= nil then
      local productIdList = {}
      local sendProductList = {}
      local finishNumList = {}
      local guidList = {}
      
      local function processCallback(rspData, errCode)
        if callback then
          callback(rspData, errCode)
        end
        if rspData and errCode == L_Const.errorCode.ErrCodeSucc then
          local csHomeBuildData = L_HomeStore:getCsHomeBuildDataByGuid(buildingGuid)
          local buildingId = csHomeBuildData.buildId
          local buildingCfg = _homeBuildingTpl:getTplById(buildingId)
          local groupId = _homeBuildingTpl:getGroupId(buildingCfg)
          L_ProductStore:call(L_ProductStore.event.productFinishGuide, groupId, sendProductList)
        end
      end
      
      for index, queueItemData in ipairs(queueDataList) do
        if queueItemData.isEmpty == false and queueItemData.csHomeBuildProductData and queueItemData.csHomeBuildProductData.productId then
          local csHomeBuildProductData = queueItemData.csHomeBuildProductData
          local finishCount = csHomeBuildProductData.finishCount
          if 0 < finishCount and csHomeBuildProductData.productId then
            table.insert(productIdList, csHomeBuildProductData.productId)
            table.insert(sendProductList, csHomeBuildProductData.productId)
            table.insert(finishNumList, finishCount)
            table.insert(guidList, csHomeBuildProductData.guid)
          end
        end
      end
      local exceedIndexList = L_ProductStore:checkProductCurrencyNumExceed(productIdList, finishNumList)
      if next(exceedIndexList) ~= nil then
        local sendGuidList = {}
        sendProductList = {}
        for index, guid in ipairs(guidList) do
          if not exceedIndexList[index] then
            sendGuidList[#sendGuidList + 1] = guid
            sendProductList[#sendGuidList + 1] = productIdList[index]
          end
        end
        local data = {
          txtTitle = L_WordsTpl:getValue("notice_home_elementcurrencystore_reachlimit_title"),
          txtContent = L_WordsTpl:getValue("notice_home_elementcurrencystore_reachlimit"),
          confirmCallback = function(txt)
            if tipCallBack ~= nil then
              tipCallBack(false)
            end
            self:internalReqCSProtoProductFinish(buildingGuid, processCallback, ignoreShowReward)
          end,
          cancelCallback = function(txt)
            if tipCallBack ~= nil then
              tipCallBack(true, sendGuidList)
            end
            self:internalReqCSProtoProductFinish(buildingGuid, processCallback, ignoreShowReward, sendGuidList)
          end
        }
        L_GameUtil.showCommonTip(data)
      else
        if tipCallBack ~= nil then
          tipCallBack(false)
        end
        self:internalReqCSProtoProductFinish(buildingGuid, processCallback, ignoreShowReward)
      end
    end
  end
end

function this:internalReqCSProtoProductFinish(buildingGuid, callback, ignoreShowReward, sendGuidList)
  local function rspCallback(rspData, errCode)
    if errCode == L_Const.errorCode.ErrCodeSucc then
      self:playProductHarvestVoice(rspData.reward)
      
      if not ignoreShowReward then
        self:showProductFinishReward(rspData, false)
      end
    end
    if callback then
      callback(rspData, errCode)
    end
  end
  
  if sendGuidList ~= nil then
    L_ProductStore:req_CSProtoProductFinishByPGuidList(buildingGuid, sendGuidList, rspCallback)
  else
    L_ProductStore:req_CSProtoProductFinish(buildingGuid, rspCallback)
  end
end

function this:showProductFinishReward(rspData, ignoreQueueCheck)
  local reward
  rspData.reward.rewards = L_DataUtil.parseRewardConfig(rspData.reward.rewards, true, true, nil, true)
  if rspData.reward then
    reward = rspData.reward.rewards
  end
  local specialReward
  if rspData.special_reward then
    specialReward = rspData.special_reward.rewards
  end
  if not table.isEmpty(reward) then
    rspData.reward.ignoreQueueCheck = ignoreQueueCheck
    L_RewardManager:ShowReward(rspData.reward)
  end
  if not table.isEmpty(specialReward) then
    rspData.special_reward.ignoreQueueCheck = ignoreQueueCheck
    L_RewardManager:ShowReward(rspData.special_reward)
  end
end

function this:isProductRewarded(buildingGuid)
  return getCsHomeStore().ProductModule:IsProductRewarded(buildingGuid)
end

function this:checkProductBuildingPetSize(tpl, size)
  if not tpl then
    return false
  end
  local homeBuildingProductionTpl = L_GameTpl:getHomeBuildingProductionTpl()
  local petSizes = homeBuildingProductionTpl:getPetSize(tpl)
  for _, petSize in ipairs(petSizes) do
    if petSize == size then
      return true
    end
  end
  return false
end

function this:getMaxproduceQueueNum(buildingId)
  return getCsHomeStore().ProductModule:GetMaxproduceQueueNum(buildingId)
end

function this:checkQueueNumValid(buildingId, checkLevel)
  local isUnlock, unlockLevel = getCsHomeStore().ProductModule:CheckQueueNumValid(buildingId, checkLevel)
  return isUnlock, unlockLevel
end

function this:getProductRewardItemData(productId)
  return getCsHomeStore().ProductModule:GetProductRewardItemData(productId)
end

function this:isBuildingOnProducing(buildingGuid)
  return getCsHomeStore().ProductModule:IsBuildingOnProducing(buildingGuid)
end

function this:isBuildingHasPet(buildingGuid)
  return getCsHomeStore().ProductModule:IsBuildingHasPet(buildingGuid)
end

function this:getProduceQueueForBuilding(buildingGuid)
  local csHomeBuildData = L_HomeStore:getCsHomeBuildDataByGuid(buildingGuid)
  if not csHomeBuildData then
    return {}
  end
  local buildingId = csHomeBuildData.buildId
  local maxQueueNum = self:getMaxproduceQueueNum(buildingId)
  local queueData = {}
  local csHomeBuildProductDataList = csHomeBuildData.products
  for i = 1, maxQueueNum do
    local isUnlock, unlockLevel = self:checkQueueNumValid(buildingId, i)
    local isEmpty = i > csHomeBuildProductDataList.Count or math.isEmpty(csHomeBuildProductDataList[i - 1].productId)
    local weight = i * 100000000000
    local csHomeBuildProductData
    if not isEmpty then
      weight = csHomeBuildProductDataList[i - 1].guid
      csHomeBuildProductData = csHomeBuildProductDataList[i - 1]
    end
    table.insert(queueData, {
      index = i,
      isUnlock = isUnlock,
      unlockLevel = unlockLevel,
      csHomeBuildProductData = csHomeBuildProductData,
      isEmpty = isEmpty,
      buildingGuid = buildingGuid,
      buildingId = buildingId,
      weight = weight
    })
  end
  table.sort(queueData, function(a, b)
    return a.weight < b.weight
  end)
  return queueData
end

function this:getProductGuidBySpecialGuid(buildGuid, specialGuid)
  return getCsHomeStore().ProductModule:GetProductGuidBySpecialGuid(buildGuid, specialGuid)
end

function this:getProductByGuid(buildingGuid, productGuid)
  return getCsHomeStore().ProductModule:GetProductByGuid(buildingGuid, productGuid)
end

function this:getProductState(buildingGuid, productGuid)
  local state, isEating = getCsHomeStore().ProductModule:GetProductState(buildingGuid, productGuid)
  local stateNumber = state.value__
  return stateNumber, isEating
end

function this:checkProduceQueueAvaliable(buildingGuid)
  return getCsHomeStore().ProductModule:CheckProduceQueueAvaliable(buildingGuid)
end

function this:getProductProduceInfo(buildingGuid, csHomeBuildProductData)
  local info = getCsHomeStore().ProductModule:GetProductProduceInfo(buildingGuid, csHomeBuildProductData)
  return info.FinishCount, info.TotalCount, info.Progress
end

local ProductProduceTimeConditions = {
  [L_HomeConst.buffConditionType.PRODUCT_TYPE] = 1
}
local ProductProduceTimeParams = {petGuid = 0}

function this:getProduceOnceTimeWithPetGuid(buildingGuid, productId, isProduct, previewPetGuid)
  return getCsHomeStore().ProductModule:GetProduceOnceTimeWithPetGuid(buildingGuid, productId, isProduct, previewPetGuid)
end

function this:getProduceOnceTime(buildingGuid, productId, isProduct)
  return getCsHomeStore().ProductModule:GetProduceOnceTime(buildingGuid, productId, isProduct)
end

function this:getFastProduceOnceTime(productId)
  return getCsHomeStore().ProductModule:GetFastProduceOnceTime(productId)
end

function this:getIsExistMaxProductLimitById(productId, excludeQueue)
  if excludeQueue == nil then
    excludeQueue = true
  end
  local isHadMax, canProductMaxNum = getCsHomeStore().ProductModule:GetIsExistMaxProductLimitById(productId, excludeQueue)
  return isHadMax, canProductMaxNum
end

function this:getProductDataListForPageProduct(buildingId, tabId)
  local productConfigDataList = L_CommonUtil.deepClone(self:getProductConfigDataListForPageProductByBuildingIdTabId(buildingId, tabId))
  local productDataList = self:getProductDataListForPageProductByProductConfigDataList(productConfigDataList)
  return productDataList
end

function this:getProductConfigDataListForPageProductByBuildingIdTabId(buildingId, tabId)
  if tabId == nil then
    tabId = -1
  end
  local productConfigDataList
  self.cachedBuildingIdAndTabId2ProductConfigDataList[buildingId] = self.cachedBuildingIdAndTabId2ProductConfigDataList[buildingId] or {}
  self.cachedBuildingIdAndTabId2ProductConfigDataList[buildingId][tabId] = self.cachedBuildingIdAndTabId2ProductConfigDataList[buildingId][tabId] or {}
  if not table.isEmpty(self.cachedBuildingIdAndTabId2ProductConfigDataList[buildingId][tabId]) then
    productConfigDataList = self.cachedBuildingIdAndTabId2ProductConfigDataList[buildingId][tabId]
    return productConfigDataList
  end
  local homeBuildingProductionTpl = _homeBuildingProductionTpl:getTplById(buildingId)
  local buildingProductionGroup = _homeBuildingProductionTpl:getGroupId(homeBuildingProductionTpl)
  if buildingProductionGroup == 0 then
    self.cachedBuildingIdAndTabId2ProductConfigDataList[buildingId][tabId] = {}
    productConfigDataList = self.cachedBuildingIdAndTabId2ProductConfigDataList[buildingId][tabId]
    return productConfigDataList
  end
  productConfigDataList = {}
  local productsTplList = _productsTpl:getTplsByGroup(buildingProductionGroup)
  self:collectSingleQualityProductConfigData(productConfigDataList, {
    buildingId = buildingId,
    tabId = tabId,
    productsTplList = productsTplList
  })
  self:collectMultiQualityProductConfigData(productConfigDataList, {
    buildingId = buildingId,
    tabId = tabId,
    buildingProductionGroup = buildingProductionGroup
  })
  self.cachedBuildingIdAndTabId2ProductConfigDataList[buildingId][tabId] = productConfigDataList
  return productConfigDataList
end

function this:collectSingleQualityProductConfigData(productConfigDataList, params)
  local buildingId = params.buildingId
  local tabId = params.tabId
  local productsTplList = params.productsTplList
  local homeBuildingTpl = _homeBuildingTpl:getTplById(buildingId)
  local homeBuildingCurLevel = _homeBuildingTpl:getLevel(homeBuildingTpl)
  for _, productsTpl in pairs(productsTplList) do
    if self:checkIsSingleQualityProduct(productsTpl) then
      local productTabId = _productsTpl:getTabId(productsTpl)
      if tabId == -1 or tabId == L_Const.FoodProductConst.all or tabId == L_Const.FoodProductConst.recent or tabId == productTabId then
        local productId = _productsTpl:getId(productsTpl)
        local reward = _productsTpl:getRewardId(productsTpl)
        local itemData = L_DataUtil.parseRewardConfigItem(reward[1])
        local itemParse = L_ItemTplManager:getItemConfig(itemData.itemType, itemData.itemId)
        local isNeedPet = _productsTpl:getIsNeedPet(productsTpl)
        table.insert(productConfigDataList, {
          id = productId,
          quality = itemParse.quality,
          productId = productId,
          lockIconActive = false,
          unlockText = L_WordsTpl:getValue("home_product_unlock_condition", {
            [0] = 0
          }),
          petNeededIconActive = isNeedPet,
          itemData = itemData,
          itemName = itemParse.name,
          buildingId = buildingId,
          tabId = tabId,
          isLock = false
        })
      end
    end
  end
end

function this:checkIsSingleQualityProduct(productsTpl)
  local material = _productsTpl:getMaterial(productsTpl)
  if material ~= nil and not table.isEmpty(material) then
    return true
  end
  local materialSelectList = _productsTpl:getMaterialSelectList(productsTpl)
  if materialSelectList ~= nil and not table.isEmpty(materialSelectList) then
    return true
  end
  return false
end

function this:collectMultiQualityProductConfigData(productConfigDataList, params)
  local buildingId = params.buildingId
  local tabId = params.tabId
  local buildingProductionGroup = params.buildingProductionGroup
  for configId, rowData in pairs(_productsMultiQualityTpl.data) do
    local defaultProductId = _productsMultiQualityTpl:getDefaultProductId(configId)
    if defaultProductId then
      local defaultProductTpl = _productsTpl:getTplById(defaultProductId)
      if defaultProductTpl then
        local groupList = _productsTpl:getGroupList(defaultProductTpl)
        local belongsToBuilding = false
        if groupList then
          for _, gid in ipairs(groupList) do
            if gid == buildingProductionGroup then
              belongsToBuilding = true
              break
            end
          end
        end
        if belongsToBuilding then
          local commonItemIds = _productsMultiQualityTpl:getCommonItemIdsByConfigId(configId)
          local defaultCommonItemId = commonItemIds and commonItemIds[1]
          local foodType = 0
          if defaultCommonItemId then
            local foodTplData = _foodTpl:getTplById(defaultCommonItemId)
            if foodTplData then
              foodType = _foodTpl:getFoodType(foodTplData)
            end
          end
          if tabId == -1 then
          elseif tabId == L_Const.FoodProductConst.all then
          elseif tabId == L_Const.FoodProductConst.recent then
          elseif tabId == L_Const.FoodProductConst.satiety and foodType == 1 then
          elseif tabId == L_Const.FoodProductConst.attack and foodType == 4 then
          elseif tabId == L_Const.FoodProductConst.defend and foodType == 3 then
            goto lbl_100
            goto lbl_152
            ::lbl_100::
            local quality = 0
            local commonIcon = ""
            if defaultCommonItemId then
              local commonItemTpl = _commonItemTpl:getTplById(defaultCommonItemId)
              if not commonItemTpl then
                goto lbl_152
              end
              quality = _commonItemTpl:getRarity(commonItemTpl)
              commonIcon = _commonItemTpl:getIcon(commonItemTpl)
            end
            local allProductIds = _productsMultiQualityTpl:getAllProductIds(configId)
            table.insert(productConfigDataList, {
              isFood = true,
              id = configId,
              quality = quality,
              foodGroupId = configId,
              productIdList = allProductIds,
              lockIconActive = false,
              unlockText = "",
              petNeededIconActive = _productsTpl:getIsNeedPet(defaultProductTpl),
              itemName = _productsMultiQualityTpl:getName(configId),
              buildingId = buildingId,
              tabId = tabId,
              isLock = false,
              foodType = foodType,
              defaultCommonItemId = defaultCommonItemId,
              commonIcon = commonIcon
            })
          end
        end
      end
    end
    ::lbl_152::
  end
end

function this:getProductDataListForPageProductByProductConfigDataList(productConfigDataList)
  local targetProductConfigDataList = {}
  for _, productConfigData in ipairs(productConfigDataList) do
    local ableToShow, isComplete = self:checkAbleToShow(productConfigData, false)
    if ableToShow then
      productConfigData.isLock = not isComplete
      local tabId = productConfigData.tabId
      if tabId == L_Const.FoodProductConst.recent then
        local isRecentProduct = self:checkIsRecentProduct(productConfigData)
        if not isRecentProduct then
          goto lbl_30
        end
      end
      table.insert(targetProductConfigDataList, productConfigData)
    end
    ::lbl_30::
  end
  for _, productConfigData in ipairs(targetProductConfigDataList) do
    if not productConfigData.isFood then
      self:setDynamicData2SingleQualityProductConfigData(productConfigData)
    else
      self:setDynamicData2MultiQualityProductConfigData(productConfigData)
    end
    productConfigData.isGray = productConfigData.isGray or productConfigData.isLock
  end
  self:sortProductDataListForPageProduct(targetProductConfigDataList)
  local productDataList = targetProductConfigDataList
  return productDataList
end

function this:getConditionTechTreeId(productId)
  return getCsHomeStore().ProductModule:GetConditionTechTreeId(productId)
end

function this:checkIsUnlockConditionComplete(productConfigData)
  local productId
  if not productConfigData.isFood then
    productId = productConfigData.id
  else
    if productConfigData.productIdList == nil then
      C_MJLog.LogError(string.format("products_multi_quality没有对应配置, foodGroupId: %d", productConfigData.id))
      return false
    end
    productId = productConfigData.productIdList[1]
  end
  local productsTpl = _productsTpl:getTplById(productId)
  if productsTpl == nil then
    C_MJLog.LogError(string.format("productId:%d 没配置", productId))
    return false
  end
  local condition = _productsTpl:getUnlockCondition(productsTpl)
  local isComplete, _ = L_ConditionManager:isComplete(condition)
  return isComplete
end

function this:checkAbleToShow(productConfigData, isQuickProduct)
  local isComplete = false
  if isQuickProduct then
    isComplete = L_ConditionManager:isComplete(productConfigData.unlockCondition)
  else
    isComplete = self:checkIsUnlockConditionComplete(productConfigData)
  end
  local isUnlockable = false
  if not productConfigData.isFood then
    isUnlockable = CS.Lens.Gameplay.UI.TechnologyStore.GetStore():IsProductUnlockable(productConfigData.productId)
  else
    isUnlockable = CS.Lens.Gameplay.UI.TechnologyStore.GetStore():IsProductUnlockable(productConfigData.productIdList[1])
  end
  local show = isComplete or isUnlockable
  if show then
    local productId
    if isQuickProduct then
      productId = productConfigData.productId
    elseif not productConfigData.isFood then
      productId = productConfigData.id
    else
      productId = productConfigData.productIdList[1]
    end
    local isHadMax, canProductMaxNum = self:getIsExistMaxProductLimitById(productId)
    if isHadMax and canProductMaxNum <= 0 then
      local productTpl = _productsTpl:getTplById(productId)
      local rewardList = productTpl and _productsTpl:getRewardId(productTpl)
      local reward = rewardList and L_DataUtil.parseRewardConfigItem(rewardList[1])
      if reward and reward.itemType == L_Const.resType.commonItem then
        show = false
      end
    end
  end
  return show, isComplete
end

function this:checkIsRecentProduct(productConfigData)
  local buildingId = productConfigData.buildingId
  local homeBuildingTpl = _homeBuildingTpl:getTplById(buildingId)
  local groupId = _homeBuildingTpl:getGroupId(homeBuildingTpl)
  local buildingGuid = AzurWorld.HomeMgr:GetHomeStore():GetMaxLvBuildIdByGroup(groupId)
  local productList = getCsHomeStore():GetRecentProductData(buildingGuid)
  if not productList then
    return false
  end
  if not productConfigData.isFood then
    local productId = productConfigData.id
    for i = 0, productList.Count - 1 do
      if productId == productList[i] then
        return true
      end
    end
  else
    local productIdList = productConfigData.productIdList
    for i = 0, productList.Count - 1 do
      if table.containsValue(productIdList, productList[i]) then
        return true
      end
    end
  end
  return false
end

function this:setDynamicData2SingleQualityProductConfigData(productConfigData)
  local productId = productConfigData.id
  local productsTpl = _productsTpl:getTplById(productId)
  local reward = _productsTpl:getRewardId(productsTpl)
  local itemData = L_DataUtil.parseRewardConfigItem(reward[1])
  local isHomeBuildingNumOverLimit = false
  if itemData.itemType == L_Const.resType.homeBuilding then
    local tplBuilding = _homeBuildingTpl:getTplById(itemData.itemId)
    local itemGroupId = _homeBuildingTpl:getGroupId(tplBuilding)
    local limitCnt = L_HomeStore:getBuildingLimitCount(itemGroupId)
    local count = L_HomeStore:getCurNumByBuildingGroupId(itemGroupId)
    if limitCnt then
      isHomeBuildingNumOverLimit = limitCnt <= count
    end
  end
  local isHasMountSaddle = false
  if itemData.itemType == L_Const.resType.mountSaddle then
    isHasMountSaddle = AzurWorld.mountMgr:GetIdMountSaddleUnlock(itemData.itemId) == true
  end
  local isOtherTypeProductNumOverLimit = false
  local isHadMax, canProductMaxNum = L_ProductManager:getIsExistMaxProductLimitById(productId)
  if isHadMax and canProductMaxNum <= 0 then
    isOtherTypeProductNumOverLimit = true
  end
  local isAllMaterialEnough = true
  local material = _productsTpl:getMaterial(productsTpl)
  if material ~= nil and not table.isEmpty(material) and not self:isMaterialEnough(material) then
    isAllMaterialEnough = false
  end
  local materialSelectList = _productsTpl:getMaterialSelectList(productsTpl)
  if materialSelectList ~= nil and not table.isEmpty(materialSelectList) then
    for _, materialGroupId in ipairs(materialSelectList) do
      local isCurGridMaterialEnough = false
      local groupData = table.clone(_productsMaterialGroupTpl:getGroupDataByMaterialGroupId(materialGroupId))
      for _, v in ipairs(groupData) do
        local needNum = v.itemNum
        local curNum = L_ItemTplManager:getItemNum(v.itemType, v.itemId)
        if needNum <= curNum then
          isCurGridMaterialEnough = true
          break
        end
      end
      if not isCurGridMaterialEnough then
        isAllMaterialEnough = false
        break
      end
    end
  end
  productConfigData.overLimit = isHomeBuildingNumOverLimit
  productConfigData.isGray = not isAllMaterialEnough or isHomeBuildingNumOverLimit or isHasMountSaddle or isOtherTypeProductNumOverLimit
end

function this:GetProductGrayState(productId)
  return getCsHomeStore().ProductModule:GetProductGrayState(productId)
end

function this:setDynamicData2MultiQualityProductConfigData(productConfigData)
  local foodGroupId = productConfigData.foodGroupId
  local isFoodMaterialEnough = self:isFoodMaterialEnough(foodGroupId)
  productConfigData.isGray = not isFoodMaterialEnough
end

function this:sortProductDataListForPageProduct(productConfigDataList)
  table.sort(productConfigDataList, function(a, b)
    if a.isLock ~= b.isLock then
      return not a.isLock
    end
    if a.isGray ~= b.isGray then
      return not a.isGray
    end
    if not a.isFood and not b.isFood then
      return self:singleProductDataSortFunc(a, b)
    elseif not a.isFood and b.isFood then
      return true
    elseif a.isFood and not b.isFood then
      return false
    elseif a.isFood and b.isFood then
      return self:multiProductDataSortFunc(a, b)
    end
  end)
  self:specialSortProductDatas(productConfigDataList)
end

function this:singleProductDataSortFunc(a, b)
  if a.quality ~= b.quality then
    return a.quality < b.quality
  elseif a.overLimit ~= b.overLimit then
    return not a.overLimit
  elseif a.lockIconActive ~= b.lockIconActive then
    return not a.lockIconActive
  else
    return a.id < b.id
  end
end

function this:multiProductDataSortFunc(a, b)
  if a.quality ~= b.quality then
    return a.quality < b.quality
  elseif a.lockIconActive ~= b.lockIconActive then
    return not a.lockIconActive
  else
    return a.id < b.id
  end
end

function this:specialSortProductDatas(targetProductDatas)
  local frontList = {}
  local endList = {}
  for _, targetProductData in ipairs(targetProductDatas) do
    if targetProductData.itemData and targetProductData.itemData.itemType then
      local targetProductItemType = targetProductData.itemData.itemType
      local funcName = ProductItemType2InsertEndCheckFuncName[targetProductItemType]
      local isNeedInsertEnd = false
      if funcName then
        isNeedInsertEnd = self[funcName](self, targetProductData)
      end
      if isNeedInsertEnd == false then
        table.insert(frontList, targetProductData)
      else
        table.insert(endList, targetProductData)
      end
    else
      table.insert(frontList, targetProductData)
    end
  end
  if #endList == 0 then
    return
  end
  for i = #targetProductDatas, 1, -1 do
    targetProductDatas[i] = nil
  end
  for _, productData in ipairs(frontList) do
    table.insert(targetProductDatas, productData)
  end
  for _, productData in ipairs(endList) do
    table.insert(targetProductDatas, productData)
  end
end

function this:isAccessoryMaterialEnough(productId)
  return getCsHomeStore().ProductModule:IsAccessoryMaterialEnough(productId)
end

function this:isMaterialEnough(material)
  for k, v in ipairs(material) do
    local itemType = v[1]
    local itemId = v[2]
    local itemNum = L_ItemTplManager:getItemNum(itemType, itemId)
    if itemNum < v[3] then
      return false
    end
  end
  return true
end

function this:isFoodMaterialEnough(configId)
  return getCsHomeStore().ProductModule:IsFoodMaterialEnough(configId)
end

function this:calculateFoodGrade(configId, selectedGrades)
  local calcMats = _productsMultiQualityTpl:getCalculateNeedMaterial(configId)
  if not calcMats or table.isEmpty(calcMats) then
    return 0, 0
  end
  local totalGradeWeight = 0
  local totalCount = 0
  for i, material in ipairs(calcMats) do
    local needCount = material[2]
    local grade = selectedGrades[i] or 0
    totalGradeWeight = totalGradeWeight + grade * needCount
    totalCount = totalCount + needCount
  end
  if totalCount == 0 then
    return 0, 0
  end
  local exactGrade = totalGradeWeight / totalCount
  local baseGrade = math.floor(exactGrade)
  local fraction = exactGrade - baseGrade
  return baseGrade, fraction
end

function this:getLimitForBuildingItem(productId)
  local count, limitCnt = getCsHomeStore().ProductModule:GetLimitForBuildingItem(productId)
  return count, limitCnt
end

function this:preloadAllProductConfigDataForBuildingByCurHomeBuildingIdList()
  getCsHomeStore().ProductModule:PreloadAllProductConfigDataForBuildingByCurHomeBuildingIdList()
  return
end

function this:preloadAllProductConfigForBuilding(buildingId)
  getCsHomeStore().ProductModule:PreloadAllProductConfigForBuilding(buildingId)
  return
end

function this:getIsHomeWorkBuildingNeedPet(buildingGuid)
  return getCsHomeStore().ProductModule:GetIsHomeWorkBuildingNeedPet(buildingGuid)
end

function this:preloadQuickProductConfigData()
  if self.cachedQuickProductConfigDataList ~= nil and not table.isEmpty(self.cachedQuickProductConfigDataList) then
    return
  end
  local configList = _productsTpl:getConfig()
  local dataList = {}
  for _, value in pairs(configList) do
    if value.isQuickProduct then
      local productId = value.id
      local rewardInfo = value.rewardId[1]
      local rewardItemType = rewardInfo[1]
      local rewardItemId = rewardInfo[2]
      local itemConfig = L_ItemTplManager:getItemConfig(rewardItemType, rewardItemId)
      local productsTpl = _productsTpl:getTplById(productId)
      local unlockCondition = value.unlockCondition
      local item = {
        productId = productId,
        itemId = rewardItemId,
        itemType = rewardItemType,
        unlockCondition = unlockCondition
      }
      table.insert(dataList, item)
    end
  end
  self.cachedQuickProductConfigDataList = dataList
end

function this:getQuickProductDataList()
  local quickProductDataList = {}
  self:preloadQuickProductConfigData()
  local quickProductConfigDataList = L_CommonUtil.deepClone(self.cachedQuickProductConfigDataList)
  for _, quickProductConfigData in pairs(quickProductConfigDataList) do
    local show, isComplete = self:checkAbleToShow(quickProductConfigData, true)
    if show then
      quickProductConfigData.isLock = not isComplete
      table.insert(quickProductDataList, quickProductConfigData)
    end
  end
  for _, quickProductData in pairs(quickProductDataList) do
    local productId = quickProductData.productId
    local productsTpl = _productsTpl:getTplById(productId)
    local maxProductCount = self:onGetMaxCountFastProduct(productId)
    if maxProductCount == 0 then
      local productTpl = _productsTpl:getTplById(productId)
      local isHadMax, maxNum = _productsTpl:getMaxProductNum(productTpl)
      if isHadMax then
        maxProductCount = maxNum
      end
    end
    quickProductData.maxCount = maxProductCount
    local hadNum = L_ProductManager:onGetAllFastProductCount(productId, false)
    local material = _productsTpl:getMaterial(productsTpl)
    local isMaterialEnough = self:isMaterialEnough(material)
    quickProductData.isGray = not isMaterialEnough or 0 < maxProductCount and maxProductCount <= hadNum or quickProductData.isLock
  end
  table.sort(quickProductDataList, function(a, b)
    if a.isLock ~= b.isLock then
      return not a.isLock
    end
    if a.isGray ~= b.isGray then
      return not a.isGray
    end
    return a.productId < b.productId
  end)
  return quickProductDataList
end

function this:onGetHomeBuildFunctionType(buildGroupType)
  local type = L_HomeConst.HomeBuildFunctionType.PRODUCT
  if buildGroupType == L_HomeConst.HomeBuildGroupType.TABLE_CUISINE or buildGroupType == L_HomeConst.HomeBuildGroupType.SHOP_CUISINE then
    type = L_HomeConst.HomeBuildFunctionType.CUISINE
  elseif buildGroupType == L_HomeConst.HomeBuildGroupType.TABLE_WEAPON_STATION or buildGroupType == L_HomeConst.HomeBuildGroupType.TABLE_ARMOR or buildGroupType == L_HomeConst.HomeBuildGroupType.SHOP_FORGE or buildGroupType == L_HomeConst.HomeBuildGroupType.SHOP_ARMOR then
    type = L_HomeConst.HomeBuildFunctionType.EQUIP
  end
  return type
end

function this:onIsHadIdleQueueWithFastProduct()
  return getCsHomeStore().ProductModule:OnIsHadIdleQueueWithFastProduct()
end

function this:onShowAllFastProductRewards(isForce)
  getCsHomeStore().ProductModule:OnShowAllFastProductRewards(isForce)
  return
end

function this:onHadInFastProduct(productId)
  return getCsHomeStore().ProductModule:OnHadInFastProduct(productId)
end

function this:onGetMaxCountFastProduct(productId)
  return getCsHomeStore().ProductModule:OnGetMaxCountFastProduct(productId)
end

function this:onGetInFastProductCount(productId)
  return getCsHomeStore().ProductModule:OnGetInFastProductCount(productId)
end

function this:onGetAllFastProductCount(productId, inProduct)
  return getCsHomeStore().ProductModule:OnGetAllFastProductCount(productId, inProduct)
end

function this:playProductHarvestVoice(reward)
  if reward and not table.isEmpty(reward.rewards) then
    local rewards = reward.rewards
    local itemType
    for i, v in pairs(rewards) do
      itemType = v.itemtype
      break
    end
    if itemType then
      local voiceKey = ""
      local voiceIndex = 0
      if itemType == L_Const.resType.homeBuilding then
        voiceKey = "Home_ProductionDoneBuilding"
      elseif itemType == L_Const.resType.accessory then
        voiceKey = "Home_ProductionDoneEquipment"
      elseif itemType == L_Const.resType.commonItem then
        local quality = 0
        for i, v in pairs(rewards) do
          local itemId = v.itemid
          local tpl = _commonItemTpl:getTplById(itemId)
          local type = _commonItemTpl:getType(tpl)
          if type ~= L_BagConst.bagItemType.food then
            voiceKey = "Home_ProductionDoneBuilding"
            break
          end
          voiceKey = "Home_ProductionDoneFood"
          quality = _productsMultiQualityTpl:getConfigIdByCommonItemId(itemId) and _commonItemTpl:getItemGrade(tpl) or 0
        end
        if voiceKey == "Home_ProductionDoneFood" then
          local voiceTpl = _SystemVoiceUnitruleTpl:getTplByKey(voiceKey)
          for i, v in pairs(_SystemVoiceUnitruleTpl:getEventParameters(voiceTpl)) do
            if v == quality then
              voiceIndex = i - 1
              break
            end
          end
        end
      end
      if not string.isEmpty(voiceKey) then
        C_AliveVoiceManager.PlayEntityVoice(voiceKey, true, voiceIndex)
      end
    end
  end
end

function this:checkIsNeedInsertEndSaddleType(saddleTypeProductData)
  local itemId = saddleTypeProductData.itemData.itemId
  local isHas = AzurWorld.mountMgr:GetIdMountSaddleUnlock(itemId)
  return isHas
end

function this:checkElementCurrencyExceed(buildingGuid)
  return getCsHomeStore().ProductModule:CheckElementCurrencyExceed(buildingGuid)
end

function this:getProductSatietyScore(productId)
  return getCsHomeStore().ProductModule:GetProductSatietyScore(productId)
end

return this
