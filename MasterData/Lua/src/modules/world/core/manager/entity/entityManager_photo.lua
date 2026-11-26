local this = {}

function this:generatePhotoPetEntity(petItem, callback, isSituation, entranceType)
  local createPhotoEntityData = C_EntityManager.CreatePhotoEntityData()
  local petTpl = L_GameTpl:getPetTpl()
  local tpl = petTpl:getTplById(petItem.id)
  createPhotoEntityData.unitId = petTpl:getUnitID(tpl)
  createPhotoEntityData.specialParam = petItem:isSpecialPet()
  createPhotoEntityData.flashParam = petItem:hasFlashGene()
  createPhotoEntityData.name = petItem.pet_name
  createPhotoEntityData.isSituation = isSituation
  createPhotoEntityData.petConfigId = petItem.petId
  createPhotoEntityData.skinId = petItem.wear_skin_id
  createPhotoEntityData.starColorId = petItem.colorMatId
  createPhotoEntityData.entityEntranceType = entranceType or C_EEntityEntranceType.None
  local entityId = C_EntityManager.CreatePhotoEntity(createPhotoEntityData, function(cEntity)
    if not isSituation then
      AzurWorldInstance:SetEntityAttachToNode(cEntity, L_Const.WorldNode.PHOTO)
    end
    local entity = require(L_EcsConst.aliveType.photoPet).new()
    entity:bindCsEntity(cEntity)
    entity:initialize()
    entity.petName = petItem.pet_name
    if callback then
      callback(entity)
    end
  end)
  return entityId
end

function this:generateUIHeroEntity(heroConfigId, callback, playerId, animatorType, entranceType, clothingId, avatarData)
  local isPlayerHero = heroConfigId == L_GameUtil.getDefaultHeroId(L_Const.sexType.male) or heroConfigId == L_GameUtil.getDefaultHeroId(L_Const.sexType.female)
  playerId = playerId or L_PlayerStore:getPlayerId()
  local skinId = clothingId or heroConfigId
  local unitId = L_GameUtil.getUnitIdByRole(isPlayerHero and heroConfigId or skinId, L_Const.roleType.hero)
  local createPhotoEntityData = C_EntityManager.CreateUIHeroEntityData()
  createPhotoEntityData.unitId = unitId
  createPhotoEntityData.heroConfigId = heroConfigId
  createPhotoEntityData.name = tostring(heroConfigId)
  createPhotoEntityData.playerId = isPlayerHero and playerId or 0
  createPhotoEntityData.entityEntranceType = entranceType or C_EEntityEntranceType.None
  animatorType = animatorType or C_AnimatorControllerType.World
  createPhotoEntityData.animatorType = animatorType
  if isPlayerHero then
    if avatarData then
      avatarData = avatarData.IsFrozen and avatarData or avatarData:Clone():Freeze()
      createPhotoEntityData.avatarData = avatarData
    end
    avatarData = avatarData or AzurWorld.avatarMgr:GetSelfData()
    local modelPath = avatarData:GetModelPath(heroConfigId)
    createPhotoEntityData.modelPath = modelPath
  else
    local unitTpl = L_GameTpl:getUnitTpl()
    local tpl = unitTpl:getTplById(unitId)
    local modelPath = unitTpl:getModel(tpl, 1)
    createPhotoEntityData.modelPath = modelPath
  end
  local entityId = C_EntityManager.CreateUIHeroEntity(createPhotoEntityData, function(cEntity)
    if cEntity == nil then
      C_MJLog.LogError(string.format("generateUIHeroEntity 创建失败 heroConfigId:%s", tostring(heroConfigId)), C_ELogModule.Entity)
      if callback then
        callback(nil)
      end
      return
    end
    local entity = require(L_EcsConst.aliveType.uiHero).new()
    entity:bindCsEntity(cEntity)
    entity:initialize()
    if callback then
      callback(entity)
    end
  end)
  return entityId
end

function this:generateUIHeroEntityWithAvatarData(heroConfigId, callback, playerId, animatorType, entranceType, avatarData)
  return self:generateUIHeroEntity(heroConfigId, callback, playerId, animatorType, entranceType, nil, avatarData)
end

function this:generateUIPetEntity(petConfigId, callback, specialParam, flashParam, skinId, starColorId, animatorType, entranceType)
  local petTpl = L_GameTpl:getPetTpl()
  local tpl = petTpl:getTplById(petConfigId)
  local unitId = petTpl:getUnitID(tpl)
  local unitTpl = L_GameTpl:getUnitTpl()
  local unit = unitTpl:getTplById(unitId)
  local createData = C_EntityManager.CreateUIPetEntityData()
  createData.unitId = unitId
  createData.petConfigId = petConfigId
  createData.name = tostring(petConfigId)
  createData.specialParam = specialParam or 0
  createData.flashParam = flashParam or false
  createData.skinId = skinId or 0
  createData.starColorId = starColorId or 0
  createData.animatorType = animatorType or C_AnimatorControllerType.World
  createData.entityEntranceType = entranceType or C_EEntityEntranceType.None
  local path = L_GameUtil.getAvatarModelPathByUnitId(unitId, L_Const.avatarModelIndex.UnitModel)
  if specialParam and specialParam ~= 0 then
    local specialParm = unitTpl:getSpecialParm(unit)
    local replaceStr = specialParm[specialParam]
    path = string.gsub(path, ".prefab", "_" .. replaceStr .. ".prefab")
  end
  createData.modelPath = path
  local entityId = C_EntityManager.CreateUIPetEntity(createData, function(cEntity)
    local entity = require(L_EcsConst.aliveType.uiPet).new()
    entity:bindCsEntity(cEntity)
    entity:initialize()
    entity:initPreview(entranceType)
    if callback then
      callback(entity)
    end
  end)
  return entityId
end

return this
