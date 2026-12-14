local CopyStageAchievementView, Super = NewClass("CopyStageAchievementView", BaseView)
CopyStageAchievementView.uiResCls = UI_Chaper_Popup_ChapterStageAchieveResource
local Difficulty = CommonDefine.Difficulty

function CopyStageAchievementView:ctor(stageGroupId)
  Super.ctor(self)
  self._sourceGroupTid = stageGroupId
  self.uiResCls = self:_ResolveUIResCls()
  self._tabDifficulty = self:_ResolveDefaultTabDifficulty(stageGroupId)
  self.stageGroupId = self:_GetDisplayGroupId()
  self.compList = {}
  CopyStageDetailModel.Instance:SetGroupId(self.stageGroupId)
end

function CopyStageAchievementView:_ResolveUIResCls()
  if self:_CanShowDifficultyTabs() then
    return UI_Chaper_Popup_ChapterStageAchieveResource
  end
  return UI_Chaper_Popup_StageAchieve_ViewResource
end

function CopyStageAchievementView:_GetUIResCls()
  return UIManager.GetUIResObj(self.uiResCls)
end

function CopyStageAchievementView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_OneKey, System.fn(self, self.GainStageGroupAchievementRw))
  self:BindEvent(EventMgr.Instance.AchieveRewarded, System.fn(self, self._OnAchieveRewarded))
  self:_BindDifficultyToggles()
end

function CopyStageAchievementView:_OnAchieveRewarded()
  self:_RefreshOnekeyBtnState()
  self:_RefreshTabProgress()
end

function CopyStageAchievementView:OnEnterView()
  Super.OnEnterView(self)
  self.ContentRect = self.ui.ScrollView:GetComponent(typeof(CS.UnityEngine.RectTransform))
  self:_FitScrollContentWidth()
  self.stageAchieveList = CopyStageDetailModel.Instance:GetStageAchieveData()
  self.stageAchieveView = self:CreateTableview(self.ui.ScrollView, function()
    if not self.stageAchieveList then
      return 0
    end
    return #self.stageAchieveList
  end, function(view, index)
    return self:StageAchieveCellByIndex(view, index)
  end, function(view, index)
    return self:StageAchieveCellSize(view, index)
  end)
  self:_RefreshDifficultyToggles()
  self:_RefreshUI()
  self:_RefreshOnekeyBtnState()
  
  function self.stageAchieveView.reloadFinishCallback()
    self:_RefreshData()
    self.stageAchieveView.reloadFinishCallback = nil
  end
end

function CopyStageAchievementView:_FitScrollContentWidth()
  if not self.ui.ScrollView or not self.ui.Content then
    return
  end
  local width = self:_GetScrollContentWidth()
  if width <= 0 then
    return
  end
  local contentRT = self.ui.Content:GetComponent(typeof(CS.UnityEngine.RectTransform))
  if not contentRT then
    return
  end
  contentRT.anchorMin = CS.UnityEngine.Vector2(0, 1)
  contentRT.anchorMax = CS.UnityEngine.Vector2(0, 1)
  contentRT.pivot = CS.UnityEngine.Vector2(0, 1)
  contentRT.anchoredPosition = CS.UnityEngine.Vector2(0, contentRT.anchoredPosition.y)
  contentRT.sizeDelta = CS.UnityEngine.Vector2(width, contentRT.sizeDelta.y)
end

function CopyStageAchievementView:_GetScrollContentWidth()
  if self.ui.ScrollView then
    local scrollRect = self.ui.ScrollView:GetComponent(typeof(CS.UnityEngine.UI.ScrollRect))
    if scrollRect and scrollRect.viewport and scrollRect.viewport.rect.width > 0 then
      return scrollRect.viewport.rect.width
    end
  end
  if self.ContentRect and self.ContentRect.rect.width > 0 then
    return self.ContentRect.rect.width
  end
  return 1256
end

function CopyStageAchievementView:_ApplyCellWidth(cellGo)
  if not cellGo then
    return
  end
  local cellRT = cellGo:GetComponent(typeof(CS.UnityEngine.RectTransform))
  if not cellRT then
    return
  end
  local width = self:_GetScrollContentWidth()
  cellRT.sizeDelta = CS.UnityEngine.Vector2(width, cellRT.sizeDelta.y)
end

function CopyStageAchievementView:OnExitView()
  Super.OnExitView(self)
end

function CopyStageAchievementView:_ResolveDefaultTabDifficulty(groupTid)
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

function CopyStageAchievementView:_GetNormalGroupId()
  return CopyDataUtils.GetMainCopyNormalGroupId(self._sourceGroupTid) or self._sourceGroupTid
end

function CopyStageAchievementView:_GetHardGroupId()
  return CopyDataUtils.GetMainCopyRelatedGroupId(self:_GetNormalGroupId(), Difficulty.Hard)
end

function CopyStageAchievementView:_CanShowDifficultyTabs()
  return CopyDataUtils.ShouldUseMainCopyStageAchieveTabPrefab(self._sourceGroupTid)
end

function CopyStageAchievementView:_GetDisplayGroupId()
  if self:_CanShowDifficultyTabs() then
    if self._tabDifficulty == Difficulty.Hard then
      return self:_GetHardGroupId() or self._sourceGroupTid
    end
    return self:_GetNormalGroupId()
  end
  return CopyDataUtils.ResolveStageAchieveDisplayGroupId(self._sourceGroupTid)
end

function CopyStageAchievementView:_BindDifficultyToggles()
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

function CopyStageAchievementView:_RefreshDifficultyToggles()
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

function CopyStageAchievementView:_RefreshTabProgress()
  self:_SetTabProgressText(self.ui.Text_Normal, Difficulty.Normal, self:_GetNormalGroupId(), self._tabDifficulty == Difficulty.Normal)
  self:_SetTabProgressText(self.ui.Text_Difficulty, Difficulty.Hard, self:_GetHardGroupId(), self._tabDifficulty == Difficulty.Hard)
end

function CopyStageAchievementView:_SetTabProgressText(textGo, difficulty, groupId, isSelected)
  if not textGo then
    return
  end
  local cur, total = CopyDataUtils.GetStageGroupAchieveProgress(groupId)
  local title = CopyDataUtils.GetMainCopyDifficultyTitle(difficulty)
  self:SetText(textGo, string.format([[
%s
<size=28>%s/%s</size>]], title, cur, total))
  self:SetTextColorType(textGo, isSelected and CommonDefine.ColorType.Light or CommonDefine.ColorType.Dark)
end

function CopyStageAchievementView:_RefreshTabRedDots()
  local normalGroupId = self:_GetNormalGroupId()
  local hardGroupId = self:_GetHardGroupId()
  if self.ui.RedDot_Normal and normalGroupId then
    self:AddRedPoint(self.ui.RedDot_Normal, RedDotDefine.DynamicRedDotID.StageGroupArchivementRedDot, {stageGroupTid = normalGroupId})
  end
  if self.ui.RedDot_Difficulty then
    local hardUnlocked = hardGroupId and CopyMainModel.Instance:CheckMainChapterDifficultyModeUnlocked(Difficulty.Hard) and CopyMainModel.Instance:CheckStageGroupUnlocked(hardGroupId)
    if hardUnlocked then
      self:SetActive(self.ui.RedDot_Difficulty, true)
      self:AddRedPoint(self.ui.RedDot_Difficulty, RedDotDefine.DynamicRedDotID.StageGroupArchivementRedDot, {stageGroupTid = hardGroupId})
    else
      self:SetActive(self.ui.RedDot_Difficulty, false)
    end
  end
end

function CopyStageAchievementView:_OnSelectTab(difficulty)
  if self._tabDifficulty == difficulty then
    return
  end
  if difficulty == Difficulty.Hard and not self:_GetHardGroupId() then
    return
  end
  self._tabDifficulty = difficulty
  self.stageGroupId = self:_GetDisplayGroupId()
  CopyStageDetailModel.Instance:SetGroupId(self.stageGroupId)
  self:_RefreshUI()
end

function CopyStageAchievementView:_RefreshData()
  local firstFinishGroupIdx, firstNotAchievedGroupIdx = 0, 0
  for idx, stageData in ipairs(self.stageAchieveList) do
    local stageCfg = DT.Stage[stageData.stageID]
    for _, taskId in pairs(stageCfg.LevelAchieve) do
      local state = stageData.achivement[taskId]
      if state == CommonDefine.MainCopyAchieveState.IsFinish and 0 == firstFinishGroupIdx then
        firstFinishGroupIdx = idx
      elseif state == CommonDefine.MainCopyAchieveState.NotAchieved and 0 == firstNotAchievedGroupIdx then
        firstNotAchievedGroupIdx = idx
      end
    end
  end
  local jumpIdx = 0
  if 0 ~= firstFinishGroupIdx then
    jumpIdx = firstFinishGroupIdx
  elseif 0 ~= firstNotAchievedGroupIdx then
    jumpIdx = firstNotAchievedGroupIdx
  end
  if 0 ~= jumpIdx then
    self.stageAchieveView:MoveCellInView(jumpIdx - 1)
  end
end

function CopyStageAchievementView:_IsHaveReward()
  for idx, stageData in ipairs(self.stageAchieveList) do
    local stageCfg = DT.Stage[stageData.stageID]
    for _, taskId in pairs(stageCfg.LevelAchieve) do
      local state = stageData.achivement[taskId]
      if state == CommonDefine.MainCopyAchieveState.IsFinish then
        return true
      end
    end
  end
end

function CopyStageAchievementView:GainStageGroupAchievementRw()
  if not self:_IsHaveReward() then
    return
  end
  CopyStageDetailController.Instance:GainStageGroupAchievementRw(self.stageGroupId, function()
    self:_RefreshUI()
  end)
end

function CopyStageAchievementView:StageAchieveCellByIndex(view, index)
  local cell = view:DequeueCell()
  cell = cell or view:AddChild(self.ui.UI_Chapter_Item_StageAchieve)
  self:_ApplyCellWidth(cell.gameObject)
  local stageAchieveData = self.stageAchieveList[index]
  local comp = self.compList[cell.gameObject]
  if not comp then
    comp = self:AddViewComponentOnce(cell.gameObject, CopyStageAchieveCell, stageAchieveData)
    self.compList[cell.gameObject] = comp
  else
    comp:RefreshData(stageAchieveData)
  end
  return cell
end

function CopyStageAchievementView:StageAchieveCellSize(view, index)
  local stageAchieveData = self.stageAchieveList[index]
  local stageCfg = DT.Stage[stageAchieveData.stageID]
  local achivementCount = table.length(stageCfg.LevelAchieve)
  local height = 126 * achivementCount + 60
  local width = self:_GetScrollContentWidth()
  return width, height
end

function CopyStageAchievementView:_RefreshUI()
  self.stageAchieveList = CopyStageDetailModel.Instance:GetStageAchieveData()
  self.stageAchieveView:ReloadData()
  self:_RefreshOnekeyBtnState()
  self:_RefreshTabProgress()
end

function CopyStageAchievementView:_RefreshOnekeyBtnState()
  self:SetButtonState(self.ui.Btn_OneKey, self:_IsHaveReward() and CommonDefine.BtnType.High or CommonDefine.BtnType.Unclickable)
end

return CopyStageAchievementView
