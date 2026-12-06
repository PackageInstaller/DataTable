require("UI.UIBasePanel")
require("UI.Common.UIComTabBtn1ItemV2")
require("UI.PVP.PVPCycleRankRewardItem")
require("UI.PVP.PVPParticipateRewardItem")
UIPVPCycleRewardDialog = class("UIPVPCycleRewardDialog", UIBasePanel)
UIPVPCycleRewardDialog.__index = UIPVPCycleRewardDialog

function UIPVPCycleRewardDialog:ctor(csPanel)
  self.super.ctor(self, csPanel)
  csPanel.Type = UIBasePanelType.Dialog
end

local CyclcRewardIndex = {Level = 1, Participation = 2}

function UIPVPCycleRewardDialog:OnAwake(root, data)
  self:SetRoot(root)
  self.ui = {}
  self:LuaUIBindTable(root, self.ui)
  UIUtils.GetButtonListener(self.ui.mBtn_Close.gameObject).onClick = function()
    UIManager.CloseUI(UIDef.PVPCycleRewardDialog)
  end
  UIUtils.GetButtonListener(self.ui.mBtn_Close1.gameObject).onClick = function()
    UIManager.CloseUI(UIDef.PVPCycleRewardDialog)
  end
  UIUtils.GetButtonListener(self.ui.mBtn_BtnReceive.gameObject).onClick = function()
    self:OnClickClaimAll()
  end
  self.participateRewardTaskData = {}
  self.participateRewardItemList = {}
  self.levelRewardTaskData = {}
  self.levelRewardItemList = {}
  self.curSelectIndex = -1
  self.tabBtnUIList = {}
  self.tabNameList = {
    TableData.GetHintById(120215),
    TableData.GetHintById(120216)
  }
end

function UIPVPCycleRewardDialog:OnInit(root, data)
  local firstIndex = -1
  for i = 1, 2 do
    local item = self.tabBtnUIList[i]
    if item == nil then
      item = UIComTabBtn1ItemV2.New()
      item:InitCtrl(self.ui.mTrans_TabList, {
        index = i,
        name = self.tabNameList[i]
      })
      table.insert(self.tabBtnUIList, item)
    end
    local canClaimList
    if i == CyclcRewardIndex.Level then
      canClaimList = NetCmdPVPData:CheckCycleLevelRewardCanClaim()
    elseif i == CyclcRewardIndex.Participation then
      canClaimList = NetCmdPVPData:CheckCycleParticipateRewardCanClaim()
    end
    if canClaimList ~= nil and canClaimList.Count > 0 then
      item:SetRedPointVisible(true)
      if firstIndex == -1 then
        firstIndex = i
      end
    end
    item:AddClickListener(function()
      self:OnClickTabItem(i)
    end)
  end
  if firstIndex == -1 then
    firstIndex = 1
  end
  self:OnClickTabItem(firstIndex)
  self.levelRewardTaskData = NetCmdPVPData:GetCurCycleLevelRewardDatas()
  if self.levelRewardTaskData ~= nil then
    for i = 1, self.levelRewardTaskData.Count do
      local cell = self.levelRewardItemList[i]
      if cell == nil then
        cell = PVPCycleRankRewardItem.New()
        cell:InitCtrl(self.ui.mTrans_Content, function()
          self:RefreshClaimAllBtn()
        end)
        table.insert(self.levelRewardItemList, cell)
      end
      cell:SetData(self.levelRewardTaskData[i - 1])
    end
  end
  self.participateRewardTaskData = NetCmdPVPData:GetCurCycleParticipateRewardDatas()
  if self.participateRewardTaskData ~= nil then
    for i = 1, self.participateRewardTaskData.Count do
      local cell = self.participateRewardItemList[i]
      if cell == nil then
        cell = PVPParticipateRewardItem.New()
        cell:InitCtrl(self.ui.mTrans_Content2, function()
          self:RefreshClaimAllBtn()
        end)
        table.insert(self.participateRewardItemList, cell)
      end
      cell:SetData(self.participateRewardTaskData[i - 1])
    end
  end
end

function UIPVPCycleRewardDialog:OnShowFinish()
  NetCmdPVPData:SetLastEnterCycleSettelSeason()
end

function UIPVPCycleRewardDialog:OnClickTabItem(index)
  if self.curSelectIndex == index then
    return
  end
  self.curSelectIndex = index
  for k, v in ipairs(self.tabBtnUIList) do
    v:SetBtnInteractable(k ~= index)
  end
  setactive(self.ui.mTrans_RewardList.gameObject, self.curSelectIndex == 1)
  setactive(self.ui.mTrans_InvolvedRewardList.gameObject, self.curSelectIndex == 2)
  self:RefreshClaimAllBtn()
end

function UIPVPCycleRewardDialog:RefreshClaimAllBtn()
  local canClaimList
  if self.curSelectIndex == CyclcRewardIndex.Level then
    canClaimList = NetCmdPVPData:CheckCycleLevelRewardCanClaim()
  elseif self.curSelectIndex == CyclcRewardIndex.Participation then
    canClaimList = NetCmdPVPData:CheckCycleParticipateRewardCanClaim()
  end
  setactive(self.ui.mTrans_GrpAction.gameObject, false)
  if canClaimList ~= nil then
    setactive(self.ui.mTrans_GrpAction.gameObject, canClaimList.Count > 0)
    if self.tabBtnUIList[self.curSelectIndex] ~= nil then
      self.tabBtnUIList[self.curSelectIndex]:SetRedPointVisible(canClaimList.Count > 0)
    end
  end
end

function UIPVPCycleRewardDialog:OnClickClaimAll()
  if self.curSelectIndex ~= CyclcRewardIndex.Level and self.curSelectIndex ~= CyclcRewardIndex.Participation then
    return
  end
  local canClaimList
  if self.curSelectIndex == CyclcRewardIndex.Level then
    canClaimList = NetCmdPVPData:CheckCycleLevelRewardCanClaim()
  elseif self.curSelectIndex == CyclcRewardIndex.Participation then
    canClaimList = NetCmdPVPData:CheckCycleParticipateRewardCanClaim()
  end
  if canClaimList == nil or canClaimList.Count == 0 then
    return
  end
  local paramList = {}
  for i = 0, canClaimList.Count - 1 do
    table.insert(paramList, canClaimList[i])
  end
  NetCmdPVPData:ReqPvpCycleReward(paramList, function(ret)
    if ret ~= ErrorCodeSuc then
      gferror("[OnClickClaimAll] error")
      return
    end
    UISystem:OpenCommonReceivePanel()
    if self.levelRewardItemList ~= nil then
      for i = 1, #self.levelRewardItemList do
        self.levelRewardItemList[i]:RefreshRewardState()
      end
    end
    if self.participateRewardItemList ~= nil then
      for i = 1, #self.participateRewardItemList do
        self.participateRewardItemList[i]:RefreshRewardState()
      end
    end
    if self.tabBtnUIList[self.curSelectIndex] ~= nil then
      self.tabBtnUIList[self.curSelectIndex]:SetRedPointVisible(false)
    end
    setactive(self.ui.mTrans_GrpAction.gameObject, false)
  end)
end

function UIPVPCycleRewardDialog:OnRelease()
  if self.levelRewardItemList ~= nil then
    for i = 1, #self.levelRewardItemList do
      self.levelRewardItemList[i]:Release()
    end
    self.levelRewardItemList = {}
  end
  if self.participateRewardItemList ~= nil then
    for i = 1, #self.participateRewardItemList do
      self.participateRewardItemList[i]:Release()
    end
    self.participateRewardItemList = {}
  end
  if self.tabBtnUIList ~= nil then
    for i = 1, #self.tabBtnUIList do
      self.tabBtnUIList[i]:OnRelease()
    end
    self.tabBtnUIList = {}
  end
end
