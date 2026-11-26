local this = class("cellPetStarSoul", G_UIModuleBase)
local petTpl = L_GameTpl:getPetTpl()
local petGradeTpl = L_GameTpl:getPetGradeTpl()
local petTalentTpl = L_GameTpl:getPetTalentTpl()
local elementTypeTpl = L_GameTpl:getElementTypeTpl()

function this.bind()
  return {
    module_pixelIcon = {
      moduleName = "pages/pet/modulePetPixelIcon"
    },
    modulePetBoxRating = {
      moduleName = "pages/pet/new/modulePetBoxRating"
    },
    txt_petName = "",
    crownSamllIcon = "",
    crownBigIcon = "",
    crownSmallIconActive = false,
    crownBigIconActive = false,
    crownActive = false,
    activeSingleElement = false,
    activeDoubleElement = false,
    imgElementBG = "",
    imgMainElementBG = "",
    imgSubElementBG = ""
  }
end

function this:methods()
  return {
    onClick_element = function(self)
      L_UI:open("pageElementalRestraint", {
        elements = self.element
      })
    end
  }
end

function this:open()
  this.super.open(self)
  self._pixelIconModule = self.modules.module_pixelIcon
end

function this:refresh()
  if not self.isBind then
    return
  end
  if not math.isEmpty(self.bind.guid) then
    self:setPetDataContent(self.bind.guid, self.bind)
  end
end

function this:setPetDataContent(guid, params)
  self.bind.guid = guid
  local serverData = L_PetStore:getPetItem(guid)
  if serverData then
    self.bind.txt_petName = serverData.pet_name
    self._pixelIconModule:setGuid(guid)
    self:refreshCrownIcon(serverData)
    self:refreshElementIcons(serverData)
    self.modules.modulePetBoxRating:setGuid(self.bind.guid)
  end
end

function this:refreshCrownIcon(serverData)
  local talentGradeTpl
  if not math.isEmpty(serverData.petTalentId) then
    talentGradeTpl = petTalentTpl:getTplById(serverData.petTalentId)
  else
    local totalIV = L_PetStore:getPetSixDimPotentialQualification(serverData)
    talentGradeTpl = L_PetStore:getPetTalentGradeTplByTotalIV(totalIV)
  end
  local tpl = petTpl:getTplById(serverData.id)
  local bodyType = petTpl:getBodyType(tpl)
  if talentGradeTpl then
    local pixelIcon = petTalentTpl:getPixelIcon(talentGradeTpl)
    if not bodyType then
      local tpl = petTpl:getTplById(serverData.id)
      bodyType = petTpl:getBodyType(tpl)
    end
    self.bind.crownBigIcon = pixelIcon or ""
    self.bind.crownSamllIcon = pixelIcon or ""
    self.bind.crownSmallIconActive = bodyType <= 2
    self.bind.crownBigIconActive = 2 < bodyType
    self.bind.crownActive = not string.isEmpty(pixelIcon)
  else
    self.bind.crownActive = false
  end
end

function this:refreshElementIcons(serverData)
  local infoTpl = petTpl:getTplById(serverData.id)
  self.element = petTpl:getElement(infoTpl)
  if not self.element then
    return
  end
  local mainElementId = self.element[1]
  local subElementId = self.element[2]
  local mainElementTypeTpl = elementTypeTpl:getTplById(mainElementId)
  if subElementId ~= nil and 0 < subElementId then
    self.bind.activeSingleElement = false
    self.bind.activeDoubleElement = true
    local subElementTypeTpl = elementTypeTpl:getTplById(subElementId)
    self.bind.imgMainElementBG = elementTypeTpl:getElementIcon(mainElementTypeTpl, L_Const.elementIconType.main)
    self.bind.imgSubElementBG = elementTypeTpl:getElementIcon(subElementTypeTpl, L_Const.elementIconType.sub)
  else
    self.bind.activeSingleElement = true
    self.bind.activeDoubleElement = false
    self.bind.imgElementBG = elementTypeTpl:getElementIcon(mainElementTypeTpl, L_Const.elementIconType.single)
  end
end

function this:playRationUpAnim()
  self.modules.modulePetBoxRating:playRationUpAnim()
end

return this
