require("UI.UIBaseCtrl")
require("UI.Common.UICommonItem")
PVPParticipateRewardItem = class("PVPParticipateRewardItem", UIBaseCtrl)
PVPParticipateRewardItem.__index = PVPParticipateRewardItem

function PVPParticipateRewardItem:ctor()
  self.rewardItemList = {}
  self.data = nil
  self.claimRewardCallBack = nil
end

function PVPParticipateRewardItem:InitCtrl(parent, claimRewardCallBack)
  local itemPrefab = parent:GetComponent(typeof(CS.ScrollListChild))
  local instObj = instantiate(itemPrefab.childItem)
  self.ui = {}
  self:LuaUIBindTable(instObj, self.ui)
  if parent then
    UIUtils.AddListItem(instObj.gameObject, parent.gameObject)
    CS.LuaUIUtils.SetParent(instObj.gameObject, parent.gameObject, true)
  end
  self:SetRoot(instObj.transform)
  self.claimRewardCallBack = claimRewardCallBack
end

function PVPParticipateRewardItem:SetData(data)
  if data == nil then
    return
  end
  self.data = data
  local atkNum = NetCmdPVPData.CycleAtkNum
  if atkNum >= data.Param then
    atkNum = data.Param
  end
  self.ui.mText_Info.text = TableData.GetHintById(data.Des, atkNum, data.Param)
  local rewardListData = UIUtils.GetKVSortItemTable(data.Reward)
  if rewardListData ~= nil then
    for i, v in ipairs(rewardListData) do
      local item
      if i <= #self.rewardItemList then
        item = self.rewardItemList[i]
      else
        item = UICommonItem.New()
        item:InitCtrl(self.ui.mTrans_Reward)
        item.mUIRoot:SetAsLastSibling()
        table.insert(self.rewardItemList, item)
      end
      item:SetItemData(v.id, v.num)
    end
    if #rewardListData < 3 then
      self.ui.mTrans_Empty:SetAsLastSibling()
      setactive(self.ui.mTrans_Empty.gameObject, true)
    else
      setactive(self.ui.mTrans_Empty.gameObject, false)
    end
  end
  self:RefreshRewardState()
end

function PVPParticipateRewardItem:OnClickClaimReward()
  if self.data == nil then
    return
  end
  NetCmdPVPData:ReqPvpCycleReward({
    self.data.Id
  }, function(ret)
    if ret ~= ErrorCodeSuc then
      gferror("[OnClickClaimReward] error")
      return
    end
    if self.data == nil then
      return
    end
    local received = NetCmdPVPData:CycleRewardClaimed(self.data.Id)
    if received then
      UISystem:OpenCommonReceivePanel()
      setactive(self.ui.mBtn_BtnRecord.gameObject, false)
      setactive(self.ui.mTrans_TextNo.gameObject, false)
      setactive(self.ui.mTrans_ImgCompleted.gameObject, true)
      if self.rewardItemList ~= nil then
        for i = 1, #self.rewardItemList do
          if self.rewardItemList[i] ~= nil then
            self.rewardItemList[i]:SetReceivedIcon(true)
          end
        end
      end
      if self.claimRewardCallBack ~= nil then
        self.claimRewardCallBack()
      end
    end
  end)
end

function PVPParticipateRewardItem:RefreshRewardState()
  if self.data == nil then
    return
  end
  setactive(self.ui.mTrans_TextNo.gameObject, false)
  setactive(self.ui.mTrans_ImgCompleted.gameObject, false)
  setactive(self.ui.mBtn_BtnRecord.gameObject, false)
  local cycleAtkNum = NetCmdPVPData.CycleAtkNum
  local received = NetCmdPVPData:CycleRewardClaimed(self.data.Id)
  if received then
    setactive(self.ui.mTrans_ImgCompleted.gameObject, true)
  elseif cycleAtkNum >= self.data.Param then
    setactive(self.ui.mBtn_BtnRecord.gameObject, true)
    UIUtils.GetButtonListener(self.ui.mBtn_BtnRecord.gameObject).onClick = function()
      self:OnClickClaimReward()
    end
  else
    setactive(self.ui.mTrans_TextNo.gameObject, true)
  end
  gfdebug("id " .. tostring(self.data.Id) .. " cycleAtkNum " .. tostring(cycleAtkNum) .. " received " .. tostring(received))
  if self.rewardItemList ~= nil then
    for i = 1, #self.rewardItemList do
      if self.rewardItemList[i] ~= nil then
        self.rewardItemList[i]:SetReceivedIcon(received)
      end
    end
  end
end

function PVPParticipateRewardItem:Release()
  self.data = nil
  if self.rewardItemList ~= nil then
    self:ReleaseCtrlTable(self.rewardItemList, true)
  end
  gfdestroy(self:GetRoot())
end
