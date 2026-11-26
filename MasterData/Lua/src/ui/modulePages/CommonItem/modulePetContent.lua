local this = class("modulePetContent", G_UIModuleBase)
local _petTpl = L_GameTpl:getPetTpl()
local _petCustomizedTpl = L_GameTpl:getPetCustomizedTpl()
local _petTalentTpl = L_GameTpl:getPetTalentTpl()
local _elementTypeTpl = L_GameTpl:getElementTypeTpl()
local _petLearingEnumTpl = L_GameTpl:getPetLearingEnumTpl()
local _petLearningAblityTpl = L_GameTpl:getPetLearningAblityTpl()
local _petDnaTpl = L_GameTpl:getDnaTpl()

function this.bind()
  return {
    img_petIcon = "",
    active_petElement = false,
    active_petElementSingle = false,
    active_petElementDual = false,
    img_petElementSingle = "",
    img_petElementMain = "",
    img_petElementSub = "",
    active_petCrown = false,
    img_petCrown = "",
    modulePetFlashEft = {
      moduleName = "pages/pet/modulePetFlashEft"
    },
    active_petStarColor = false
  }
end

function this.methods()
  return {}
end

function this:open()
end

function this:close()
end

function this:refreshView(data)
  self.bind.img_petIcon = data.icon
  if not data.itemType then
    return
  end
  local petConfigId = data.petConfigId or data.itemId
  local isSpecial = 0
  local isStarColor = false
  local isFlash = false
  if data.itemType == L_Const.resType.petCustomized then
    local cTpl = _petCustomizedTpl:getTplById(data.itemId)
    if cTpl then
      isSpecial, isStarColor, isFlash = L_PetStore:resolvePetCustomizedVariant(data.itemId)
    end
  end
  if 0 < isSpecial then
    local petTpl = _petTpl:getTplById(petConfigId)
    if petTpl then
      self.bind.img_petIcon = _petTpl:getPetIcon(petTpl, isSpecial)
    end
  end
  if self.modules and self.modules.modulePetFlashEft then
    self.modules.modulePetFlashEft:setModulePetHasFlashEft(isFlash)
  end
  self.bind.active_petStarColor = isStarColor ~= 0
  self:_setPetElement(petConfigId)
  if data.itemType == L_Const.resType.petCustomized then
    self:_setPetCrown(data.itemId)
  else
    self.bind.active_petCrown = false
  end
  self._petConfigId = petConfigId
  self._isSpecial = isSpecial
  self._isStarColor = isStarColor
  self._isFlash = isFlash
end

function this:_setPetElement(petConfigId)
  local petTpl = _petTpl:getTplById(petConfigId)
  if not petTpl then
    self.bind.active_petElement = false
    return
  end
  local element = _petTpl:getElement(petTpl)
  if not element or #element == 0 then
    self.bind.active_petElement = false
    return
  end
  self.bind.active_petElement = true
  local mainId = element[1]
  local subId = element[2]
  local mainTpl = _elementTypeTpl:getTplById(mainId)
  if subId and 0 < subId then
    local subTpl = _elementTypeTpl:getTplById(subId)
    self.bind.active_petElementSingle = false
    self.bind.active_petElementDual = true
    self.bind.img_petElementMain = _elementTypeTpl:getElementIcon(mainTpl, L_Const.elementIconType.main)
    self.bind.img_petElementSub = _elementTypeTpl:getElementIcon(subTpl, L_Const.elementIconType.sub)
  else
    self.bind.active_petElementSingle = true
    self.bind.active_petElementDual = false
    self.bind.img_petElementSingle = _elementTypeTpl:getElementIcon(mainTpl, L_Const.elementIconType.single)
  end
end

function this:_setPetCrown(petCustomizedId)
  local cTpl = _petCustomizedTpl:getTplById(petCustomizedId)
  if not cTpl then
    self.bind.active_petCrown = false
    return
  end
  local petAttr = _petCustomizedTpl:getPetAttr(cTpl)
  if not petAttr or #petAttr == 0 then
    self.bind.active_petCrown = false
    return
  end
  local comprehension = {}
  for _, entry in ipairs(petAttr) do
    local attrId = entry[1]
    local level = entry[2] or 0
    if 9 < level then
      local enumData = _petLearingEnumTpl:getTplByEnumId(attrId)
      if enumData then
        local rangeList = _petLearningAblityTpl:getTplByEnumId(_petLearingEnumTpl:getId(enumData))
        local mapped = 0
        for _, row in pairs(rangeList or {}) do
          local range = row.range or row.Range
          if range and level <= range[2] and level > range[1] then
            mapped = row.type or row.Type or 0
            break
          end
        end
        table.insert(comprehension, {attr_id = attrId, level = mapped})
      else
        table.insert(comprehension, {attr_id = attrId, level = level})
      end
    else
      table.insert(comprehension, {attr_id = attrId, level = level})
    end
  end
  local petConfigId = _petCustomizedTpl:getPetId(cTpl)
  local mockPetData = {id = petConfigId, comprehension = comprehension}
  local totalIV = L_PetStore:getPetSixDimPotentialQualification(mockPetData)
  local talentTpl = L_PetStore:getPetTalentGradeTplByTotalIV(totalIV)
  if not talentTpl then
    self.bind.active_petCrown = false
    return
  end
  local pixelIcon = _petTalentTpl:getPixelIcon(talentTpl)
  if not pixelIcon or string.isEmpty(pixelIcon) then
    self.bind.active_petCrown = false
    return
  end
  self.bind.active_petCrown = true
  self.bind.img_petCrown = pixelIcon
end

return this
