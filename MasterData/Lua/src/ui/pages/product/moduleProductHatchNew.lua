local this = class("moduleProductHatchNew", G_UIModuleBase)
local columnNum = 4
local minLineNum = L_DeviceTpl:getIsPc() and 8 or 7

function this.bind()
  return {
    grid_petEgg = {
      moduleName = "pages/pet/cellPetEggItem"
    },
    active_gridEmpty = false
  }
end

function this.methods()
  return {}
end

function this:open()
  function self._refreshView(guidDict)
    if not self._guid then
      return
    end
    if guidDict and not guidDict[self._guid] then
      return
    end
    self:refreshList()
  end
  
  L_HomeStore:listenCallFunc(L_HomeStore.event.syncWorldMapHomeItem, self._refreshView)
  L_ProductStore:listenCallFunc(L_ProductStore.event.refreshHomeProduct, self._refreshView)
end

function this:close()
  L_HomeStore:unListenCallFunc(L_HomeStore.event.syncWorldMapHomeItem, self._refreshView)
  L_ProductStore:unListenCallFunc(L_ProductStore.event.refreshHomeProduct, self._refreshView)
end

function this:initModule(buildGuid)
  self._guid = buildGuid
  self:refreshList()
end

function this:refreshList()
  local petEggsList = self:getSortPetEggList()
  if #petEggsList <= 0 then
    self.bind.active_gridEmpty = true
    self.bind.grid_petEgg:clear()
    self:onSelectEgg(0)
    return
  end
  if #petEggsList == self._lastNum then
    for i, module in ipairs(self.modules.grid_petEgg) do
      module:refreshView(module.guid, self._guid)
    end
    return
  end
  self._lastNum = #petEggsList
  local lineNum = math.max(minLineNum, math.ceil(#petEggsList / columnNum))
  self.bindComponents.produceTargetList.disableScroll = lineNum <= minLineNum
  local dataListCount = lineNum * columnNum
  if #self.modules.grid_petEgg ~= dataListCount then
    self.bind.grid_petEgg:clear()
    self.bind.grid_petEgg:insert_array(L_DataUtil.getEmptyModuleDatas(dataListCount))
  end
  for i, module in ipairs(self.modules.grid_petEgg) do
    module:refreshView(petEggsList[i] and petEggsList[i].guid, self._guid)
  end
  self:onSelectEgg(0)
end

function this:onSelectEgg(guid)
  self._selectedGuid = guid
  for i, module in ipairs(self.modules.grid_petEgg) do
    module:setSelect(guid == module.guid)
  end
  self.parent:onSelectId(guid)
end

function this:_setStars(num)
  if not self.isBind then
    return
  end
  local stars = {}
  for i = 1, num do
    table.insert(stars, {})
  end
  self.bind.list_star:clear()
  self.bind.list_star:insert_array(stars)
end

function this:getSortPetEggList()
  local petEggsDic = L_PetStore:getPetEggList()
  local petEggsList = {}
  for _, v in pairs(petEggsDic) do
    if self:checkPetEggShow(v.guid) then
      table.insert(petEggsList, v)
    end
  end
  table.sort(petEggsList, function(a, b)
    local productGuidA = L_ProductManager:getProductGuidBySpecialGuid(self._guid, a.guid)
    local stateA = L_ProductManager:getProductState(self._guid, productGuidA)
    local productGuidB = L_ProductManager:getProductGuidBySpecialGuid(self._guid, b.guid)
    local stateB = L_ProductManager:getProductState(self._guid, productGuidB)
    local eggHatchTimeA = L_PetStore:getEggIncubationTime(a.configId)
    local eggHatchTimeB = L_PetStore:getEggIncubationTime(b.configId)
    local weightA = stateA * 10000000 - eggHatchTimeA * 100 - L_PetStore:getEggElementId(a.configId)
    local weightB = stateB * 10000000 - eggHatchTimeB * 100 - L_PetStore:getEggElementId(b.configId)
    if weightA == weightB then
      return a.guid < b.guid
    end
    return weightA > weightB
  end)
  return petEggsList
end

function this:checkPetEggShow(eggUid)
  local eggInfo = L_PetStore:getPetEggItem(eggUid)
  if eggInfo and eggInfo.hatch_state == 0 then
    return true
  end
  return false
end

return this
