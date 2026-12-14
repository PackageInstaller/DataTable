local DRAW_STEP = {
  MarchIn = "MarchIn",
  Idle = "Idle",
  InsertKey = "InsertKey",
  Result = "Result",
  Finish = "Finish"
}
local DRAW_STEP_ORDER = {
  [DRAW_STEP.MarchIn] = 1,
  [DRAW_STEP.Idle] = 2,
  [DRAW_STEP.InsertKey] = 3,
  [DRAW_STEP.Result] = 4,
  [DRAW_STEP.Finish] = 5
}
local MINI_ITEM_QUALITY_LEVEL = 3
local SummonSkinResultView, Super = NewClass("SummonSkinResultView", BaseView)
SummonSkinResultView.uiResCls = UI_Summon_Skin_Result_PanelResource

function SummonSkinResultView:ctor(drawFunc)
  Super.ctor(self)
  self._drawFunc = drawFunc
  self._rewardLevel = nil
  self._reqDraw = false
  self._insertKeyFinished = false
  self._curStep = nil
  self._skinItemTid = nil
  self._skinTransData = nil
  self.assumedOpenAnimTime = 0.1
  self._skipMarchIn = ClientDataUtils.GetClientSubData(cd.ClientSubKey.PlayedSkinSummon)
  ClientDataUtils.SetClientSubData(cd.ClientSubKey.PlayedSkinSummon, cd.NumberTrue)
end

function SummonSkinResultView:OnBuildView()
  self:InitTimelineRoot()
end

function SummonSkinResultView:RegisterNotifications()
end

function SummonSkinResultView:RegisterEvents()
  self:SetSummonWord()
  self:PlayEnterSound()
  self:SetLayerVisible(false)
  self:_BindDrawEvents()
  self:StartDrawAnim()
  GyroscopeManager.Instance:HideBg()
  UpdateBeat.Instance:Add(self.UpdateHideOtherVideo, self)
  LateUpdateBeat.Instance:Add(self.UpdateHideOtherVideo, self)
end

function SummonSkinResultView:OnEnterView()
  Super.OnEnterView(self)
end

function SummonSkinResultView:OnExitView()
  AudioManager.Instance:PostSoundEvent("SET_STATE_ANIM_FASHION_SUM")
  LateUpdateBeat.Instance:Remove(self.UpdateHideOtherVideo, self)
  UpdateBeat.Instance:Remove(self.UpdateHideOtherVideo, self)
  GyroscopeManager.Instance:ShowBg()
  self:DisposeTimeline()
  self:SetLayerVisible(true)
  if self._drawSkinQueue then
    self._drawSkinQueue:OnDestroy()
    self._drawSkinQueue = nil
  end
  Super.OnExitView(self)
end

function SummonSkinResultView:StartDrawAnim()
  self._drawSkinQueue = Z1Queue()
  self._drawSkinQueue:Insert(DRAW_STEP.MarchIn, function()
    self._curStep = DRAW_STEP.MarchIn
    if not self._skipMarchIn then
      self:PlayMarchInTimeline()
      self:PrepareIdleTimeline()
    else
      self:PrepareIdleTimeline()
      self:RunStep(DRAW_STEP.Idle)
    end
  end)
  self._drawSkinQueue:Insert(DRAW_STEP.Idle, function()
    self._curStep = DRAW_STEP.Idle
    self:PlayIdleTimeline()
    self:PrepareInsertKeyTimeline()
  end)
  self._drawSkinQueue:Insert(DRAW_STEP.InsertKey, function()
    self._curStep = DRAW_STEP.InsertKey
    self:PlayInsertKeyTimeline()
  end)
  self._drawSkinQueue:Insert(DRAW_STEP.Result, function()
    self._curStep = DRAW_STEP.Result
    self:StopIdleTimeline()
    self:PlayResultTimeline(self._rewardLevel)
  end)
  self._drawSkinQueue:Insert(DRAW_STEP.Finish, function()
    self._curStep = DRAW_STEP.Finish
    self:ShowSkinRewards()
  end)
end

function SummonSkinResultView:ShowSkinRewards()
  if self._skinItemTid then
    UIAsyncLoadMgr.Instance:PrecreatePanel(Urls.SummonNewItemPanel)
    UIManager.Instance:Reopen(Urls.SummonSkinResultNextPanel, self._skinItemTid, System.fn(self, self.Close), self._skinTransData or {})
  else
    self:Close()
  end
end

function SummonSkinResultView:RunStep(step)
  if not (self._drawSkinQueue and self._curStep) or not step then
    return
  end
  if step == DRAW_STEP.Result and (not self._rewardLevel or not self._insertKeyFinished) then
    return
  end
  local curOrder = DRAW_STEP_ORDER[self._curStep]
  local stepOrder = DRAW_STEP_ORDER[step]
  if 1 == stepOrder - curOrder then
    self._drawSkinQueue:Next()
  end
end

function SummonSkinResultView:UpdateHideOtherVideo()
  if not self._curStep then
    return
  end
  local stepOrder = DRAW_STEP_ORDER[self._curStep]
  if self._curStep ~= DRAW_STEP.Idle and self.idleTimelinePlayer then
    self:PauseTimeline(self.idleTimelinePlayer)
  end
  if stepOrder < DRAW_STEP_ORDER[DRAW_STEP.InsertKey] and self.insertKeyTimePlayer then
    self:PauseTimeline(self.insertKeyTimePlayer)
  end
  if self._curStep ~= DRAW_STEP.Result and self.resultTimelinePlayer then
    self:PauseTimeline(self.resultTimelinePlayer)
    self.resultTimelinePlayer:HideVideoPlayers()
    if not self._resultTimelineTicker then
      self._resultTimelineTicker = self:BindTimer(0.03, 0, nil, function()
        self._resultTimelineTicker = nil
        self:PauseTimeline(self.resultTimelinePlayer)
      end)
    end
  end
end

function SummonSkinResultView:SetSummonWord()
  self.ui.Text_Summon:SetActive(false)
  self:SetText(self.ui.Text_Summon, LT.Text("TapToSummon"))
  self._summonWordTicker = self:BindTimer(0.1, 0, nil, function()
    self._summonWordTicker = nil
    if self._curStep == DRAW_STEP.Idle then
      self.ui.Text_Summon:SetActive(true)
    end
  end)
end

function SummonSkinResultView:PlayEnterSound()
  AudioManager.Instance:PostSoundEvent("SET_STATE_ANIM_FASHION_MARCHIN")
  if not self._skipMarchIn then
    AudioManager.Instance:PostSoundEvent("PLAY_ANIM_FASHION_MARCHIN")
  end
end

function SummonSkinResultView:_BindDrawEvents()
  self.ui.Btn_Skip:SetActive(true)
  self:BindTimer(0.5, 0, nil, function()
    self:AddButtonClickListener(self.ui.Mask, function()
      self:OnTouchToDraw()
    end)
  end)
  self:AddButtonClickListener(self.ui.Btn_Skip, function()
    self:OnBtnSkip()
  end)
  self:BindEvent(EventMgr.Instance.TurntableRewardLevel, function(level)
    self:OnTurntableRewardLevel(level)
  end)
  self:BindEvent(EventMgr.Instance.UpdateBagEvent, function(datas)
    self:OnSyncReward(datas)
  end)
end

function SummonSkinResultView:OnTouchToDraw()
  if self._reqDraw then
    return
  end
  if self._curStep ~= DRAW_STEP.Idle then
    return
  end
  self.ui.Text_Summon:SetActive(false)
  if self._drawFunc then
    self._reqDraw = true
    self._drawFunc()
    self:RunStep(DRAW_STEP.InsertKey)
  end
end

function SummonSkinResultView:OnBtnSkip()
  self:SkipToDraw()
  if self._skinItemTid and self._curStep ~= DRAW_STEP.Finish then
    self:ShowSkinRewards()
  else
    self:Close()
  end
end

function SummonSkinResultView:SkipToDraw()
  if self._reqDraw then
    return
  end
  if self._drawFunc then
    self._reqDraw = true
    self._drawFunc()
  end
end

function SummonSkinResultView:OnTurntableRewardLevel(level)
  self._rewardLevel = math.min(MINI_ITEM_QUALITY_LEVEL, level)
  self:PrepareResultTimeline(self._rewardLevel)
  self:RunStep(DRAW_STEP.Result)
end

function SummonSkinResultView:OnSyncReward(datas)
  local isTurnReward = false
  for _, data in ipairs(datas) do
    if data.reason == cd.ItemReason.Turntable then
      isTurnReward = true
      local itemCfg = ItemDataUtils.GetItemConfig(data.tid)
      if itemCfg.Type == cd.ItemType.SkinItem and self._skinItemTid ~= data.tid then
        self._skinItemTid = data.tid
      end
      local transData = not data.transData and data.overflow and {
        tid = data.tid,
        num = data.changedNum,
        reason = data.reason
      }
      if transData and table.next(transData) ~= nil then
        self._skinTransData = transData
      end
    end
  end
  if not isTurnReward then
    return
  end
end

function SummonSkinResultView:InitTimelineRoot()
  local uiNodeTf = self.ui.uiNode.transform
  self.SummonSkinMarchInTimeline = CS.UnityEngine.GameObject("SummonSkinMarchInTimeline")
  self.SummonSkinMarchInTimeline.transform.parent = uiNodeTf
  self.SummonSkinIdleTimeline = CS.UnityEngine.GameObject("SummonSkinIdleTimeline")
  self.SummonSkinIdleTimeline.transform.parent = uiNodeTf
  self.SummonSkinInsertKeyTimeline = CS.UnityEngine.GameObject("SummonSkinInsertKeyTimeline")
  self.SummonSkinInsertKeyTimeline.transform.parent = uiNodeTf
  self.SummonSkinResultTimeline = CS.UnityEngine.GameObject("SummonSkinResultTimeline")
  self.SummonSkinResultTimeline.transform.parent = uiNodeTf
end

function SummonSkinResultView:SetLayerVisible(visible)
end

function SummonSkinResultView:DisposeTimeline()
  if self.idleTimelinePlayer then
    self.idleTimelinePlayer:Stop()
  end
  if self.resultTimelinePlayer then
    if self.resultTimelinePlayer.amPlayer then
      self.resultTimelinePlayer.amPlayer:RevertHideTracks()
    end
    self.resultTimelinePlayer:Stop()
  end
  if self.insertKeyTimePlayer then
    self.insertKeyTimePlayer:Stop()
  end
  if self.marchInTimelinePlayer then
    self.marchInTimelinePlayer:Stop()
  end
  if not IsNil(self.SummonSkinMarchInTimeline) then
    CS.UnityEngine.GameObject.Destroy(self.SummonSkinMarchInTimeline)
    CS.UnityEngine.GameObject.Destroy(self.SummonSkinIdleTimeline)
    CS.UnityEngine.GameObject.Destroy(self.SummonSkinInsertKeyTimeline)
    CS.UnityEngine.GameObject.Destroy(self.SummonSkinResultTimeline)
  end
end

function SummonSkinResultView:PauseTimeline(timelinePlayer)
  if timelinePlayer then
    timelinePlayer:Pause()
    timelinePlayer:HideVideoPlayers()
  end
end

function SummonSkinResultView:PlayTimeline(timelinePlayer)
  if timelinePlayer then
    timelinePlayer:Seek(0)
    timelinePlayer:Resume()
    timelinePlayer:ShowVideoPlayers()
  end
end

function SummonSkinResultView:ShowTimelineTrackByLevel(level)
  for showLevel, trackName in ipairs({
    "Effect_Orange",
    "Effect_Purple",
    "Effect_Blue"
  }) do
    if showLevel ~= level and self.resultTimelinePlayer and self.resultTimelinePlayer.amPlayer then
      self.resultTimelinePlayer.amPlayer:HideTrack(trackName)
    end
  end
end

function SummonSkinResultView:AddBindings(timelinePlayer)
end

function SummonSkinResultView:PlayMarchInTimeline()
  if not self.marchInTimelinePlayer then
    self.marchInTimelinePlayer = PortraitTimelinePlayer(self.SummonSkinMarchInTimeline)
  end
  local timelineConfig = TimelineConfig()
  timelineConfig.assetPath = "TimelineRoot/ClotherLottery/ClotherLottery_Result_MarchIn.prefab"
  
  function timelineConfig.OnBeforePlay()
    self:AddBindings(self.marchInTimelinePlayer)
  end
  
  function timelineConfig.onComplete()
    self:RunStep(DRAW_STEP.Idle)
  end
  
  self.marchInTimelinePlayer:Play(timelineConfig)
end

function SummonSkinResultView:PrepareIdleTimeline()
  if self.idleTimelinePlayer then
    return
  end
  self.idleTimelinePlayer = PortraitTimelinePlayer(self.SummonSkinIdleTimeline)
  local timelineConfig = TimelineConfig()
  timelineConfig.assetPath = "TimelineRoot/ClotherLottery/ClotherLottery_Idle.prefab"
  
  function timelineConfig.OnBeforePlay()
    self:AddBindings(self.idleTimelinePlayer)
  end
  
  timelineConfig.looping = 1000
  
  function timelineConfig.onComplete()
  end
  
  self.idleTimelinePlayer:Play(timelineConfig)
  self:PauseTimeline(self.idleTimelinePlayer)
end

function SummonSkinResultView:PlayIdleTimeline()
  if not self.idleTimelinePlayer then
    self:PrepareIdleTimeline()
  end
  if self._curStep == DRAW_STEP.Idle and not self._summonWordTicker then
    self.ui.Text_Summon:SetActive(true)
  end
  self:PlayTimeline(self.idleTimelinePlayer)
end

function SummonSkinResultView:StopIdleTimeline()
  if self.idleTimelinePlayer then
    self.idleTimelinePlayer:Stop()
  end
  self.ui.IdleTimeline:SetActive(false)
end

function SummonSkinResultView:PrepareInsertKeyTimeline()
  if not self.insertKeyTimePlayer then
    self.insertKeyTimePlayer = PortraitTimelinePlayer(self.SummonSkinInsertKeyTimeline)
    self.insertKeyTimePlayer.isSync = true
  end
  local timelineConfig = TimelineConfig()
  timelineConfig.assetPath = "TimelineRoot/ClotherLottery/ClotherLottery_Result.prefab"
  
  function timelineConfig.OnBeforePlay()
    self:AddBindings(self.insertKeyTimePlayer)
  end
  
  function timelineConfig.onComplete()
    self._insertKeyFinished = true
    self.insertKeyTimePlayer:Pause()
  end
  
  self.insertKeyTimePlayer:Play(timelineConfig)
  self:PauseTimeline(self.insertKeyTimePlayer)
end

function SummonSkinResultView:PlayInsertKeyTimeline()
  if not self.insertKeyTimePlayer then
    self:PrepareInsertKeyTimeline()
  end
  self:PlayTimeline(self.insertKeyTimePlayer)
  self:BindTimer(6, 0, nil, function()
    self._insertKeyFinished = true
    self:RunStep(DRAW_STEP.Result)
  end)
end

function SummonSkinResultView:PrepareResultTimeline(level)
  if not self.resultTimelinePlayer then
    self.resultTimelinePlayer = PortraitTimelinePlayer(self.SummonSkinResultTimeline)
    self.resultTimelinePlayer.isSync = true
  end
  local resultTimeline = {
    [1] = "TimelineRoot/ClotherLottery/ClotherLottery_Result_Orange.prefab",
    [2] = "TimelineRoot/ClotherLottery/ClotherLottery_Result_Purple.prefab",
    [3] = "TimelineRoot/ClotherLottery/ClotherLottery_Result_Blue.prefab"
  }
  local assetPath = resultTimeline[level]
  local timelineConfig = TimelineConfig()
  timelineConfig.assetPath = assetPath
  
  function timelineConfig.OnBeforePlay()
    self:AddBindings(self.resultTimelinePlayer)
  end
  
  function timelineConfig.onComplete()
    self:SetLayerVisible(true)
    self:RunStep(DRAW_STEP.Finish)
  end
  
  self.resultTimelinePlayer:Play(timelineConfig)
  self:PlayRewardSound(self._rewardLevel)
end

function SummonSkinResultView:PlayResultTimeline(level)
  if not self.resultTimelinePlayer then
    self:PrepareResultTimeline(level)
  end
  if self._resultTimelineTicker then
    self:StopTimer(self._resultTimelineTicker)
    self._resultTimelineTicker = nil
  end
  self:PlayTimeline(self.resultTimelinePlayer)
end

function SummonSkinResultView:PlayRewardSound(level)
  if 1 == level then
    AudioManager.Instance:PostSoundEvent("PLAY_ANIM_FASHION_SSR")
    AudioManager.Instance:PostSoundEvent("SET_STATE_ANIM_FASHION_SSR")
  elseif 2 == level then
    AudioManager.Instance:PostSoundEvent("PLAY_ANIM_FASHION_SR")
    AudioManager.Instance:PostSoundEvent("SET_STATE_ANIM_FASHION_SR")
  else
    AudioManager.Instance:PostSoundEvent("PLAY_ANIM_FASHION_R")
    AudioManager.Instance:PostSoundEvent("SET_STATE_ANIM_FASHION_R")
  end
end

function SummonSkinResultView:Close()
  self:DisposeTimeline()
  self:BindTimer(0.01, 0, nil, function()
    Super.Close(self)
    EventMgr.Instance.CheckShowRewardEvent:Dispatch()
  end)
end

return SummonSkinResultView
