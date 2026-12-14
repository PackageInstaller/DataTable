local PvpLobbyFightRecordView, Super = System.NewClass("PvpLobbyFightRecordView", BaseView)
PvpLobbyFightRecordView.uiResCls = UI_Pvp_Popup_Tips2Resource

function PvpLobbyFightRecordView:ctor()
  Super.ctor(self)
end

function PvpLobbyFightRecordView:OnBuildView()
  Super.OnBuildView(self)
  self.ui.Button_OneKeyGet:SetActive(true)
  self:_UpdateTaskList()
  self:_CreateTaskTable()
end

function PvpLobbyFightRecordView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Mask, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Button_OneKeyGet, System.fn(self, self._OnClickOneKey))
end

function PvpLobbyFightRecordView:OnEnterView()
  Super.OnEnterView(self)
  self:RefreshTableView()
  self:_RefreshHighestText()
end

function PvpLobbyFightRecordView:_RefreshHighestText()
  local preBuiltMaxScore = SeasonRotationModel.Instance:GetPvpPrebuildSeasonData() and SeasonRotationModel.Instance:GetPvpPrebuildSeasonData().maxScore or 0
  local draftMaxScore = SeasonRotationModel.Instance:GetPvpDraftSeasonData() and SeasonRotationModel.Instance:GetPvpDraftSeasonData().maxScore or 0
  self:SetText(self.ui.Text_Highest, math.max(preBuiltMaxScore, draftMaxScore))
end

function PvpLobbyFightRecordView:_RefreshOneKeyButtonState()
  self:SetButtonState(self.ui.Button_OneKeyGet, self:_HasReward() and CommonDefine.BtnType.High or CommonDefine.BtnType.Unclickable)
end

function PvpLobbyFightRecordView:_UpdateTaskList()
  local taskList = TaskDataUtils.GetTaskListByType(CommonDefine.TaskType.TaskType_PVPHistory)
  table.sort(taskList, function(a, b)
    local cfgA = DT.Task[a.tid]
    local cfgB = DT.Task[b.tid]
    local taskDataA = TaskDataUtils.GetTaskData(a.tid) or {}
    local taskDataB = TaskDataUtils.GetTaskData(b.tid) or {}
    if taskDataA.state ~= taskDataB.state then
      if taskDataA.state == CommonDefine.TaskState.Done then
        return false
      end
      if taskDataB.state == CommonDefine.TaskState.Done then
        return true
      end
    end
    return cfgA.BaseSortID < cfgB.BaseSortID
  end)
  self._taskList = taskList
end

function PvpLobbyFightRecordView:_HasReward()
  local taskList = TaskDataUtils.GetTaskListByType(CommonDefine.TaskType.TaskType_PVPHistory)
  for _, taskData in ipairs(taskList) do
    if taskData.state == CommonDefine.TaskState.Receive then
      return true
    end
  end
end

function PvpLobbyFightRecordView:_OnClickOneKey()
  TaskController.Instance:ReqOnTaskGainAllPrize(CommonDefine.TaskServerIndex.PVPHistory, function()
    if not self.ui then
      return
    end
    self:RefreshTableView()
  end)
end

function PvpLobbyFightRecordView:_CreateTaskTable()
  local baseGameObj = self.ui.UI_Pvp_Item_Popup_Award3
  local sizeDelta = baseGameObj.transform.sizeDelta
  local itemW, itemH = sizeDelta.x, sizeDelta.y
  self._tableView = self:CreateTableview(self.ui.ScrollView_Popup_Award, function()
    return #self._taskList
  end, function(view, idx)
    local cell = self:DequeueCell(view, baseGameObj)
    local taskData = self._taskList[idx]
    self:AddViewComponentOnce(cell.gameObject, PvpLobbyFightRecordItem, taskData.tid, System.fn(self, self.RefreshTableView))
    return cell
  end, function()
    return itemW, itemH
  end)
end

function PvpLobbyFightRecordView:RefreshTableView()
  self:_UpdateTaskList()
  self._tableView:ReloadData()
  self:_RefreshOneKeyButtonState()
end

return PvpLobbyFightRecordView
