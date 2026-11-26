local this = class("modulePetAttrUp", G_UIModuleBase)
local _petTpl = L_GameTpl:getPetTpl()
local _petStarSoulTpl = L_GameTpl:getPetStarSoulTpl()
local _battleInfoTpl = L_GameTpl:getBattleInfoTpl()

function this.bind()
  return {
    attrList = {
      moduleName = "pages/Pet/cellPetAttrUpItem"
    }
  }
end

function this:setShowPetGuid(petGuid)
  self.petGuid = petGuid
end

function this:refreshUI(tpl, isMaxLv)
  if not tpl or not self.petGuid then
    return
  end
  local pet = L_PetStore:getPetItem(self.petGuid)
  local property
  if not math.isEmpty(pet.hero_id) then
    property = L_PetStore:getPetProperty(pet, nil, nil, nil)
  else
    property = L_PetStore:getPetOriginalProperty(pet, nil, nil, false)
  end
  if not pet or not property then
    return
  end
  local cellAttrs = {}
  if isMaxLv then
    cellAttrs = self:buildMaxAttrData(pet, property)
  else
    cellAttrs = self:buildAddAttrData(tpl, property)
  end
  self.bind.attrList:clear()
  self.bind.attrList:insert_array(cellAttrs)
end

function this:buildAddAttrData(tpl, property)
  local attrs = _petStarSoulTpl:getUpgradeAttr(tpl)
  if not attrs or table.isEmpty(attrs) then
    return {}
  end
  local cellAttrs = {}
  for attrId, addVal in pairs(attrs) do
    local btTpl = _battleInfoTpl:getTplById(attrId)
    if btTpl then
      local queryId = _battleInfoTpl:getGroupId(btTpl) or attrId
      local curVal = L_PetStore:getPetAttFinalValue(property, queryId, self.petGuid)
      table.insert(cellAttrs, {
        attrIcon = _battleInfoTpl:getIcon(btTpl),
        name = _battleInfoTpl:getName(btTpl),
        value = _battleInfoTpl:getShowTxtComma(attrId, curVal),
        nextVal = string.concat("+", _battleInfoTpl:getShowTxtComma(attrId, addVal)),
        color_bg = C_Color(1, 1, 1, #cellAttrs % 2 == 0 and 0.7 or 0.3),
        active_arrow = false
      })
    end
  end
  return cellAttrs
end

function this:buildMaxAttrData(pet, property)
  local petTpl = _petTpl:getTplById(pet.petId)
  local templateId = _petTpl:getStarsoulId(petTpl)
  local attrs = _petStarSoulTpl:getUpgradeCumulativeAttr(templateId, pet.stage, pet.node)
  if not attrs or table.isEmpty(attrs) then
    return {}
  end
  local cellAttrs = {}
  for attrId, addVal in pairs(attrs) do
    local btTpl = _battleInfoTpl:getTplById(attrId)
    if btTpl then
      local queryId = _battleInfoTpl:getGroupId(btTpl) or attrId
      local curVal = L_PetStore:getPetAttFinalValue(property, queryId, self.petGuid)
      table.insert(cellAttrs, {
        attrIcon = _battleInfoTpl:getIcon(btTpl),
        name = _battleInfoTpl:getName(btTpl),
        value = _battleInfoTpl:getShowTxtComma(attrId, curVal - addVal),
        nextVal = _battleInfoTpl:getShowTxtComma(attrId, curVal),
        color_bg = C_Color(1, 1, 1, #cellAttrs % 2 == 0 and 0.7 or 0.3),
        active_arrow = true
      })
    end
  end
  return cellAttrs
end

function this:playStarUpEffect()
  self.bindComponents.animation:Play("anim_modulePetAttrUp_starup")
end

function this:close()
  L_TimerManager:clearTimer(self)
end

function this:playAttrOutAnim()
  for i = 1, #self.bind.attrList do
    local cell = self.bind.attrList:getItemCls(i)
    if cell and cell.gameObject and cell.gameObject.activeSelf then
      cell:playAnimOut()
    end
  end
end

function this:playAttrInAnim()
  local count = #self.bind.attrList
  if count == 0 then
    return
  end
  local index = 0
  
  local function playNext()
    index = index + 1
    local cell = self.bind.attrList:getItemCls(index)
    if cell and cell.gameObject and cell.gameObject.activeSelf then
      cell:playAnimIn()
    end
  end
  
  playNext()
  if 1 < count then
    L_TimerManager:newOrResetTimer(self, "attrIn", playNext, 0.033, count - 1)
  end
end

return this
