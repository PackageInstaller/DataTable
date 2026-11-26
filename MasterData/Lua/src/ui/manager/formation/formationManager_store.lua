local this = {}
local FormationPosData = CS.Azur.Gameplay.PlayerModule.FormationPosData

function this:csUlongListToTable(csList)
  if csList == nil then
    return {}
  end
  local t = {}
  for i = 0, csList.Count - 1 do
    table.insert(t, csList[i])
  end
  return t
end

function this:csPosDataListToTable(csList)
  if csList == nil then
    return {}
  end
  local t = {}
  for i = 0, csList.Count - 1 do
    local item = csList[i]
    t[i + 1] = {
      hero_guid = item.hero_guid,
      pet_guid = item.pet_guid
    }
  end
  return t
end

function this:tableToCsPosDataList(luaList)
  local csList = CS.System.Collections.Generic.List(FormationPosData)()
  for _, v in ipairs(luaList) do
    local item = FormationPosData()
    item.hero_guid = v.hero_guid or 0
    item.pet_guid = v.pet_guid or 0
    csList:Add(item)
  end
  return csList
end

function this:syncCsPosDataListToTable(csList, luaList)
  for i = 0, csList.Count - 1 do
    luaList[i + 1] = {
      hero_guid = csList[i].hero_guid,
      pet_guid = csList[i].pet_guid
    }
  end
end

function this:getFormationDataByType(fType)
  return AzurWorld.formationMgr:GetFormationGroupByType(fType)
end

function this:getFormationTeam(fType, formationIndex)
  formationIndex = formationIndex or self:getUsingTeamIndex(fType)
  return AzurWorld.formationMgr:GetFormation(fType, formationIndex)
end

function this:getUsingTeamIndex(fType)
  return AzurWorld.formationMgr:GetUsingTeamIndex(fType)
end

function this:getControl(fType)
  local formation = AzurWorld.formationMgr:GetFormation(fType)
  if formation then
    return formation.mainControl
  end
  return 0
end

function this:getFormationPosData(fType, formationIndex)
  formationIndex = formationIndex or self:getUsingTeamIndex(fType)
  local csList = AzurWorld.formationMgr:GetFormationPosData(fType, formationIndex)
  return self:csUlongListToTable(csList)
end

function this:getAllPosData(formationType, formationIndex)
  formationIndex = formationIndex or self:getUsingTeamIndex(formationType)
  local csList = AzurWorld.formationMgr:GetAllPosData(formationType, formationIndex)
  return self:csPosDataListToTable(csList)
end

function this:getTeamHeroCount(formationType, formationIndex)
  formationIndex = formationIndex or self:getUsingTeamIndex(formationType)
  return AzurWorld.formationMgr:GetFormationHeroCount(formationType, formationIndex)
end

function this:getFormationName(formationType, formationIndex)
  formationIndex = formationIndex or self:getUsingTeamIndex(formationType)
  local name = AzurWorld.formationMgr:GetFormationName(formationType, formationIndex)
  if not name then
    return L_WordsTpl:getValue(string.format("ui_formaiton_default_name_%s", formationIndex))
  end
  return name
end

function this:getHeroPlaceInTeam(formationType, formationIndex, heorId)
  formationIndex = formationIndex or self:getUsingTeamIndex(formationType)
  return AzurWorld.formationMgr:GetHeroPlaceInTeamLua(formationType, formationIndex, heorId)
end

function this:getPetPlaceInTeam(formationType, formationIndex, petGuid)
  if petGuid == 0 then
    return 0
  end
  formationIndex = formationIndex or self:getUsingTeamIndex(formationType)
  return AzurWorld.formationMgr:GetPetPlaceInTeamLua(formationType, formationIndex, petGuid)
end

function this:getCurTeamValidHeroes(formationType)
  local csList = AzurWorld.formationMgr:GetCurTeamValidHeroes(formationType)
  return self:csUlongListToTable(csList)
end

function this:getFormationHeroHp(heroId)
  return AzurWorld.formationMgr:GetFormationHeroHp(heroId)
end

function this:getFormationPosPetGuid(formationType, formationIndex, pos)
  formationIndex = formationIndex or self:getUsingTeamIndex(formationType)
  return AzurWorld.formationMgr:GetPetByFormationPosIndex(formationType, formationIndex, pos - 1)
end

function this:getIsTrailFormation(formationType)
  return AzurWorld.formationMgr:GetIsTrailFormation(formationType)
end

function this:checkIsFullFormation(formationType)
  formationType = formationType or self:getCurFormationType()
  return AzurWorld.formationMgr:CheckIsFullFormation(formationType)
end

function this:getAverageHeroLevelOfCurFormation(formationType)
  formationType = formationType or self:getCurFormationType()
  return AzurWorld.formationMgr:GetAverageHeroLevelOfCurFormation(formationType)
end

function this:doAutoQuickFormation(selectPosData)
  local csList = self:tableToCsPosDataList(selectPosData)
  AzurWorld.formationMgr:DoAutoQuickFormation(csList)
  self:syncCsPosDataListToTable(csList, selectPosData)
end

return this
