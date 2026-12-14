local DungeonStatisticMO = NewClass("DungeonStatisticMO")

function DungeonStatisticMO:ctor()
  self._statisticDataList = {}
  self._viewData = nil
  self._settleAwakerDatas = {}
  self._recordStageData = nil
  self._teamAssistSlot = CommonDefine.TeamAssistPos
end

function DungeonStatisticMO:UpdateData(svrData)
  self._statisticDataList = svrData or {}
end

function DungeonStatisticMO:UpdateSourceData(settleAwakerDatas, recordStageData, teamAssistSlot)
  self._settleAwakerDatas = settleAwakerDatas or {}
  self._recordStageData = recordStageData
  self._teamAssistSlot = teamAssistSlot or CommonDefine.TeamAssistPos
  self._viewData = CopyBattleStatisticsDataUtils.BuildViewData(self._settleAwakerDatas, self._recordStageData, self._teamAssistSlot)
end

function DungeonStatisticMO:RebuildByScope(battleIndex, roundIndex)
  self._statisticDataList = CopyBattleStatisticsDataUtils.BuildOwnerRowsByScope(self._viewData, battleIndex, roundIndex)
end

function DungeonStatisticMO:BuildStatisticDataListByScope(battleIndex, roundIndex)
  return CopyBattleStatisticsDataUtils.BuildOwnerRowsByScope(self._viewData, battleIndex, roundIndex)
end

function DungeonStatisticMO:GetBattleCount()
  local battles = self._viewData and self._viewData.battles or {}
  return #battles
end

function DungeonStatisticMO:GetBattleRowByIndex(battleIndex)
  local battles = self._viewData and self._viewData.battles or {}
  local targetIndex = tonumber(battleIndex) or 0
  if targetIndex <= 0 then
    return nil, nil, battles
  end
  for pos, battleRow in ipairs(battles) do
    local idx = tonumber(battleRow.battleIndex) or pos
    if idx == targetIndex then
      return battleRow, pos, battles
    end
  end
  return nil, nil, battles
end

function DungeonStatisticMO:GetRoundCount(battleIndex)
  return CopyBattleStatisticsDataUtils.GetMaxRoundIndex(self._viewData, battleIndex)
end

function DungeonStatisticMO:GetRoundSummaryList(battleIndex, roundIndex)
  return CopyBattleStatisticsDataUtils.BuildRoundRowsByScope(self._viewData, battleIndex, roundIndex)
end

function DungeonStatisticMO:GetSkillStatisticRowsByScope(awakerTid, battleIndex, roundIndex)
  local rows = CopyBattleStatisticsDataUtils.BuildOwnerSkillRowsByScope(self._viewData, awakerTid, battleIndex, roundIndex)
  return rows
end

function DungeonStatisticMO:GetSkillRowsByScope(ownerId, battleIndex, roundIndex, extraFields)
  return CopyBattleStatisticsDataUtils.BuildOwnerSkillRowsByScope(self._viewData, ownerId, battleIndex, roundIndex, extraFields)
end

function DungeonStatisticMO:GetLastBossBattleIndex()
  return CopyBattleStatisticsDataUtils.GetLastBossBattleIndex(self._viewData)
end

function DungeonStatisticMO:GetBattleOptionList()
  return CopyBattleStatisticsDataUtils.GetBattleOptionList(self._viewData)
end

function DungeonStatisticMO:GetStatisticDataList()
  return self._statisticDataList
end

function DungeonStatisticMO:_Aggregate(field, mode)
  local rst = 0
  for _, statisticData in ipairs(self._statisticDataList) do
    local v = statisticData[field] or 0
    if "sum" == mode then
      rst = rst + v
    elseif v > rst then
      rst = v
    end
  end
  return rst
end

function DungeonStatisticMO:GetTotalDamage()
  return self:_Aggregate("damage", "sum")
end

function DungeonStatisticMO:GetTotalHeal()
  return self:_Aggregate("heal", "sum")
end

function DungeonStatisticMO:GetTotalShield()
  return self:_Aggregate("shield", "sum")
end

function DungeonStatisticMO:GetMaxDamage()
  return self:_Aggregate("damage", "max")
end

function DungeonStatisticMO:GetMaxHeal()
  return self:_Aggregate("heal", "max")
end

function DungeonStatisticMO:GetMaxShield()
  return self:_Aggregate("shield", "max")
end

function DungeonStatisticMO:GetBarNormalizedByPercentCeil(value, vmax)
  local p = CopyBattleStatisticsDataUtils.BarPercentCeil(value, vmax)
  return p > 0 and p / 100 or 0
end

return DungeonStatisticMO
