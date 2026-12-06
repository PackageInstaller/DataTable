require("UI.UIBaseCtrl")
ArchivesCenterAchievementChallengeLeftTabItem = class("ArchivesCenterAchievementChallengeLeftTabItem", UIBaseCtrl)
ArchivesCenterAchievementChallengeLeftTabItem.__index = ArchivesCenterAchievementChallengeLeftTabItem

function ArchivesCenterAchievementChallengeLeftTabItem:ctor()
end

function ArchivesCenterAchievementChallengeLeftTabItem:InitCtrl(parent)
  local itemPrefab = parent:GetComponent(typeof(CS.ScrollListChild))
  local instObj = instantiate(itemPrefab.childItem)
  self.ui = {}
  self:LuaUIBindTable(instObj, self.ui)
  if parent then
    UIUtils.AddListItem(instObj.gameObject, parent.gameObject)
  end
  self:SetRoot(instObj.transform)
end

function ArchivesCenterAchievementChallengeLeftTabItem:SetData(data)
  self.tagId = data.id
  self.mData = data
  self.ui.mText_Name.text = data.tag_name.str
  self.ui.mImg_Icon.sprite = IconUtils.GetAchievementChallengeIcon(data.icon)
  self:RefreshData()
end

function ArchivesCenterAchievementChallengeLeftTabItem:RefreshData()
  local count = NetCmdAchieveData:GetDataProcessByChallengeTag(self.mData.id)
  self.ui.mText_Num.text = count
  self.ui.mText_TotalNum.text = "/" .. NetCmdAchieveData:GetTotalCountByChallengeTagId(self.mData.id)
  self.isShowRedPoint = NetCmdAchieveData:CanReceiveByChallengeTagId(self.mData.id)
  setactive(self.ui.mTrans_RedPoint, self.isShowRedPoint)
end

function ArchivesCenterAchievementChallengeLeftTabItem:UpdateRedData()
  self.isShowRedPoint = NetCmdAchieveData:CanReceiveByChallengeTagId(self.mData.id)
end

function ArchivesCenterAchievementChallengeLeftTabItem:SetItemState(isChoose)
  self.ui.mBtn_Root.interactable = not isChoose
  local count = NetCmdAchieveData:GetDataProcessByChallengeTag(self.mData.id)
  if isChoose then
    self.ui.mText_Num.text = count
    self.ui.mText_TotalNum.text = "/" .. NetCmdAchieveData:GetTotalCountByChallengeTagId(self.mData.id)
  else
    self.ui.mText_Num.text = count
    self.ui.mText_TotalNum.text = "/" .. NetCmdAchieveData:GetTotalCountByChallengeTagId(self.mData.id)
  end
end
