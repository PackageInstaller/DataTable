local PVPCollectionFilterType = CommonDefine.PVPCollectionFilterType
local PVPCollectionType = CommonDefine.PVPCollectionType
local PvpCollectionListModel = NewClass("PvpCollectionListModel", BaseModel)

function PvpCollectionListModel:OnInit()
  self:OnReset()
end

function PvpCollectionListModel:OnReset()
  self._filterType = PVPCollectionFilterType.All
  self._filterListMap = nil
  self._showList = {}
end

function PvpCollectionListModel:InitFilterType(filterType)
  self._filterType = filterType or PVPCollectionFilterType.All
end

function PvpCollectionListModel:SetFilterType(filterType)
  if not filterType then
    return
  end
  self._filterType = filterType
  self:_RefreshShowList()
end

function PvpCollectionListModel:GetFilterType()
  return self._filterType
end

function PvpCollectionListModel:GetShowList()
  return self._showList
end

function PvpCollectionListModel:GetFilterList()
  local list = {
    PVPCollectionFilterType.All
  }
  local positionList = PVPCollectionDataUtils.GetPvpPositionList()
  table.mergeArray(list, positionList)
  table.mergeArray(list, {
    PVPCollectionFilterType.Weapon,
    PVPCollectionFilterType.KeeperSkill
  })
  return list
end

function PvpCollectionListModel:RebuildFilterListMap()
  local map = {}
  for tid, _ in pairs(DataCenter.pvpCollectionData.collectionMap) do
    local cfg = PvpCollectCfgUtils.GetCfg(tid)
    if not cfg then
    elseif not PVPCollectionDataUtils.IsOpenedInTime(tid) then
    else
      local filterType
      if cfg.Type == PVPCollectionType.Awaker then
        filterType = PvpCollectCfgUtils.GetCollectAwakerPvpPosition(tid)
      elseif cfg.Type == PVPCollectionType.Weapon then
        filterType = PVPCollectionFilterType.Weapon
      elseif cfg.Type == PVPCollectionType.KeeperSkill then
        filterType = PVPCollectionFilterType.KeeperSkill
      end
      if not filterType then
      else
        if not map[filterType] then
          map[filterType] = {}
        end
        if not map[PVPCollectionFilterType.All] then
          map[PVPCollectionFilterType.All] = {}
        end
        table.insert(map[filterType], tid)
        table.insert(map[PVPCollectionFilterType.All], tid)
      end
    end
  end
  for k, list in pairs(map) do
    map[k] = PVPCollectionDataUtils.SortCollections(list)
  end
  self._filterListMap = map
  self:_RefreshShowList()
end

function PvpCollectionListModel:_RefreshShowList()
  self._showList = self._filterListMap and self._filterListMap[self._filterType] or {}
end

return PvpCollectionListModel
