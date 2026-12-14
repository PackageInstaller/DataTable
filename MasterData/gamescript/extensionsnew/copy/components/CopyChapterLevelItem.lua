local CopyChapterLevelItem, Super = NewViewComponent("CopyChapterLevelItem")

function CopyChapterLevelItem:ctor(uiNode, view, stageData)
  Super.ctor(self, uiNode, view)
  local isBoss = CopyDataUtils.IsWorldBossStage(stageData.stageID)
  local uiRes = isBoss and UI_Chaper_Item_Boss_ContentResource or UI_Chaper_Item_Level_ContentResource
  self.ui = uiRes(uiNode)
  self.stageData = stageData
  self.stageCfg = CopyDataUtils.GetStageCfg(stageData.stageID)
end

function CopyChapterLevelItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Button_Click, System.fn(self, self._OnClickStage))
  self:AddButtonClickListener(self.ui.Btn_Open, System.fn(self, self._OnClickBtnOpen))
end

function CopyChapterLevelItem:OnEnterComponent()
  self:LoadAllLangFont(self.ui.Text_Level_Name)
  self:_OnBindLockGroup()
  self:_OnBindHighDifficultyUI()
  self:_RefreshStageInfo()
end

function CopyChapterLevelItem:OnExitComponent()
  CopyChapterLevelItem._SelectedItem = nil
  if self.view and self.ui.RedDot then
    self.view:RemoveRedPoint(self.ui.RedDot)
  end
  Super.OnExitComponent(self)
end

function CopyChapterLevelItem:_OnBindLockGroup()
  local isUnlocked, lockReason = CopyDataUtils.CheckStageIsUnlocked(self.stageData.stageID)
  self:SetActive(self.ui.Btn_Open, not isUnlocked)
  if not isUnlocked then
    self:SetText(self.ui.Text_Open, LT.Text(lockReason))
  end
end

function CopyChapterLevelItem:_OnBindHighDifficultyUI()
  local isHighDifficulty = self.stageCfg and 1 == self.stageCfg.StageHighDifficulty or false
  local isStoryReviewMode = StoryReviewModel.Instance:IsReviewingStory()
  if self.ui.Image_Select_Effect1 then
    self:SetActive(self.ui.Image_Select_Effect1, isHighDifficulty and not isStoryReviewMode)
  end
  if self.ui.Image_Select_Effect2 then
    self:SetActive(self.ui.Image_Select_Effect2, isHighDifficulty and not isStoryReviewMode)
  end
  if self.ui.Image_Icon_Fight then
    self:SetActive(self.ui.Image_Icon_Fight, not isHighDifficulty)
  end
  if self.ui.Image_Icon_Fight_Difficulty then
    self:SetActive(self.ui.Image_Icon_Fight_Difficulty, isHighDifficulty)
  end
  if not CopyDataUtils.IsWorldBossStage(self.stageData.stageID) then
    local colorType = isHighDifficulty and CommonDefine.ColorType.Light or CommonDefine.ColorType.Normal
    self:SetTextColorType(self.ui.Text_Level_Number, colorType)
    self:SetTextColorType(self.ui.Text_Level_Name, colorType)
  end
end

function CopyChapterLevelItem:_RefreshStageInfo()
  local model = CopyChapterModel.Instance
  local stageId = self.stageData.stageID
  local isStoryReviewMode = StoryReviewModel.Instance:IsReviewingStory()
  local isHaveMap = model:IsHaveMap(stageId)
  local isErosionLocked = CopyDataUtils.IsMainCopyHardErosionLocked(stageId, self.stageData.unlocked)
  if self.ui.Group_Lock then
    self:SetActive(self.ui.Group_Lock, not self.stageData.unlocked)
  end
  if self.ui.Image_Select then
    self.ui.Image_Select:SetActive(false)
  end
  self:SetText(self.ui.Text_Level_Number, self.stageCfg and self.stageCfg.NameNumber or "")
  if isErosionLocked then
    local confuseText = "　　　　"
    self:SetText(self.ui.Text_Level_Name, StrUtils.GetConfuseText(self.ui.Text_Level_Name, confuseText))
  else
    self:SetText(self.ui.Text_Level_Name, StageCfgUtils.GetStageName(stageId, self.ui.Text_Level_Name))
  end
  if self.ui.Star_1 then
    if isHaveMap and not isStoryReviewMode then
      local starCount = model:GetStarCount(self.stageData) or 0
      self:SetActive(self.ui.Star_1, starCount >= 1)
      self:SetActive(self.ui.Star_2, starCount >= 2)
      self:SetActive(self.ui.Star_3, starCount >= 3)
    else
      self:SetActive(self.ui.Star_1, false)
      self:SetActive(self.ui.Star_2, false)
      self:SetActive(self.ui.Star_3, false)
    end
  end
  if self.ui.Group_Fight then
    self:SetActive(self.ui.Group_Fight, isHaveMap and not isStoryReviewMode)
  end
  if self.ui.Group_AVG then
    self:SetActive(self.ui.Group_AVG, not isHaveMap or isStoryReviewMode)
  end
  if self.ui.Image_Icon_Trophy then
    self:SetActive(self.ui.Image_Icon_Trophy, false)
  end
  if self.ui.Text_Achievement then
    self:SetActive(self.ui.Text_Achievement, false)
  end
  if isStoryReviewMode then
    self.ui.RedDot:SetActive(false)
  else
    self.ui.RedDot:SetActive(true)
    self:AddRedPoint(self.ui.RedDot, RedDotDefine.DynamicRedDotID.ChapterStageNewRedDot, {stageTid = stageId})
  end
end

function CopyChapterLevelItem:_OnClickStage()
  if not self.stageData.unlocked then
    if CopyDataUtils.IsMainCopyHardErosionLocked(self.stageData.stageID, self.stageData.unlocked) then
      self:_ShowHardUnlockTips()
    end
    return
  end
  UIManager.Instance:Reopen(Urls.CopyStageDetailView, self.stageData.stageID, function()
    StageExitPanelManager.Instance:PushWhenMainCopyExit(self.stageData.stageID)
  end)
  self:SetSelected(true)
  CopyDataUtils.ClearMainCopyNewStageRed(self.stageData.stageID)
end

function CopyChapterLevelItem:_OnClickBtnOpen()
  if CopyDataUtils.IsMainCopyHardErosionLocked(self.stageData.stageID, self.stageData.unlocked) then
    self:_ShowHardUnlockTips()
    return
  end
  local isInOpenTime = CopyDataUtils.CheckStageIsInOpenTime(self.stageData.stageID)
  if not isInOpenTime then
    local leftTimeText = TimeUtils.UnlockedCountDownFormat(CopyDataUtils.GetStageOpenCountDown(self.stageData.stageID))
    local tipStr = DT.TipsType[10647].Desc
    tipStr = LT.Textf(tipStr, leftTimeText)
    Alert.Show(10647, nil, nil, nil, tipStr)
  else
    local isUnlocked, lockReason = CopyDataUtils.CheckStageIsUnlocked(self.stageData.stageID)
    if not isUnlocked then
      Alert.ShowStr(lockReason)
    end
  end
end

function CopyChapterLevelItem:_ShowHardUnlockTips()
  local tipStr = CopyDataUtils.GetMainCopyHardUnlockTips(self.stageData.stageID)
  if tipStr then
    Alert.ShowStr(tipStr)
  end
end

function CopyChapterLevelItem:SetSelected(isSelected)
  if self.ui.Image_Select then
    self.ui.Image_Select:SetActive(isSelected)
  end
  if isSelected then
    local selectedItem = CopyChapterLevelItem._SelectedItem
    if selectedItem and selectedItem ~= self then
      selectedItem:SetSelected(false)
    end
    CopyChapterLevelItem._SelectedItem = self
  end
end

return CopyChapterLevelItem
