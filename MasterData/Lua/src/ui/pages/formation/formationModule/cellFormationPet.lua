local this = class("cellFormationPet", G_UIModuleBase)
local petTpl = L_GameTpl:getPetTpl()
local GifPath = "UI/Texture/PetPixelIcon/tex_icon_pet_%s_%d.png"
local _petTpl = L_GameTpl:getPetTpl()
local _petGradeTpl = L_GameTpl:getPetGradeTpl()

function this.bind()
  return {
    sel = false,
    Panel_pet_empty = false,
    Panel_content = false,
    txt_posIndex = "1",
    activeAdd = false,
    modulePetFlashEft = {
      moduleName = "pages/pet/modulePetFlashEft"
    },
    module_petLevel = {
      moduleName = "pages/pet/cellPixelPetLevel"
    },
    module_pixelIcon = {
      moduleName = "pages/pet/modulePetPixelIcon"
    },
    active_annoy = false
  }
end

function this.methods()
  return {}
end

function this:open()
  self._pixelIconModule = self.modules.module_pixelIcon
  self._isSelected = false
  self:initCell()
  L_PetStore:listenCallFunc(L_PetStore.event.refreshPet, self.onEvent_refreshPet, self)
end

function this:close()
  self._isSelected = false
  L_PetStore:unListenCallFunc(L_PetStore.event.refreshPet, self.onEvent_refreshPet, self)
  if self._pixelIconModule then
    self._pixelIconModule:hide()
  end
end

function this:initCell()
  if not self.isBind then
    return
  end
  self:refreshView()
end

function this:refresh()
  self:refreshView()
end

function this:refreshView()
  if not self.isBind then
    return
  end
  local isEmpty = math.isEmpty(self.bind.guid)
  if isEmpty then
    self.bind.active_annoy = false
    self:PlayGif(false)
  else
    local serverData = L_PetStore:getPetItem(self.bind.guid)
    self.bind.active_annoy = serverData:getPetAbilityLimited()
    local tpl = petTpl:getTplById(serverData.id)
    self.modules.modulePetFlashEft:setModulePetFlashEftData(self.bind.guid)
    local grade, gradeRank = L_PetStore:getPetGradeNew(self.bind.guid)
    local gradeTpl = _petGradeTpl:getTplById(gradeRank)
    local basePath = _petGradeTpl:getPetPixelBase(gradeTpl)
    self:_SetLvAndElement()
    self._pixelIconModule:setGuid(self.bind.guid, nil, serverData, nil)
    self:PlayGif(self._isSelected == true)
  end
end

function this:setSelectNew(isSelect)
  self.bind.sel = isSelect
  self._isSelected = isSelect == true
  if not self.isBind or not self._pixelIconModule then
    return
  end
  if math.isEmpty(self.bind.guid) then
    self:PlayGif(false)
  else
    self:PlayGif(self._isSelected)
  end
end

function this:PlayGif(isSelect)
  self._pixelIconModule:outLineShow(isSelect)
  if isSelect then
    self._pixelIconModule:playPixelGif()
  else
    self._pixelIconModule:stopPixelGif()
  end
end

function this:_SetLvAndElement()
  local serverData = L_PetStore:getPetItem(self.bind.guid)
  self.levelValue = string.format("Lv.%d", serverData.lv)
  local modulePetLevel = self.modules.module_petLevel
  if modulePetLevel and modulePetLevel.refreshData then
    modulePetLevel:refreshData({
      levelValue = self.levelValue,
      petConfigId = serverData.id
    })
  end
end

function this:setPetDataContent(guid)
  local petData = L_PetStore:getPetItem(guid)
  if petData then
    self.bind.Panel_content = true
    self.bind.Panel_pet_empty = false
    self.bind.guid = guid
    self.bind.active_annoy = petData:getPetAbilityLimited()
    local tpl = _petTpl:getTplById(petData.id)
    self.modules.modulePetFlashEft:setModulePetFlashEftData(guid)
    local grade, gradeRank = L_PetStore:getPetGradeNew(self.bind.guid)
    local gradeTpl = _petGradeTpl:getTplById(gradeRank)
    local basePath = _petGradeTpl:getPetPixelBase(gradeTpl)
    self:_SetLvAndElement()
    self._pixelIconModule:setGuid(guid, nil, petData, nil)
    self:PlayGif(self._isSelected == true)
  else
    self.bind.Panel_content = false
    self.bind.Panel_pet_empty = true
    self.bind.active_annoy = false
    self:PlayGif(false)
  end
end

function this:setPosIndex(index)
  local needShowFormationData = index ~= nil and 0 < index or false
  self.bind.posIndex = index
  if needShowFormationData then
    self.bind.txt_posIndex = tostring(index)
  end
  self.bind.go_posIndex = needShowFormationData
end

function this:onEvent_refreshPet(pet)
  if pet.guid == self.bind.guid then
    self:refreshView()
  end
end

return this
