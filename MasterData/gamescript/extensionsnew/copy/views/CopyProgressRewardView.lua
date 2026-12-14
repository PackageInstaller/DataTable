local CopyProgressRewardView, Super = NewClass("CopyProgressRewardView", ProgressRewardViewBase)
CopyProgressRewardView.uiResCls = UI_Chaper_Popup_ChapterStageAwardResource
local MAX_SHOW_ITEM_NUM = 4
local Difficulty = CommonDefine.Difficulty

function CopyProgressRewardView:ctor(progressDrops, star, groupTid, getData, starRewardDatas)
  Super.ctor(self)
  self.progressDrops = progressDrops
  self.star = star
  self.groupTid = groupTid
  self.getData = getData or {}
  self.starRewardDatas = starRewardDatas
  self._sourceGroupTid = groupTid
  self.uiResCls = self:_ResolveUIResCls()
  self._tabDifficulty = self:_ResolveDefaultTabDifficulty(groupTid)
  self:_ApplyDisplayGroup(false)
end

function CopyProgressRewardView:_ResolveUIResCls()
  if self:_CanShowDifficultyTabs() then
    return UI_Chaper_Popup_ChapterStageAwardResource
  end
  return UI_Chaper_Popup_Award_OptimizedResource
end

function CopyProgressRewardView:_GetUIResCls()
  return UIManager.GetUIResObj(self.uiResCls)
end

function CopyProgressRewardView:OnBuildView()
  Super.OnBuildView(self)
end

function CopyProgressRewardView:RegisterEvents()
  Super.RegisterEvents(self)
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Question, System.fn(self, self._OnClickQuestion))
  self:_BindDifficultyToggles()
end

function CopyProgressRewardView:OnEnterView()
  Super.OnEnterView(self)
  self.ui.UI_Common_Btn_Question:SetActive(true)
  self:_RefreshDifficultyToggles()
  PlayerDataUtils.OpenFirstTimeIllustrate(self.__name, nil, LT.Text("StarRatingRules"))
end

function CopyProgressRewardView:OnExitView()
  Super.OnExitView(self)
end

function CopyProgressRewardView:_ResolveDefaultTabDifficulty(groupTid)
  local difficulty = CopyDataUtils.GetMainCopyDifficultyByGroupId(groupTid)
  if difficulty == Difficulty.Hard or difficulty == Difficulty.Super then
    return Difficulty.Hard
  end
  if CopyChapterModel and CopyChapterModel.Instance then
    local hardMode = CopyChapterModel.Instance:GetHardMode()
    if hardMode == Difficulty.Hard or hardMode == Difficulty.Super then
      return Difficulty.Hard
    end
  end
  return Difficulty.Normal
end

function CopyProgressRewardView:_GetNormalGroupId()
  return CopyDataUtils.GetMainCopyNormalGroupId(self._sourceGroupTid) or self._sourceGroupTid
end

function CopyProgressRewardView:_GetHardGroupId()
  return CopyDataUtils.GetMainCopyRelatedGroupId(self:_GetNormalGroupId(), Difficulty.Hard)
end

function CopyProgressRewardView:_CanShowDifficultyTabs()
  if self.starRewardDatas then
    return false
  end
  return CopyDataUtils.ShouldUseMainCopyDifficultyTabPrefab(self._sourceGroupTid)
end

function CopyProgressRewardView:_BindDifficultyToggles()
  if not self.ui.Toogle_Normal or not self.ui.Toogle_Difficulty then
    return
  end
  self:AddZ1ToggleValueChangedListener(self.ui.Toogle_Normal, function(isOn)
    if isOn then
      self:_OnSelectTab(Difficulty.Normal)
    end
  end)
  self:AddZ1ToggleValueChangedListener(self.ui.Toogle_Difficulty, function(isOn)
    if isOn then
      self:_OnSelectTab(Difficulty.Hard)
    end
  end)
end

function CopyProgressRewardView:_RefreshDifficultyToggles()
  local showTabs = self:_CanShowDifficultyTabs()
  if self.ui.Group_Toggles then
    self:SetActive(self.ui.Group_Toggles, showTabs)
  end
  if not showTabs then
    return
  end
  local isNormal = self._tabDifficulty == Difficulty.Normal
  self:SetZ1Toggle(self.ui.Toogle_Normal, isNormal, true)
  self:SetZ1Toggle(self.ui.Toogle_Difficulty, not isNormal, true)
  self:_RefreshTabRedDots()
  self:_RefreshTabProgress()
end

function CopyProgressRewardView:_RefreshTabProgress()
  self:_SetTabProgressText(self.ui.Text_Normal, Difficulty.Normal, self:_GetNormalGroupId(), self._tabDifficulty == Difficulty.Normal)
  self:_SetTabProgressText(self.ui.Text_Difficulty, Difficulty.Hard, self:_GetHardGroupId(), self._tabDifficulty == Difficulty.Hard)
end

function CopyProgressRewardView:_SetTabProgressText(textGo, difficulty, groupId, isSelected)
  if not textGo then
    return
  end
  local cur = 0
  local total = 0
  if groupId then
    cur = MainCopyDataUtils.GetStageGroupCurStar(groupId) or 0
    total = MainCopyDataUtils.GetTotalStar(groupId) or 0
  end
  local title = CopyDataUtils.GetMainCopyDifficultyTitle(difficulty)
  self:SetText(textGo, string.format([[
%s
<size=28>%s/%s</size>]], title, cur, total))
  self:SetTextColorType(textGo, isSelected and CommonDefine.ColorType.Light or CommonDefine.ColorType.Dark)
end

function CopyProgressRewardView:_RefreshTabRedDots()
  local normalGroupId = self:_GetNormalGroupId()
  local hardGroupId = self:_GetHardGroupId()
  if self.ui.RedDot_Normal and normalGroupId then
    self:AddRedPoint(self.ui.RedDot_Normal, RedDotDefine.DynamicRedDotID.StageGroupStarsProgRedDot, {stageGroupTid = normalGroupId})
  end
  if self.ui.RedDot_Difficulty then
    local hardUnlocked = hardGroupId and CopyMainModel.Instance:CheckMainChapterDifficultyModeUnlocked(Difficulty.Hard) and CopyMainModel.Instance:CheckStageGroupUnlocked(hardGroupId)
    if hardUnlocked then
      self:SetActive(self.ui.RedDot_Difficulty, true)
      self:AddRedPoint(self.ui.RedDot_Difficulty, RedDotDefine.DynamicRedDotID.StageGroupStarsProgRedDot, {stageGroupTid = hardGroupId})
    else
      self:SetActive(self.ui.RedDot_Difficulty, false)
    end
  end
end

function CopyProgressRewardView:_OnSelectTab(difficulty)
  if self._tabDifficulty == difficulty then
    return
  end
  if difficulty == Difficulty.Hard and not self:_GetHardGroupId() then
    return
  end
  self._tabDifficulty = difficulty
  self:_ApplyDisplayGroup(true)
  self:_RefreshTabProgress()
end

function CopyProgressRewardView:_ApplyDisplayGroup(needRefresh)
  local displayGroupId = self._sourceGroupTid
  if self:_CanShowDifficultyTabs() then
    if self._tabDifficulty == Difficulty.Hard then
      displayGroupId = self:_GetHardGroupId() or displayGroupId
    else
      displayGroupId = self:_GetNormalGroupId()
    end
  end
  self.groupTid = displayGroupId
  if not self.starRewardDatas then
    local stageGroupCfg = DT.StageGroup[displayGroupId]
    self.progressDrops = stageGroupCfg and stageGroupCfg.StageGroupDrop
    self.star = MainCopyDataUtils.GetStageGroupCurStar(displayGroupId) or 0
    local curGroupData = CopyMainModel.Instance:GetGroupData(displayGroupId)
    self.getData = curGroupData and curGroupData.starGainInfo or {}
  end
  self:_UpdateProgressDataList()
  if needRefresh then
    self:_RefreshRewardList(true)
  end
end

function CopyProgressRewardView:_UpdateProgressDataList()
  local rst = {}
  if self.progressDrops then
    rst = CopyDataUtils.GetShowRewardItemGroup(self.progressDrops, self.star, self.getData, self.groupTid)
  elseif self.starRewardDatas then
    rst = CopyDataUtils.GetShowRewardItemGroupByStarItemReward(self.starRewardDatas, self.star, self.getData, self.groupTid)
  end
  for _, progressInfo in ipairs(rst) do
    function progressInfo.gainRewardFunc()
      self:_ReqGainReward(progressInfo)
    end
  end
  self.progressDataList = rst
end

function CopyProgressRewardView:_GetProgressDataList()
  return self.progressDataList
end

function CopyProgressRewardView:_SortRewardList()
  if not self.progressDataList or #self.progressDataList <= MAX_SHOW_ITEM_NUM then
    table.sort(self.progressDataList, function(a, b)
      return a.needStar < b.needStar
    end)
    return
  end
  Super._SortRewardList(self)
end

function CopyProgressRewardView:_ReqGainReward(progressInfo)
  if not progressInfo.isAttach then
    Alert.ShowStr("星级数目未达成")
    return
  end
  EventMgr.Instance.OpenReqMask:Dispatch()
  
  local function _OnReqSucc()
    self:OnProgressAwardGet(progressInfo.needStar)
  end
  
  if progressInfo.reqGetAwardFunc then
    progressInfo.reqGetAwardFunc(_OnReqSucc)
    return
  end
  ProtoManager.Instance:ReqServer("StageRequest", "AwardGet", _OnReqSucc, nil, progressInfo.groupTid, progressInfo.needStar)
end

function CopyProgressRewardView:OnProgressAwardGet(needStar)
  for _, progressInfo in ipairs(self.progressDataList) do
    if progressInfo.needStar == needStar then
      progressInfo.isGet = true
    end
  end
  self:_RefreshRewardList(true)
  self:_RefreshTabProgress()
end

function CopyProgressRewardView:ReqOneKeyReward(callback)
  ProtoManager.Instance:ReqServer("GameRequest", "GainAllStageGroupStarRw", function(_)
    if callback then
      callback()
    end
  end, nil, self.groupTid)
end

function CopyProgressRewardView:MarkRewardGet()
  local curGroupData = CopyMainModel.Instance:GetGroupData(self.groupTid)
  if curGroupData then
    curGroupData.starGainInfo = curGroupData.starGainInfo or {}
    for _, progressInfo in ipairs(self.progressDataList) do
      if progressInfo.needStar <= self.star then
        curGroupData.starGainInfo[progressInfo.needStar] = true
      end
    end
  end
  DataCenter.stageGroupVersions = DataCenter.stageGroupVersions or {}
  DataCenter.stageGroupVersions[self.groupTid] = (DataCenter.stageGroupVersions[self.groupTid] or 0) + 1
  GlobalDispatcher:Dispatch(NotifyId.OnStageDataChanged, self.groupTid)
  Super.MarkRewardGet(self)
  self:_RefreshTabProgress()
end

function CopyProgressRewardView:_OnClickQuestion()
  PlayerDataUtils.OpenIllustrate(nil, LT.Text("StarRatingRules"))
end

return CopyProgressRewardView
