local System = require("System.System")
local bc = require("Battle.BattleConst")
local BP = bc.BattleProperty
local BattleCommand = require("Battle.DbgEngine.Event.BattleCommand")
local BattleLogicEvent = require("Battle.DbgEngine.Event.BattleLogicEvent")
local BattleUtilServer = require("Battle.Util.BattleUtilServer")
local BattleEngineComponent = require("Battle.Ecs.BattleEngineComponent")
local BattleSnapshotMgr, Super = System.NewClass("BattleSnapshotMgr", BattleEngineComponent)

function BattleSnapshotMgr:ctor(battleEngine)
  Super.ctor(self, battleEngine)
  self.battleEngine:RegisterEvent(BattleLogicEvent.BFSaveSnapshot, self.OnSaveSnapshot, self)
  local battleData = battleEngine.initData
  self.battleReview = {
    battleData = battleData,
    records = {},
    recordZips = {},
    pendingReviewSnapShot = nil,
    resourceRecords = battleEngine.resourceCache and battleEngine.resourceCache.records or {},
    startTime = os.time(),
    boutMaxVersionMap = {}
  }
end

function BattleSnapshotMgr:OnSaveSnapshot()
  local boutMgr = self.battleEngine.boutMgr
  local currentBoutNumber = boutMgr:GetBoutNum()
  if self.battleEngine.data.needReview then
    self:FlushReviewRecord(currentBoutNumber - 1)
    self:TakeReviewSnapShot(currentBoutNumber)
  end
  if self.battleEngine:ShouldSaveBoutSnapshot() then
    local costStartTs = BattleUtilServer.GetCurTime(self.battleEngine)
    self.battleEngine:SaveSnapShot()
    local costEndTs = BattleUtilServer.GetCurTime(self.battleEngine)
    if currentBoutNumber >= bc.rewindBoutLimitLogThreshold then
      self.battleEngine:Info(string.format("OnSaveSnapshot 回合:%s 快照存档耗时: %.3f秒", currentBoutNumber, costEndTs - costStartTs))
    end
  end
end

function BattleSnapshotMgr:ctorData()
  if not self.battleEngine.data[self.__name] then
    self.battleEngine.data[self.__name] = {
      boutNumberToSnapshot = {},
      snapshotBoutList = {}
    }
  end
  return self.battleEngine.data[self.__name]
end

function BattleSnapshotMgr:TakeAtBoutStart(snapshot)
  if not snapshot or not snapshot.boutMgr then
    self.battleEngine:Error("TakeAtBoutStart 失败: snapshot 或 boutMgr 为空")
    return
  end
  local boutNumber = snapshot.boutMgr.boutNumber
  if not boutNumber then
    self.battleEngine:Error("TakeAtBoutStart 失败: boutNumber 为空")
    return
  end
  if snapshot.boutMgr.isExtraBout then
    self.battleEngine:Debug("TakeAtBoutStart 跳过超维回合快照: 回合 %s", boutNumber)
    return
  end
  local maxBacktrackRounds = self.battleEngine.battleDT.GetConstant("MaxBacktrackRounds", 25)
  if boutNumber > maxBacktrackRounds then
    self.battleEngine:Info("TakeAtBoutStart 跳过超出回溯回合数: 回合 %s", boutNumber)
    return
  end
  local isNewBout = self.data.boutNumberToSnapshot[boutNumber] == nil
  self.data.boutNumberToSnapshot[boutNumber] = snapshot
  if isNewBout then
    table.insert(self.data.snapshotBoutList, boutNumber)
  end
  self:SyncMaxRewindBoutProperty()
  self.battleEngine:Info("TakeAtBoutStart 快照已保存: 回合 %s (最大可回溯: %s)", boutNumber, self:GetMaxRewindBout())
end

function BattleSnapshotMgr:Has(boutNumber)
  return self.data.boutNumberToSnapshot[boutNumber] ~= nil
end

function BattleSnapshotMgr:Get(boutNumber)
  return self.data.boutNumberToSnapshot[boutNumber]
end

function BattleSnapshotMgr:GetAvailableBouts()
  return table.deepclone(self.data.snapshotBoutList)
end

function BattleSnapshotMgr:GetSnapshotCount()
  return #self.data.snapshotBoutList
end

function BattleSnapshotMgr:SyncMaxRewindBoutProperty()
  local maxRewindBout = self:GetMaxRewindBout()
  local player = self.battleEngine.roleMgr:GetPlayer(bc.BattleCamp.Camp1)
  if player then
    player:SetProperty(BP.rewind_bout, maxRewindBout, {
      reason = bc.PropertyChangeReason.AttrSet
    })
  end
end

function BattleSnapshotMgr:GetMaxRewindBout()
  local maxBout = 0
  for boutNumber in pairs(self.data.boutNumberToSnapshot) do
    if boutNumber > maxBout then
      maxBout = boutNumber
    end
  end
  return maxBout
end

function BattleSnapshotMgr:ClearAll()
  self.data.boutNumberToSnapshot = {}
  self.data.snapshotBoutList = {}
  self.battleEngine:Info("所有快照已清空")
end

function BattleSnapshotMgr:InsertReviewRecord(msgId, msgData)
  if not self.battleEngine.data.needReview then
    return
  end
  if self.battleEngine.recovering then
    return
  end
  if msgId == BattleCommand.rd_CommandResult or msgId == BattleCommand.lg_RewindToBout or msgId == BattleCommand.rd_RecoverBattle then
    return
  end
  local currentBoutNumber = self.battleEngine.boutMgr:GetBoutNum()
  if currentBoutNumber > bc.reviewBoutLimit then
    self.battleEngine.logger:DebugS("BattleSnapshotMgr:InsertReviewRecord, bout limit reached {cur}", currentBoutNumber)
    return
  end
  table.insert(self.battleReview.records, {
    time = os.time(),
    msgId = msgId,
    msgData = msgData
  })
end

function BattleSnapshotMgr:FlushReviewRecord(boutNumber)
  local boutMaxVersionMap = self.battleReview.boutMaxVersionMap
  local version = (boutMaxVersionMap[boutNumber] or 0) + 1
  boutMaxVersionMap[boutNumber] = version
  local preVersion = boutMaxVersionMap[boutNumber - 1] or 0
  local dataSize = 0
  local records = self.battleReview.records
  local MsgPack = require("cmsgpack")
  local Lz4 = require("lz4")
  local data = MsgPack.pack(records)
  local compressed = Lz4.compress(data)
  dataSize = #compressed
  local recordZips = self.battleReview.recordZips
  local oneRecord = {
    preVersion = preVersion,
    version = version,
    boutNumber = boutNumber,
    data = compressed
  }
  local pendingSnapShot = self.battleReview.pendingReviewSnapShot
  if pendingSnapShot and pendingSnapShot.boutNumber == boutNumber then
    oneRecord.snapShot = pendingSnapShot.data
    self.battleReview.pendingReviewSnapShot = nil
  end
  if not recordZips[boutNumber] then
    recordZips[boutNumber] = {}
  end
  recordZips[boutNumber][version] = oneRecord
  self.battleReview.records = {}
  self.battleEngine:Info(string.format("FlushReviewRecord 回合:%s 版本:%s 指令数:%s 数据大小:%s", boutNumber, version, #records, dataSize))
  self:PruneUnreachableReviewRecords()
end

function BattleSnapshotMgr:PruneUnreachableReviewRecords()
  local battleReview = self.battleReview
  local recordZips = battleReview.recordZips
  local boutMaxVersionMap = battleReview.boutMaxVersionMap
  local liveBoutVersions = {}
  for startBoutNumber, startVersion in pairs(boutMaxVersionMap) do
    local boutNumber = startBoutNumber
    local version = startVersion
    while boutNumber >= 0 do
      local boutRecords = recordZips[boutNumber]
      local record = boutRecords and boutRecords[version]
      if not record then
        self.battleEngine:Warn("PruneUnreachableReviewRecords 断链: bout=%s version=%s", boutNumber, version)
        break
      end
      local liveVersions = liveBoutVersions[boutNumber]
      if not liveVersions then
        liveVersions = {}
        liveBoutVersions[boutNumber] = liveVersions
      end
      if liveVersions[version] then
        break
      end
      liveVersions[version] = true
      version = record.preVersion
      boutNumber = boutNumber - 1
    end
  end
  local prunedCount = 0
  local prunedDescList = {}
  for boutNumber, boutRecords in pairs(recordZips) do
    for recordVersion, _ in pairs(boutRecords) do
      local liveVersions = liveBoutVersions[boutNumber]
      if not liveVersions or not liveVersions[recordVersion] then
        boutRecords[recordVersion] = nil
        prunedCount = prunedCount + 1
        table.insert(prunedDescList, string.format("bout=%s@version=%s", boutNumber, recordVersion))
      end
    end
    if nil == next(boutRecords) then
      recordZips[boutNumber] = nil
    end
  end
  if prunedCount > 0 then
    self.battleEngine:Info(string.format("PruneUnreachableReviewRecords 已删除不可达回放块:%s", prunedCount))
    self.battleEngine:Debug(string.format("PruneUnreachableReviewRecords 删除列表: %s", table.concat(prunedDescList, ", ")))
  end
end

function BattleSnapshotMgr:TakeReviewSnapShot(boutNumber)
  if boutNumber <= 0 or boutNumber > bc.reviewBoutLimit then
    return
  end
  if 0 ~= boutNumber % bc.reviewSnapShotBoutInterval then
    return
  end
  local MsgPack = require("cmsgpack")
  local Lz4 = require("lz4")
  local ok, compressed = xpcall(function()
    local camp
    if self.battleEngine:IsPVP() then
      local gameplay = self.battleEngine.gameplay
      local svrBattleEntity = self.battleEngine:GetSvrBattleEntity()
      camp = gameplay:GetPlayerCamp(svrBattleEntity.playerId)
    end
    local snapshotData = self.battleEngine:BuildRecoverBattleData(camp, true)
    return Lz4.compress(MsgPack.pack(snapshotData))
  end, debug.traceback)
  if not ok then
    self.battleEngine.logger:ErrorS("TakeReviewSnapShot {boutNumber} {err}", boutNumber, compressed)
    return
  end
  self.battleReview.pendingReviewSnapShot = {boutNumber = boutNumber, data = compressed}
  self.battleEngine:InfoS("TakeReviewSnapShot {boutNumber} {dataSize}", boutNumber, #compressed)
end

function BattleSnapshotMgr:OnRewind(currentBoutNumber, targetBoutNumber)
  local battleReview = self.battleReview
  battleReview.records = {}
  battleReview.pendingReviewSnapShot = nil
  if self.battleEngine.data.needReview then
    self:TakeReviewSnapShot(targetBoutNumber)
  end
  self.battleEngine:Info(string.format("OnRewind 从回合:%s 回溯到回合:%s, 最新版本:%s", currentBoutNumber, targetBoutNumber, battleReview.boutMaxVersionMap[targetBoutNumber]))
end

function BattleSnapshotMgr:GetVersionStamp(boutNumber)
  local boutMaxVersionMap = self.battleReview.boutMaxVersionMap
  return {
    version = (boutMaxVersionMap[boutNumber] or 0) + 1,
    preVersion = boutMaxVersionMap[boutNumber - 1] or 0
  }
end

function BattleSnapshotMgr:GetValidReviewZips(boutNumber)
  local battleReview = self.battleReview
  local recordZips = battleReview.recordZips
  local reversedRecordZips = {}
  local snapShotZips = {}
  local version = battleReview.boutMaxVersionMap[boutNumber]
  for i = boutNumber, 0, -1 do
    if not recordZips[i] or not recordZips[i][version] then
      self.battleEngine.logger:ErrorS("GetValidReviewZips recordZips break, {boutNumber} {i} {version}", boutNumber, i, version)
      break
    end
    local record = recordZips[i][version]
    table.insert(reversedRecordZips, record.data)
    if record.snapShot then
      snapShotZips[i] = record.snapShot
    end
    version = record.preVersion
  end
  local validRecordZips = {}
  for i = #reversedRecordZips, 1, -1 do
    table.insert(validRecordZips, reversedRecordZips[i])
  end
  return validRecordZips, snapShotZips
end

function BattleSnapshotMgr:SaveBattleReview()
  local svrBattleEntity = self.battleEngine:GetSvrBattleEntity()
  if not svrBattleEntity then
    return
  end
  local ServerUtil = require("ServerUtil")
  local reviewEnv = ServerUtil.GetEnv("battle_review")
  if not reviewEnv then
    return
  end
  if self._isSaveBattleReview then
    return
  end
  self._isSaveBattleReview = true
  if self.battleEngine.data.needReview then
    local finalBoutNumber = self.battleEngine.boutMgr:GetBoutNum()
    self:FlushReviewRecord(finalBoutNumber)
    local validRecordZips, snapShotZips = self:GetValidReviewZips(finalBoutNumber)
    local finalBattleReview = {
      battleData = self.battleReview.battleData,
      recordZips = validRecordZips,
      snapShotZips = snapShotZips,
      resourceRecords = self.battleReview.resourceRecords,
      startTime = self.battleReview.startTime
    }
    self.battleEngine:InfoS("SaveBattleReview {finalBoutNumber} {recordCount}", finalBoutNumber, #validRecordZips)
    svrBattleEntity:SaveBattleReview(finalBattleReview)
  end
end

function BattleSnapshotMgr:Dispose()
  self:ClearAll()
  Super.Dispose(self)
end

return BattleSnapshotMgr
