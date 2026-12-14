local GuideNoteResExplorationView, Super = NewClass("GuideNoteResExplorationView", BaseView)
GuideNoteResExplorationView.uiResCls = "UI/UI_GuideNote/UI_GuideNote_Prefab/UI_GuideNote_Panel_ResExploration.prefab"
local FilterMode = {
  All = 1,
  LimitedTime = 2,
  Permanent = 3
}

function GuideNoteResExplorationView:ctor()
  Super.ctor(self)
  self._summaryList = nil
  self._filteredList = nil
  self._filterMode = FilterMode.All
  self._cardTableView = nil
  self._waitActivityStageData = false
  self._moduleCardCache = {}
end

function GuideNoteResExplorationView:OnBuildView()
  Super.OnBuildView(self)
  self:_CreateTableView()
  self:_InitToggles()
end

function GuideNoteResExplorationView:OnEnterView()
  Super.OnEnterView(self)
  self._listDirty = false
  SchoolTowerController.Instance:ReqDisposableTowerAwardProgressForGuideNote()
  GuideNoteController.Instance:ReqOnPrepareResExplorationStageData()
  self._waitActivityStageData = GuideNoteController.Instance:ReqOnPrepareAwakerStrengthStageData(PermResDataUtils.CollectActivityProgressStageGroupIds(), System.fn(self, self._OnActivityStageDataPrepared))
  if self._waitActivityStageData then
    return
  end
  self:_BuildSummaryList()
end

function GuideNoteResExplorationView:OnExitView()
  self._waitActivityStageData = false
  Super.OnExitView(self)
end

function GuideNoteResExplorationView:_OnActivityStageDataPrepared()
  if not self._waitActivityStageData then
    return
  end
  self._waitActivityStageData = false
  self:MarkListDirty()
end

function GuideNoteResExplorationView:RegisterEvents()
  Super.RegisterEvents(self)
  self:BindEvent(EventMgr.Instance.CloseUIPanel, System.fn(self, self._OnPanelClose))
  self:BindEvent(EventMgr.Instance.OnAwardProgressDataChanged, System.fn(self, self._OnAwardProgressChanged))
  self:BindEvent(EventMgr.Instance.OnActivityDisplayChanged, System.fn(self, self._OnActivityDisplayChanged))
  self:BindEvent(EventMgr.Instance.TaskInfoUpdated, System.fn(self, self.MarkListDirty))
end

function GuideNoteResExplorationView:_OnPanelClose(panelUrl)
  if panelUrl == Urls.GuideNoteResSummaryView then
    self:MarkListDirty()
  end
end

function GuideNoteResExplorationView:_OnAwardProgressChanged()
  self:MarkListDirty()
end

function GuideNoteResExplorationView:_OnActivityDisplayChanged()
  self:MarkListDirty()
end

function GuideNoteResExplorationView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:RegisterNotify(NotifyId.OnStageDataChanged, self._OnStageDataChanged, self)
end

function GuideNoteResExplorationView:_OnStageDataChanged(stageGroupId)
  if stageGroupId and not PermResDataUtils.IsMainCopyProgressStageGroup(stageGroupId) then
    return
  end
  self:MarkListDirty()
end

function GuideNoteResExplorationView:MarkListDirty()
  if self._listDirty or self._waitActivityStageData then
    return
  end
  self._listDirty = true
  self._stageRefreshTimerId = self:BindTimer(0.1, 0, nil, System.fn(self, self._DoStageDataRefresh))
end

function GuideNoteResExplorationView:_DoStageDataRefresh()
  self._stageRefreshTimerId = nil
  if not self._listDirty then
    return
  end
  self._listDirty = false
  self:RefreshView()
end

function GuideNoteResExplorationView:RefreshView()
  self:_BuildSummaryList()
end

function GuideNoteResExplorationView:_BuildSummaryList()
  local merged = {}
  for _, act in ipairs(PermResDataUtils.GetDynamicActivityList()) do
    merged[#merged + 1] = act
  end
  for _, cfg in ipairs(PermResDataUtils.GetSortedSummaryList()) do
    merged[#merged + 1] = cfg
  end
  self._summaryList = merged
  self:_CacheModuleCardData()
  self:_ApplyFilter()
end

function GuideNoteResExplorationView:_CacheModuleCardData()
  self._moduleCardCache = {}
  for _, cfg in ipairs(self._summaryList or {}) do
    if not cfg.isActivity then
      self._moduleCardCache[cfg.Key] = {
        progressPercent = PermResDataUtils.GetModuleProgressPercent(cfg.Key),
        remainCurrency = PermResDataUtils.GetRemainingSpecialCurrency(cfg.Key)
      }
    end
  end
end

function GuideNoteResExplorationView:_CreateTableView()
  local itemTemplate = self.ui.UI_GuideNote_Item_Exploration
  if nil == itemTemplate then
    return
  end
  itemTemplate:SetActive(false)
  local sizeDelta = itemTemplate.transform.sizeDelta
  local cellWidth, cellHeight = sizeDelta.x, sizeDelta.y
  self._cardTableView = self:CreateTableview(self.ui.ResExplorationView, function()
    return self._filteredList and #self._filteredList or 0
  end, function(view, index)
    local cell = view:DequeueCell()
    cell = cell or view:AddChild(itemTemplate)
    self:SetActive(cell.gameObject, true)
    local cfg = self._filteredList[index]
    if cfg then
      self:_RefreshCard(cell.gameObject, cfg)
    end
    return cell
  end, function()
    return cellWidth, cellHeight
  end)
end

function GuideNoteResExplorationView:_InitToggles()
  self:_BindFilterToggle(self.ui.Toggle_All, FilterMode.All)
  self:_BindFilterToggle(self.ui.Toggle_LimitedTime, FilterMode.LimitedTime)
  self:_BindFilterToggle(self.ui.Toggle_Permanent, FilterMode.Permanent)
end

function GuideNoteResExplorationView:_BindFilterToggle(toggle, mode)
  if nil == toggle then
    return
  end
  self:AddZ1ToggleValueChangedListener(toggle, function(isOn)
    if isOn and self._filterMode ~= mode then
      self._filterMode = mode
      self:_ApplyFilter()
    end
  end)
end

function GuideNoteResExplorationView:_ApplyFilter()
  local full = self._summaryList or {}
  if self._filterMode == FilterMode.All then
    self._filteredList = full
  else
    local wantPermanent = self._filterMode == FilterMode.Permanent
    local list = {}
    for _, cfg in ipairs(full) do
      if self:_IsEntryPermanent(cfg) == wantPermanent then
        list[#list + 1] = cfg
      end
    end
    self._filteredList = list
  end
  if self._cardTableView then
    self._cardTableView:ReloadData()
  end
end

function GuideNoteResExplorationView:_IsEntryPermanent(cfg)
  if cfg.isActivity then
    return PermResDataUtils.IsActivityPermanentTid(cfg.activityTid)
  end
  return PermResDataUtils.IsModulePermanent(cfg.Key)
end

function GuideNoteResExplorationView:_RefreshCard(itemGo, cfg)
  if nil == itemGo or nil == cfg then
    return
  end
  local cellUi = UIBaseResource(itemGo)
  if nil == cellUi then
    return
  end
  if cfg.isActivity then
    self:_RefreshActivityCard(cellUi, cfg)
    return
  end
  local moduleKey = cfg.Key
  local isUnlocked = PermResDataUtils.IsModuleUnlocked(moduleKey)
  local title = PermResDataUtils.GetModuleTitle(moduleKey) or ""
  self:SetText(cellUi.Text_Title, title)
  if cellUi.Image_Bg and cfg.Image then
    self:SetImage(cellUi.Image_Bg, cfg.Image)
  end
  self:SetActive(cellUi.Group_Disable, not isUnlocked)
  self:SetActive(cellUi.Group_High, isUnlocked)
  if not isUnlocked then
    self:SetText(cellUi.Text_Featuree, PermResDataUtils.GetModuleFeatureeText(moduleKey))
  end
  local cardCache = self._moduleCardCache and self._moduleCardCache[moduleKey]
  local progressPercent = cardCache and cardCache.progressPercent or 0
  if isUnlocked then
    self:SetText(cellUi.Text_Progress, tostring(progressPercent) .. "%")
    local fillAmount = progressPercent / 100
    self:SetImageFillAmount(cellUi.Image_Progress, fillAmount)
    local remainCurrency = cardCache and cardCache.remainCurrency
    local isDone = not remainCurrency or remainCurrency <= 0
    self:SetActive(cellUi.UI_Common_State_Done, isDone)
    self:SetActive(cellUi.UI_Common_Item_WuPin_Type2, not isDone)
    if not isDone and cellUi.UI_Common_Item_WuPin_Type2 then
      self:AddViewComponentOnce(cellUi.UI_Common_Item_WuPin_Type2, CompPublicIconItemType2, {
        itemTid = CommonDefine.CurrencyType.SeniorMoney,
        itemCount = remainCurrency,
        extraDesc = LT.Text("TagRemaining")
      })
    end
    if cellUi.UI_Main_Item_Time_End then
      if not PermResDataUtils.IsModulePermanent(moduleKey) then
        self:AddViewComponentOnce(cellUi.UI_Main_Item_Time_End, CompMainTimeEndComp, function()
          return PermResDataUtils.GetModuleLeftTimeStamp(moduleKey)
        end)
      else
        self:RemoveViewComponentOnce(cellUi.UI_Main_Item_Time_End, CompMainTimeEndComp)
        self:SetActive(cellUi.UI_Main_Item_Time_End, false)
      end
    end
  else
    self:SetActive(cellUi.UI_Common_State_Done, false)
    if cellUi.UI_Main_Item_Time_End then
      self:RemoveViewComponentOnce(cellUi.UI_Main_Item_Time_End, CompMainTimeEndComp)
      self:SetActive(cellUi.UI_Main_Item_Time_End, false)
    end
  end
  if cellUi.Btn_ResSummary then
    self:AddButtonClickListener(cellUi.Btn_ResSummary, function()
      if not isUnlocked then
        Alert.ShowStr(PermResDataUtils.GetModuleFeatureeText(moduleKey))
        return
      end
      local popupTitle = PermResDataUtils.GetModuleTitle(moduleKey) or ""
      UIManager.Instance:Reopen(Urls.GuideNoteResSummaryView, cfg.ID, popupTitle)
    end)
  end
end

function GuideNoteResExplorationView:_RefreshActivityCard(cellUi, cfg)
  self:SetText(cellUi.Text_Title, cfg.title or "")
  if cellUi.Image_Bg and cfg.image then
    self:SetImage(cellUi.Image_Bg, cfg.image)
  end
  self:SetActive(cellUi.Group_Disable, false)
  self:SetActive(cellUi.Group_High, true)
  local progressPercent = PermResDataUtils.GetActivityProgressPercent(cfg.activityTid)
  self:SetText(cellUi.Text_Progress, tostring(progressPercent) .. "%")
  self:SetImageFillAmount(cellUi.Image_Progress, progressPercent / 100)
  local remainCurrency = PermResDataUtils.GetActivityRemainingSpecialCurrency(cfg.activityTid)
  local isDone = not remainCurrency or remainCurrency <= 0
  self:SetActive(cellUi.UI_Common_State_Done, isDone)
  self:SetActive(cellUi.UI_Common_Item_WuPin_Type2, not isDone)
  if not isDone and cellUi.UI_Common_Item_WuPin_Type2 then
    self:AddViewComponentOnce(cellUi.UI_Common_Item_WuPin_Type2, CompPublicIconItemType2, {
      itemTid = CommonDefine.CurrencyType.SeniorMoney,
      itemCount = remainCurrency,
      extraDesc = LT.Text("TagRemaining")
    })
  end
  if cellUi.UI_Main_Item_Time_End then
    if not PermResDataUtils.IsActivityPermanentTid(cfg.activityTid) then
      self:AddViewComponentOnce(cellUi.UI_Main_Item_Time_End, CompMainTimeEndComp, function()
        return PermResDataUtils.GetActivityLeftTimeStamp(cfg.activityTid)
      end, {hideSevenDays = false})
    else
      self:RemoveViewComponentOnce(cellUi.UI_Main_Item_Time_End, CompMainTimeEndComp)
      self:SetActive(cellUi.UI_Main_Item_Time_End, false)
    end
  end
  if cellUi.Btn_ResSummary then
    self:AddButtonClickListener(cellUi.Btn_ResSummary, function()
      UIManager.Instance:Reopen(Urls.GuideNoteResSummaryView, cfg.activityTid, "activity")
    end)
  end
end

return GuideNoteResExplorationView
