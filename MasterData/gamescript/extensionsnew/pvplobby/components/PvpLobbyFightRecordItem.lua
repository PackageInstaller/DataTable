local PvpLobbyFightRecordItem, Super = NewViewComponent("PvpLobbyFightRecordItem")

function PvpLobbyFightRecordItem:ctor(gameObject, view, taskTid, rewardCb)
  Super.ctor(self, gameObject, view)
  self.ui = UI_Pvp_Item_Popup_Award3Resource(gameObject)
  self._taskTid = taskTid
  self._taskData = TaskDataUtils.GetTaskData(taskTid)
  self._rewardCb = rewardCb
  self._rewardList = self:_GetRewardList()
end

function PvpLobbyFightRecordItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Button_Get, System.fn(self, self._OnClickGet))
end

function PvpLobbyFightRecordItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  local taskCfg = DT.Task[self._taskTid] or {}
  self:SetText(self.ui.Text_Title, LT.Text(taskCfg.Desc))
  local score = table.unpack(taskCfg.CompleteCondPara or {})
  self:SetText(self.ui.Text_StarNumber, score)
  self:SetButtonText(self.ui.Button_Get, LT.Text("CommonReceive"))
  self:SetButtonState(self.ui.Button_Get, self:_GetBtnState())
  self.ui.Button_Get:SetActive(self._taskData.state == CommonDefine.TaskState.Receive)
  self.ui.Image_Finish:SetActive(self._taskData.state == CommonDefine.TaskState.Done)
  self.ui.Text_C_Lost:SetActive(self._taskData.state < CommonDefine.TaskState.Receive)
  self:_CreateRewardTable()
end

function PvpLobbyFightRecordItem:_GetBtnState()
  local btnType = CommonDefine.BtnType.Normal
  if self._taskData.state == CommonDefine.TaskState.Receive then
    btnType = CommonDefine.BtnType.High
  elseif self._taskData.state == CommonDefine.TaskState.UnDone then
    btnType = CommonDefine.BtnType.Unclickable
  end
  return btnType
end

function PvpLobbyFightRecordItem:_GetRewardList()
  local taskCfg = DT.Task[self._taskTid] or {}
  local rewards = {}
  for tid, count in table.iteraDouble(taskCfg.CompleteAward) do
    table.insert(rewards, {itemTid = tid, itemCount = count})
  end
  return rewards
end

function PvpLobbyFightRecordItem:_OnClickGet()
  TaskDataUtils.TaskComplete(self._taskTid, function(svrData)
    if self._rewardCb then
      self._rewardCb(self._taskTid)
    end
  end)
end

function PvpLobbyFightRecordItem:_CreateRewardTable()
  local baseGameObj = self.ui.UI_Dungeous_Item_Award_1
  local sizeDelta = baseGameObj.transform.sizeDelta
  local itemW, itemH = sizeDelta.x, sizeDelta.y
  self._tableView = self:CreateTableview(self.ui.RewardScrollView, function()
    return #self._rewardList
  end, function(view, idx)
    local cell = view:DequeueCell()
    cell = cell or view:AddChild(baseGameObj)
    local itemData = self._rewardList[idx]
    self:AddViewComponentOnce(cell.gameObject, CompPublicIconItemType2, itemData)
    return cell
  end, function()
    return itemW, itemH
  end)
  self._tableView:ReloadData()
end

return PvpLobbyFightRecordItem
