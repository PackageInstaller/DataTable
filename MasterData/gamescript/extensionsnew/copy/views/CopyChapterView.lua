local T_UIAnimationController = typeof(CS.Z1Client.UIAnimationController)
local T_NormalListView = typeof(CS.Z1ScrollView.NormalListView)
local Vector3 = CS.UnityEngine.Vector3
local AddClipToPlay = AnimatorUtils.AddClipToPlay
local Difficulty = CommonDefine.Difficulty
local StageGroupType = CommonDefine.StageGroupType
local CopyChapterView, Super = NewClass("CopyChapterView", BaseView)
CopyChapterView.uiResCls = UI_Chapter_Panel_MainResource

function CopyChapterView:ctor(stageGroupId, defaultStageData, noShowDetail, difficulty)
  Super.ctor(self)
  self.stageGroupId = stageGroupId
  self.defaultStageData = defaultStageData
  self.noShowDetail = noShowDetail
  self.difficulty = difficulty
  self.panelStageList = {}
  self.stageGameObjListOnShow = {}
  self._containerComps = {}
  self._isBossBg = false
  self._isListInited = false
  self.assumedOpenAnimTime = 0
end

function CopyChapterView:GetTempDependenciesResources()
  local Scene_MainInterface_P = GyroscopeManager.Instance:GetGyroscopeBgByUrl(Urls.CopyChapterView)
  return {Scene_MainInterface_P}
end

function CopyChapterView:OnBuildView()
  Super.OnBuildView(self)
  self.uiAnimController = self.ui.uiNode:GetComponent(T_UIAnimationController)
  self.compBtnClosed = self:AddViewComponent(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, function()
    self:Close()
  end)
  self.normalListView = self.ui.ScrollView_Level_List_Dbg:GetComponent(T_NormalListView)
  self.resonanceUI = UI_Common_Btn_Level3Resource(self.ui.Group_Resonance)
  if self.ui.UI_Chapter_Hard_Swich_Group_New then
    self.switchGroupUI = UI_Chapter_Hard_Swich_Group_NewResource(self.ui.UI_Chapter_Hard_Swich_Group_New)
    self.ui.UI_Chapter_Hard_Swich_Group_New:SetActive(true)
  end
end

function CopyChapterView:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnCopyChapterStageGroupChanged, self._OnStageGroupChanged, self)
  self:RegisterNotify(NotifyId.OnStageDataChanged, self._OnStageDataChanged, self)
end

function CopyChapterView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Left, System.fn(self, self._OnClickBtnLeft))
  self:AddButtonClickListener(self.ui.Btn_Right, System.fn(self, self._OnClickBtnRight))
  self:BindEvent(EventMgr.Instance.OnStoryReviewEnd, System.fn(self, self._OnStoryReviewEnd))
  self:_RegisterDifficultyTaps()
end

function CopyChapterView:OnEnterView()
  Super.OnEnterView(self)
  local model = CopyChapterModel.Instance
  local difficulty = self.difficulty
  if not difficulty then
    local stageGroupCfg = CopyDataUtils.GetStageGroupConfig(self.stageGroupId)
    if stageGroupCfg.Type == StageGroupType.MainCopyHard then
      difficulty = Difficulty.Hard
    elseif stageGroupCfg.Type == StageGroupType.MainCopyCrazy then
      difficulty = Difficulty.Super
    else
      difficulty = Difficulty.Normal
    end
  end
  model:SetStageGroupId(self.stageGroupId)
  model:SetHardMode(difficulty)
  self:_OnStageGroupChanged()
  local openClips = "UI_Chapter_Panel_Main_Open"
  if difficulty == Difficulty.Hard then
    openClips = AddClipToPlay(openClips, "UI_Chapter_Panel_Difficulty_Open")
  elseif difficulty == Difficulty.Super then
    openClips = AddClipToPlay(openClips, "UI_Chapter_Panel_Nightmare_Open")
  end
  self.uiAnimController:PlayMultiState(openClips, function()
  end)
  if self.defaultStageData then
    local jumpIndex = 1
    for index, data in pairs(MainCopyDataUtils.GetChapterEntryStageList(model:GetStageGroupId())) do
      if data.stageID == self.defaultStageData.stageID then
        jumpIndex = index
        break
      end
    end
    self.normalListView:ScrollTo(jumpIndex)
    if not self.noShowDetail then
      self:_OpenStageDetail()
    end
  end
  self:BindTimer(0.1, -1, System.fn(self, self._CheckIsBossBg))
end

function CopyChapterView:OnExitView()
  if StoryReviewModel.Instance:IsReviewingStory() then
    StoryReviewModel.Instance:StopReviewStory()
  end
  if self.normalListView then
    self.normalListView:ResetAll()
  end
  self.stageGameObjListOnShow = {}
  self._containerComps = {}
  self._isListInited = false
  Super.OnExitView(self)
end

function CopyChapterView:Close()
  self.compBtnClosed:PlayCloseAnim()
  self.uiAnimController:PlayState("UI_Chapter_Panel_Main_Close", function()
    Super.Close(self)
    GyroscopeManager.Instance:EnableGyroscope(Urls.MainPanel)
  end)
end

function CopyChapterView:_OpenStageDetail()
  UIManager.Instance:Reopen(Urls.CopyStageDetailView, self.defaultStageData.stageID, function()
    CopyChapterController.Instance:OnOpenCopyChapterView(CopyChapterModel.Instance:GetStageGroupId())
  end)
end

function CopyChapterView:_OnStoryReviewEnd()
  AudioManager.Instance:PostSoundEvent("SET_STATE_A_INTERFACE_STORY")
end

function CopyChapterView:_OnClickBtnLeft()
  local model = CopyChapterModel.Instance
  local preId = model:GetPreStageGroup(model:GetStageGroupId())
  if preId then
    model:SetStageGroupId(preId)
    self.uiAnimController:PlayState("UI_Chapter_Panel_Main_Change_Left")
  end
end

function CopyChapterView:_OnClickBtnRight()
  local model = CopyChapterModel.Instance
  local nextId = model:GetNextStageGroup(model:GetStageGroupId())
  if not nextId then
    return
  end
  if not StoryReviewModel.Instance:IsReviewingStory() then
    model:SetStageGroupId(nextId)
    self.uiAnimController:PlayState("UI_Chapter_Panel_Main_Change_Right")
  elseif StoryReviewModel.Instance:IsCopyStoryShouldReivew(nextId) then
    model:SetStageGroupId(nextId)
    self.uiAnimController:PlayState("UI_Chapter_Panel_Main_Change_Right")
  else
    Alert.Show(10904)
  end
end

function CopyChapterView:_OnStageGroupChanged()
  local model = CopyChapterModel.Instance
  local stageGroupId = model:GetStageGroupId()
  self:SetText(self.ui.Text_Gamecopy_Name, model:GetStageGroupName(stageGroupId))
  self:SetText(self.ui.Text_Gamecopy_NameNum, model:GetStageGroupChapter(stageGroupId))
  self.ui.Btn_Left:SetActive(model:GetPreStageGroup(stageGroupId) ~= nil)
  self.ui.Btn_Right:SetActive(nil ~= model:GetNextStageGroup(stageGroupId))
  self.panelStageList = model:GetPanelStageList(stageGroupId)
  self.normalListView:Init(#self.panelStageList, function()
    return "UI_Chaper_Item_Level"
  end, function(loopListViewItem, index)
    self:_OnUpdateStageItem(loopListViewItem.gameObject, index)
  end, function(index)
    self:_OnRecycleStageItem(index)
  end, nil)
  self._isListInited = true
  if not self.defaultStageData then
    local stageList = MainCopyDataUtils.GetChapterEntryStageList(stageGroupId)
    for index, stageData in ipairs(stageList) do
      if not stageData.unlocked or index == #stageList then
        if index > 2 then
          self.normalListView:ScrollTo(index - 1)
          self:_CheckIsBossBg()
        end
        break
      end
    end
  end
  local isStoryReviewMode = StoryReviewModel.Instance:IsReviewingStory()
  self.ui.Group_Progress:SetActive(not isStoryReviewMode)
  self.ui.Group_Success:SetActive(not isStoryReviewMode)
  if not isStoryReviewMode then
    self:AddViewComponentOnce(self.ui.Group_Progress, UICompSatgeGroupStarsProgress, stageGroupId)
    self:AddViewComponentOnce(self.ui.Group_Success, UICompSatgeGroupArchiveGroup, stageGroupId)
  end
  self:_RefreshResonanceGroup(stageGroupId, isStoryReviewMode)
  self:RefreshGyroscopeBg()
  self:_RefreshDifficultiesTap()
  self:_RefreshStoryReview()
end

function CopyChapterView:_OnStageDataChanged(stageGroupId)
  if not self._isListInited then
    return
  end
  local model = CopyChapterModel.Instance
  if stageGroupId ~= model:GetStageGroupId() then
    return
  end
  self.panelStageList = model:GetPanelStageList(stageGroupId)
  self.normalListView:OnListNumChanged(#self.panelStageList)
end

function CopyChapterView:_OnUpdateStageItem(itemGo, index)
  local stageInfo = self.panelStageList[index] or {}
  local comp = self:AddViewComponentOnce(itemGo, CopyChapterContainer, stageInfo)
  self._containerComps[index] = comp
  if stageInfo.stageData then
    self.stageGameObjListOnShow[stageInfo.stageData.stageID] = itemGo
  end
end

function CopyChapterView:_OnRecycleStageItem(index)
  local comp = self._containerComps[index]
  if comp then
    self:RemoveViewComponentOnce(comp.gameObject, CopyChapterContainer)
    self._containerComps[index] = nil
  end
  local stageInfo = self.panelStageList[index]
  if stageInfo and stageInfo.stageData then
    self.stageGameObjListOnShow[stageInfo.stageData.stageID] = nil
  end
end

function CopyChapterView:_RefreshResonanceGroup(stageGroupId, isStoryReviewMode)
  self:RemoveViewComponentOnce(self.ui.Group_Resonance, CompResonanceGroup)
  if isStoryReviewMode then
    self.ui.Group_Resonance:SetActive(false)
    return
  end
  self.ui.Group_Resonance:SetActive(true)
  self:SetText(self.resonanceUI.Text_Name, LT.Text("CopyResonanceBtnGroupName"))
  local resonanceGroupId = ResonanceDataUtils.GetReonanceGroupIdByStageGroupId(stageGroupId)
  self:AddViewComponentOnce(self.ui.Group_Resonance, CompResonanceGroup, {
    resonanceGroupId = resonanceGroupId,
    btnGo = self.resonanceUI.Btn_Progress,
    textProgressGo = self.resonanceUI.Text_Progress_Cur,
    textTotalGo = self.resonanceUI.Text_Progress_Limit,
    redGo = self.resonanceUI.RedDot
  })
end

function CopyChapterView:_CheckIsBossBg()
  local isBossBg = false
  for stageId, gameObj in pairs(self.stageGameObjListOnShow) do
    if self:_IsGameObjInCenter(gameObj) then
      local stageCfg = DT.Stage[stageId]
      if stageCfg.StageHighDifficulty == CommonDefine.StageDiffType.Boss then
        isBossBg = true
      end
      break
    end
  end
  if self._isBossBg ~= isBossBg then
    self._isBossBg = isBossBg
    self:RefreshGyroscopeBg()
  end
end

function CopyChapterView:_IsGameObjInCenter(gameObj)
  if not gameObj.activeSelf then
    return false
  end
  local rootTransform = self.ui.uiNode.transform
  local panelCenterX = 0
  local goTransForm = gameObj.transform
  local goWidth = goTransForm.rect.width
  local goCenterWorldPos = goTransForm:TransformPoint(Vector3.zero + Vector3(goWidth / 2, 0, 0))
  local goCenterPanelPos = rootTransform:InverseTransformPoint(goCenterWorldPos)
  local threshold = 30
  local widthThreshold = goWidth + threshold
  if goCenterPanelPos.x > panelCenterX - widthThreshold / 2 and goCenterPanelPos.x < panelCenterX + widthThreshold / 2 then
    return true
  end
  return false
end

function CopyChapterView:RefreshGyroscopeBg()
  if self._isBossBg then
    GyroscopeManager.Instance:ChangeBg(CommonRes.BossBgPrefab, true)
    return
  end
  local stageGroupId = CopyChapterModel.Instance:GetStageGroupId()
  if stageGroupId then
    local stageGroupCfg = DT.StageGroup[stageGroupId]
    if stageGroupCfg.BackgrandPrefab then
      GyroscopeManager.Instance:ChangeBg(stageGroupCfg.BackgrandPrefab, true)
    end
  end
end

function CopyChapterView:_RegisterDifficultyTaps()
  local switchGroupUI = self.switchGroupUI
  if not switchGroupUI then
    return
  end
  self:AddZ1ToggleValueChangedListener(switchGroupUI.Toggle_Simple, function(isOn)
    if isOn then
      self:SwitchDifficulty(Difficulty.Normal)
    end
  end)
  self:AddZ1ToggleValueChangedListener(switchGroupUI.Toggle_Difficulty, function(isOn)
    if isOn then
      self:SwitchDifficulty(Difficulty.Hard)
    end
  end)
  self:AddZ1ToggleValueChangedListener(switchGroupUI.Toggle_Nightmare, function(isOn)
    if isOn then
      self:SwitchDifficulty(Difficulty.Super)
    end
  end)
  self:AddButtonClickListener(switchGroupUI.Image_lock_1, function()
    self:SwitchDifficulty(Difficulty.Normal)
  end)
  self:AddButtonClickListener(switchGroupUI.Image_lock_2, function()
    self:SwitchDifficulty(Difficulty.Hard)
  end)
  self:AddButtonClickListener(switchGroupUI.Image_lock_3, function()
    self:SwitchDifficulty(Difficulty.Super)
  end)
  self:AddZ1ToggleValueChangedListener(switchGroupUI.Toggle_Remember, function(isOn)
    if isOn then
      self:_OnClickReviewStory()
    end
  end)
  self:AddButtonClickListener(switchGroupUI.Image_lock_5, function()
    self:_OnClickReviewStory()
  end)
end

function CopyChapterView:SwitchDifficulty(difficulty)
  local switchGroupUI = self.switchGroupUI
  if not switchGroupUI then
    return
  end
  local model = CopyChapterModel.Instance
  local relatedGroupId = model:GetRelatedStageGroupId(difficulty)
  if difficulty ~= Difficulty.Normal and not relatedGroupId then
    self:_RefreshDifficultiesTap()
    return
  end
  if not CopyMainModel.Instance:CheckMainChapterDifficultyModeUnlocked(difficulty, true) then
    self:_RefreshDifficultiesTap()
    return
  end
  if difficulty ~= Difficulty.Normal and relatedGroupId and not CopyMainModel.Instance:CheckStageGroupUnlocked(relatedGroupId, true) then
    self:_RefreshDifficultiesTap()
    return
  end
  local wasReviewing = StoryReviewModel.Instance:IsReviewingStory()
  local lastDifficulty = model:GetHardMode()
  if wasReviewing then
    StoryReviewModel.Instance:StopReviewStory()
  end
  self.defaultStageData = nil
  if lastDifficulty ~= difficulty or wasReviewing then
    self:_PlayDifficultySwitchAnim(lastDifficulty, difficulty, wasReviewing, false)
  end
  if model:GetHardMode() ~= difficulty then
    model:SetHardMode(difficulty)
  elseif wasReviewing then
    self:_OnStageGroupChanged()
  end
  self:_RefreshDifficultiesTap()
  self:_RefreshStoryReview()
end

function CopyChapterView:_IsCurChapterStoryReviewUnlocked()
  local normalGroupId = CopyDataUtils.GetMainCopyNormalGroupId(CopyChapterModel.Instance:GetStageGroupId())
  return StoryReviewModel.Instance:IsCopyStoryShouldReivew(normalGroupId)
end

function CopyChapterView:_OnClickReviewStory()
  if StoryReviewModel.Instance:IsReviewingStory() then
    return
  end
  local isUnlocked = self:_IsCurChapterStoryReviewUnlocked()
  if not isUnlocked then
    Alert.Show(10904)
    self:_RefreshStoryReview()
    return
  end
  self.defaultStageData = nil
  local model = CopyChapterModel.Instance
  local lastDifficulty = model:GetHardMode()
  StoryReviewModel.Instance:StartReviewStory()
  self:_PlayDifficultySwitchAnim(lastDifficulty, Difficulty.Normal, false, true)
  if model:GetHardMode() ~= Difficulty.Normal then
    model:SetHardMode(Difficulty.Normal)
  else
    self:_OnStageGroupChanged()
  end
  self:_RefreshDifficultiesTap()
  self:_RefreshStoryReview()
end

function CopyChapterView:_PlayDifficultySwitchAnim(lastDifficulty, curDifficulty, lastStoryReview, curStoryReview)
  local clipsToPlay = ""
  if lastStoryReview then
    clipsToPlay = AddClipToPlay(clipsToPlay, "UI_Chapter_Panel_Remember_Close")
  elseif lastDifficulty == Difficulty.Hard then
    clipsToPlay = AddClipToPlay(clipsToPlay, "UI_Chapter_Panel_Difficulty_Close")
  elseif lastDifficulty == Difficulty.Super then
    clipsToPlay = AddClipToPlay(clipsToPlay, "UI_Chapter_Panel_Nightmare_Close")
  end
  if curStoryReview then
    clipsToPlay = AddClipToPlay(clipsToPlay, "UI_Chapter_Panel_Remember_Open")
  elseif curDifficulty == Difficulty.Hard then
    clipsToPlay = AddClipToPlay(clipsToPlay, "UI_Chapter_Panel_Difficulty_Open")
  elseif curDifficulty == Difficulty.Super then
    clipsToPlay = AddClipToPlay(clipsToPlay, "UI_Chapter_Panel_Nightmare_Open")
  end
  if #clipsToPlay > 0 then
    self.uiAnimController:StopPlayableGraph()
    self.uiAnimController:PlayMultiState(clipsToPlay, function()
    end)
  end
end

function CopyChapterView:_RefreshDifficultiesTap()
  local switchGroupUI = self.switchGroupUI
  if not switchGroupUI then
    return
  end
  self:_RefreshDifficulty(Difficulty.Normal, switchGroupUI.Toggle_Simple, switchGroupUI.CheckmarkBgSimple, switchGroupUI.Image_lock_1, switchGroupUI.Group_NorSimple)
  self:_RefreshDifficulty(Difficulty.Hard, switchGroupUI.Toggle_Difficulty, switchGroupUI.CheckmarkBgDifficulty, switchGroupUI.Image_lock_2, switchGroupUI.Group_NorDifficulty)
  self:_RefreshDifficulty(Difficulty.Super, switchGroupUI.Toggle_Nightmare, switchGroupUI.CheckmarkBgNightmare, switchGroupUI.Image_lock_3, switchGroupUI.Group_NorNightmare)
  self:_RefreshDifficultyRedDots()
end

function CopyChapterView:_RefreshDifficultyRedDots()
  local switchGroupUI = self.switchGroupUI
  if not switchGroupUI then
    return
  end
  self:_AddDifficultyRedDot(switchGroupUI.RedDot_Simple, Difficulty.Normal)
  self:_AddDifficultyRedDot(switchGroupUI.RedDot_Hard, Difficulty.Hard)
  self:_AddDifficultyRedDot(switchGroupUI.RedDot_NorNightmare, Difficulty.Super)
end

function CopyChapterView:_AddDifficultyRedDot(uiNode, difficulty)
  if not uiNode then
    return
  end
  if not CopyMainModel.Instance:CheckMainChapterDifficultyModeUnlocked(difficulty) then
    self:SetActive(uiNode, false)
    return
  end
  local model = CopyChapterModel.Instance
  local groupTid = model:GetRelatedStageGroupId(difficulty)
  if not groupTid or 0 == groupTid then
    self:SetActive(uiNode, false)
    return
  end
  if not CopyMainModel.Instance:CheckStageGroupUnlocked(groupTid) then
    self:SetActive(uiNode, false)
    return
  end
  self:SetActive(uiNode, true)
  self:AddRedPoint(uiNode, RedDotDefine.DynamicRedDotID.StageGroupRedDot, {stageGroupTid = groupTid, onlySelfStageNew = true})
end

function CopyChapterView:_RefreshDifficulty(difficulty, toggle, checkmarkBg, lock, norGroup)
  if not toggle then
    return
  end
  local model = CopyChapterModel.Instance
  if difficulty ~= Difficulty.Normal then
    local relatedGroupId = model:GetRelatedStageGroupId(difficulty)
    if not relatedGroupId then
      toggle:SetActive(false)
      return
    end
  end
  toggle:SetActive(true)
  local isReviewing = StoryReviewModel.Instance:IsReviewingStory()
  local isSelected = difficulty == model:GetHardMode() and not isReviewing
  self:SetZ1Toggle(toggle, isSelected, true)
  self:SetZ1ToggleInteractable(toggle, not isSelected)
  if checkmarkBg then
    checkmarkBg:SetActive(isSelected)
  end
  local isUnlocked = CopyMainModel.Instance:CheckMainChapterDifficultyModeUnlocked(difficulty)
  if isUnlocked and difficulty ~= Difficulty.Normal then
    local relatedGroupId = model:GetRelatedStageGroupId(difficulty)
    if relatedGroupId then
      isUnlocked = CopyMainModel.Instance:CheckStageGroupUnlocked(relatedGroupId)
    end
  end
  local colorType = isSelected and CommonDefine.ColorType.Light or CommonDefine.ColorType.Normal
  if not isUnlocked then
    colorType = CommonDefine.ColorType.Dark
  end
  self:SetZ1ToggleTextColorType(toggle, colorType)
  if lock then
    lock:SetActive(not isUnlocked)
  end
  if norGroup then
    norGroup:SetActive(not isSelected and isUnlocked)
  end
end

function CopyChapterView:_RefreshStoryReview()
  local switchGroupUI = self.switchGroupUI
  if not switchGroupUI or not switchGroupUI.Toggle_Remember then
    return
  end
  local isUnlocked = self:_IsCurChapterStoryReviewUnlocked()
  local isReviewing = StoryReviewModel.Instance:IsReviewingStory()
  self:SetZ1Toggle(switchGroupUI.Toggle_Remember, isReviewing, true)
  if switchGroupUI.Group_NorRemember then
    switchGroupUI.Group_NorRemember:SetActive(not isReviewing and isUnlocked)
  end
  if switchGroupUI.CheckmarkBgRemember then
    switchGroupUI.CheckmarkBgRemember:SetActive(isReviewing)
  end
  self:SetZ1ToggleInteractable(switchGroupUI.Toggle_Remember, not isReviewing)
  local colorType = isReviewing and CommonDefine.ColorType.Light or CommonDefine.ColorType.Normal
  if not isUnlocked then
    colorType = CommonDefine.ColorType.Dark
  end
  self:SetZ1ToggleTextColorType(switchGroupUI.Toggle_Remember, colorType)
  if switchGroupUI.Image_lock_5 then
    switchGroupUI.Image_lock_5:SetActive(not isUnlocked)
  end
end

return CopyChapterView
