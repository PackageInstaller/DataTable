local CopyAchieveItem, Super = NewViewComponent("CopyAchieveItem")

function CopyAchieveItem:ctor(uiNode, view, data)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Chapter_Item_Achievement_ListResource(uiNode)
  self.index = data.index
  self.taskId = data.taskId
  self.achieveState = data.achieveState or CommonDefine.MainCopyAchieveState.NotAchieved
  self.stageId = data.stageId
  self.getBtnType = CommonDefine.BtnType.High
  self.fromStage = data.fromStage
  self.cfg = DT.Task[self.taskId]
  self._rewardTableView = nil
end

function CopyAchieveItem:OnEnterComponent()
  self:_RefreshText()
  self:_RefreshState()
  self:_InitRewardTableView()
  self:_RefreshReward()
end

function CopyAchieveItem:RegisterNotifications()
  self:BindEvent(EventMgr.Instance.AchieveRewarded, function()
    self:Refresh()
  end)
end

function CopyAchieveItem:OnExitComponent()
  Super.OnExitComponent(self)
end

function CopyAchieveItem:Refresh()
  self:_RefreshState()
  self:_RefreshReward()
end

function CopyAchieveItem:RefreshData(data)
  self.index = data.index
  self.taskId = data.taskId
  self.achieveState = data.achieveState or CommonDefine.MainCopyAchieveState.NotAchieved
  self.stageId = data.stageId
  self.fromStage = data.fromStage
  self.cfg = DT.Task[self.taskId]
  self:Refresh()
end

function CopyAchieveItem:_RefreshText()
  local taskName = self.cfg and LT.Text(self.cfg.Name) or ""
  local taskDesc = self.cfg and LT.Text(self.cfg.Desc) or ""
  self:SetText(self.ui.Text_Normal_Title, taskName)
  self:SetText(self.ui.Text_Normal_Tips, taskDesc)
  self:SetText(self.ui.Text_Finish_Title, taskName)
  self:SetText(self.ui.Text_Finish_Tips, taskDesc)
  local progressText = self:_GetTaskProgressText()
  self:SetText(self.ui.Text_Progress, LT.Text(progressText))
end

function CopyAchieveItem:_RefreshState()
  local isFinish = self.achieveState >= CommonDefine.MainCopyAchieveState.IsFinish
  local isNotAchieved = self:_IsNotAchieved()
  local isGot = self.achieveState == CommonDefine.MainCopyAchieveState.IsGot
  local isGet = self.achieveState == CommonDefine.MainCopyAchieveState.IsFinish
  local showProgress = self:_IsShowTaskProgress()
  self.ui.Group_Finish:SetActive(isFinish)
  self.ui.Group_Normal:SetActive(isNotAchieved)
  local isLost = not showProgress and (not self.achieveState or isNotAchieved)
  self.ui.Text_Lost:SetActive(isLost)
  self.ui.Image_Got:SetActive(isGot)
  self.ui.Btn_Get:SetActive(isGet)
  self.ui.Text_Progress:SetActive(showProgress)
  if isGet then
    self:AddButtonClickListener(self.ui.Btn_Get, System.fn(self, self._OnClickGetReward))
    self:SetButtonText(self.ui.Btn_Get, LT.Text("StoryLineTask_String_Available"))
    self:SetButtonState(self.ui.Btn_Get, CommonDefine.BtnType.High)
  end
end

function CopyAchieveItem:_InitRewardTableView()
  local cellGameObj = self.ui.UI_Common_Item_WuPin_Type2
  if not cellGameObj then
    return
  end
  local sizeDelta = cellGameObj.transform.sizeDelta
  local w, h = sizeDelta.x, sizeDelta.y
  local layout = self.ui.Content:GetComponent(typeof(CS.UnityEngine.UI.HorizontalLayoutGroup))
  self._rewardTableView = self:CreateTableview(self.ui.ScrollView_Award, function()
    return #self:_GetRewards()
  end, function(view, index)
    local rewards = self:_GetRewards()
    local cell = view:DequeueCell()
    cell = cell or view:AddChild(cellGameObj)
    local itemData = {
      itemTid = rewards[index].itemTid,
      itemCount = rewards[index].itemCount
    }
    self:AddViewComponentOnce(cell.gameObject, CompPublicIconItemType2, itemData)
    if layout then
      if 1 == index then
        layout.enabled = false
      end
      if index == #rewards then
        layout.enabled = true
      end
    end
    return cell
  end, function()
    return w, h
  end)
end

function CopyAchieveItem:_RefreshReward()
  if not self._rewardTableView then
    return
  end
  self._rewardTableView:ReloadData()
end

function CopyAchieveItem:_GetRewards()
  local rewards = {}
  for itemTid, itemCount in table.iteraDouble(self.cfg and self.cfg.CompleteAward or {}) do
    table.insert(rewards, {
      itemTid = itemTid,
      itemCount = itemCount,
      itemAwardType = CommonDefine.ItemAwardType.Normal,
      isGot = self.achieveState == CommonDefine.MainCopyAchieveState.IsGot
    })
  end
  return rewards
end

function CopyAchieveItem:_OnClickGetReward()
  ProtoManager.Instance:ReqServer("GameRequest", "GainStageAchievementRw", function(_)
    local stageData = MainCopyDataUtils.GetStageData(self.stageId)
    if stageData.achivement then
      stageData.achivement[self.taskId] = CommonDefine.MainCopyAchieveState.IsGot
    end
    self.achieveState = CommonDefine.MainCopyAchieveState.IsGot
    EventMgr.Instance.AchieveRewarded:Dispatch()
  end, nil, self.stageId, self.taskId)
end

function CopyAchieveItem:_IsShowTaskProgress()
  if not self.fromStage then
    return false
  end
  return self:_IsStatsTask() and self:_IsNotAchieved()
end

function CopyAchieveItem:_IsStatsTask()
  local statsType = TaskDataUtils.GetStageTaskShowType(self.taskId)
  return nil ~= statsType
end

function CopyAchieveItem:_IsNotAchieved()
  local state = self.achieveState
  return state == CommonDefine.MainCopyAchieveState.NotAchieved
end

function CopyAchieveItem:_GetTaskStatsCount()
  if not self:_IsStatsTask() then
    return 0
  end
  local stageData = WorldStageManager.Instance:GetCurStageData()
  if stageData and stageData.achivement and stageData.achivement[self.taskId] and (stageData.achivement[self.taskId].count or 0) > 0 then
    return stageData.achivement[self.taskId].count
  end
  return 0
end

function CopyAchieveItem:_GetTaskProgressText()
  if not self:_IsStatsTask() then
    return
  end
  local count = self:_GetTaskStatsCount() or 0
  local completeCount = self:_GetCompleteCond()
  local compareType = TaskDataUtils.GetStageTaskCompareType(self.taskId)
  if not compareType then
    return ""
  end
  local isOk
  if compareType == CommonDefine.CompareType.Greater then
    isOk = count >= completeCount
  elseif compareType == CommonDefine.CompareType.Less then
    isOk = count <= completeCount
  end
  local langKey = isOk and "MainLines_CurrentProgressGreen" or "MainLines_CurrentProgressRed"
  return LT.Textf(langKey, count)
end

function CopyAchieveItem:_GetCompleteCond()
  local rst = 0
  if not (self.cfg and self.cfg.CompleteCondPara) or not self.cfg.CompleteCondPara[1] then
    return rst
  end
  if type(self.cfg.CompleteCondPara[1]) == "string" then
    rst = self.cfg.CompleteCondPara[2] or 0
  elseif type(self.cfg.CompleteCondPara[1]) == "number" then
    rst = self.cfg.CompleteCondPara[1]
  end
  return rst
end

return CopyAchieveItem
