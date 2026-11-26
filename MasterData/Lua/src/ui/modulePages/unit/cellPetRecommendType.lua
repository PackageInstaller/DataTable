local this = class("cellPetRecommendType", G_UIModuleBase)
local petTpl = L_GameTpl:getPetTpl()

function this.bind()
  return {
    recommendList = {
      moduleName = "modulePages/unit/cellPetRecommend"
    },
    typeTitle = ""
  }
end

function this:open()
  self:refreshInfo()
end

function this:refreshInfo()
  self.bind.recommendList:clear()
  if not self.bind.petList then
    return
  end
  local cellList = {}
  for _, petConfigId in pairs(self.bind.petList) do
    local tpl = petTpl:getTplById(petConfigId)
    local isUnlock = L_CatalogStore:isUnlockPet(petConfigId) and true or false
    local petNum = L_PetStore:getPetNum(petConfigId)
    table.insert(cellList, {
      heroConfigId = self.bind.heroConfigId,
      petConfigId = petConfigId,
      petIcon = petTpl:getPetPixelIcon(tpl),
      petLockIcon = petTpl:getPetPixelIcon(tpl),
      name = petTpl:getName(tpl),
      possessActive = isUnlock and petNum == 0,
      unPossessActive = isUnlock and petNum ~= 0,
      unlockActive = isUnlock,
      lockActive = not isUnlock
    })
  end
  self.bind.recommendList:insert_array(cellList)
end

return this
