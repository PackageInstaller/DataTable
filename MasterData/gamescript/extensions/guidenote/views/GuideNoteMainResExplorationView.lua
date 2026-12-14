local GuideNoteMainResExplorationView, Super = NewClass("GuideNoteMainResExplorationView", BaseView)
GuideNoteMainResExplorationView.uiResCls = "UI/UI_GuideNote/UI_GuideNote_Prefab/UI_GuideNote_Popup_MainResExploration.prefab"
local Vector3 = CS.UnityEngine.Vector3
local CELL_TAG_GROUP = 1
local CELL_TAG_DETAIL = 2
local ARROW_NORMAL_SCALE = Vector3(1, 1, 1)
local ARROW_EXPANDED_SCALE = Vector3(1, -1, 1)
local STAGE_TAG_TEXT_KEY = {
  First = "GuideNote_ResExploration_Tag_First",
  Hide = "GuideNote_ResExploration_Tag_Hide",
  Perfect = "GuideNote_ResExploration_Tag_Perfect",
  Achieve = "GuideNote_ResExploration_Tag_Achieve"
}

local function IsViewAliveAndRendering(url, view)
  return nil ~= view and UIManager.Instance:GetWindow(url) == view and nil ~= view.root and not IsNil(view.root) and nil ~= view.binder and not view.binder:isDestroyed() and view.isRendering == true
end

local function GetRenderedResExplorationView(mainView)
  if not IsViewAliveAndRendering(Urls.GuideNoteMainView, mainView) then
    return nil
  end
  local page = GuideNoteDefine.Page.ResExploration
  local pageCfg = mainView.childrenTapViews and mainView.childrenTapViews[page]
  local resExplorationView = pageCfg and pageCfg.viewInstance or nil
  if mainView.childTapViewKey ~= page or not IsViewAliveAndRendering(Urls.GuideNoteResExplorationView, resExplorationView) then
    return nil
  end
  return resExplorationView
end

local latestRestoreOperation

local function CreateRestoreCallback(slotIndex, slotTitle, summaryConfigId, summaryTitle)
  return function()
    local manager = StageExitPanelManager.Instance
    local operationToken = {}
    latestRestoreOperation = operationToken
    local restoreState = {
      waiter = nil,
      ownsMask = false,
      cleaned = false
    }
    
    local function OwnsCurrentQueueItem()
      return not restoreState.cleaned and latestRestoreOperation == operationToken and manager.isExitStage == true and manager.lastUrl == Urls.GuideNoteMainResExplorationView
    end
    
    local function CleanupRestore(shouldAdvanceQueue)
      if restoreState.cleaned then
        return
      end
      local ownsQueueItem = shouldAdvanceQueue and OwnsCurrentQueueItem()
      restoreState.cleaned = true
      if restoreState.waiter then
        FrameWaiter.RemoveWaiter(restoreState.waiter)
        restoreState.waiter = nil
      end
      if restoreState.ownsMask then
        restoreState.ownsMask = false
        EventMgr.Instance.CloseReqMask:Dispatch()
      end
      if not ownsQueueItem or latestRestoreOperation ~= operationToken or true ~= manager.isExitStage or manager.lastUrl ~= Urls.GuideNoteMainResExplorationView then
        return
      end
      local targetView = UIManager.Instance:GetWindow(Urls.GuideNoteMainResExplorationView)
      if targetView then
        targetView.closeWithoutAnim = true
        targetView:Close()
        return
      end
      manager:Dequeue()
    end
    
    local function CancelIfOwnershipLost()
      if OwnsCurrentQueueItem() then
        return false
      end
      CleanupRestore(false)
      return true
    end
    
    local RunRestoreStep
    
    local function ScheduleNextFrame(step)
      if restoreState.cleaned then
        return
      end
      if restoreState.waiter then
        FrameWaiter.RemoveWaiter(restoreState.waiter)
      end
      restoreState.waiter = FrameWaiter.OnNextFrame(function()
        restoreState.waiter = nil
        if restoreState.cleaned or CancelIfOwnershipLost() then
          return
        end
        RunRestoreStep(step)
      end)
    end
    
    local function ReopenTargetView()
      local targetUrl = Urls.GuideNoteMainResExplorationView
      local retainedTargetView = UIManager.Instance:GetWindow(targetUrl)
      local shouldIgnoreRetainedClose = nil ~= retainedTargetView and OwnsCurrentQueueItem()
      if shouldIgnoreRetainedClose then
        manager.lastUrl = nil
      end
      local success, result = xpcall(function()
        return UIManager.Instance:Reopen(targetUrl, slotIndex, slotTitle, summaryConfigId, summaryTitle)
      end, debug.traceback)
      if shouldIgnoreRetainedClose and latestRestoreOperation == operationToken and manager.isExitStage == true and nil == manager.lastUrl then
        manager.lastUrl = targetUrl
      end
      if not success then
        error(result)
      end
    end
    
    function RunRestoreStep(step)
      local success, err = xpcall(step, debug.traceback)
      if not success then
        Logger.Error("[GuideNoteMainResExplorationView] Restore failed: %s", tostring(err))
        CleanupRestore(true)
      end
    end
    
    RunRestoreStep(function()
      if CancelIfOwnershipLost() then
        return
      end
      restoreState.ownsMask = true
      EventMgr.Instance.OpenReqMask:Dispatch()
      GuideNoteDataUtils.OpenMainView(GuideNoteDefine.Page.ResExploration)
      ScheduleNextFrame(function()
        local mainView = UIManager.Instance:GetWindow(Urls.GuideNoteMainView)
        if nil == GetRenderedResExplorationView(mainView) then
          CleanupRestore(true)
          return
        end
        UIManager.Instance:Reopen(Urls.GuideNoteResSummaryView, summaryConfigId, summaryTitle)
        local summaryView = UIManager.Instance:GetWindow(Urls.GuideNoteResSummaryView)
        if not IsViewAliveAndRendering(Urls.GuideNoteResSummaryView, summaryView) then
          CleanupRestore(true)
          return
        end
        ScheduleNextFrame(function()
          if nil == GetRenderedResExplorationView(mainView) or not IsViewAliveAndRendering(Urls.GuideNoteResSummaryView, summaryView) then
            CleanupRestore(true)
            return
          end
          ReopenTargetView()
          if CancelIfOwnershipLost() then
            return
          end
          local explorationView = UIManager.Instance:GetWindow(Urls.GuideNoteMainResExplorationView)
          if not IsViewAliveAndRendering(Urls.GuideNoteMainResExplorationView, explorationView) then
            CleanupRestore(true)
            return
          end
          CleanupRestore(false)
        end)
      end)
    end)
  end
end

local function CreateChallengeCallback(slotIndex, slotTitle, summaryConfigId, summaryTitle, stageId)
  local restoreCallback = CreateRestoreCallback(slotIndex, slotTitle, summaryConfigId, summaryTitle)
  return function()
    local stageCfg = StageCfgUtils.GetCfg(stageId)
    if stageCfg and stageCfg.Map == nil and nil ~= stageCfg.StartStory then
      StageExitPanelManager.Instance:PushCallback(function()
        local mgr = StageExitPanelManager.Instance
        mgr.isExitStage = false
        mgr.lastUrl = nil
      end, Urls.GuideNoteMainResExplorationView)
      return
    end
    local manager = StageExitPanelManager.Instance
    for _, info in ipairs(manager.panelOrCallbackQueue or {}) do
      if info.callback == restoreCallback and info.afterUrl == Urls.GuideNoteMainResExplorationView then
        return
      end
    end
    manager:PushCallback(restoreCallback, Urls.GuideNoteMainResExplorationView)
  end
end

function GuideNoteMainResExplorationView:ctor(slotIndex, slotTitle, summaryConfigId, summaryTitle)
  Super.ctor(self)
  self._slotIndex = slotIndex
  self._slotTitle = slotTitle
  self._summaryConfigId = summaryConfigId
  self._summaryTitle = summaryTitle
  self._groupList = {}
  self._rowList = {}
  self._expandedMap = {}
  self._resTableView = nil
  self._stageRefreshTimerId = nil
end

function GuideNoteMainResExplorationView:OnBuildView()
  Super.OnBuildView(self)
  self._groupNotFinished = self.ui.Group_NotFinished
  self._groupFinished = self.ui.Group_Finished
  self.ui.UI_GuideNote_Item_MainResGroup:SetActive(false)
  self.ui.UI_GuideNote_Item_MainResDetail:SetActive(false)
  self.chapterRes = UI_Common_StageChapterResource(self.ui.UI_Common_StageChapter)
  self:_CreateTableView()
end

function GuideNoteMainResExplorationView:_CreateTableView()
  local progressView = self.ui.ProgressView
  local groupTemplate = self.ui.UI_GuideNote_Item_MainResGroup
  local detailTemplate = self.ui.UI_GuideNote_Item_MainResDetail
  local groupSize = groupTemplate.transform.sizeDelta
  local detailSize = detailTemplate.transform.sizeDelta
  self._resTableView = self:CreateTableview(progressView, function()
    return #self._rowList
  end, function(view, index)
    local row = self._rowList[index]
    local cell
    if row.isGroup then
      cell = self:DequeueCellByTag(view, CELL_TAG_GROUP, groupTemplate)
      self:_RefreshGroupCell(cell.gameObject, row.data)
    else
      cell = self:DequeueCellByTag(view, CELL_TAG_DETAIL, detailTemplate)
      self:_RefreshDetailCell(cell.gameObject, row.data, row.isStarDrop, row.isLastInGroup)
    end
    self:SetActive(cell.gameObject, true)
    return cell
  end, function(view, index)
    local row = self._rowList[index]
    local size = row.isGroup and groupSize or detailSize
    return size.x, size.y
  end)
end

function GuideNoteMainResExplorationView:_RefreshGroupCell(itemGo, groupData)
  local cellUi = UIBaseResource(itemGo)
  self:SetText(cellUi.Text_Title, groupData.title)
  self:SetText(cellUi.Text_Count, tostring(groupData.remainCurrency))
  cellUi.Image_Arrow.transform.localScale = self._expandedMap[groupData.groupID] and ARROW_EXPANDED_SCALE or ARROW_NORMAL_SCALE
  self:AddButtonClickListener(cellUi.Btn_Click, function()
    self:_ToggleGroupExpanded(groupData.groupID)
  end)
end

function GuideNoteMainResExplorationView:_RefreshDetailCell(itemGo, stageData, isStarDrop, isLastInGroup)
  local cellUi = UIBaseResource(itemGo)
  self:SetActive(cellUi.Image_Line, not isLastInGroup)
  if isStarDrop then
    self:SetText(cellUi.Text_Title, LT.Text("CopyCollectBtnGroupName"))
    self:SetActive(cellUi.Group_Item, true)
    self:SetText(cellUi.Text_Count, tostring(stageData.starDropRemainCurrency))
    self:SetImage(cellUi.Imag_Item, ItemDataUtils.GetIcon(CommonDefine.CurrencyType.SeniorMoney))
    self:_RefreshStageTagList(cellUi, nil)
    self:AddButtonClickListener(cellUi.Btn_Goto, function()
      if not MainCopyDataUtils.IsStageGroupUnlock(stageData.groupID) then
        Alert.ShowStr(DT.TipsType[10382].Desc)
        return
      end
      UIManager.Instance:Reopen(Urls.CopyProgressRewardView, nil, nil, stageData.groupID)
    end)
    return
  end
  self:SetText(cellUi.Text_Title, stageData.title)
  local hasCurrency = (stageData.remainCurrency or 0) > 0
  self:SetActive(cellUi.Group_Item, hasCurrency)
  if hasCurrency then
    self:SetText(cellUi.Text_Count, tostring(stageData.remainCurrency))
    self:SetImage(cellUi.Imag_Item, ItemDataUtils.GetIcon(CommonDefine.CurrencyType.SeniorMoney))
  end
  self:_RefreshStageTagList(cellUi, stageData.tagList)
  self:AddButtonClickListener(cellUi.Btn_Goto, function()
    local serverStageData = MainCopyDataUtils.GetStageData(stageData.stageID)
    if not serverStageData or not serverStageData.unlocked then
      local _, lockReason = CopyDataUtils.CheckStageIsUnlocked(stageData.stageID)
      Alert.ShowStr(lockReason or DT.TipsType[10382].Desc)
      return
    end
    local capturedSlotIndex = self._slotIndex
    local capturedSlotTitle = self._slotTitle
    local capturedSummaryConfigId = self._summaryConfigId
    local capturedSummaryTitle = self._summaryTitle
    local challengeCb = CreateChallengeCallback(capturedSlotIndex, capturedSlotTitle, capturedSummaryConfigId, capturedSummaryTitle, stageData.stageID)
    UIManager.Instance:Reopen(Urls.CopyStageDetailView, stageData.stageID, challengeCb)
  end)
end

function GuideNoteMainResExplorationView:_RefreshStageTagList(cellUi, tagList)
  tagList = tagList or {}
  local template = cellUi.UI_Battle_Tag
  local parentTransform = template.transform.parent
  local cnt = parentTransform.childCount
  while cnt < #tagList do
    CS.UnityEngine.GameObject.Instantiate(template, parentTransform)
    cnt = cnt + 1
  end
  for i = 1, cnt do
    local tagGo = parentTransform:GetChild(i - 1).gameObject
    local hasTag = i <= #tagList
    tagGo:SetActive(hasTag)
    if hasTag then
      local tagUi = UIBaseResource(tagGo)
      self:SetText(tagUi.Text_Tag, LT.Text(STAGE_TAG_TEXT_KEY[tagList[i]] or ""))
    end
  end
  CS.Framework.UIUtilTool.RefreshLayout(parentTransform.gameObject)
end

function GuideNoteMainResExplorationView:_ToggleGroupExpanded(groupID)
  self._expandedMap[groupID] = not self._expandedMap[groupID]
  self:_RebuildRowList()
  if self._resTableView then
    self._resTableView:ReloadData()
    self:_ScrollGroupRowToCenter(groupID)
  end
end

function GuideNoteMainResExplorationView:_ScrollGroupRowToCenter(groupID)
  local tv = self._resTableView
  if not tv then
    return
  end
  for i, row in ipairs(self._rowList) do
    if row.isGroup and row.data.groupID == groupID then
      local groupRowIndex = i - 1
      if tv.isReady then
        tv:MoveCellToCenter(groupRowIndex)
        break
      end
      do
        local oldCb = tv.reloadFinishCallback
        
        function tv.reloadFinishCallback(t)
          tv.reloadFinishCallback = oldCb
          if oldCb then
            oldCb(t)
          end
          tv:MoveCellToCenter(groupRowIndex)
        end
      end
      break
    end
  end
end

function GuideNoteMainResExplorationView:RegisterEvents()
  Super.RegisterEvents(self)
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
end

function GuideNoteMainResExplorationView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:RegisterNotify(NotifyId.OnStageDataChanged, self._OnStageDataChanged, self)
end

function GuideNoteMainResExplorationView:_OnStageDataChanged()
  if self._stageRefreshTimerId then
    self:StopTimer(self._stageRefreshTimerId)
    self._stageRefreshTimerId = nil
  end
  self._stageRefreshTimerId = self:BindTimer(0.1, 0, nil, System.fn(self, self._DoStageDataRefresh))
end

function GuideNoteMainResExplorationView:AfterSetRenderTrue()
  self:_RefreshView()
end

function GuideNoteMainResExplorationView:_DoStageDataRefresh()
  self._stageRefreshTimerId = nil
  self:_RefreshView()
end

function GuideNoteMainResExplorationView:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshView()
end

function GuideNoteMainResExplorationView:_RefreshView()
  self._groupList = PermResDataUtils.GetMainCopyResExplorationData(self._slotIndex)
  local isFinished = true
  for _, groupData in ipairs(self._groupList) do
    if 0 ~= (groupData.remainCurrency or 0) then
      isFinished = false
      break
    end
  end
  self:SetActive(self._groupNotFinished, not isFinished)
  self:SetActive(self._groupFinished, isFinished)
  for _, groupData in ipairs(self._groupList) do
    if self._expandedMap[groupData.groupID] == nil then
      self._expandedMap[groupData.groupID] = false
    end
  end
  self:_RebuildRowList()
  self:_RefreshChapterTitle()
  self:_RefreshEmptyState()
  self:_RefreshTotalRemainCurrency()
  if self._resTableView then
    self._resTableView:ReloadData()
  end
end

function GuideNoteMainResExplorationView:_RefreshChapterTitle()
  self:SetText(self.chapterRes.Text_ChapterName, self._slotTitle or "")
  AutoAdaptionText.StartAutoAdaptionText(self.chapterRes.Text_ChapterName, 0, 0, 0, nil, true)
  local isStarChapter = 3 == self._slotIndex or 4 == self._slotIndex
  self:SetActive(self.chapterRes.Image_Bg1, not isStarChapter)
  self:SetActive(self.chapterRes.Image_Bg2, isStarChapter)
end

function GuideNoteMainResExplorationView:_RefreshEmptyState()
  local hasData = #self._rowList > 0
  self:SetActive(self.ui.ProgressView, hasData)
  self:SetActive(self.ui.Text_C_Remain, hasData)
end

function GuideNoteMainResExplorationView:_RefreshTotalRemainCurrency()
  if not self.ui.UI_Common_Item_WuPin_Type2 then
    return
  end
  local totalRemain = 0
  for _, groupData in ipairs(self._groupList) do
    totalRemain = totalRemain + (groupData.remainCurrency or 0)
  end
  local hasGroups = #self._groupList > 0
  self:SetActive(self.ui.UI_Common_Item_WuPin_Type2, hasGroups)
  if hasGroups then
    self:AddViewComponentOnce(self.ui.UI_Common_Item_WuPin_Type2, CompPublicIconItemType2, {
      itemTid = CommonDefine.CurrencyType.SeniorMoney,
      itemCount = totalRemain
    })
  end
end

function GuideNoteMainResExplorationView:_RebuildRowList()
  local rowList = {}
  for _, groupData in ipairs(self._groupList) do
    rowList[#rowList + 1] = {isGroup = true, data = groupData}
    if self._expandedMap[groupData.groupID] then
      local hasStarDrop = (groupData.starDropRemainCurrency or 0) > 0
      for i, stageData in ipairs(groupData.stageList) do
        rowList[#rowList + 1] = {
          isGroup = false,
          data = stageData,
          isLastInGroup = i == #groupData.stageList and not hasStarDrop
        }
      end
      if hasStarDrop then
        rowList[#rowList + 1] = {
          isGroup = false,
          isStarDrop = true,
          data = groupData,
          isLastInGroup = true
        }
      end
    end
  end
  self._rowList = rowList
end

return GuideNoteMainResExplorationView
