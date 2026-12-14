local UICompActivitySkinTaskItem, Super = NewViewComponent("UICompActivitySkinTaskItem", CompSummonGiftTask)

function UICompActivitySkinTaskItem:ctor(uiNode, view, skinTaskInfo)
  Super.ctor(self, uiNode, view, skinTaskInfo and skinTaskInfo.skinTaskTid, System.fn(self, self._ReqTaskReward), {isHideTime = true})
  self._skinTaskInfo = skinTaskInfo
end

function UICompActivitySkinTaskItem:OnEnterComponent()
  if not self._skinTaskInfo then
    self:SetActive(self.ui.uiNode, false)
    return
  end
  local skinActivityTid = self._skinTaskInfo.skinActivityTid
  local skinActivityData = ActivityDataUtils.GetActivityData(skinActivityTid)
  if not skinActivityData or not ActivityDataUtils.IsActivityOpen(skinActivityTid) then
    self:SetActive(self.ui.uiNode, false)
    return
  end
  self:SetActive(self.ui.uiNode, true)
  Super.OnEnterComponent(self)
  local taskData = TaskDataUtils.GetTaskData(self.taskTid) or {}
  self:AddViewComponent(self.ui.Com_RedDot, UICompRedDot, nil, nil, function()
    return taskData.state == cd.TaskState.Receive
  end)
end

function UICompActivitySkinTaskItem:GetTaskEndTs()
  local skinActivityData = ActivityDataUtils.GetActivityData(self._skinTaskInfo.skinActivityTid)
  return skinActivityData and skinActivityData.base.endTime or math.maxinteger
end

function UICompActivitySkinTaskItem:_ReqTaskReward()
  ActivityDataUtils.ReqGainAward(self._skinTaskInfo.skinActivityTid, self._skinTaskInfo.skinTaskTid)
end

return UICompActivitySkinTaskItem
