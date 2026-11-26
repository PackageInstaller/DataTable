local this = {}

function this:getSquadHeroPetState(squadIndex)
  local formationType = self:getRuntimeFormationType()
  local formationIndex = self:getRuntimeFormationIndex()
  local posData = L_FormationStore:getFormationPosData(formationType, formationIndex)
  local heroId = posData[squadIndex]
  local hasHero = not math.isEmpty(heroId)
  local petId = L_FormationStore:getFormationPosPetGuid(formationType, formationIndex, squadIndex)
  local hasPet = not math.isEmpty(petId)
  return hasHero, hasPet
end

function this:getNavIndex(squadId, type)
  local map = L_FormationConst.SquadTypeToNavIndex[squadId]
  return map and map[type] or nil
end

function this:getNavInfo(navIndex)
  local info = L_FormationConst.NavIndexToInfo[navIndex]
  return info.squad, info.type
end

function this:isPositionValid(squadId, type)
  local hasHero = self:getSquadHeroPetState(squadId)
  if type == L_FormationConst.FormationEditTarget.Hero then
    return true
  elseif type == L_FormationConst.FormationEditTarget.Pet then
    return hasHero
  end
  return false
end

function this:createNavigationInfo(squadId, type)
  return {squadId = squadId, type = type}
end

function this:getNavigationInfo()
  return self._currentNavInfo
end

function this:setNavigationInfo(info)
  self._currentNavInfo = info
  if info then
    self:setNavigationEffect(self:getNavigationEffectIndex(info))
  else
    self:setNavigationEffect(nil)
  end
  self:refreshBottomGamepadCuts(self:getNavigationInfo())
end

function this:getPositionNavIndex(squadId, type)
  return self:getNavIndex(squadId, type)
end

function this:getNavigationEffectIndex(navInfo)
  local squadId = navInfo.squadId
  local type = navInfo.type
  local base = (squadId - 1) * 3
  if type == L_FormationConst.FormationEditTarget.Pet then
    return base + 3
  end
  local hasHero, hasPet = self:getSquadHeroPetState(squadId)
  if not hasHero and not hasPet then
    return base + 1
  else
    return base + 2
  end
end

function this:getNextNavigationInfo()
  local currentInfo = self._currentNavInfo
  if currentInfo == nil then
    for _, info in ipairs(L_FormationConst.NavIndexToInfo) do
      if self:isPositionValid(info.squad, info.type) then
        return self:createNavigationInfo(info.squad, info.type)
      end
    end
    return nil
  end
  local currentIndex = self:getNavIndex(currentInfo.squadId, currentInfo.type)
  local total = #L_FormationConst.NavIndexToInfo
  for offset = 1, total - 1 do
    local nextPos = currentIndex + offset
    if total < nextPos then
      nextPos = nextPos - total
    end
    local info = L_FormationConst.NavIndexToInfo[nextPos]
    if self:isPositionValid(info.squad, info.type) then
      return self:createNavigationInfo(info.squad, info.type)
    end
  end
  return nil
end

function this:getPrevNavigationInfo()
  local currentInfo = self._currentNavInfo
  if currentInfo == nil then
    for i = #L_FormationConst.NavIndexToInfo, 1, -1 do
      local info = L_FormationConst.NavIndexToInfo[i]
      if self:isPositionValid(info.squad, info.type) then
        return self:createNavigationInfo(info.squad, info.type)
      end
    end
    return nil
  end
  local currentIndex = self:getNavIndex(currentInfo.squadId, currentInfo.type)
  local total = #L_FormationConst.NavIndexToInfo
  for offset = 1, total - 1 do
    local prevPos = currentIndex - offset
    if prevPos < 1 then
      prevPos = prevPos + total
    end
    local info = L_FormationConst.NavIndexToInfo[prevPos]
    if self:isPositionValid(info.squad, info.type) then
      return self:createNavigationInfo(info.squad, info.type)
    end
  end
  return nil
end

function this:refreshNavigationInfo(teamId, type)
  local currentInfo = self:getNavigationInfo()
  local currentSquad = currentInfo and currentInfo.squadId or nil
  if currentSquad == teamId then
    if self:isPositionValid(teamId, type) then
      return self:createNavigationInfo(teamId, type)
    end
    local otherType = type == L_FormationConst.FormationEditTarget.Hero and L_FormationConst.FormationEditTarget.Pet or L_FormationConst.FormationEditTarget.Hero
    if self:isPositionValid(teamId, otherType) then
      return self:createNavigationInfo(teamId, otherType)
    end
    return nil
  else
    if self:isPositionValid(teamId, type) then
      return self:createNavigationInfo(teamId, type)
    end
    local otherType = type == L_FormationConst.FormationEditTarget.Hero and L_FormationConst.FormationEditTarget.Pet or L_FormationConst.FormationEditTarget.Hero
    if self:isPositionValid(teamId, otherType) then
      return self:createNavigationInfo(teamId, otherType)
    end
    for _, info in ipairs(L_FormationConst.NavIndexToInfo) do
      if info.squad == teamId and self:isPositionValid(info.squad, info.type) then
        return self:createNavigationInfo(info.squad, info.type)
      end
    end
    return nil
  end
end

function this:navigateNext()
  local nextInfo = self:getNextNavigationInfo()
  if nextInfo then
    self:setNavigationInfo(nextInfo)
  end
end

function this:navigatePrevious()
  local prevInfo = self:getPrevNavigationInfo()
  if prevInfo then
    self:setNavigationInfo(prevInfo)
  end
end

function this:initNavigation(squadId)
  if squadId then
    local info = self:refreshNavigationInfo(squadId, L_FormationConst.FormationEditTarget.Hero)
    if info then
      self:setNavigationInfo(info)
      return
    end
    info = self:refreshNavigationInfo(squadId, L_FormationConst.FormationEditTarget.Pet)
    if info then
      self:setNavigationInfo(info)
      return
    end
  end
  for _, info in ipairs(L_FormationConst.NavIndexToInfo) do
    if self:isPositionValid(info.squad, info.type) then
      self:setNavigationInfo(self:createNavigationInfo(info.squad, info.type))
      return
    end
  end
  self:setNavigationInfo(nil)
end

function this:getNavigationCount()
  local count = 0
  for _, info in ipairs(L_FormationConst.NavIndexToInfo) do
    if self:isPositionValid(info.squad, info.type) then
      count = count + 1
    end
  end
  return count
end

function this:clearNavigation()
  self._currentNavInfo = nil
  self:setNavigationEffect(nil)
end

function this:refreshBottomGamepadCuts(navInfo)
  if navInfo == nil then
    return
  end
  local squadId = navInfo.squadId
  local navType = navInfo.type
  local posData = L_FormationStore:getFormationPosData(L_FormationManager:getRuntimeFormationType(), L_FormationManager:getRuntimeFormationIndex())
  local heroId = posData[squadId]
  local petId = L_FormationStore:getFormationPosPetGuid(L_FormationManager:getRuntimeFormationType(), L_FormationManager:getRuntimeFormationIndex(), squadId)
  local guid
  if navType == L_FormationConst.FormationEditTarget.Hero then
    guid = heroId
  elseif navType == L_FormationConst.FormationEditTarget.Pet then
    guid = petId
  end
  local groupName = "OverlookEmpty"
  if not math.isEmpty(guid) then
    groupName = "Overlook"
  end
  local args = CS.Lens.Gameplay.UI.BottomGamepadCutsEventArgs()
  args.isLuaEvent = true
  args.luaTable = {
    moduleOrPageName = "pageFormationMain",
    changeGroupName = groupName
  }
  C_ExternalManager.DispatchEvent(C_EExternalEventType.BottomGamepadCutsGroupChange, args)
end

return this
