local CompSummonGiftTask, Super = NewViewComponent("CompSummonGiftTask")
CompSummonGiftTask.uiResCls = UI_Summon_GiftTaskResource

function CompSummonGiftTask:ctor(uiNode, view, taskTid, reqTaskRewardFunc, extraParam)
  Super.ctor(self, uiNode, view)
  self.ui = CompSummonGiftTask.uiResCls(uiNode)
  self.taskTid = taskTid
  self.extraParam = extraParam or {}
  self.isHideTime = self.extraParam.isHideTime
  self.reqTaskRewardFunc = reqTaskRewardFunc
end

function CompSummonGiftTask:OnEnterComponent()
  local taskCfg = TaskDataUtils.GetTaskConfigByTid(self.taskTid)
  if not taskCfg then
    Logger.Error("CompSummonGiftTask 任务配置错误，taskTid: " .. self.taskTid)
    return
  end
  self:AddButtonClickListener(self.ui.Btn_Reward, System.fn(self, self.OnReward))
  self:AddButtonClickListener(self.ui.Btn_Icon, System.fn(self, self.OnClickIcon))
  self:BindEvent(EventMgr.Instance.UpdateBagEvent, System.fn(self, self.OnObtainRewards))
  self:SetActive(self.ui.Text_Time, not self.isHideTime)
  self:SetActive(self.ui.Group_Expired, false)
  if not self.isHideTime then
    self:BindActivityTimer()
  end
  self:RefreshTaskInfo()
end

function CompSummonGiftTask:RefreshTaskInfo()
  local taskCfg = TaskDataUtils.GetTaskConfigByTid(self.taskTid)
  local taskData = TaskDataUtils.GetTaskData(self.taskTid) or {}
  self:SetText(self.ui.Text_C_GiftTitle, LT.Text(taskCfg.Name))
  self:SetText(self.ui.Text_Task, LT.Textf(taskCfg.Desc, taskData.count or 0))
  local titleTxtComp = AutoAdaptionText.StartAutoAdaptionText(self.ui.Text_C_GiftTitle, 0, 0, 0, nil, true)
  local taskTxtComp = AutoAdaptionText.StartAutoAdaptionText(self.ui.Text_Task, 0, 0, 0, nil, true)
  if titleTxtComp and self.ui.Btn_Reward then
    titleTxtComp:SetBtn(self.ui.Btn_Reward)
  end
  if titleTxtComp and self.OnDrag and self.OnBeginDrag then
    titleTxtComp:SetDragDelegate(self)
  end
  if taskTxtComp and self.ui.Btn_Reward then
    taskTxtComp:SetBtn(self.ui.Btn_Reward)
  end
  if taskTxtComp and self.OnDrag and self.OnBeginDrag then
    taskTxtComp:SetDragDelegate(self)
  end
  local rewardItemTid = self:GetRewardItemTid()
  local itemIcon = ItemDataUtils.GetItemIcon(rewardItemTid)
  if itemIcon then
    if ItemDataUtils.GetItemConfigByField("Type", rewardItemTid) == cd.ItemType.SkinItem then
      local skinCfg = AwakerSkinUtils.GetSkinByItem(rewardItemTid)
      if skinCfg then
        self:SetImage(self.ui.Image_Awaker, AwakerSkinUtils.GetSkinFullHeadImg(skinCfg))
      end
      self:SetActive(self.ui.Group_Awkar, true)
      self:SetActive(self.ui.Image_Icon_Gift, false)
    else
      self:SetImage(self.ui.Image_Icon_Gift, itemIcon)
      self:SetActive(self.ui.Group_Awkar, false)
      self:SetActive(self.ui.Image_Icon_Gift, true)
    end
  end
  self:SetActive(self.ui.UI_Vx_Summon_Gift_Select_01, taskData.state == cd.TaskState.Receive)
  self:SetActive(self.ui.Group_Received, taskData.state == cd.TaskState.Done)
  if taskData.state == cd.TaskState.Done then
    self:RemoveEvent(EventMgr.Instance.UpdateBagEvent, System.fn(self, self.OnObtainRewards))
  end
end

function CompSummonGiftTask:BindActivityTimer()
  self:ClearTimer()
  self:TimerFixedUpdate()
  local now = TimeUtils.GetFixedTimestamp(TimeUtils.GetServerTime())
  if now > self:GetTaskEndTs() then
    self:HideGift()
    return
  end
  self.activityTimer = self:BindTimer(1, -1, System.fn(self, self.TimerFixedUpdate))
end

function CompSummonGiftTask:TimerFixedUpdate()
  local now = TimeUtils.GetFixedTimestamp(TimeUtils.GetServerTime())
  local finishTimeCountdown = self:GetTaskEndTs() - now
  if finishTimeCountdown < 0 then
    self:ClearTimer()
    self:HideGift()
  end
  local timeText = ""
  if finishTimeCountdown >= 0 then
    timeText = TimeUtils.ActivityCountDownFormat(finishTimeCountdown)
  else
    timeText = LT.Text("ActivityTimeExpired")
    self:SetTextColorCode(self.ui.Text_Time, ColorUtils.GetColorHexCode("UXWarning", cd.ColorType.Dark))
    self:SetActive(self.ui.Group_Expired, true)
  end
  self:SetText(self.ui.Text_Time, timeText)
end

function CompSummonGiftTask:GetTaskEndTs()
  return DT.GetConstant("DeepSeaInvasionDefensiveActiviityTaskEnd")
end

function CompSummonGiftTask:ClearTimer()
  if self.activityTimer then
    self:StopTimer(self.activityTimer)
    self.activityTimer = nil
  end
end

function CompSummonGiftTask:HideGift()
  self.ui.uiNode:SetActive(false)
end

function CompSummonGiftTask:OnClickIcon()
  local taskData = TaskDataUtils.GetTaskData(self.taskTid) or {}
  if taskData.state == cd.TaskState.Receive then
    self:OnReward()
    return
  end
  local rewardItemTid = self:GetRewardItemTid()
  if not rewardItemTid then
    return
  end
  ItemDataUtils.ShowItemDetailTips(self.binder, self.ui.uiNode, nil, rewardItemTid)
end

function CompSummonGiftTask:GetRewardItemTid()
  local taskCfg = TaskDataUtils.GetTaskConfigByTid(self.taskTid)
  return taskCfg.CompleteAward and taskCfg.CompleteAward[1]
end

function CompSummonGiftTask:OnReward()
  local taskData = TaskDataUtils.GetTaskData(self.taskTid) or {}
  if taskData.state < cd.TaskState.Receive then
    Logger.Warn("CompSummonGiftTask 任务未完成，taskTid: " .. self.taskTid)
    Alert.Show(20198)
    return
  end
  if taskData.state == cd.TaskState.Done then
    Alert.Show(20208)
    return
  end
  if self.reqTaskRewardFunc then
    self.reqTaskRewardFunc(self.taskTid)
  end
end

function CompSummonGiftTask:OnObtainRewards(datas)
  if not datas or not table.next(datas) then
    return
  end
  for _, data in pairs(datas or {}) do
    if data.reason ~= cd.ItemReason.Task then
      return
    end
  end
  self:RefreshTaskInfo()
  ItemDataUtils.ShowRewardPanel(LT.Text("ItemGain_String_MainTitle"), "", datas)
end

return CompSummonGiftTask
