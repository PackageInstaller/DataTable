local CompMapAndBattleSettingGroup, Super = NewViewComponent("CompMapAndBattleSettingGroup")

function CompMapAndBattleSettingGroup:ctor(uiNode, view, stageId, stageGroupId, isInWorldStage)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Common_BattleAndMapSet_BgResource(uiNode)
  self.stageId = stageId
  self.stageGroupId = stageGroupId or 0
  self.isInWorldStage = isInWorldStage
  self.settingVisible = false
  self.isExiting = false
end

function CompMapAndBattleSettingGroup:OnEnterComponent()
  self:_InitUI()
  self:_RefreshAll()
end

function CompMapAndBattleSettingGroup:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self._OnClickMask))
  self:AddButtonClickListener(self.ui.Btn_Survey_Evaluation, System.fn(self, self.OnBtnStageThreeStar))
  self:AddButtonClickListener(self.ui.Btn_Achievement_Reward, System.fn(self, self.OnBtnAchievementReward))
  self:AddButtonClickListener(self.ui.Btn_Tutorial, System.fn(self, self.OnBtnTutorial))
  self:AddButtonClickListener(self.ui.Btn_ReStart_Battle, System.fn(self, self.OnRestartBattle))
  self:AddButtonClickListener(self.ui.Btn_Exit_Survey, System.fn(self, self.OnExitSurvey))
  self:AddButtonClickListener(self.ui.Btn_Setting, System.fn(self, self.OnBtnSetting))
  self:AddButtonClickListener(self.ui.Btn_Daily_Rule, System.fn(self, self._OnClickDailyRule))
  self:AddButtonClickListener(self.ui.Btn_SaveAndExit, System.fn(self, self._OnClickSaveAndExit))
end

function CompMapAndBattleSettingGroup:_InitUI()
  self:SetButtonState(self.ui.Btn_Survey_Evaluation, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Survey_Evaluation, LT.Text("MainLines_ThreeStarConditionTips"))
  self:SetButtonState(self.ui.Btn_Achievement_Reward, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Achievement_Reward, LT.Text("AchievementRewards"))
  self:SetButtonState(self.ui.Btn_Tutorial, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Tutorial, LT.Text("TutorialTitle"))
  self:SetButtonState(self.ui.Btn_ReStart_Battle, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_ReStart_Battle, LT.Text("FightAgain"))
  self:SetButtonState(self.ui.Btn_Exit_Survey, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Exit_Survey, LT.Text("ExitInvestigation"))
  self:SetButtonState(self.ui.Btn_Setting, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Setting, LT.Text("setUp"))
  self:SetButtonState(self.ui.Btn_Daily_Rule, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Daily_Rule, LT.Text("DailyChallengeRules"))
  self:SetButtonState(self.ui.Btn_SaveAndExit, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_SaveAndExit, LT.Text("RailWaySaveAndExit"))
  self:SetActive(self.ui.Btn_Setting, not bg.isReplay)
end

function CompMapAndBattleSettingGroup:_RefreshAll()
  self:SetActive(self.ui.uiNode, self.settingVisible)
  self:SetActive(self.ui.Btn_Survey_Evaluation, self:IsShowSurveyEvaluation())
  self:SetActive(self.ui.Btn_Tutorial, self:IsShowTutorial())
  self:SetActive(self.ui.Btn_Achievement_Reward, self:IsShowAchievementReward())
  self:SetActive(self.ui.Btn_ReStart_Battle, self:_IsShowRestartBattle())
  self:SetActive(self.ui.Btn_Daily_Rule, self:_IsShowDailyRule())
  self:SetActive(self.ui.Btn_SaveAndExit, self:_IsShowSaveAndExit())
end

function CompMapAndBattleSettingGroup:_OnClickMask()
  if self.settingVisible then
    self.settingVisible = false
    self:_RefreshAll()
  end
end

function CompMapAndBattleSettingGroup:IsShowSurveyEvaluation()
  if self.isInWorldStage then
    return false
  end
  if bg.isReplay then
    return false
  end
  if 0 == self.stageId then
    return false
  end
  local config = DT.Stage[self.stageId]
  return config.PerfectCondition and table.next(config.PerfectCondition) ~= nil
end

function CompMapAndBattleSettingGroup:IsShowTutorial()
  if bg.isReplay then
    return false
  end
  local _, unlock = PlayerDataUtils.IsFeatureUnlock(CommonDefine.FeatureId.Tutorial, 0)
  return unlock
end

function CompMapAndBattleSettingGroup:IsShowAchievementReward()
  if self.isInWorldStage then
    return false
  end
  if bg.isReplay then
    return false
  end
  if 0 == self.stageId then
    return false
  end
  local awakerTid = FreeTrialController.Instance:GetAwakerByStageId(self.stageId)
  local isAwakerTrialStage = awakerTid and awakerTid > 0
  if isAwakerTrialStage then
    return false
  end
  local config = DT.Stage[self.stageId]
  return config.LevelAchieve ~= nil
end

function CompMapAndBattleSettingGroup:_IsShowRestartBattle()
  if bg.isReplay then
    return false
  end
  return not self.isInWorldStage
end

function CompMapAndBattleSettingGroup:_IsShowDailyRule()
  if bg.isReplay then
    return false
  end
  if 0 == self.stageGroupId then
    return false
  end
  local stageGroupCfg = DT.StageGroup[self.stageGroupId]
  return stageGroupCfg.Type == CommonDefine.StageGroupType.DailyChallenge and stageGroupCfg.IntegralTerm
end

function CompMapAndBattleSettingGroup:_IsShowSaveAndExit()
  if bg.isReplay then
    return false
  end
  if 0 == self.stageGroupId then
    return false
  end
  local stageGroupCfg = DT.StageGroup[self.stageGroupId]
  return stageGroupCfg.Type == CommonDefine.StageGroupType.RailWay
end

function CompMapAndBattleSettingGroup:OnRestartBattle()
  Alert.Show(20109, nil, function()
    BattleBackTrackUtils.RestartBattle()
  end)
  self.settingVisible = false
  self:_RefreshAll()
  GuideManager.Instance:ClearBattleTriggeredGuideList()
end

function CompMapAndBattleSettingGroup:OnExitSurvey()
  self.settingVisible = false
  self:_RefreshAll()
  if bg.isReplay and bg.replayPlayer then
    bg.replayPlayer:Stop()
    return
  end
  if self.isExiting then
    Logger.Warn("地图副本正在退出中，不要重复退出")
    return
  end
  local stageId = WorldStageManager.Instance:GetCurStageId()
  local tipsId = 20039
  local leastCost = 0
  local desc
  if stageId then
    local stageCfg = DT.Stage[stageId]
    leastCost = stageCfg and stageCfg.WithdrawDeductsStamina or 0
  end
  if 0 ~= leastCost then
    tipsId = 20040
    desc = LT.Textf(DT.TipsType[tipsId].Desc, leastCost)
  end
  Alert.SetMaskClickClose(true)
  Alert.Show(tipsId, nil, function()
    WorldStageManager.Instance:ReqExit(self.stageGroupId, function()
      self.isExiting = true
    end)
  end, nil, desc)
end

function CompMapAndBattleSettingGroup:OnBtnStageThreeStar()
  if 0 == self.stageId then
    return
  end
  local stageData = MainCopyDataUtils.GetStageData(self.stageId)
  if stageData then
    UIManager.Instance:Reopen(Urls.WorldStageStarDetailView, {
      stageTid = self.stageId,
      star = stageData.star
    })
  else
    UIManager.Instance:Reopen(Urls.WorldStageStarDetailView, {
      stageTid = self.stageId,
      star = 0
    })
  end
  self.settingVisible = false
  self:_RefreshAll()
end

function CompMapAndBattleSettingGroup:OnBtnAchievementReward()
  if 0 == self.stageId then
    return
  end
  local cfg = DT.Stage[self.stageId]
  if cfg.LevelAchieve then
    UIManager.Instance:Reopen(Urls.CopyAchieveView, cfg.LevelAchieve, self.stageId, true)
    self.settingVisible = false
    self:_RefreshAll()
  end
end

function CompMapAndBattleSettingGroup:OnBtnTutorial()
  TutorialDataUtils.OpenTutorialMainPanel(nil, true)
  self.settingVisible = false
  self:_RefreshAll()
end

function CompMapAndBattleSettingGroup:OnBtnSetting()
  UIManager.Instance:Reopen(Urls.SettingMainPanel)
  self.settingVisible = false
  self:_RefreshAll()
end

function CompMapAndBattleSettingGroup:_OnClickDailyRule()
  if 0 == self.stageGroupId then
    return
  end
  TaskDataUtils.ShowDailyChallengeRulePanel(self.stageGroupId)
  self.settingVisible = false
  self:_RefreshAll()
end

function CompMapAndBattleSettingGroup:_OnClickSaveAndExit()
  self.settingVisible = false
  self:_RefreshAll()
  if bg.isReplay and bg.replayPlayer then
    bg.replayPlayer:Stop()
    return
  end
  if self.isExiting then
    Logger.Warn("地图副本正在退出中，不要重复退出")
    return
  end
  local stageId = WorldStageManager.Instance:GetCurStageId()
  local tipsId = self.isInWorldStage and "RailWaySaveAndExitTips" or "RailWaySaveAndExitInBattleTips"
  local leastCost = 0
  local desc
  if stageId then
    local stageCfg = DT.Stage[stageId]
    leastCost = stageCfg and stageCfg.WithdrawDeductsStamina or 0
  end
  if 0 ~= leastCost then
    tipsId = 20040
    desc = LT.Textf(DT.TipsType[tipsId].Desc, leastCost)
  end
  Alert.SetMaskClickClose(true)
  Alert.Show(tipsId, nil, function()
    WorldStageManager.Instance:ReqSaveAndExit(self.stageGroupId, function()
      self.isExiting = true
    end)
  end, nil, desc)
end

function CompMapAndBattleSettingGroup:SwitchVisible()
  self.settingVisible = not self.settingVisible
  self:_RefreshAll()
  if self.settingVisible == true then
    AudioManager.Instance:PostSoundEvent("Play_UI_Exp_SettingMenu_On")
  else
    AudioManager.Instance:PostSoundEvent("Play_UI_Exp_SettingMenu_Off")
  end
end

return CompMapAndBattleSettingGroup
