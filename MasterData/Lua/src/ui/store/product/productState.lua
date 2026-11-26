local this = {}

local function getCSharpModule()
  return AzurWorld.HomeMgr:GetHomeStore().ProductModule
end

function this:init()
  this.super.init(self)
  self.csHomeStoreProductData = nil
  self.productHadNumRecordList = nil
  self.cacheAccessorySelectedUid = {}
  self.cacheViewIndex2groupDataIndex = {}
end

function this:getHomeProductMap()
  return getCSharpModule():GetHomeProductMap()
end

function this:getFastProductMap()
  return getCSharpModule():GetFastProductMap()
end

function this:getFastProductRewards()
  return getCSharpModule():GetFastProductRewards()
end

function this:clearFastProductRewards()
  getCSharpModule():ClearFastProductRewards()
end

function this:getHadProductRecordNumById(productId)
  return getCSharpModule():GetHadProductRecordNumById(productId)
end

function this:setHadProductRecordNumList(dateList)
  local isMaxLimitDirty = getCSharpModule():SetHadProductRecordNumList(dateList)
  if isMaxLimitDirty then
    L_ProductStore:call(L_ProductStore.event.refreshMaxLimitProductFormulaInfo)
  end
end

function this:checkProductCurrencyNumExceed(productIdList, finishNumList)
  return getCSharpModule():CheckProductCurrencyNumExceed(productIdList, finishNumList)
end

return this
