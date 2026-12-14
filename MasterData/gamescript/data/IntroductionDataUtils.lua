local IntroductionDataUtils = {}

function IntroductionDataUtils.ResetAll()
end

function IntroductionDataUtils.InitIntroData(serverIntroData)
  DataCenter.introductionData.introData = serverIntroData
end

function IntroductionDataUtils.Init()
  local stepCfg = DT.GetOriginalConstant("PrologueBeginPlot")
  local steps = {}
  local maxStep = 0
  for i = 1, #stepCfg, 2 do
    local key = stepCfg[i]
    local val = stepCfg[i + 1]
    table.insert(steps, {id = key, stepType = val})
    maxStep = maxStep + 1
  end
  DataCenter.introductionData.steps = steps
  DataCenter.introductionData.maxStep = maxStep
end

function IntroductionDataUtils.IsFirstBattle(_step)
  if not _step then
    _step = DataCenter.introductionData.introData.step
    _step = DataCenter.introductionData.introData.step
  end
  local stepInfo = DataCenter.introductionData.steps[_step]
  if stepInfo then
    return stepInfo.stepType == "Constant"
  else
    return false
  end
end

function IntroductionDataUtils.IsFinish(_step)
  _step = _step or IntroductionDataUtils.GetStep()
  if _step then
    return _step > DataCenter.introductionData.maxStep
  else
    return true
  end
end

function IntroductionDataUtils.IsFinishSetNameStep()
  local step = IntroductionDataUtils.GetStep()
  local setNameStep
  for i = 1, #DataCenter.introductionData.steps do
    local stepData = DataCenter.introductionData.steps[i]
    if stepData and stepData.stepType == "Name" then
      setNameStep = i
    end
  end
  return step and step > setNameStep
end

function IntroductionDataUtils.GetStep()
  local data = DataCenter.introductionData.introData
  if data then
    return data.step
  else
    return 0
  end
end

function IntroductionDataUtils.SetStep(step)
  local data = DataCenter.introductionData.introData
  if data then
    data.step = step
  else
    Logger.Error("SetStep Error")
  end
end

function IntroductionDataUtils.GetStepData(_step)
  _step = _step or IntroductionDataUtils.GetStep()
  local stepInfo = DataCenter.introductionData.steps[_step]
  return stepInfo
end

function IntroductionDataUtils.GetStageGroupId()
  if DataCenter.introductionData.groupTid then
    return DataCenter.introductionData.groupTid
  end
  local steps = DataCenter.introductionData.steps
  for k, v in pairs(steps) do
    if v.stepType == "StageGroup" then
      DataCenter.introductionData.groupTid = v.id
      return v.id
    end
  end
end

function IntroductionDataUtils.ShowPV(callback)
  local guideVideoName = DT.GetConstant("PrologueVideoFileName")
  local key = "PrologueVideoFileName"
  local lastVideoName = MobileFileDataManager.Instance:GetCommFileValue(key)
  if lastVideoName and lastVideoName == guideVideoName then
    if callback then
      callback()
    end
    return
  end
  local url = StrUtils.GetVideoUrl(guideVideoName)
  print("--------return url", url)
  
  local function OnVideoEnd()
    MobileFileDataManager.Instance:SetCommFileValue(key, guideVideoName)
    MobileFileDataManager.Instance:OnSaveCommInfo()
    if callback then
      callback()
    end
  end
  
  UIManager.Instance:Reopen(Urls.CommonVideoPanel, url, OnVideoEnd)
end

local REPLAY_COVER_URLS

local function _MarkCloseWithoutAnim(url)
  local panel = UIManager.Instance:GetWindow(url)
  if panel then
    panel.closeWithoutAnim = true
  end
end

function IntroductionDataUtils._CloseReplayCoverPanels()
  if not REPLAY_COVER_URLS then
    REPLAY_COVER_URLS = {
      Urls.CopyStageDetailView,
      Urls.CopyMainChapterView,
      Urls.CopyStoryGuideView,
      Urls.CopyMainView,
      Urls.GuideNoteMainView,
      Urls.MainPanel
    }
  end
  for _, url in ipairs(REPLAY_COVER_URLS) do
    _MarkCloseWithoutAnim(url)
  end
  for _, url in ipairs({
    Urls.CopyStageDetailView,
    Urls.CopyMainView,
    Urls.GuideNoteMainView,
    Urls.MainPanel
  }) do
    if UIManager.Instance:GetWindow(url) then
      UIManager.Instance:CloseByUrl(url)
    end
  end
end

function IntroductionDataUtils._PlayReplayPlots(plots, finishCb)
  local tid = table.remove(plots, 1)
  local stepName = table.remove(plots, 1)
  if "AvgDialog" == stepName then
    AvgStoryManager.Instance:StartStoryById(tid, nil, nil, function()
      IntroductionDataUtils._PlayReplayPlots(plots, finishCb)
    end)
    return
  end
  if "GetAwaker" == stepName then
    local animData = {
      summonNum = 1,
      skipBeginAnim = true,
      isSpecialAwakerTid = true,
      forbidShare = true
    }
    local summonItemData = {awakerItemTid = tid}
    SummonDataUtils.ShowGainItems(summonItemData)
    UIManager.Instance:Reopen(Urls.SummonNewItemPanel, nil, nil, nil, animData, function()
      IntroductionDataUtils._PlayReplayPlots(plots, finishCb)
    end)
    return
  end
  if tid then
    IntroductionDataUtils._PlayReplayPlots(plots, finishCb)
    return
  end
  if finishCb then
    finishCb()
  end
end

function IntroductionDataUtils.ReplayPrologue(stageGroupId)
  for _, guideId in ipairs(DT.GetOriginalConstant("PrologueResetGuideConfig", {})) do
    GuideManager.Instance:ResetTrigeredGuideId(guideId)
  end
  AvgStoryManager.Instance:ClearSkipPlot()
  IntroductionDataUtils._CloseReplayCoverPanels()
  GyroscopeManager.Instance:HideBg()
  GyroscopeManager.Instance:DisableGyroscope()
  UIAudioManager.Instance:SetMainSceneMusicState(false)
  AudioManager.Instance:PostSoundEvent("Stop_Mus")
  AvgStoryManager.Instance:SetSuppressExitAudio(true)
  local plots = table.clone(DT.GetOriginalConstant("PrologueBeginPlot"))
  IntroductionDataUtils._PlayReplayPlots(plots, function()
    AvgStoryManager.Instance:SetSuppressExitAudio(false)
    local entered = false
    for stageId, stageCfg in pairs(DT.Stage) do
      if stageCfg.BelongGroup == stageGroupId then
        entered = true
        StageExitPanelManager.Instance:PushWhenMainCopyExit(stageId)
        WorldStageManager.Instance:CheckOpen(stageId)
        break
      end
    end
    if not entered then
      UIAudioManager.Instance:SetMainSceneMusicState(true)
    end
  end)
end

return IntroductionDataUtils
