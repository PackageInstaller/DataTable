local ItemType = CommonDefine.ItemType
local PvPBuildTagType = CommonDefine.PvPBuildTagType
local FIGHT_AWAKER_NUM = 4
local FIGHT_WEAPON_NUM = 4
local FIGHT_KEEPERSKILL_NUM = 2
local PERLINE_MAX_SHOW_NUM = 6
local PvpTeamModel = NewClass("PvpTeamModel", BaseModel)

function PvpTeamModel:OnInit()
end

function PvpTeamModel:OnReset()
  self._curTeamIdx = 1
  self._awakerGroup = {}
  self._weaponGroup = {}
  self._keeperSkillGroup = {}
  self._singleType = nil
  self._singleBuildIdx = 0
  self._singleCurTag = PvPBuildTagType.All
  self._singleCurSelectTid = 0
  self._singleContentGroup = {}
  self._multiCurTag = PvPBuildTagType.All
  self._multiCurSelectTid = 0
  self._multiAwakerGroup = {
    0,
    0,
    0,
    0
  }
  self._multiWeaponGroup = {
    0,
    0,
    0,
    0
  }
  self._multiKeeperSkillGroup = {0, 0}
  self._multiContentGroup = {}
end

function PvpTeamModel:GetCurTeamIdx()
  return self._curTeamIdx
end

function PvpTeamModel:SetCurTeamIdx(teamIdx)
  if not teamIdx then
    Logger.Debug("Error Val ", teamIdx)
    return
  end
  self._curTeamIdx = teamIdx
  PvpModel.Instance:SetCurTeamIdx(teamIdx)
  self:UpdateShowTeam()
end

function PvpTeamModel:GetAwakerGroup()
  return self._awakerGroup
end

function PvpTeamModel:GetWeaponGroup()
  return self._weaponGroup
end

function PvpTeamModel:GetKeeperSkillGroup()
  return self._keeperSkillGroup
end

function PvpTeamModel:GetType2GroupMap()
  return {
    [ItemType.AwakerItem] = self._awakerGroup,
    [ItemType.Weapon] = self._weaponGroup,
    [ItemType.KeeperSkill] = self._keeperSkillGroup
  }
end

function PvpTeamModel:SetAwakerGroup(awakerGroup)
  if not awakerGroup then
    Logger.Debug("Error Val ", awakerGroup)
    return
  end
  self._awakerGroup = awakerGroup
  self:Notify(NotifyId.OnPvpTeamDataChanged)
end

function PvpTeamModel:SetWeaponGroup(weaponGroup)
  if not weaponGroup then
    Logger.Debug("Error Val ", weaponGroup)
    return
  end
  self._weaponGroup = weaponGroup
  self:Notify(NotifyId.OnPvpTeamDataChanged)
end

function PvpTeamModel:SetKeeperSkillGroup(keeperSkillGroup)
  if not keeperSkillGroup then
    Logger.Debug("Error Val ", keeperSkillGroup)
    return
  end
  self._keeperSkillGroup = keeperSkillGroup
  self:Notify(NotifyId.OnPvpTeamDataChanged)
end

function PvpTeamModel:UpdateShowTeam()
  local awakerGroup, weaponGroup, keeperSkillGroup = {}, {}, {}
  
  local function handleSvrData(sourceGroup, targetGroup, num)
    if sourceGroup then
      for _, teamAwakerData in ipairs(sourceGroup) do
        table.insert(targetGroup, teamAwakerData.tid)
      end
    else
      for _ = 1, num do
        table.insert(targetGroup, 0)
      end
    end
    return targetGroup
  end
  
  awakerGroup = handleSvrData(PvPTeamBuildDataUtils.GetTeamDataByIdx(self._curTeamIdx, "awakerList"), awakerGroup, FIGHT_AWAKER_NUM)
  weaponGroup = handleSvrData(PvPTeamBuildDataUtils.GetTeamDataByIdx(self._curTeamIdx, "weaponList"), weaponGroup, FIGHT_WEAPON_NUM)
  keeperSkillGroup = handleSvrData(PvPTeamBuildDataUtils.GetTeamDataByIdx(self._curTeamIdx, "keeperSkillList"), keeperSkillGroup, FIGHT_KEEPERSKILL_NUM)
  self._awakerGroup = awakerGroup
  self._weaponGroup = weaponGroup
  self._keeperSkillGroup = keeperSkillGroup
  self:Notify(NotifyId.OnPvpTeamDataChanged)
end

function PvpTeamModel:IsCanChallenge()
  local scanGroup = {
    self._awakerGroup,
    self._weaponGroup,
    self._keeperSkillGroup
  }
  for _, group in pairs(scanGroup) do
    for _, tid in pairs(group) do
      if 0 == tid then
        return false
      end
    end
  end
  return true
end

function PvpTeamModel:IsNeedUnlockBattlePass()
  local scanGroup = {
    self._awakerGroup,
    self._weaponGroup,
    self._keeperSkillGroup
  }
  for _, group in pairs(scanGroup) do
    for _, tid in pairs(group) do
      if not PVPCollectionDataUtils.IsAvailable(tid) then
        return true
      end
    end
  end
  return false
end

function PvpTeamModel:InitSingleBuild(itemType, buildIdx)
  self._singleType = itemType
  self._singleBuildIdx = buildIdx
  self._singleCurTag = PvPBuildTagType.All
  self._singleCurSelectTid = self:GetSingleOriTid()
  self:UpdateSingleContentGroup()
end

function PvpTeamModel:GetSingleType()
  return self._singleType
end

function PvpTeamModel:GetSingleBuildIdx()
  return self._singleBuildIdx
end

function PvpTeamModel:GetSingleCurTag()
  return self._singleCurTag
end

function PvpTeamModel:GetSingleCurSelectTid()
  return self._singleCurSelectTid
end

function PvpTeamModel:GetSingleContentGroup()
  return self._singleContentGroup
end

function PvpTeamModel:GetSingleOriTid()
  return self:GetType2GroupMap()[self._singleType][self._singleBuildIdx]
end

function PvpTeamModel:GetSingleChosenPosTids()
  local chosenPostionTids = {}
  local oriSelectTid = self:GetSingleOriTid()
  for _, collectTid in ipairs(self._awakerGroup) do
    if 0 ~= collectTid and collectTid ~= oriSelectTid then
      local posTid = PvpCollectCfgUtils.GetCollectAwakerPvpPosition(collectTid)
      table.insert(chosenPostionTids, posTid)
    end
  end
  return chosenPostionTids
end

function PvpTeamModel:SetSingleCurTag(tag)
  if not tag then
    return
  end
  self._singleCurTag = tag
  self:UpdateSingleContentGroup()
  self:Notify(NotifyId.OnPvpTeamSingleTagChanged)
end

function PvpTeamModel:SetSingleCurSelectTid(tid)
  if not tid then
    return
  end
  self._singleCurSelectTid = tid
  self:Notify(NotifyId.OnPvpTeamSingleSelectChanged)
end

local function SingleSortCollectTids(cacheTbl, tid2IdxMap)
  local positionSortMap = PVPCollectionDataUtils.GetPvpPostionSortMap() or {}
  table.sort(cacheTbl, function(a, b)
    local aItemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(a)
    local bItemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(b)
    local aType = aItemCfg.Type
    local bType = bItemCfg.Type
    local aIsAwakerItem = aType == ItemType.AwakerItem
    local bIsAwakerItem = bType == ItemType.AwakerItem
    local aSortId = DT.PVPCollect[a].BaseSortID
    local bSortId = DT.PVPCollect[b].BaseSortID
    local aPositionSort = aIsAwakerItem and positionSortMap[PvpCollectCfgUtils.GetCollectAwakerPvpPosition(a)] or 0
    local bPositionSort = bIsAwakerItem and positionSortMap[PvpCollectCfgUtils.GetCollectAwakerPvpPosition(b)] or 0
    local aChooingSort = tid2IdxMap[a] or math.maxinteger
    local bChooingSort = tid2IdxMap[b] or math.maxinteger
    if aChooingSort ~= bChooingSort then
      return aChooingSort < bChooingSort
    end
    local ownedA = PVPCollectionDataUtils.HasOwnedCollection(a) and 0 or 1
    local ownedB = PVPCollectionDataUtils.HasOwnedCollection(b) and 0 or 1
    if ownedA ~= ownedB then
      return ownedA < ownedB
    end
    local aIsWeaponItem = aType == ItemType.Weapon
    local bIsWeaponItem = bType == ItemType.Weapon
    if aIsWeaponItem and bIsWeaponItem then
      local qualitySortA = ItemCfgUtils.GetItemQualitySort(aItemCfg.ID) or 0
      local qualitySortB = ItemCfgUtils.GetItemQualitySort(bItemCfg.ID) or 0
      if qualitySortA == qualitySortB then
        local configA = ItemDataUtils.GetItemConfig(aItemCfg.ID)
        local configB = ItemDataUtils.GetItemConfig(bItemCfg.ID)
        if qualitySortA == ItemCfgUtils.QualitySortValueTable.Orange then
          local isRecommendA = configA.RecommendedAwaker and 1 or 0
          local isRecommendB = configB.RecommendedAwaker and 1 or 0
          if isRecommendA == isRecommendB then
            if 1 == isRecommendB then
              local aSchool = CommonDefine.Schoolweight[AwakerDataUtils.GetAwakerConfig(configA.RecommendedAwaker).School]
              local bSchool = CommonDefine.Schoolweight[AwakerDataUtils.GetAwakerConfig(configB.RecommendedAwaker).School]
              if aSchool == bSchool then
                return aItemCfg.BaseSortID < bItemCfg.BaseSortID
              end
              return aSchool > bSchool
            else
              return aItemCfg.BaseSortID < bItemCfg.BaseSortID
            end
          end
          return isRecommendA > isRecommendB
        end
      end
    end
    if aPositionSort ~= bPositionSort then
      return aPositionSort < bPositionSort
    end
    return aSortId < bSortId
  end)
end

function PvpTeamModel:UpdateSingleContentGroup()
  local rst = {}
  local cacheTbl = {}
  local collectDataMap = PVPCollectionDataUtils.GetDisplayCollection()
  for _, collectData in pairs(collectDataMap) do
    if not PVPCollectionDataUtils.IsOpenedInTime(collectData.tid) then
    else
      local itemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(collectData.tid)
      if itemCfg and itemCfg.Type == self._singleType then
        table.insert(cacheTbl, collectData.tid)
      end
    end
  end
  local cloneTmp = {}
  if self._singleType == ItemType.AwakerItem then
    cloneTmp = table.clone(self._awakerGroup)
  elseif self._singleType == ItemType.Weapon then
    cloneTmp = table.clone(self._weaponGroup)
  end
  table.reverse(cloneTmp)
  local tid2IdxMap = {}
  for idx, tid in pairs(cloneTmp) do
    tid2IdxMap[tid] = idx
  end
  SingleSortCollectTids(cacheTbl, tid2IdxMap)
  local tmp = {}
  for _, tid in pairs(cacheTbl) do
    if tid == self._singleCurSelectTid then
      table.insert(tmp, tid)
    elseif self._singleType == ItemType.AwakerItem and self._singleCurTag ~= PvPBuildTagType.All then
      local positionTid = PvpCollectCfgUtils.GetCollectAwakerPvpPosition(tid)
      if positionTid == self._singleCurTag then
        table.insert(tmp, tid)
      end
    else
      table.insert(tmp, tid)
    end
  end
  cacheTbl = tmp
  local line = 1
  local num = 0
  for idx, tid in ipairs(cacheTbl) do
    if not rst[line] then
      rst[line] = {}
    end
    table.insert(rst[line], tid)
    num = num + 1
    if 0 == num % PERLINE_MAX_SHOW_NUM and idx ~= #cacheTbl then
      line = line + 1
    end
  end
  self._singleContentGroup = rst
end

function PvpTeamModel:InitMultiBuild()
  self._multiCurTag = PvPBuildTagType.All
  self._multiCurSelectTid = 0
  self._multiAwakerGroup = table.clone(self._awakerGroup)
  self._multiWeaponGroup = table.clone(self._weaponGroup)
  self._multiKeeperSkillGroup = table.clone(self._keeperSkillGroup)
  self:UpdateMultiContentGroup()
end

function PvpTeamModel:GetMultiCurTag()
  return self._multiCurTag
end

function PvpTeamModel:GetMultiCurSelectTid()
  return self._multiCurSelectTid
end

function PvpTeamModel:GetMultiAwakerGroup()
  return self._multiAwakerGroup
end

function PvpTeamModel:GetMultiWeaponGroup()
  return self._multiWeaponGroup
end

function PvpTeamModel:GetMultiKeeperSkillGroup()
  return self._multiKeeperSkillGroup
end

function PvpTeamModel:GetMultiType2GroupMap()
  return {
    [ItemType.AwakerItem] = self._multiAwakerGroup,
    [ItemType.Weapon] = self._multiWeaponGroup,
    [ItemType.KeeperSkill] = self._multiKeeperSkillGroup
  }
end

function PvpTeamModel:GetMultiContentGroup()
  return self._multiContentGroup
end

function PvpTeamModel:GetMultiCurSelectPosGroup()
  local chosenPostionTids = {}
  for _, collectTid in ipairs(self._multiAwakerGroup) do
    if 0 ~= collectTid then
      local posTid = PvpCollectCfgUtils.GetCollectAwakerPvpPosition(collectTid)
      table.insert(chosenPostionTids, posTid)
    end
  end
  return chosenPostionTids
end

function PvpTeamModel:SetMultiCurTag(tag)
  if not tag then
    return
  end
  self._multiCurTag = tag
  self:UpdateMultiContentGroup()
  self:Notify(NotifyId.OnPvpTeamMultiTagChanged)
end

function PvpTeamModel:SetMultiCurSelectTid(tid)
  if not tid then
    return
  end
  self._multiCurSelectTid = tid
  self:Notify(NotifyId.OnPvpTeamMultiSelectChanged)
end

function PvpTeamModel:IsMultiInTeam(tid)
  if 0 == tid then
    return false
  end
  return table.contains(self._multiAwakerGroup, tid) or table.contains(self._multiWeaponGroup, tid) or table.contains(self._multiKeeperSkillGroup, tid)
end

function PvpTeamModel:MultiAddGroupByType(tid, itemType)
  if not tid or not itemType then
    return
  end
  local group = self:GetMultiType2GroupMap()[itemType]
  for key, val in ipairs(group) do
    if 0 == val then
      group[key] = tid
      self:Notify(NotifyId.OnPvpTeamMultiTeamChanged)
      break
    end
  end
end

function PvpTeamModel:MultiRemoveGroupByType(tid, itemType)
  if not tid or not itemType then
    return
  end
  local group = self:GetMultiType2GroupMap()[itemType]
  for key, val in ipairs(group) do
    if tid == val then
      group[key] = 0
      self:Notify(NotifyId.OnPvpTeamMultiTeamChanged)
      break
    end
  end
end

function PvpTeamModel:MultiCheckEffectNumLimit(itemType)
  local group = self:GetMultiType2GroupMap()[itemType]
  local limitNum = #group
  local effectNum = 0
  for _, tid in pairs(group) do
    if 0 ~= tid then
      effectNum = effectNum + 1
    end
  end
  return limitNum <= effectNum
end

function PvpTeamModel:UpdateMultiContentGroup()
  local rst = {}
  local awakerTids = {}
  local weaponTids = {}
  local keeperSkillTids = {}
  local type2GroupMap = {
    [ItemType.AwakerItem] = awakerTids,
    [ItemType.Weapon] = weaponTids,
    [ItemType.KeeperSkill] = keeperSkillTids
  }
  local collectDataMap = PVPCollectionDataUtils.GetDisplayCollection()
  for _, collectData in pairs(collectDataMap) do
    if not PVPCollectionDataUtils.IsOpenedInTime(collectData.tid) then
    else
      local itemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(collectData.tid)
      if itemCfg then
        table.insert(type2GroupMap[itemCfg.Type], collectData.tid)
      end
    end
  end
  local multiType2GroupMap = self:GetMultiType2GroupMap()
  for curType, group in pairs(type2GroupMap) do
    local cloneTmp = table.clone(multiType2GroupMap[curType])
    table.reverse(cloneTmp)
    local tid2IdxMap = {}
    for index, tid in ipairs(cloneTmp) do
      tid2IdxMap[tid] = index
    end
    SingleSortCollectTids(group, tid2IdxMap)
  end
  
  local function ScanTids(line, tids)
    line = line + 1
    local num = 0
    for idx, tid in ipairs(tids) do
      if not rst[line] then
        rst[line] = {}
      end
      table.insert(rst[line], tid)
      num = num + 1
      if 0 == num % PERLINE_MAX_SHOW_NUM and idx ~= #tids then
        line = line + 1
      end
    end
    return line
  end
  
  local function ScanAwakerTids(oldAwakerTids)
    local newAwakerTids = {}
    if self._multiCurTag == PvPBuildTagType.All then
      newAwakerTids = oldAwakerTids
    else
      for _, tid in pairs(oldAwakerTids) do
        local itemType = PvpCollectCfgUtils.GetItemCfgByCollectTid(tid).Type
        if table.contains(multiType2GroupMap[itemType], tid) then
          table.insert(newAwakerTids, tid)
        else
          local positionTid = PvpCollectCfgUtils.GetCollectAwakerPvpPosition(tid)
          if positionTid == self._multiCurTag then
            table.insert(newAwakerTids, tid)
          end
        end
      end
    end
    return newAwakerTids
  end
  
  local cacheLine = 0
  local checkTagList = {
    PvPBuildTagType.All,
    PvPBuildTagType.Chaos,
    PvPBuildTagType.Ocean,
    PvPBuildTagType.Blood,
    PvPBuildTagType.Dimension
  }
  local positionList = PVPCollectionDataUtils.GetPvpPositionList()
  table.mergeArray(checkTagList, positionList)
  if table.contains(checkTagList, self._multiCurTag) then
    awakerTids = ScanAwakerTids(awakerTids)
    cacheLine = ScanTids(cacheLine, awakerTids)
  end
  if table.contains({
    PvPBuildTagType.All,
    PvPBuildTagType.Weapon
  }, self._multiCurTag) then
    cacheLine = ScanTids(cacheLine, weaponTids)
  end
  if table.contains({
    PvPBuildTagType.All,
    PvPBuildTagType.KeeperSkill
  }, self._multiCurTag) then
    ScanTids(cacheLine, keeperSkillTids)
  end
  self._multiContentGroup = rst
end

function PvpTeamModel:ValidateTeamName(name)
  if "" == name then
    return 10528
  end
  if StrUtils.IsCnJpAlphaNum(name) == false then
    return 10520
  end
  return nil
end

function PvpTeamModel:LimitTeamNameLength(name)
  local charLimit = DT.GetConstant("TeamNameCharacterLimit")
  return StrUtils.SubStr(name, charLimit)
end

return PvpTeamModel
