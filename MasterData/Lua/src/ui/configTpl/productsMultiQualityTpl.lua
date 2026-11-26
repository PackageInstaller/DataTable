local this = class("productsMultiQualityTpl")
local _foodMaterialTpl = L_GameTpl:getFoodMaterialGroupTpl()
local _productsTpl = L_GameTpl:getProductsTpl()

function this:init(config)
  self.data = config
  self._gradeToProductId = {}
  self._allProductIds = {}
  self._productId2ConfigId = {}
  self._commonItemId2ConfigId = {}
  self._configId2CommonItemIds = {}
  for configId, rowData in pairs(config) do
    local gradeMap = {}
    local allPids = {}
    local commonItemIds = {}
    if rowData.productId then
      for _, pair in ipairs(rowData.productId) do
        local grade = pair[1]
        local pid = pair[2]
        gradeMap[grade] = pid
        table.insert(allPids, pid)
        self._productId2ConfigId[pid] = configId
        local productsTpl = _productsTpl:getTplById(pid)
        if productsTpl then
          local reward = _productsTpl:getRewardId(productsTpl)
          if reward and reward[1] then
            local commonItemId = reward[1][2]
            if commonItemId then
              self._commonItemId2ConfigId[commonItemId] = configId
              table.insert(commonItemIds, commonItemId)
            end
          end
        end
      end
    end
    self._gradeToProductId[configId] = gradeMap
    self._allProductIds[configId] = allPids
    self._configId2CommonItemIds[configId] = commonItemIds
  end
end

function this:tryGetRowDataByConfigId(configId)
  if self.data[configId] then
    return self.data[configId]
  else
    errorf(string.format("productsMultiQualityTpl 没有该配置id:%d", configId))
    return {}
  end
end

function this:containsConfigId(configId)
  if self.data[configId] then
    return true
  else
    return false
  end
end

function this:getName(configId)
  local rowData = self:tryGetRowDataByConfigId(configId)
  return rowData.name
end

function this:getDefaultProductId(configId)
  local allPids = self._allProductIds[configId]
  if allPids and allPids[1] then
    return allPids[1]
  end
  return nil
end

function this:getProductIdByGrade(configId, grade)
  local gradeMap = self._gradeToProductId[configId]
  if gradeMap then
    return gradeMap[grade]
  end
  return nil
end

function this:getGradeToProductIdMap(configId)
  return self._gradeToProductId[configId]
end

function this:getAllProductIds(configId)
  return self._allProductIds[configId]
end

function this:getConfigIdByProductId(productId)
  return self._productId2ConfigId[productId]
end

function this:containsProductId(productId)
  return self._productId2ConfigId[productId] ~= nil
end

function this:getConfigIdByCommonItemId(commonItemId)
  return self._commonItemId2ConfigId[commonItemId]
end

function this:getCommonItemIdsByConfigId(configId)
  return self._configId2CommonItemIds[configId]
end

function this:getCalculateNeedMaterial(configId)
  local rowData = self:tryGetRowDataByConfigId(configId)
  return rowData.calculateNeedMaterial
end

function this:getUncalculateNeedMaterial(configId)
  local rowData = self:tryGetRowDataByConfigId(configId)
  return rowData.uncalculateNeedMaterial
end

function this:getAllNeedMaterial(configId)
  local calcMats = self:getCalculateNeedMaterial(configId)
  local uncalcMats = self:getUncalculateNeedMaterial(configId)
  local result = {}
  if calcMats then
    for _, mat in ipairs(calcMats) do
      table.insert(result, mat)
    end
  end
  if uncalcMats then
    for _, mat in ipairs(uncalcMats) do
      table.insert(result, mat)
    end
  end
  return result
end

function this:getNeedMaterialByConfigId(configId)
  return self:getAllNeedMaterial(configId)
end

function this:getNeedMaterialByProductId(productId, selectGrades)
  local configId = self._productId2ConfigId[productId]
  if not configId then
    return
  end
  local calcMats = self:getCalculateNeedMaterial(configId) or {}
  local uncalcMats = self:getUncalculateNeedMaterial(configId) or {}
  selectGrades = selectGrades or {}
  local materials = {}
  for i, material in ipairs(calcMats) do
    local materialGroupId = material[1]
    local needCount = material[2]
    local grade = selectGrades[i] or 1
    local itemId = _foodMaterialTpl:getItemId(materialGroupId, grade)
    if itemId then
      table.insert(materials, {
        item_id = itemId,
        item_num = needCount,
        item_type = L_Const.resType.commonItem
      })
    end
  end
  for _, material in ipairs(uncalcMats) do
    local materialGroupId = material[1]
    local needCount = material[2]
    local itemId = _foodMaterialTpl:getItemId(materialGroupId, 1)
    if not itemId then
      local groupItems = _foodMaterialTpl:getGroupItemIds(materialGroupId)
      if groupItems then
        for _, id in pairs(groupItems) do
          itemId = id
          break
        end
      end
    end
    if itemId then
      table.insert(materials, {
        item_id = itemId,
        item_num = needCount,
        item_type = L_Const.resType.commonItem
      })
    end
  end
  return materials
end

function this:getCanDoMaxNum(configId, rarityList)
  local materials = self:getAllNeedMaterial(configId)
  if not materials or table.isEmpty(materials) then
    return 0
  end
  local _foodMaterialGroupTpl = L_GameTpl:getFoodMaterialGroupTpl()
  local canNum = L_Const.maxInt
  for i, material in ipairs(materials) do
    local materialGroupId = material[1]
    local needCount = material[2]
    local ra = rarityList and rarityList[i] or 1
    local itemId = _foodMaterialGroupTpl:getItemId(materialGroupId, ra)
    if itemId then
      local haveNum = C_BagMgr:getItemNumByItemId(itemId)
      canNum = math.min(canNum, math.floor(haveNum / needCount))
    end
  end
  return canNum
end

function this:getProductGroupByConfigId(configId)
  errorf("productsMultiQualityTpl:getProductGroupByConfigId is deprecated, productGroup field no longer exists")
  return 0
end

function this:getProductIdByConfigId(configId)
  return self:getDefaultProductId(configId)
end

function this:getProductRarityByConfigId(configId)
  errorf("productsMultiQualityTpl:getProductRarityByConfigId is deprecated, productRarity field no longer exists")
  return 0
end

function this:getProductIdListByFoodGroupId(foodGroupId)
  errorf(string.format("productsMultiQualityTpl:getProductIdListByFoodGroupId is deprecated, use getAllProductIds instead. foodGroupId:%d", foodGroupId))
  return nil
end

function this:getItemIdListByFoodGroupId(foodGroupId)
  errorf(string.format("productsMultiQualityTpl:getItemIdListByFoodGroupId is deprecated, foodGroupId concept removed. foodGroupId:%d", foodGroupId))
  return nil
end

function this:getCanDoTpl(groupId, rarityList)
  errorf("productsMultiQualityTpl:getCanDoTpl is deprecated, use calculateFoodGrade in productManager instead")
  return nil
end

return this
