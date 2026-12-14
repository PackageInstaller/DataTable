local PvpSpectateDataUtils = {}
PvpSpectateDataUtils.SessionState = {
  Idle = 0,
  Loading = 1,
  Watching = 2,
  Kicked = 3,
  Finished = 4
}
PvpSpectateDataUtils.SpectateFailReason = {
  Banned = "Banned",
  NotCorrelation = "NotCorrelation",
  NotOpened = "NotOpened",
  Offline = "Offline",
  FeatureLocked = "FeatureLocked"
}
local _spectateList = {}
local _listCacheValid = false
local _listRequesting = false
local ListRequestCd = 1
local _lastListRequestTime
local _allowSpectate = false
local _allowSpectateInited = false
local _sessionState = PvpSpectateDataUtils.SessionState.Idle
local _targetUid, _targetMode, _battleUuid, _sourceUrl, _sourceArgs
local _spectatorList = {}
local _watchingTargetUid = 0
local _pendingBattleFinish = false
local _pendingRecoverUid, _enterWatchTimerId, _CancelEnterWatchTimer
local EnterWatchTimeout = 30

function PvpSpectateDataUtils.ResetAll()
  _spectateList = {}
  _listCacheValid = false
  _listRequesting = false
  _lastListRequestTime = nil
  _allowSpectate = false
  _allowSpectateInited = false
  _sessionState = PvpSpectateDataUtils.SessionState.Idle
  _targetUid = nil
  _targetMode = nil
  _battleUuid = nil
  _sourceUrl = nil
  _sourceArgs = nil
  _spectatorList = {}
  _pendingBattleFinish = false
  _watchingTargetUid = 0
  _pendingRecoverUid = nil
  _CancelEnterWatchTimer()
end

function PvpSpectateDataUtils.IsAllowSpectate()
  return _allowSpectate and true or false
end

function PvpSpectateDataUtils.SetAllowSpectateFromSvr(enable)
  _allowSpectate = enable and true or false
  _allowSpectateInited = true
end

function PvpSpectateDataUtils.IsAllowSpectateInited()
  return _allowSpectateInited
end

function PvpSpectateDataUtils.ReqSetAllowSpectate(enable, failCallback)
  local enableBefore = _allowSpectate
  _allowSpectate = enable and true or false
  _allowSpectateInited = true
  ProtoManager.Instance:ReqServer("PvpRequest", "SetHideWatch", function(data)
    Logger.Info("[PvpSpectate] SetHideWatch success enable=", enable)
  end, function(data)
    _allowSpectate = enableBefore
    Logger.Info("[PvpSpectate] SetHideWatch fail rollback to=", enableBefore)
    if failCallback then
      failCallback(data)
    end
  end, enable and 0 or 1)
end

local function SortSpectateListByScore(list)
  local function GetTotalScore(item)
    local pvpData = item and item.pvpData
    
    local draftScore = pvpData and tonumber(pvpData.draftScore) or 0
    local prebuildScore = pvpData and tonumber(pvpData.prebuildScore) or 0
    return draftScore + prebuildScore
  end
  
  table.sort(list, function(a, b)
    return GetTotalScore(a) > GetTotalScore(b)
  end)
end

function PvpSpectateDataUtils.ReqSpectateList(callback)
  if _listRequesting then
    if callback then
      callback()
    end
    return
  end
  local curTime = TimeUtils.GetRealTime()
  if _lastListRequestTime and curTime - _lastListRequestTime < ListRequestCd then
    if callback then
      callback()
    end
    return
  end
  _listRequesting = true
  _lastListRequestTime = curTime
  ProtoManager.Instance:ReqServer("PvpRequest", "QueryWatchableList", function(data)
    _spectateList = data and data.list or {}
    SortSpectateListByScore(_spectateList)
    _listCacheValid = true
    _listRequesting = false
    Logger.Info("[PvpSpectate] QueryWatchableList success count=", #_spectateList)
    if callback then
      callback()
    end
  end, function(data, code)
    _listRequesting = false
    Logger.Info("[PvpSpectate] QueryWatchableList fail code=", code and code.code)
    if callback then
      callback()
    end
  end)
end

function PvpSpectateDataUtils.IsListCacheValid()
  return _listCacheValid
end

function PvpSpectateDataUtils.SetSpectateListFromSvr(list)
  _spectateList = list or {}
  SortSpectateListByScore(_spectateList)
  _listCacheValid = true
end

function PvpSpectateDataUtils.GetSpectateList()
  return _spectateList
end

function PvpSpectateDataUtils.IsInSpectateList(uid)
  for i = 1, #_spectateList do
    local item = _spectateList[i]
    if item and item.uid == uid then
      return true
    end
  end
  return false
end

function PvpSpectateDataUtils.CanSpectate(uid, isFromSvr)
  local _, isUnlock = PlayerDataUtils.IsFeatureUnlock(cd.FeatureId.PVP, 0)
  if not isUnlock then
    return false, PvpSpectateDataUtils.SpectateFailReason.FeatureLocked
  end
  if not uid then
    return false, PvpSpectateDataUtils.SpectateFailReason.NotCorrelation
  end
  if isFromSvr then
    return true, nil
  end
  if SocialDataUtils.IsBanned(uid) then
    return false, PvpSpectateDataUtils.SpectateFailReason.Banned
  end
  local facade = SocialDataUtils.GetFollowFacadeByUid(uid)
  if not facade then
    return false, PvpSpectateDataUtils.SpectateFailReason.NotCorrelation
  end
  if facade.relation ~= SocialDefine.SocialRelationType.Cor then
    return false, PvpSpectateDataUtils.SpectateFailReason.NotCorrelation
  end
  local hideWatch = facade.pvpData and tonumber(facade.pvpData.hideWatch)
  if 0 ~= hideWatch then
    return false, PvpSpectateDataUtils.SpectateFailReason.NotOpened
  end
  local state = facade.state
  local legalStates = {
    [SocialDefine.OnlineState.PVP] = true,
    [SocialDefine.OnlineState.PVPPreBuilt] = true,
    [SocialDefine.OnlineState.PVPDraft] = true,
    [SocialDefine.OnlineState.PVPPwdPrebuilt] = true,
    [SocialDefine.OnlineState.PVPPwdDraft] = true
  }
  if not legalStates[state] then
    return false, PvpSpectateDataUtils.SpectateFailReason.Offline
  end
  return true, nil
end

function PvpSpectateDataUtils.GetSpectateFailTipsId(reason)
  local tipsId
  if reason == PvpSpectateDataUtils.SpectateFailReason.NotCorrelation then
    tipsId = "PvpSpectateNotCorAttentionTip"
  elseif reason == PvpSpectateDataUtils.SpectateFailReason.NotOpened then
    tipsId = "PvpSpectateNotOpenTip"
  elseif reason == PvpSpectateDataUtils.SpectateFailReason.Offline then
    tipsId = "PvpSpectateNotOnlineTip"
  elseif reason == PvpSpectateDataUtils.SpectateFailReason.FeatureLocked then
    tipsId = 100005
  end
  if tipsId and not DT.TipsType[tipsId] then
    return nil
  end
  return tipsId
end

function _CancelEnterWatchTimer()
  if _enterWatchTimerId then
    TimerManager.Instance:StopTimer(_enterWatchTimerId)
    _enterWatchTimerId = nil
  end
end

local function _StartEnterWatchTimer()
  _CancelEnterWatchTimer()
  _enterWatchTimerId = TimerManager.Instance:CreateTimer(EnterWatchTimeout, 0, nil, function()
    _enterWatchTimerId = nil
    if PvpSpectateDataUtils.GetSessionState() ~= PvpSpectateDataUtils.SessionState.Loading then
      return
    end
    Logger.Info("[PvpSpectate] enter watch timeout: no battle data in ", EnterWatchTimeout, "s")
    Alert.ShowStr(LT.Text("TimeoutText"))
    PvpSpectateDataUtils.ExitSpectateWithoutPanel(false)
  end)
end

function PvpSpectateDataUtils.RequestEnterSpectate(uid, returnInfo, isFromSvr)
  local isOk, reason = PvpSpectateDataUtils.CanSpectate(uid, isFromSvr)
  if not isOk then
    local tipsId = PvpSpectateDataUtils.GetSpectateFailTipsId(reason)
    if tipsId then
      Alert.Show(tipsId)
    end
    return
  end
  if PvpSpectateDataUtils.IsSpectating() then
    return
  end
  local sourceUrl = returnInfo and returnInfo.url or UIManager.Instance:GetTopFullScreenPanel()
  local sourceArgs = returnInfo and returnInfo.args or nil
  PvpSpectateDataUtils.BeginSession(uid, nil, nil, sourceUrl, sourceArgs)
  UIManager.Instance:Reopen(Urls.BattleReplayWaitPanel, LT.Text("PvpSpectateWaitTitle"), LT.Text("PvpSpectateWaitTip"), function()
    _CancelEnterWatchTimer()
    PvpSpectateDataUtils.EndSession(PvpSpectateDataUtils.SessionState.Idle)
    PvpSpectateDataUtils.ReqExitSpectate()
  end)
  PvpSpectateDataUtils.ReqStartSpectate(uid, function(data)
    PvpSpectateDataUtils.SetSessionBattleInfo(data and data.mode, data and data.battleUuid)
    if PvpSpectateDataUtils.GetSessionState() ~= PvpSpectateDataUtils.SessionState.Loading then
      PvpSpectateDataUtils.ReqExitSpectate()
      return
    end
    _StartEnterWatchTimer()
  end, function()
    UIManager.Instance:CloseByUrl(Urls.BattleReplayWaitPanel)
    PvpSpectateDataUtils.EndSession(PvpSpectateDataUtils.SessionState.Idle)
  end)
end

function PvpSpectateDataUtils.BeginSession(uid, mode, battleUuid, sourceUrl, sourceArgs)
  _targetUid = uid
  _targetMode = mode
  _battleUuid = battleUuid
  _sourceUrl = sourceUrl
  _sourceArgs = sourceArgs
  _sessionState = PvpSpectateDataUtils.SessionState.Loading
  _pendingBattleFinish = false
end

function PvpSpectateDataUtils.OnEnterWatchScene()
  _CancelEnterWatchTimer()
  if _sessionState == PvpSpectateDataUtils.SessionState.Loading then
    _sessionState = PvpSpectateDataUtils.SessionState.Watching
  end
end

function PvpSpectateDataUtils.OnWatchDraftSynced()
  if not PvpSpectateDataUtils.IsSpectating() then
    return
  end
  _CancelEnterWatchTimer()
end

function PvpSpectateDataUtils.EndSession(state)
  if state == PvpSpectateDataUtils.SessionState.Kicked or state == PvpSpectateDataUtils.SessionState.Finished then
    _sessionState = state
  else
    _sessionState = PvpSpectateDataUtils.SessionState.Idle
  end
end

function PvpSpectateDataUtils.ClearSession()
  _sessionState = PvpSpectateDataUtils.SessionState.Idle
  _targetUid = nil
  _targetMode = nil
  _battleUuid = nil
  _sourceUrl = nil
  _sourceArgs = nil
  _spectatorList = {}
  _pendingBattleFinish = false
  _watchingTargetUid = 0
end

function PvpSpectateDataUtils.StashPendingBattleFinish()
  _pendingBattleFinish = true
end

function PvpSpectateDataUtils.ExitSpectateWithoutPanel(showKickedTip)
  if bg and bg.battlePanel then
    return
  end
  if not PvpSpectateDataUtils.IsSpectating() then
    return
  end
  Logger.Info("[PvpSpectate] exit spectate without battle panel, kicked=", showKickedTip)
  PvpSpectateDataUtils.ClearPendingBattleFinish()
  if showKickedTip then
    Alert.ShowStr(LT.Text("PvpSpectateNotKickTip"))
  end
  UIManager.Instance:CloseByUrl(Urls.BattleReplayWaitPanel)
  UIManager.Instance:CloseByUrl(Urls.PvpDraftView)
  UIManager.Instance:CloseByUrl(Urls.PvpDraftAdjustTeamView)
  PvpSpectateDataUtils.ReqExitSpectate()
  PvpSpectateDataUtils.EndSession(PvpSpectateDataUtils.SessionState.Idle)
  TimerManager.Instance:CreateTimer(0.1, 0, nil, function()
    if bg and bg.battleRender then
      BattleManager.Instance:DisposeCurrentBattle()
    end
    if bg then
      bg.isSpectate = false
    end
    SceneMgr.Instance:EnterTown()
    if not UIManager.Instance:GetWindow(Urls.MainPanel) then
      UIManager.Instance:Reopen(Urls.MainPanel)
    end
    local returnUrl, returnArgs = PvpSpectateDataUtils.GetReturnInfo()
    if returnUrl then
      UIManager.Instance:Reopen(returnUrl, table.unpack(returnArgs or {}))
    end
    PvpSpectateDataUtils.ClearSession()
  end)
end

function PvpSpectateDataUtils.ShowSpectateSettleTipAndExit(data)
  _CancelEnterWatchTimer()
  local isWin = nil ~= data and data.winnerId == PvpSpectateDataUtils.GetTargetUid()
  local url = isWin and Urls.PvpBattleWinTip or Urls.PvpBattleFailTip
  if UIManager.Instance:GetWindow(url) then
    return
  end
  UIManager.Instance:Reopen(url, function()
    PvpSpectateDataUtils.ExitSpectateWithoutPanel(false)
  end)
end

function PvpSpectateDataUtils.OnWatchingChangeFallback(data)
  if not data or data.changeReason ~= "kicked" then
    return
  end
  PvpSpectateDataUtils.ExitSpectateWithoutPanel(true)
end

function PvpSpectateDataUtils.ClearPendingBattleFinish()
  _pendingBattleFinish = false
end

function PvpSpectateDataUtils.ConsumePendingBattleFinish()
  if not _pendingBattleFinish then
    return false
  end
  _pendingBattleFinish = false
  return true
end

function PvpSpectateDataUtils.GetSessionState()
  return _sessionState
end

function PvpSpectateDataUtils.IsSpectating()
  return _sessionState == PvpSpectateDataUtils.SessionState.Loading or _sessionState == PvpSpectateDataUtils.SessionState.Watching
end

function PvpSpectateDataUtils.IsWatching()
  return _sessionState == PvpSpectateDataUtils.SessionState.Watching
end

function PvpSpectateDataUtils.GetTargetUid()
  return _targetUid
end

function PvpSpectateDataUtils.GetTargetMode()
  return _targetMode
end

function PvpSpectateDataUtils.GetBattleUuid()
  return _battleUuid
end

function PvpSpectateDataUtils.GetReturnInfo()
  return _sourceUrl, _sourceArgs
end

function PvpSpectateDataUtils.SetSessionBattleInfo(mode, battleUuid)
  _targetMode = mode
  _battleUuid = battleUuid
end

function PvpSpectateDataUtils.OnWatchingChange(data)
  local targetUid = tonumber(data and data.targetUid) or 0
  _watchingTargetUid = targetUid
  if 0 ~= targetUid then
    return
  end
  if not PvpSpectateDataUtils.IsSpectating() then
    return
  end
  Logger.Info("[PvpSpectate] OnWatchingChange ended, reason=", data and data.changeReason)
  PvpSpectateDataUtils.StashPendingBattleFinish()
end

function PvpSpectateDataUtils.GetWatchingTargetUid()
  return _watchingTargetUid
end

function PvpSpectateDataUtils.EnterWatchBattle(battleInfo, replayMsgId, replayMsgData)
  local battleManager = BattleManager.Instance
  battleInfo = battleInfo or battleManager.pvpBattleInfo
  if not battleInfo then
    Logger.Info("[PvpSpectate] EnterWatchBattle pending: 进战数据未就位，等待服务端战斗消息驱动")
    return
  end
  if not battleInfo.battleTid then
    local tidList = DT.GetOriginalConstant("PVPBattleConfigList")
    battleInfo.battleTid = tidList and tidList[1]
    Logger.Warn("[PvpSpectate] EnterWatchBattle 进战数据缺 battleTid，兜底使用 PVP 战斗配置列表首项 battleTid = ", battleInfo.battleTid)
    if not battleInfo.battleTid then
      Logger.Error("[PvpSpectate] EnterWatchBattle 进战数据缺 battleTid 且无 PVP 战斗配置兜底，等待服务端消息携带 battleTid/scendId")
      return
    end
  end
  battleInfo.svrRunBattle = false
  battleInfo.isReplay = true
  battleInfo.isSpectate = true
  battleInfo.watchPlayerUid = PvpSpectateDataUtils.GetTargetUid() or PvpSpectateDataUtils.GetWatchingTargetUid()
  battleInfo.gameplayType = battleInfo.gameplayType or bc.BattleGameplayType.PVP
  bg.isReplay = true
  bg.isSpectate = true
  StageExitPanelManager.Instance:Clear()
  UIManager.Instance:CloseAllExcept()
  PvPSettleDataUtils.Reset()
  battleManager.pvpBattleInfo = battleInfo
  EventMgr.Instance.PvPEnterBattle:Dispatch()
  if not bg.battleRender or bg.battleData ~= battleInfo then
    return
  end
  bg.battleDataCenter.isInit = true
  PvpSpectateDataUtils.OnEnterWatchScene()
  UIManager.Instance:CloseByUrl(Urls.BattleReplayWaitPanel)
  if replayMsgId then
    battleManager:OnReceiveBattleCommand(replayMsgId, replayMsgData)
  end
end

function PvpSpectateDataUtils.SetSpectatorList(list)
  _spectatorList = list or {}
end

function PvpSpectateDataUtils.OnSpectatorEnter(spectator)
  if not spectator or not spectator.uid then
    return
  end
  _spectatorList[spectator.uid] = spectator
end

function PvpSpectateDataUtils.OnSpectatorLeave(uid)
  if nil == uid then
    return
  end
  _spectatorList[uid] = nil
end

function PvpSpectateDataUtils.GetSpectatorList()
  return _spectatorList
end

function PvpSpectateDataUtils.GetSpectatorCount()
  local count = 0
  for _ in pairs(_spectatorList) do
    count = count + 1
  end
  return count
end

function PvpSpectateDataUtils.ApplyWatcherListChange(data)
  if not data then
    return
  end
  if data.changeType == CommonDefine.ChangeType.All then
    local list = {}
    for uid, info in pairs(data.list or {}) do
      local uidNum = tonumber(uid) or uid
      list[uidNum] = {
        uid = uidNum,
        nodeInstance = info and info.nodeInstance,
        name = info and info.name
      }
    end
    PvpSpectateDataUtils.SetSpectatorList(list)
    return
  end
  for uid, item in pairs(data) do
    if type(item) == "table" then
      local uidNum = tonumber(item.uid) or tonumber(uid) or uid
      if item.changeType == CommonDefine.ChangeType.Add then
        PvpSpectateDataUtils.OnSpectatorEnter({
          uid = uidNum,
          nodeInstance = item.info and item.info.nodeInstance,
          name = item.info and item.info.name
        })
      elseif item.changeType == CommonDefine.ChangeType.Remove then
        PvpSpectateDataUtils.OnSpectatorLeave(uidNum)
      end
    end
  end
end

function PvpSpectateDataUtils.ReqStartSpectate(uid, successCallback, failCallback)
  ProtoManager.Instance:ReqServer("PvpRequest", "WatchPvp", function(data)
    Logger.Info("[PvpSpectate] StartSpectate success uid=", uid)
    if successCallback then
      successCallback(data)
    end
  end, function(data)
    Logger.Info("[PvpSpectate] StartSpectate fail uid=", uid)
    if failCallback then
      failCallback(data)
    end
  end, uid)
end

function PvpSpectateDataUtils.ReqExitSpectate()
  local targetUid = _targetUid or 0 ~= _watchingTargetUid and _watchingTargetUid or nil
  Logger.Info("[PvpSpectate] ReqExitSpectate targetUid=", targetUid)
  ProtoManager.Instance:ReqServer("PvpRequest", "ExitWatchPvp", function(data)
    Logger.Info("[PvpSpectate] ExitWatchPvp success")
  end, function(data)
    Logger.Info("[PvpSpectate] ExitWatchPvp fail")
  end, targetUid)
end

function PvpSpectateDataUtils.SetPendingRecoverUid(uid)
  _pendingRecoverUid = uid and 0 ~= uid and uid or nil
end

function PvpSpectateDataUtils.OnEnterTownTriggerRecover()
  if not _pendingRecoverUid then
    return
  end
  local pendingUid = _pendingRecoverUid
  _pendingRecoverUid = nil
  if PvpSpectateDataUtils.IsSpectating() or 0 ~= PvpSpectateDataUtils.GetWatchingTargetUid() then
    Logger.Info("[PvpSpectate] pending recover skipped: session exists")
    return
  end
  Logger.Info("[PvpSpectate] pending recover trigger on enter town, uid=", pendingUid)
  PvpSpectateDataUtils.ReqRecoverWatchPvp(pendingUid)
end

function PvpSpectateDataUtils.ReqRecoverWatchPvp(targetUid)
  if nil == targetUid or 0 == targetUid then
    return
  end
  
  local function successCallback(data)
    local recoveredUid = data and tonumber(data.targetUid) or 0
    Logger.Info("[PvpSpectate] RecoverWatchPvp targetUid=", recoveredUid)
    if 0 ~= recoveredUid then
      PvpSpectateDataUtils.BeginSession(recoveredUid, nil, nil, nil, nil)
    end
  end
  
  local function failCallback()
    Logger.Info("[PvpSpectate] RecoverWatchPvp no watch record")
  end
  
  ProtoManager.Instance:ReqServer("PvpRequest", "RecoverWatchPvp", function(data)
    Logger.Info("[PvpSpectate] RecoverWatchPvp success")
    if successCallback then
      successCallback(data)
    end
  end, function(data)
    Logger.Info("[PvpSpectate] RecoverWatchPvp fail")
    if failCallback then
      failCallback(data)
    end
  end)
end

function PvpSpectateDataUtils.ReqKickSpectator(uid, successCallback, failCallback)
  ProtoManager.Instance:ReqServer("PvpRequest", "KickWatcher", function(data)
    PvpSpectateDataUtils.OnSpectatorLeave(uid)
    if successCallback then
      successCallback()
    end
  end, function(data)
    Logger.Info("[PvpSpectate] KickSpectator fail uid=", uid)
    if failCallback then
      failCallback(data)
    end
  end, uid)
end

function PvpSpectateDataUtils.ReqKickAllSpectator(successCallback, failCallback)
  ProtoManager.Instance:ReqServer("PvpRequest", "KickWatcher", function(data)
    if successCallback then
      successCallback()
    end
  end, function(data)
    Logger.Info("[PvpSpectate] KickAllSpectator fail")
    if failCallback then
      failCallback(data)
    end
  end)
end

function PvpSpectateDataUtils.ReqGetWatcherList(successCallback, failCallback)
  ProtoManager.Instance:ReqServer("PvpRequest", "GetWatcherList", function(data)
    Logger.Info("[PvpSpectate] GetWatcherList success")
    if data and data.watcherUid2Info ~= nil then
      local allData = {
        changeType = CommonDefine.ChangeType.All,
        list = data.watcherUid2Info
      }
      PvpSpectateDataUtils.ApplyWatcherListChange(allData)
      ProtoManager.Instance.RoleResponse:Dispatch("OnWatcherListChange", allData)
    end
    if successCallback then
      successCallback(data)
    end
  end, function(data)
    Logger.Info("[PvpSpectate] GetWatcherList fail")
    if failCallback then
      failCallback(data)
    end
  end)
end

GlobalDispatcher:AddListener(NotifyId.OnEnterTown, PvpSpectateDataUtils.OnEnterTownTriggerRecover)
ProtoBase.RegisterDispatcher(PvpSpectateDataUtils, "Role", "OnWatchingChange", PvpSpectateDataUtils.OnWatchingChangeFallback)
return PvpSpectateDataUtils
