local E = require("ejoysdk_lua.ejoysdk")
local JSON = require("ejoysdk_lua.libs.lunajson")
local lz4 = require("lz4")
local cmsgpack = require("cmsgpack")
local RECORD_STEP_TIME = 2
local TimeUtil = CS.Framework.TimeUtil
local BattleReplayPlayer, Super = System.NewClass("BattleReplayPlayer")

function BattleReplayPlayer:ctor(battleUuid, watchUid, speed)
  Super.ctor(self)
  self._battleUuid = battleUuid
  self._battleEngineUuid = nil
  self.watchUid = watchUid
  self._isReady = false
  self._isPlaying = false
  self._isPause = false
  self._isDownloading = false
  self._isDownloaded = false
  self.replayData = nil
  self.recordZipList = nil
  self.recordUnZipList = nil
  self._playedRecordIndex = 0
  self._boutSnapshotMap = nil
  self._initRecord = nil
  self._isSeeking = false
  self._isSeekWaiting = false
  self._seekRecoverData = nil
  self._seekDelayTimer = nil
  self._hasBattleFinish = false
  self._lazySegmentMode = false
  self._snapShotZips = nil
  self._serverRecoverMap = nil
  self._zipCache = nil
  self._initMsgData = nil
  self._maxBout = 0
  self._appendZipIndex = nil
  self._appendLocalIndex = nil
  self._seekableBoutList = nil
  self._hasReqWatchReplay = false
  self.playSpeed = speed or 1
  self._extraScale = 1
  self._tickTimeDelta = 0.1
  self._curTime = 0
  self._replayStartTime = 0
  self._updateTimer = nil
end

function BattleReplayPlayer:GetRecordOssUrl(objName)
  local url
  if PlayerDataUtils.IsJpZone() then
    url = "https://z1j-warreport.oss-ap-northeast-1.aliyuncs.com"
  else
    local serverDomain = SdkMgr.Instance:GetServerDomain() or ""
    if string.find(serverDomain, "sialiagames") then
      url = "https://z1g-warreport.sialiagamesinc.com.tw"
    else
      url = "https://z1g-warreport.qookkagames.com"
    end
  end
  if not objName then
    return string.format("%s/BattleReplay_%s.json", url, self._battleUuid)
  else
    return string.format("%s/%s", url, objName)
  end
end

function BattleReplayPlayer:Play()
  bg.replayPlayer = self
  if self._updateTimer then
    return
  end
  self._updateTimer = TimerManager.Instance:CreateTimer(self._tickTimeDelta, -1, System.fn(self, self.Update))
end

function BattleReplayPlayer:SetPause(isPause)
  self._isPause = isPause
  if bg.battleRender and bg.battleRender.recordMgr then
    local state = isPause and bc.BattleRecordPlayState.Pause or bc.BattleRecordPlayState.Play
    bg.battleRender.recordMgr:SetRecordState(state, 999)
  end
end

function BattleReplayPlayer:SetPauseDelay(delay)
  self._pauseedTime = os.time() + delay
end

function BattleReplayPlayer:Stop()
  bg.replayPlayer = nil
  self:CloseWaitPanel()
  self:ClearDownloadTimeoutTimer()
  self:ClearSeekDelayTimer()
  if self._updateTimer then
    print("-----------stop update", debug.traceback())
    TimerManager.Instance:StopTimer(self._updateTimer)
    self._updateTimer = nil
    EventMgr.Instance.BattleReplayStop:Dispatch()
  end
  self.replayData = nil
  self.recordZipList = nil
  self.recordUnZipList = nil
  self._boutSnapshotMap = nil
  self._initRecord = nil
  self._hasBattleFinish = false
  self._isSeeking = false
  self._isSeekWaiting = false
  self._seekRecoverData = nil
  self._lazySegmentMode = false
  self._snapShotZips = nil
  self._serverRecoverMap = nil
  self._zipCache = nil
  self._initMsgData = nil
  self._maxBout = 0
  self._appendZipIndex = nil
  self._appendLocalIndex = nil
  self._seekableBoutList = nil
  self._hasReqWatchReplay = false
end

function BattleReplayPlayer:SetSpeed(speed)
  self.playSpeed = speed
end

function BattleReplayPlayer:Update()
  if not (self._isReady and self.replayData) or not self.recordZipList then
    return
  end
  if self._isPause then
    return
  end
  if self._pauseedTime and os.time() < self._pauseedTime then
    return
  end
  if not self._isPlaying and not self._isSeekWaiting then
    self:_EnterReplayBattle()
  end
  if not BattleManager.Instance.isBattleResReady then
    return
  end
  local timeScale = TimeUtil.GetTimeScale()
  local timeDelta = self._tickTimeDelta * self.playSpeed * self._extraScale * timeScale
  self._curTime = self._curTime + timeDelta
  local curPlayTime = self._curTime + self._replayStartTime
  if self._isPause then
    return
  end
  self:CheckMaxBout()
  if self._isPause then
    return
  end
  local record = self:GetRecord(self._playedRecordIndex + 1)
  if not record then
    if not self._hasBattleFinish and self._isPlaying and not self._isSeeking and not self._isSeekWaiting and self:_IsPlaybackDrained() then
      self:SetPause(true)
      Alert.ShowWithParams("PVEReplayMaxRounds", {25}, nil, function()
        self:Stop()
      end)
      return
    end
    return
  end
  if curPlayTime < record.time then
    if not self:IsCanPlayNext() then
      return
    end
    local nextRecordDelay = record.time - curPlayTime
    local stepTime = RECORD_STEP_TIME
    if nextRecordDelay > stepTime then
      self._curTime = self._curTime + nextRecordDelay - stepTime
    end
    return
  end
  local msgId, msgData = record.msgId, record.msgData
  if msgId == BattleCommand.rd_BattleInstantCut then
    msgId = BattleCommand.rd_BattleCut
  elseif msgId == BattleCommand.rd_CommandResult then
    msgId = BattleCommand.rd_BattleCut
    record.msgData.realMsgId = BattleCommand.rd_CommandResult
    record.msgData.time = record.time
    msgData = {
      battleEngineUuid = self._battleEngineUuid,
      frameList = {
        [1] = record.msgData
      }
    }
  end
  BattleManager.Instance:OnReceiveBattleCommand(msgId, msgData)
  self._playedRecordIndex = self._playedRecordIndex + 1
  self:CheckNextRecord(self:GetRecord(self._playedRecordIndex + 1))
  return
end

function BattleReplayPlayer:CheckNextRecord(record)
  if not record then
    return
  end
  if record.msgId == BattleCommand.rd_CommandResult then
    local msgData = record.msgData
    if msgData.msgId == BattleCommand.lg_ExtraBout and msgData.isEnterExtraBout then
      self:SetPauseDelay(1.5)
    end
    if msgData.msgId == BattleCommand.lg_BoutEnd and msgData.isExtraBout then
      self:SetPauseDelay(1.5)
    end
  end
end

function BattleReplayPlayer:IsCanPlayNext()
  if self:IsPVPSelectInitCardPanel() then
    return true
  end
  if bg.battleRender and bg.battleRender.recordMgr then
    local isStopTick = bg.battleRender.recordMgr:IsStopTick()
    return not isStopTick
  end
  return true
end

function BattleReplayPlayer:_IsPlaybackDrained()
  local recordMgr = bg.battleRender and bg.battleRender.recordMgr
  if not recordMgr or not bg.battleScene then
    return false
  end
  local msgList = BattleManager.Instance.msgListOfBattleEngineUuid[self._battleEngineUuid]
  if msgList and next(msgList) then
    return false
  end
  if next(recordMgr.recordList) or recordMgr.curPlayRecordList and next(recordMgr.curPlayRecordList) then
    return false
  end
  if next(recordMgr.animAwaiters) or recordMgr:IsStopTick() then
    return false
  end
  return not bg.battleScene:HasAwakerPlayingSkill()
end

function BattleReplayPlayer:SetExtraScale(scale)
  self._extraScale = scale
end

function BattleReplayPlayer:IsPVPSelectInitCardPanel()
  if UIManager.Instance:GetWindow(Urls.PvPOtherSelectInitCardPanel) then
    return true
  end
  if UIManager.Instance:GetWindow(Urls.PvPSelectInitCardPanel) then
    return true
  end
end

function BattleReplayPlayer:CheckMaxBout()
  if bg.battleDataCenter then
    local curBout = bg.battleDataCenter:GetCurBout() or 0
    local maxBout = DT.GetConstant("MaxBacktrackRounds", 101) - 1
    if curBout >= maxBout then
      self:SetPause(true)
      Alert.ShowWithParams("PVEReplayMaxRounds", {maxBout}, nil, function()
        self:Stop()
      end)
    end
  end
end

function BattleReplayPlayer:GetSeekableBoutList()
  if self._lazySegmentMode then
    if not self._seekableBoutList then
      self._seekableBoutList = BattleReplaySeekUtils.BuildLazySeekableBoutList(self._maxBout)
    end
    return self._seekableBoutList
  end
  return BattleReplaySeekUtils.GetBoutList(self._boutSnapshotMap)
end

function BattleReplayPlayer:GetCurSeekBout()
  if bg.battleDataCenter then
    return bg.battleDataCenter:GetCurBout()
  end
end

function BattleReplayPlayer:SeekToBout(targetBout)
  if not self._isReady then
    Alert.ShowStr("录像尚未就绪")
    return false
  end
  if not self._lazySegmentMode and not self.recordUnZipList then
    Alert.ShowStr("录像尚未就绪")
    return false
  end
  if self._isSeeking then
    return false
  end
  if not (self._isPlaying and bg.battleRender) or not BattleManager.Instance.isBattleResReady then
    Alert.ShowStr("战斗尚未开始，无法跳转")
    return false
  end
  local snapshot
  if self._lazySegmentMode then
    snapshot = self:EnsureLazyBoutSnapshot(targetBout)
  else
    snapshot = self._boutSnapshotMap and self._boutSnapshotMap[targetBout]
  end
  if not snapshot then
    local boutList = self:GetSeekableBoutList()
    Alert.ShowStr(string.format("录像中不存在回合 %s（可跳转: %s）", tostring(targetBout), table.concat(boutList or {}, ",")))
    return false
  end
  self._isSeeking = true
  self._isPause = false
  self._pauseedTime = nil
  if bg.isPVP then
    for _, url in ipairs({
      Urls.PvPBattleMainPanel,
      Urls.PvPBattleOppsiteMainPanel
    }) do
      local panel = UIManager.Instance:GetWindow(url)
      if panel then
        panel.closeWithoutAnim = true
      end
      UIManager.Instance:CloseByUrl(url)
    end
  end
  BattleManager.Instance:DisposeCurrentBattle()
  local recoverData = table.deepclone(snapshot.recoverData)
  recoverData.battleEngineUuid = self._battleEngineUuid
  recoverData.isReplaySeek = true
  self._seekRecoverData = recoverData
  self._isPlaying = false
  if self._lazySegmentMode then
    self:RebuildPlayWindowFrom(snapshot.zipIndex, snapshot.localIndex)
    local targetRecord = self:GetRecord(1)
    self._playedRecordIndex = 0
    self._curTime = (targetRecord and targetRecord.time or self._replayStartTime) - (self._replayStartTime or 0)
  else
    self:ClearCachedRecordDeletedFlags()
    self._playedRecordIndex = snapshot.recordIndex - 1
    local targetRecord = self.recordUnZipList[snapshot.recordIndex]
    self._curTime = (targetRecord and targetRecord.time or self._replayStartTime) - (self._replayStartTime or 0)
  end
  self._isSeekWaiting = true
  self:ClearSeekDelayTimer()
  self._seekDelayTimer = TimerManager.Instance:CreateTimer(1, 0, nil, function()
    self._seekDelayTimer = nil
    self._isSeekWaiting = false
  end)
  return true
end

function BattleReplayPlayer:ClearSeekDelayTimer()
  if self._seekDelayTimer then
    TimerManager.Instance:StopTimer(self._seekDelayTimer)
    self._seekDelayTimer = nil
  end
end

function BattleReplayPlayer:_EnterReplayBattle()
  if self._isPlaying then
    return
  end
  local battleData = self.replayData and self.replayData.battleDat
  if not battleData then
    return
  end
  StageExitPanelManager.Instance:Clear()
  self._isPlaying = true
  battleData.svrRunBattle = false
  battleData.isReplay = true
  battleData.watchPlayerUid = self.watchUid
  bg.isReplay = true
  UIManager.Instance:CloseAllExcept()
  BattleManager.Instance:EnterBattle(battleData)
  if self._isSeeking and self._seekRecoverData then
    BattleManager.Instance:OnReceiveBattleCommand(BattleCommand.rd_RecoverBattle, self._seekRecoverData)
    self._seekRecoverData = nil
    self._isSeeking = false
  elseif self._initRecord then
    BattleManager.Instance:OnReceiveBattleCommand(self._initRecord.msgId, self._initRecord.msgData)
    self._firstRecord = nil
  elseif self._firstRecord then
    BattleManager.Instance:OnReceiveBattleCommand(self._firstRecord.msgId, self._firstRecord.msgData)
    self._firstRecord = nil
  end
  bg.battleDataCenter.isInit = true
  self:CloseWaitPanel()
  if not self._hasReqWatchReplay then
    self._hasReqWatchReplay = true
    if bg.isPVP then
      PvpController.Instance:ReqOnWatchPvpReplay(self._battleUuid, -1)
    else
      local stageId = battleData.stageId
      if stageId then
        local stageGroupTid = CopyDataUtils.GetStageGroupId(stageId)
        if stageGroupTid then
          PvpController.Instance:ReqOnWatchPvpReplay(self._battleUuid, stageGroupTid)
        end
      end
    end
  end
  EventMgr.Instance.BattleReplayStart:Dispatch()
end

function BattleReplayPlayer:DownloadRecord()
  if self._isDownloading then
    return
  end
  self._isDownloading = true
  self:CreateDownloadTimeoutTimer()
  self:GetOssHeaderAndDownload()
  self:ShowWaitPanel()
end

function BattleReplayPlayer:ShowWaitPanel()
  local title = LT.Text("ReplayLoadingTitle")
  local content = LT.Text("ReplayLoadingTips")
  UIManager.Instance:Reopen(Urls.BattleReplayWaitPanel, title, content, function()
    UIManager.Instance:CloseByUrl(Urls.PVEReplayBattlePanel)
    UIManager.Instance:CloseByUrl(Urls.PVPReplayBattlePanel)
  end)
end

function BattleReplayPlayer:CloseWaitPanel()
  UIManager.Instance:CloseByUrl(Urls.BattleReplayWaitPanel)
end

function BattleReplayPlayer:GetOssHeaderAndDownload()
  local startTime = os.clock()
  ProtoManager.Instance:ReqServer("GameRequest", "GetOSSHeader", function(data, errcode)
    Logger.Proto("GetOSSheader", table.tostring(data))
    Logger.Info("请求OssHeader时间", os.clock() - startTime)
    if not data or not data.header then
      return
    end
    local ossUrl = self:GetRecordOssUrl(data.objName)
    local downloadStartTime = os.clock()
    E.HTTP.get(ossUrl, {
      headers = data.header,
      raw_body = true
    }, function(resp)
      Logger.Info("下载战斗录像时间", os.clock() - downloadStartTime)
      self:DealDownloadContent(resp)
    end)
  end, function()
  end, self._battleUuid)
end

function BattleReplayPlayer:LoadFromLocalFile(filePath)
  if not filePath or "" == filePath then
    self:PlayFailed("文件路径为空")
    return
  end
  local file, err = io.open(filePath, "rb")
  if not file then
    self:PlayFailed(string.format("无法打开文件: %s", err or filePath))
    return
  end
  local content = file:read("*a")
  file:close()
  if not content or "" == content then
    self:PlayFailed(string.format("文件为空: %s", filePath))
    return
  end
  self:DealReplayContent(content)
end

function BattleReplayPlayer:DealDownloadContent(resp)
  self._isDownloading = false
  self:ClearDownloadTimeoutTimer()
  if resp.status ~= 200 then
    Logger.Warn("oss download content failed", table.tostring(resp))
    self:PlayFailed(resp.status)
    return
  end
  local content = resp.body
  self:DealReplayContent(content)
end

local LZ4_FRAME_MAGIC = "\004\"M\024"

function BattleReplayPlayer:DealReplayContent(content)
  local startTime = os.clock()
  local compStr
  if type(content) == "table" then
    compStr = content.compStr
  elseif type(content) == "string" and string.sub(content, 1, 4) == LZ4_FRAME_MAGIC then
    compStr = content
  elseif type(content) == "string" then
    local test = JSON.decode(content)
    if not test then
      self:PlayFailed("JSON 解析失败")
      return
    end
    compStr = test.compStr
  end
  if not compStr then
    self:PlayFailed("录像格式错误(缺少 compStr)")
    return
  end
  local decompressedData = lz4.decompress(compStr)
  if not decompressedData then
    self:PlayFailed(LT.Text("解压缩失败"))
    return
  end
  local unpackedData = cmsgpack.unpack(decompressedData)
  if not unpackedData then
    self:PlayFailed(LT.Text("解压缩失败"))
    return
  end
  self.replayData = unpackedData
  self.recordZipList = unpackedData.recordZips
  local snapShotZips = unpackedData.snapShotZips
  local hasServerSnap = snapShotZips and next(snapShotZips) ~= nil
  self._lazySegmentMode = hasServerSnap and true or false
  self._snapShotZips = snapShotZips
  self._boutSnapshotMap = {}
  self._seekableBoutList = nil
  self._playedRecordIndex = 0
  self._curTime = 0
  if self._lazySegmentMode then
    self:InitLazySegmentReplay(unpackedData)
    if not self._initRecord then
      return
    end
    self._hasBattleFinish = true
    local serverSnapCount = 0
    for _ in pairs(self._serverRecoverMap or {}) do
      serverSnapCount = serverSnapCount + 1
    end
    Logger.Info("解压战斗录像时间(分段按需)", os.clock() - startTime, "maxBout", self._maxBout, "serverSnapCount", serverSnapCount)
  else
    self.recordUnZipList = self:UnZipList(unpackedData.recordZips)
    local firstRecord = table.remove(self.recordUnZipList, 1)
    self._firstRecord = firstRecord
    self._initRecord = firstRecord
    self._initMsgData = firstRecord and firstRecord.msgData
    self._battleEngineUuid = firstRecord and firstRecord.msgData.battleEngineUuid
    Logger.Info("BattleReplayData FirstRecord:", table.tostring(firstRecord))
    self._replayStartTime = firstRecord and firstRecord.time
    Logger.Info("解压战斗录像时间", os.clock() - startTime)
    self._boutSnapshotMap = BattleReplaySeekUtils.BuildBoutSnapshots(firstRecord and firstRecord.msgData, self.recordUnZipList, snapShotZips)
    self._hasBattleFinish = self:_ScanBattleFinish()
  end
  self._isReady = true
  self._isDownloaded = true
  EventMgr.Instance.BattleReplayDownload:Dispatch()
end

function BattleReplayPlayer:GetRecord(recordIndex)
  if self._lazySegmentMode then
    self:EnsurePlayRecord(recordIndex)
    return self.recordUnZipList and self.recordUnZipList[recordIndex]
  end
  return self.recordUnZipList and self.recordUnZipList[recordIndex]
end

function BattleReplayPlayer:_ScanBattleFinish()
  for _, record in ipairs(self.recordUnZipList or {}) do
    local frameList = record.msgData and record.msgData.frameList
    for _, frameData in ipairs(frameList or {}) do
      if frameData.eventId == BattleRenderEvent.BattleFinish then
        return true
      end
    end
  end
  return false
end

function BattleReplayPlayer:GetBoutZipIndex(boutNumber)
  return boutNumber + 1
end

function BattleReplayPlayer:InitLazySegmentReplay(unpackedData)
  self._zipCache = {}
  self._serverRecoverMap = BattleReplaySeekUtils.UnpackSnapShotZips(unpackedData.snapShotZips)
  self._maxBout = math.max(0, #(self.recordZipList or {}) - 1)
  self.recordUnZipList = {}
  local zip1 = self:DecodeZip(1)
  if not zip1 or not zip1[1] then
    self:PlayFailed("分段录像缺少 InitBattle")
    return
  end
  local firstRecord = zip1[1]
  self._firstRecord = firstRecord
  self._initRecord = firstRecord
  self._initMsgData = firstRecord.msgData
  self._battleEngineUuid = firstRecord.msgData and firstRecord.msgData.battleEngineUuid
  self._replayStartTime = firstRecord.time
  Logger.Info("BattleReplayData FirstRecord(lazy):", table.tostring(firstRecord))
  self:RebuildPlayWindowFrom(1, 2)
  for boutNumber, recoverData in pairs(self._serverRecoverMap) do
    self._boutSnapshotMap[boutNumber] = {
      recoverData = BattleReplaySeekUtils.NormalizeServerRecoverData(recoverData, boutNumber),
      zipIndex = self:GetBoutZipIndex(boutNumber),
      localIndex = nil,
      recordIndex = nil
    }
  end
end

function BattleReplayPlayer:DecodeZip(zipIndex)
  if not (zipIndex and self.recordZipList) or not self.recordZipList[zipIndex] then
    return nil
  end
  self._zipCache = self._zipCache or {}
  local cached = self._zipCache[zipIndex]
  if cached then
    return cached
  end
  local ok, records = xpcall(function()
    return cmsgpack.unpack(lz4.decompress(self.recordZipList[zipIndex]))
  end, debug.traceback)
  if not ok or not records then
    Logger.Error("BattleReplayPlayer DecodeZip 失败 zipIndex=%s err=%s", tostring(zipIndex), tostring(records))
    return nil
  end
  self._zipCache[zipIndex] = records
  return records
end

function BattleReplayPlayer:ClearCachedRecordDeletedFlags()
  local function clearRecord(record)
    local msgData = record and record.msgData
    
    if not msgData then
      return
    end
    msgData.isDeleted = false
    for _, frame in ipairs(msgData.frameList or {}) do
      frame.isDeleted = false
    end
  end
  
  if self._zipCache then
    for _, records in pairs(self._zipCache) do
      for _, record in ipairs(records or {}) do
        clearRecord(record)
      end
    end
  end
  for _, record in ipairs(self.recordUnZipList or {}) do
    clearRecord(record)
  end
end

function BattleReplayPlayer:RebuildPlayWindowFrom(zipIndex, localIndex)
  self.recordUnZipList = {}
  self._appendZipIndex = zipIndex
  self._appendLocalIndex = localIndex or 1
  self._playedRecordIndex = 0
  self:ClearCachedRecordDeletedFlags()
end

function BattleReplayPlayer:EnsurePlayRecord(recordIndex)
  if not recordIndex or recordIndex < 1 then
    return
  end
  self.recordUnZipList = self.recordUnZipList or {}
  while recordIndex > #self.recordUnZipList do
    local zipIndex = self._appendZipIndex
    if not zipIndex or zipIndex > #(self.recordZipList or {}) then
      return
    end
    local records = self:DecodeZip(zipIndex)
    if not records then
      return
    end
    local startLocal = self._appendLocalIndex or 1
    for localIndex = startLocal, #records do
      table.insert(self.recordUnZipList, records[localIndex])
    end
    self._appendZipIndex = zipIndex + 1
    self._appendLocalIndex = 1
  end
end

function BattleReplayPlayer:FindAnchorLocalIndex(records, boutNumber)
  return BattleReplaySeekUtils.FindBoutAnchorRecordIndex(records, boutNumber)
end

function BattleReplayPlayer:CollectBoutRecordList(startBout, endBout, startAfterAnchorBout)
  local list = {}
  local startZip = self:GetBoutZipIndex(startBout)
  local endZip = self:GetBoutZipIndex(endBout)
  for zipIndex = startZip, endZip do
    local records = self:DecodeZip(zipIndex)
    if records then
      local beginLocal = 1
      if zipIndex == startZip and startAfterAnchorBout then
        local anchorLocal = self:FindAnchorLocalIndex(records, startAfterAnchorBout)
        if anchorLocal then
          beginLocal = anchorLocal + 1
        end
      end
      if 1 == zipIndex and 1 == beginLocal and self._initRecord and records[1] == self._initRecord then
        beginLocal = 2
      elseif 1 == zipIndex and 1 == beginLocal and records[1] and records[1].msgId == BattleCommand.rd_InitBattle then
        beginLocal = 2
      end
      for localIndex = beginLocal, #records do
        table.insert(list, records[localIndex])
      end
    end
  end
  return list
end

function BattleReplayPlayer:EnsureLazyBoutSnapshot(targetBout)
  if not targetBout or targetBout < 1 or targetBout > self._maxBout then
    return nil
  end
  local cached = self._boutSnapshotMap and self._boutSnapshotMap[targetBout]
  if cached and cached.localIndex and cached.recoverData then
    return cached
  end
  local serverBout = BattleReplaySeekUtils.FindNearestServerBout(self._serverRecoverMap, targetBout)
  local zipIndex = self:GetBoutZipIndex(targetBout)
  local targetZipRecords = self:DecodeZip(zipIndex)
  local anchorLocal = self:FindAnchorLocalIndex(targetZipRecords, targetBout)
  if not anchorLocal then
    Logger.Warn("EnsureLazyBoutSnapshot 无锚点 bout=%s", tostring(targetBout))
    return nil
  end
  local recoverData
  if serverBout == targetBout and self._serverRecoverMap[targetBout] then
    recoverData = BattleReplaySeekUtils.NormalizeServerRecoverData(self._serverRecoverMap[targetBout], targetBout)
  elseif serverBout and serverBout > 0 then
    local baseRecover = BattleReplaySeekUtils.NormalizeServerRecoverData(self._serverRecoverMap[serverBout], serverBout)
    local segmentList = self:CollectBoutRecordList(serverBout, targetBout, serverBout)
    local segmentMap = BattleReplaySeekUtils.BuildSegmentBoutSnapshots(baseRecover, nil, segmentList, targetBout, {
      [serverBout] = {recordIndex = 1, recoverData = baseRecover}
    })
    local segSnap = segmentMap[targetBout]
    if not segSnap then
      Logger.Warn("EnsureLazyBoutSnapshot 段投影失败 bout=%s base=%s", tostring(targetBout), tostring(serverBout))
      return nil
    end
    recoverData = segSnap.recoverData
    for boutNumber, snap in pairs(segmentMap) do
      if boutNumber ~= serverBout then
        local bZip = self:GetBoutZipIndex(boutNumber)
        local bRecords = self:DecodeZip(bZip)
        local bLocal = self:FindAnchorLocalIndex(bRecords, boutNumber)
        if bLocal then
          self._boutSnapshotMap[boutNumber] = {
            recoverData = snap.recoverData,
            zipIndex = bZip,
            localIndex = bLocal + 1
          }
        end
      end
    end
  else
    local segmentList = self:CollectBoutRecordList(0, targetBout, nil)
    local segmentMap = BattleReplaySeekUtils.BuildSegmentBoutSnapshots(nil, self._initMsgData, segmentList, targetBout, nil)
    local segSnap = segmentMap[targetBout]
    if not segSnap then
      Logger.Warn("EnsureLazyBoutSnapshot Init 段投影失败 bout=%s", tostring(targetBout))
      return nil
    end
    recoverData = segSnap.recoverData
    for boutNumber, snap in pairs(segmentMap) do
      local bZip = self:GetBoutZipIndex(boutNumber)
      local bRecords = self:DecodeZip(bZip)
      local bLocal = self:FindAnchorLocalIndex(bRecords, boutNumber)
      if bLocal then
        self._boutSnapshotMap[boutNumber] = {
          recoverData = snap.recoverData,
          zipIndex = bZip,
          localIndex = bLocal + 1
        }
      end
    end
  end
  local snapshot = {
    recoverData = recoverData,
    zipIndex = zipIndex,
    localIndex = anchorLocal + 1
  }
  self._boutSnapshotMap[targetBout] = snapshot
  return snapshot
end

function BattleReplayPlayer:UnZipList(recordZips)
  local unZippedRecords = {}
  for zipIndex, list in ipairs(recordZips) do
    local decompressedData = lz4.decompress(self.recordZipList[zipIndex])
    local unZipData = cmsgpack.unpack(decompressedData)
    for i, data in ipairs(unZipData) do
      table.insert(unZippedRecords, data)
    end
  end
  return unZippedRecords
end

function BattleReplayPlayer:SaveRecordList(unpackedData)
  local unZippedRecords = {}
  local recordZips = unpackedData.recordZips
  for zipIndex, list in ipairs(recordZips) do
    print("-------------------zipIndex and index of count", zipIndex, #list)
    local decompressedData = lz4.decompress(self.recordZipList[zipIndex])
    local unZipData = cmsgpack.unpack(decompressedData)
    for i, data in ipairs(unZipData) do
      table.insert(unZippedRecords, data)
    end
  end
  unpackedData.unZippedRecord = unZippedRecords
end

function BattleReplayPlayer:CreateDownloadTimeoutTimer()
  self:ClearDownloadTimeoutTimer()
  local timeOut = DT.GetOriginalConstant("ReplayDownloadTime", 20)
  self._timeoutTimer = TimerManager.Instance:CreateTimer(timeOut, 0, nil, function()
    self:PlayFailed(LT.Text("TimeoutText"))
  end)
end

function BattleReplayPlayer:ClearDownloadTimeoutTimer()
  if self._timeoutTimer then
    TimerManager.Instance:StopTimer(self._timeoutTimer)
    self._timeoutTimer = nil
  end
end

function BattleReplayPlayer:PlayFailed(errorCode)
  local tipsCfg = DT.TipsType.PVEReplayErrorTips
  Alert.ShowStr(string.format("%s(%s)", tipsCfg.Desc, errorCode))
  EventMgr.Instance.BattleReplayFailed:Dispatch()
end

return BattleReplayPlayer
