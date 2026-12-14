local PvpType = PvpDefine.PvpType
local BtnType = CommonDefine.BtnType
local SeasonGameplayType = CommonDefine.SeasonGameplayType
local UIAnimationController = CS.Z1Client.UIAnimationController
local PvpLobbyMainView, Super = System.NewClass("PvpLobbyMainView", BaseView)
PvpLobbyMainView.uiResCls = UI_Pvp_Panel_Main_1Resource

function PvpLobbyMainView:ctor()
  Super.ctor(self)
  self.assumedOpenAnimTime = 0
end

function PvpLobbyMainView:OnBuildView()
  Super.OnBuildView(self)
  self:_BindAnim()
  self:_CreateSeasonTaskTableViews()
end

function PvpLobbyMainView:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.OnCareerLevelDataChanged, System.fn(self, self._OnCareerLevelDataChanged))
  self:BindEvent(EventMgr.Instance.RankUpdate, System.fn(self, self._OnRankUpdate))
  self:BindEvent(EventMgr.Instance.TaskViewUpdate, System.fn(self, self._OnTaskViewUpdate))
  self:BindEvent(EventMgr.Instance.OnStoryEnd, function()
    local content = LT.Textf("PVPInstructions", PlayerDataUtils.GetRoleData().dayExp or 0, PlayerDataUtils.GetRoleDayExpLimit())
    PlayerDataUtils.OpenFirstTimeIllustrate(self.__name, nil, content)
  end)
end

function PvpLobbyMainView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Exclamation_Mark, System.fn(self, self._OnClickBtnExclamationMark))
  self:AddButtonClickListener(self.ui.Btn_Ranking, System.fn(self, self._OnClickBtnRanking))
  self:AddButtonClickListener(self.ui.Btn_Record, System.fn(self, self._OnClickBtnRecord))
  self:AddButtonClickListener(self.ui.Btn_Collection, System.fn(self, self._OnClickBtnCollection))
  self:AddButtonClickListener(self.ui.Btn_Expression, System.fn(self, self._OnClickBtnExpression))
  self:AddButtonClickListener(self.ui.Btn_CardEdit, System.fn(self, self._OnClickBtnCardEdit))
  self:AddButtonClickListener(self.ui.Btn_Password, System.fn(self, self._OnClickBtnPassword))
  self:AddButtonClickListener(self.ui.Btn_Reward_Precon, System.fn(self, self._OnClickBtnRewardPrecon))
  self:AddButtonClickListener(self.ui.Btn_Reward_DraftPick, System.fn(self, self._OnClickBtnRewardDraftPick))
  self:AddButtonClickListener(self.ui.Btn_Matching, System.fn(self, self._OnClickMatchBtn))
  self:AddZ1ToggleValueChangedListener(self.ui.Toggle_Speed, System.fn(self, self._OnToggleSpeed))
  self:AddZ1ToggleValueChangedListener(self.ui.Toggle_Robot, System.fn(self, self._OnToggleRobot))
  self:AddZ1ToggleValueChangedListener(self.ui.Toggle_Pvp, System.fn(self, self._OnTogglePvpMode))
  self:AddZ1ToggleValueChangedListener(self.ui.Toggle_RotationMode, System.fn(self, self._OnToggleRotationMode))
end

function PvpLobbyMainView:OnEnterView()
  Super.OnEnterView(self)
  self:_BindCloseBtn()
  self:_BindCurrencyList()
  self:_InitCareerLevelRedDots()
  self:_InitEmojiRedDot()
  self:_RefreshRecordRedDot()
  self:_BindPvpMatchParamSelectGroup()
  self:_RequestWeeklyRankData()
  PvPSeasonDataUtils.RequestSeasonInfoOrUseCache()
  self:_RefreshSeasonTaskRewardArea()
  self:_BindSeason()
  PVPCollectionDataUtils.ReqServerData()
  self:_RefreshMatchBtnState()
  self:_RefreshRankLevel()
  self:_RefreshTaskProgress()
  self:_RefreshCareerLevelProgress()
  GyroscopeManager.Instance:EnableGyroscope(Urls.MainPanelPVP)
  GyroscopeManager.Instance:InitCameraPos()
end

function PvpLobbyMainView:OnExitView()
  Super.OnExitView(self)
  self.tableViewPreBuilt = nil
  self.tableViewDraft = nil
end

function PvpLobbyMainView:GetTempDependenciesResources()
  local Scene_MainInterface_P = GyroscopeManager.Instance:GetGyroscopeBgByUrl(Urls.MainPanelPVP)
  return {Scene_MainInterface_P}
end

function PvpLobbyMainView:Close()
  if CopyBackJumpUtils.startStackJumpFunc then
    CopyBackJumpUtils.startStackJumpFunc(function()
      self.binder:BindTimer(0.1, 0, nil, function()
        self:Close()
      end)
    end)
    return
  end
  Super.Close(self)
  if not CopyBackJumpUtils.needStackJump and not SceneMgr.Instance:IsInTown() then
    SceneMgr.Instance:EnterTown(true)
  end
  GyroscopeManager.Instance:EnableGyroscope(Urls.MainPanel)
end

function PvpLobbyMainView:_OnRankUpdate()
  self:_RefreshRankLevel()
end

function PvpLobbyMainView:_OnCareerLevelDataChanged()
  self:_InitCareerLevelRedDots()
  self:_RefreshCareerLevelProgress()
end

function PvpLobbyMainView:_OnTaskViewUpdate()
  self:_RefreshTaskProgress()
  self:_RefreshSeasonTaskRewardArea()
  self:_RefreshRecordRedDot()
end

function PvpLobbyMainView:_OnClickBtnRewardPrecon()
  PvpController.Instance:OpenPvpHistoryLevelView(CareerLevelDefine.CareerLevelType.PvpPreBuilt)
end

function PvpLobbyMainView:_OnClickBtnRewardDraftPick()
  PvpController.Instance:OpenPvpHistoryLevelView(CareerLevelDefine.CareerLevelType.PvpDraft)
end

function PvpLobbyMainView:_OnClickBtnExclamationMark()
  UIManager.Instance:Reopen(Urls.PvpillustratePanel)
end

function PvpLobbyMainView:_OnClickBtnRanking()
  PvpLobbyController.Instance:OnOpenPvpLobbyRankView()
end

function PvpLobbyMainView:_OnClickBtnRecord()
  PvpController.Instance:OpenPvpTaskView()
end

function PvpLobbyMainView:_OnClickBtnCollection()
  PVPCollectionDataUtils.OpenCollectionListPanel()
end

function PvpLobbyMainView:_OnClickBtnExpression()
  UIManager.Instance:Reopen(Urls.EmojiMainView)
end

function PvpLobbyMainView:_OnClickBtnCardEdit()
  PvpController.Instance:OpenPvPTeamBuildMainOnlyEditPanel()
end

function PvpLobbyMainView:_OnClickBtnPassword()
  UIManager.Instance:Reopen(Urls.PvpPasswordEnterView)
end

function PvpLobbyMainView:_OnClickMatchBtn()
  if not PvpMatchModel.Instance:GetIsOpenDraft() and not PvpMatchModel.Instance:GetIsOpenPreBuilt() then
    Alert.ShowStr(LT.Text("PvpMatchEmptyPvpTypeTips"))
    return
  end
  StageExitPanelManager.Instance:PushStackJump()
  local targetPvpType = PvpMatchModel.Instance:GetPvpType()
  if targetPvpType == PvpType.PreBuilt or targetPvpType == PvpType.DraftAndPreBuilt then
    PvPTeamBuildDataUtils.OpenPvPTeamBuildMainPanel()
  else
    local param = {
      pvpType = targetPvpType,
      onlyHuman = not PvpMatchModel.Instance:GetIsMatchMachine(),
      speedFirst = PvpMatchModel.Instance:GetIsSpeedFirst()
    }
    PvpController.Instance:ReqOnMatch(param)
  end
end

function PvpLobbyMainView:_OnTogglePvpMode(isOn)
  PvpMatchModel.Instance:SetIsOpenPreBuilt(isOn)
  self:_RefreshMatchBtnState()
end

function PvpLobbyMainView:_OnToggleRotationMode(isOn)
  PvpMatchModel.Instance:SetIsOpenDraft(isOn)
  self:_RefreshMatchBtnState()
end

function PvpLobbyMainView:_OnToggleSpeed(isOn)
  PvpMatchModel.Instance:SetIsSpeedFirst(not isOn)
end

function PvpLobbyMainView:_OnToggleRobot(isOn)
  PvpMatchModel.Instance:SetIsMatchMachine(isOn)
end

function PvpLobbyMainView:_BindAnim()
  self.uiAnimController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
end

function PvpLobbyMainView:_BindCloseBtn()
  self:AddViewComponent(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, function()
    self:Close()
  end)
end

function PvpLobbyMainView:_BindCurrencyList()
  local coinList = DT.Constant.PVPCurrencies.Data
  self:AddViewComponent(self.ui.Group_Coin, UICompCommonCurrencyGroupItem, coinList)
end

function PvpLobbyMainView:_BindPvpMatchParamSelectGroup()
  self:SetZ1Toggle(self.ui.Toggle_Pvp, PvpMatchModel.Instance:GetIsOpenPreBuilt(), true)
  self:SetZ1Toggle(self.ui.Toggle_RotationMode, PvpMatchModel.Instance:GetIsOpenDraft(), true)
  local isSpeedFirst = PvpMatchModel.Instance:GetIsSpeedFirst()
  self:SetZ1Toggle(self.ui.Toggle_Speed, not isSpeedFirst, true)
  local isMatchMachine = PvpMatchModel.Instance:GetIsMatchMachine()
  self:SetZ1Toggle(self.ui.Toggle_Robot, isMatchMachine, true)
  self.ui.Group_RotationMode:SetActive(true)
end

function PvpLobbyMainView:_InitCareerLevelRedDots()
  self:AddRedPoint(self.ui.RedDot_Precon, RedDotDefine.DynamicRedDotID.PvpCareerLevelReward, {
    careerLevelType = CareerLevelDefine.CareerLevelType.PvpPreBuilt
  })
  self:AddRedPoint(self.ui.RedDot_DraftPick, RedDotDefine.DynamicRedDotID.PvpCareerLevelReward, {
    careerLevelType = CareerLevelDefine.CareerLevelType.PvpDraft
  })
end

function PvpLobbyMainView:_InitEmojiRedDot()
  self:AddRedPoint(self.ui.Com_RedDot_Expression, RedDotDefine.DynamicRedDotID.DynamicFuncNew, function()
    return RedPointDataUtils.IsPVPEmojiNew()
  end)
end

function PvpLobbyMainView:_RefreshRecordRedDot()
  self.ui.Image_RecordRedDot:SetActive(RedPointDataUtils.IsPVPChallengeTaskReward())
end

function PvpLobbyMainView:_RefreshMatchBtnState()
  self:SetButtonState(self.ui.Btn_Matching, self:_GetMatchBtnState())
end

function PvpLobbyMainView:_RefreshTaskProgress()
  local targetFormat = "<color=#E8EEF2><size=36>%s</size></color>/%s"
  local taskList = TaskDataUtils.GetTaskListByType(cd.TaskType.TaskType_PVPRewardTask, true)
  local totalCount = #taskList or 0
  local completeCount = 0
  for _, taskData in ipairs(taskList or {}) do
    if taskData.state == CommonDefine.TaskState.Done then
      completeCount = completeCount + 1
    end
  end
  self:SetText(self.ui.Text_Task_Progress, string.format(targetFormat, completeCount, totalCount))
end

function PvpLobbyMainView:_RefreshCareerLevelProgress()
  local targetFormat = "<color=#ffffff><size=36>%s</size></color>/%s"
  local preconLevel, preconMaxLevel = CareerLevelModel.Instance:GetCareerLevelProgress(CareerLevelDefine.CareerLevelType.PvpPreBuilt)
  self:SetText(self.ui.Text_Precon_Progress, string.format(targetFormat, preconLevel, preconMaxLevel))
  local draftPickLevel, draftPickMaxLevel = CareerLevelModel.Instance:GetCareerLevelProgress(CareerLevelDefine.CareerLevelType.PvpDraft)
  self:SetText(self.ui.Text_DraftPick_Progress, string.format(targetFormat, draftPickLevel, draftPickMaxLevel))
end

function PvpLobbyMainView:_RefreshRankPositioning(rankType, gameplayType, imageNode, textNode)
  local seasonId = SeasonRotationModel.Instance:GetSeasonId(gameplayType)
  local selfRank = RankModel.Instance:GetSelfRankData(rankType, seasonId)
  selfRank = selfRank or RankModel.Instance:GetSelfRankData(rankType)
  if selfRank and selfRank:GetSeasonTid() and selfRank:GetSeasonTid() > 0 then
    seasonId = selfRank:GetSeasonTid()
  end
  local rewardRankIndex = selfRank and selfRank:GetRewardRankIndex() or 0
  if rewardRankIndex <= 0 and selfRank then
    rewardRankIndex = selfRank:GetRank() or 0
  end
  local playersNum = RankModel.Instance:GetRankParticipantCnt(rankType, seasonId) or RankModel.Instance:GetRankParticipantCnt(rankType) or 0
  playersNum = math.max(playersNum, 100)
  local rankData = GuideNotePermTrainingRankUi.GetRankTierDisplayData({
    rewardRankIndex = rewardRankIndex,
    seasonId = seasonId,
    gameplayType = gameplayType,
    playersNum = playersNum,
    rankType = rankType,
    rankSubTid = seasonId
  })
  local hasData = rankData and rankData.hasData == true
  imageNode:SetActive(hasData)
  if hasData then
    self:SetImage(imageNode, rankData.rankIcon)
    self:SetText(textNode, rankData.rankName)
    ColorUtils.SetRankTitleColor(self, rankData.rankIcon, textNode)
  end
end

function PvpLobbyMainView:_RefreshRankLevel()
  self:_RefreshRankPositioning(RankDefine.RankType.SeasonRoPvpPrebuilt, SeasonGameplayType.PvpPreBuilt, self.ui.Image_Pvp_Positioning, self.ui.Text_Pvp_Positioning)
  self:_RefreshRankPositioning(RankDefine.RankType.SeasonRoPvpDraft, SeasonGameplayType.PvpDraft, self.ui.Image_Rotation_Positioning, self.ui.Text_Rotation_Positioning)
end

function PvpLobbyMainView:_CreateSeasonTaskTableViews()
  local baseGameObj = self.ui.UI_Common_Item_WuPin_Type2
  if not baseGameObj then
    return
  end
  local sizeDelta = baseGameObj.transform.sizeDelta
  local itemW, itemH = sizeDelta.x, sizeDelta.y
  
  local function createCellHandler(gameplayType)
    return function(view, idx)
      local cell = self:DequeueCell(view, baseGameObj)
      local seasonRewardList
      if gameplayType == SeasonGameplayType.PvpPreBuilt then
        seasonRewardList = self._preBuiltRewardList
      else
        seasonRewardList = self._draftRewardList
      end
      local seasonId = SeasonRotationModel.Instance:GetSeasonId(gameplayType)
      local seasonTaskId = SeasonRotationCfgUtils.GetSeasonTaskId(seasonId, gameplayType)
      local reward = seasonRewardList[idx]
      local gameObj = cell.gameObject
      local itemData = {
        itemTid = reward.tid,
        itemCount = reward.num,
        isolateStreamerMaterialForRectMask = true,
        isGot = TaskDataUtils.TaskFinshAndGetedAward(seasonTaskId),
        isShowRing = TaskDataUtils.IsTaskCanReward(seasonTaskId),
        clickFunc = function()
          if not TaskDataUtils.IsTaskCanReward(seasonTaskId) then
            ItemDataUtils.ShowItemDetailTips(self.binder, gameObj.transform, nil, reward.tid)
            return
          end
          self:_ReqTaskAward(seasonTaskId)
        end
      }
      self:AddViewComponentOnce(gameObj, CompPublicIconItemType2, itemData)
      return cell
    end
  end
  
  if self.ui.ScrollView_Victory_Pvp then
    self.tableViewPreBuilt = self:CreateTableview(self.ui.ScrollView_Victory_Pvp, function()
      return self._preBuiltRewardList and #self._preBuiltRewardList or 0
    end, createCellHandler(SeasonGameplayType.PvpPreBuilt), function()
      return itemW, itemH
    end)
  end
  if self.ui.ScrollView_Victory_RotationMode then
    self.tableViewDraft = self:CreateTableview(self.ui.ScrollView_Victory_RotationMode, function()
      return self._draftRewardList and #self._draftRewardList or 0
    end, createCellHandler(SeasonGameplayType.PvpDraft), function()
      return itemW, itemH
    end)
  end
end

function PvpLobbyMainView:_GetSeasonRewardList(gameplayType)
  local seasonId = SeasonRotationModel.Instance:GetSeasonId(gameplayType)
  local seasonRewardList = SeasonRotationCfgUtils.GetSeasonRewardList(seasonId, gameplayType)
  return seasonRewardList
end

function PvpLobbyMainView:_ReloadSeasonTaskTableViews()
  self._preBuiltRewardList = self:_GetSeasonRewardList(SeasonGameplayType.PvpPreBuilt)
  self._draftRewardList = self:_GetSeasonRewardList(SeasonGameplayType.PvpDraft)
  if self.tableViewPreBuilt then
    self.tableViewPreBuilt:ReloadData()
  end
  if self.tableViewDraft then
    self.tableViewDraft:ReloadData()
  end
  self:_UpdateRewardViewPosition(self.ui.ScrollView_Victory_Pvp, self._preBuiltRewardList and #self._preBuiltRewardList or 0)
  self:_UpdateRewardViewPosition(self.ui.ScrollView_Victory_RotationMode, self._draftRewardList and #self._draftRewardList or 0)
end

function PvpLobbyMainView:_UpdateRewardViewPosition(node, rewardsNum)
  if rewardsNum >= 3 then
    CS.Framework.TransformUtil.SetAnchoredPos(node.transform, 184, -108)
  elseif 2 == rewardsNum then
    CS.Framework.TransformUtil.SetAnchoredPos(node.transform, 226, -108)
  else
    CS.Framework.TransformUtil.SetAnchoredPos(node.transform, 268, -108)
  end
end

function PvpLobbyMainView:_RefreshSeasonTaskRewardArea()
  local preBuiltSeasonId = SeasonRotationModel.Instance:GetSeasonId(SeasonGameplayType.PvpPreBuilt)
  local draftSeasonId = SeasonRotationModel.Instance:GetSeasonId(SeasonGameplayType.PvpDraft)
  local preBuiltRewards = SeasonRotationCfgUtils.GetSeasonReward(preBuiltSeasonId, SeasonGameplayType.PvpPreBuilt)
  local draftRewards = SeasonRotationCfgUtils.GetSeasonReward(draftSeasonId, SeasonGameplayType.PvpDraft)
  if self.ui.ScrollView_Victory_Pvp then
    self.ui.ScrollView_Victory_Pvp:SetActive(#preBuiltRewards > 0)
  end
  if self.ui.ScrollView_Victory_RotationMode then
    self.ui.ScrollView_Victory_RotationMode:SetActive(#draftRewards > 0)
  end
  self:_ReloadSeasonTaskTableViews()
end

function PvpLobbyMainView:_ReqTaskAward(taskId)
  TaskDataUtils.TaskComplete(taskId, function()
    self:_ReloadSeasonTaskTableViews()
  end)
end

function PvpLobbyMainView:_BindSeason()
  self:_SetSeasonNameAndCountdown()
  self:BindTimer(0.033, -1, function()
    self:_SetSeasonNameAndCountdown()
  end)
end

function PvpLobbyMainView:_SetSeasonNameAndCountdown()
  local preBuiltSeasonData = SeasonRotationModel.Instance:GetPvpPrebuildSeasonData() or {}
  local draftSeasonData = SeasonRotationModel.Instance:GetPvpDraftSeasonData() or {}
  self:SetText(self.ui.Text_Pvp_Score, preBuiltSeasonData.score or 0)
  self:SetText(self.ui.Text_RotationMode_Score, draftSeasonData.score or 0)
  local preBuiltSeasonId = SeasonRotationModel.Instance:GetSeasonId(SeasonGameplayType.PvpPreBuilt)
  local draftSeasonId = SeasonRotationModel.Instance:GetSeasonId(SeasonGameplayType.PvpDraft)
  self:SetText(self.ui.Text_Countdown_Pvp, SeasonRotationCfgUtils.GetLeftTimeTextColored(preBuiltSeasonId, SeasonGameplayType.PvpPreBuilt))
  self:SetText(self.ui.Text_Countdown_RotationMode, SeasonRotationCfgUtils.GetLeftTimeTextColored(draftSeasonId, SeasonGameplayType.PvpDraft))
  self:SetText(self.ui.Text_WinCount_Pvp, LT.Text(SeasonRotationCfgUtils.GetSeasonTaskDesc(preBuiltSeasonId, SeasonGameplayType.PvpPreBuilt)))
  self:SetText(self.ui.Text_WinCount_RotationMode, LT.Text(SeasonRotationCfgUtils.GetSeasonTaskDesc(draftSeasonId, SeasonGameplayType.PvpDraft)))
  if SeasonRotationCfgUtils.IsFarFromClose(preBuiltSeasonId, SeasonGameplayType.PvpPreBuilt) then
    self:SetImage(self.ui.Icon_CountDown_Pvp, CommonRes.HourglassIcon.Far)
  elseif SeasonRotationCfgUtils.IsInMiddleSeason(preBuiltSeasonId, SeasonGameplayType.PvpPreBuilt) then
    self:SetImage(self.ui.Icon_CountDown_Pvp, CommonRes.HourglassIcon.Middle)
  elseif SeasonRotationCfgUtils.IsNearClose(preBuiltSeasonId, SeasonGameplayType.PvpPreBuilt) then
    self:SetImage(self.ui.Icon_CountDown_Pvp, CommonRes.HourglassIcon.Near)
  end
  if SeasonRotationCfgUtils.IsFarFromClose(draftSeasonId, SeasonGameplayType.PvpDraft) then
    self:SetImage(self.ui.Icon_CountDown_RotationMode, CommonRes.HourglassIcon.Far)
  elseif SeasonRotationCfgUtils.IsInMiddleSeason(draftSeasonId, SeasonGameplayType.PvpDraft) then
    self:SetImage(self.ui.Icon_CountDown_RotationMode, CommonRes.HourglassIcon.Middle)
  elseif SeasonRotationCfgUtils.IsNearClose(draftSeasonId, SeasonGameplayType.PvpDraft) then
    self:SetImage(self.ui.Icon_CountDown_RotationMode, CommonRes.HourglassIcon.Near)
  end
end

function PvpLobbyMainView:_GetMatchBtnState()
  if not PvpMatchModel.Instance:GetIsOpenDraft() and not PvpMatchModel.Instance:GetIsOpenPreBuilt() then
    return BtnType.Unclickable
  end
  return BtnType.High
end

function PvpLobbyMainView:_RequestWeeklyRankData()
  local preBuiltSeasonId = SeasonRotationModel.Instance:GetSeasonId(SeasonGameplayType.PvpPreBuilt)
  local draftSeasonId = SeasonRotationModel.Instance:GetSeasonId(SeasonGameplayType.PvpDraft)
  RankController.Instance:QueryRankInfoBatch({
    {
      type = RankDefine.RankType.SeasonRoPvpPrebuilt,
      extraId = preBuiltSeasonId
    },
    {
      type = RankDefine.RankType.SeasonRoPvpDraft,
      extraId = draftSeasonId
    }
  })
end

return PvpLobbyMainView
