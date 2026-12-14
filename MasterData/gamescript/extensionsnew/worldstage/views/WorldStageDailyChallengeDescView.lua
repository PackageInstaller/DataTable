local WorldStageDailyChallengeDescView, Super = NewClass("WorldStageDailyChallengeDescView", WorldStageDescView)
WorldStageDailyChallengeDescView.uiResCls = UI_Dbgcopy_Item_Target_TitleResource

function WorldStageDailyChallengeDescView:ctor(data)
  Super.ctor(self, data)
end

function WorldStageDailyChallengeDescView:OnBuildView()
  Super.OnBuildView(self)
end

function WorldStageDailyChallengeDescView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:RegisterLocalNotify(NotifyId.OnWorldStageDailyChallengeTaskNeedRefresh, System.fn(self, self._OnDailyTaskDataNeedRefresh))
end

function WorldStageDailyChallengeDescView:RegisterEvents()
  Super.RegisterEvents(self)
end

function WorldStageDailyChallengeDescView:OnEnterView()
  Super.OnEnterView(self)
end

function WorldStageDailyChallengeDescView:OnExitView()
  Super.OnExitView(self)
end

function WorldStageDailyChallengeDescView:_OnDailyTaskDataNeedRefresh()
  if not self.ui then
    return
  end
  self:_RefreshDailyTaskGroup()
  self:_NeedScroll()
end

function WorldStageDailyChallengeDescView:_RefreshText()
  self.ui.Text_Introduce.gameObject:SetActive(false)
  self.ui.Text_Iayer.gameObject:SetActive(true)
  local layerText = string.format("%s<space=0.4em>%s", LT.Text(self._stageNumber), LT.Text(self._stageName))
  self:SetText(self.ui.Text_Iayer, layerText)
end

function WorldStageDailyChallengeDescView:_RefreshStarDetailGroup()
  self.ui.Group_Star:SetActive(false)
end

function WorldStageDailyChallengeDescView:_RefreshAchieveGroup()
  self.ui.Group_Achievement:SetActive(false)
  self:_RefreshDailyTaskGroup()
end

function WorldStageDailyChallengeDescView:_RefreshDailyTaskGroup()
  local dailyChallengeTaskList = self:_GetDailyChallengeTaskTidList()
  local stageData = WorldStageManager.Instance:GetCurStageData()
  if not (stageData and stageData.ChallengeScore) or not stageData.ChallengeScore.taskList then
    self.ui.Group_Daily_Special_Rate:SetActive(false)
    return
  end
  self.ui.Group_Daily_Special_Rate:SetActive(true)
  self:SetText(self.ui.Text_Daily_Special_Rate, LT.Text("SpecialRating"))
  local taskParent = self.ui.UI_Daily_Task_1.transform.parent
  for i = taskParent.childCount - 1, 0, -1 do
    local child = taskParent:GetChild(i)
    if child.gameObject ~= self.ui.UI_Daily_Task_1 then
      CS.UnityEngine.GameObject.Destroy(child.gameObject)
    end
  end
  local totalHeight = 0
  local space = 11
  for i = 1, #dailyChallengeTaskList do
    local taskTid = dailyChallengeTaskList[i]
    local uiNode = CS.UnityEngine.GameObject.Instantiate(self.ui.UI_Daily_Task_1, self.ui.UI_Daily_Task_1.transform.parent)
    local showTaskCfg = TaskDataUtils.GetConfig(taskTid)
    uiNode:SetActive(nil ~= showTaskCfg)
    if showTaskCfg then
      local uiRes = UI_Dbgcopy_Panel_Main_New_AchievementResource(uiNode)
      local taskDesc = self:_GetTaskDesc(taskTid)
      self:SetText(uiRes.Text_Achievement, taskDesc)
      uiRes.Image_Win:SetActive(false)
      uiRes.Image_Lose:SetActive(false)
      uiRes.Image_Nor:SetActive(true)
      local height = StrUtils.SetPreferredHeight(uiRes.Text_Achievement)
      self:_SetItemHeight(uiNode, height)
      totalHeight = totalHeight + height + space
      local _, isOk = self:_GetTaskReplaceContentAndIsOk(taskTid)
      uiRes.Image_Win:SetActive(true == isOk)
      uiRes.Image_Lose:SetActive(false == isOk)
      uiRes.Image_Nor:SetActive(nil == isOk)
      local colorType = CommonDefine.ColorType.Normal
      if nil ~= isOk then
        colorType = isOk and CommonDefine.ColorType.Light or CommonDefine.ColorType.Dark
      end
      self:SetTextColorType(uiRes.Text_Achievement, colorType)
    end
  end
  self:_SetItemHeight(self.ui.Group_AchievementInfo, totalHeight - space)
  totalHeight = totalHeight + 36
  self:_SetItemHeight(self.ui.Group_Special_Rate, totalHeight)
  self.ui.Group_Daily_Total_Step:SetActive(false)
end

function WorldStageDailyChallengeDescView:_GetDailyChallengeTaskTidList()
  local stageGroupCfg = DT.StageGroup[self._stageGroupId]
  local taskSortMap = {}
  if stageGroupCfg and stageGroupCfg.IntegralTerm then
    for index, taskTid in ipairs(stageGroupCfg.IntegralTerm) do
      taskSortMap[taskTid] = index
    end
  end
  local stageData = WorldStageManager.Instance:GetCurStageData()
  local stageDataTaskMap = stageData and stageData.ChallengeScore and stageData.ChallengeScore.taskList
  if not stageDataTaskMap then
    return
  end
  local dailyChallengeTaskList = {}
  for _, taskData in pairs(stageDataTaskMap) do
    table.insert(dailyChallengeTaskList, taskData.tid)
  end
  table.sort(dailyChallengeTaskList, function(a, b)
    local sortA = a and taskSortMap[a] or 999
    local sortB = b and taskSortMap[b] or 999
    return sortA < sortB
  end)
  return dailyChallengeTaskList
end

function WorldStageDailyChallengeDescView:_GetTaskData(taskTid)
  local curStageData = WorldStageManager.Instance:GetCurStageData()
  local taskMap = curStageData and curStageData.ChallengeScore and curStageData.ChallengeScore.taskList
  return taskMap and taskMap[taskTid]
end

function WorldStageDailyChallengeDescView:_GetTaskDesc(taskTid)
  local taskCfg = TaskDataUtils.GetConfig(taskTid)
  local desc = LT.Text(taskCfg.Desc)
  local taskShowType = taskCfg and taskCfg.ExtraCondPara and taskCfg.ExtraCondPara[1]
  local showTaskCount = taskShowType == CommonDefine.StageTaskShowType.Common
  local taskData = self:_GetTaskData(taskTid)
  local taskCount = taskData and taskData.count or 0
  if showTaskCount then
    desc = string.format("%s %s", desc, LT.Textf("DailyChallenge_CurrentProgress", taskCount or 0))
  end
  if string.contains(desc, "{s1}") then
    local replaceStr = self:_GetTaskReplaceContentAndIsOk(taskTid)
    desc = string.replace(desc, "{s1}", replaceStr or 0, true)
  end
  return desc
end

function WorldStageDailyChallengeDescView:_GetTaskReplaceContentAndIsOk(taskTid)
  local taskCfg = TaskDataUtils.GetConfig(taskTid)
  if not taskCfg then
    return 0
  end
  local taskData = self:_GetTaskData(taskTid)
  if taskCfg.CompleteCond == "DailyChallengeGlobalRoundsLeft" then
    local totalRound = taskCfg.CompleteCondPara and taskCfg.CompleteCondPara[1] or 0
    local curStageData = WorldStageManager.Instance:GetCurStageData()
    local curRound = curStageData and curStageData.stats and curStageData.stats.BoutCount or 0
    local leftRound = math.max(0, totalRound - curRound)
    local isOk = leftRound > 0
    return leftRound, isOk
  end
  if taskCfg.CompleteCond == "DailyChallengeDesignationAwaker" then
    local specialAwakerCount = taskData and taskData.count or 0
    local isOk = specialAwakerCount > 0
    return specialAwakerCount, isOk
  end
  if taskCfg.CompleteCond == "DailyChallengeFirstScore" then
    local count = taskData and taskData.count or 0
    local isOk = 1 == count
    return count, isOk
  end
  if taskCfg.CompleteCond == "DailyResurrectionDeductPoints" then
    local curStageData = WorldStageManager.Instance:GetCurStageData()
    return curStageData and curStageData.respawnedNum or 0, nil
  end
  return taskData and taskData.count or 0
end

return WorldStageDailyChallengeDescView
