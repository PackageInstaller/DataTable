require("UI.UIBaseCtrl")
ArchivesCenterAchievementChallengeItemV2 = class("ArchivesCenterAchievementChallengeItemV2", UIBaseCtrl)
ArchivesCenterAchievementChallengeItemV2.__index = ArchivesCenterAchievementChallengeItemV2

function ArchivesCenterAchievementChallengeItemV2:ctor()
end

function ArchivesCenterAchievementChallengeItemV2:InitCtrl(parent)
  local itemPrefab = parent:GetComponent(typeof(CS.ScrollListChild))
  local instObj = instantiate(itemPrefab.childItem)
  self.ui = {}
  self:LuaUIBindTable(instObj, self.ui)
  if parent then
    UIUtils.AddListItem(instObj.gameObject, parent.gameObject)
  end
  self:SetRoot(instObj.transform)
  self.itemUIList = {}
end

function ArchivesCenterAchievementChallengeItemV2:SetData(data)
  if data ~= nil then
    setactive(self.ui.mUIRoot, true)
    self.ui.mText_Tittle.text = data.Name.str
    self.ui.mText_Content.text = data.Des.str
    setactive(self.ui.mTrans_NotFinished.gameObject, false)
    if self.ui.mBtn_BtnGoOn then
      setactive(self.ui.mBtn_BtnGoOn.gameObject, false)
    end
    setactive(self.ui.mBtn_BtnReceive.gameObject, false)
    setactive(self.ui.mTrans_Finished.gameObject, false)
    local index = 1
    for itemid, num in pairs(data.Reward) do
      local itemview
      if index <= #self.itemUIList then
        self.itemUIList[index]:SetItemData(itemid, num)
      else
        itemview = UICommonItem.New()
        itemview:InitCtrl(self.ui.mTrans_Item)
        itemview:SetItemData(itemid, num)
        itemview.mUIRoot:SetAsLastSibling()
        table.insert(self.itemUIList, itemview)
      end
      local stcData = TableData.GetItemData(itemid)
      TipsManager.Add(self.itemUIList[index].mUIRoot, stcData)
      index = index + 1
    end
    local isCompleted = NetCmdAchieveData:IsAchievementChallengeCompleted(data.id)
    local isReceived = NetCmdAchieveData:IsAchievementChallengeReceived(data.id)
    local subAchievement = NetCmdAchieveData:GetAchieveSubChallengeCount(data.id)
    local dataConditionNum = subAchievement
    if dataConditionNum == 0 then
      local detailData = TableData.listAchievementChallengeDetailDatas:GetDataById(data.achievement_id)
      dataConditionNum = detailData and detailData.ConditionNum or 1
    end
    if isCompleted then
      if isReceived then
        self.ui.mImg_ProgressBar.fillAmount = 1
        self.ui.mText_Num.text = "<color=#384B52>" .. dataConditionNum .. "/" .. dataConditionNum .. "</color>"
        setactive(self.ui.mTrans_Finished.gameObject, true)
        self.ui.mText_Time.text = NetCmdAchieveData:GetCompleteRewardTimeStr(data.id)
      else
        self.ui.mImg_ProgressBar.fillAmount = 1
        self.ui.mText_Num.text = "<color=#f26c1c>" .. dataConditionNum .. "/" .. dataConditionNum .. "</color>"
        setactive(self.ui.mBtn_BtnReceive.gameObject, true)
      end
    else
      local dataCounter = NetCmdAchieveData:GetAchievementChallengeCounter(data.id)
      self.ui.mImg_ProgressBar.fillAmount = dataCounter / dataConditionNum
      self.ui.mText_Num.text = "<color=#384B52>" .. math.floor(dataCounter) .. "/" .. dataConditionNum .. "</color>"
      setactive(self.ui.mTrans_NotFinished.gameObject, true)
    end
    local hasSubAchievement = 0 < subAchievement
    setactive(self.ui.mTrans_BtnDetail.gameObject, hasSubAchievement)
    setactive(self.ui.mTrans_GrpDeco.gameObject, hasSubAchievement)
    setactive(self.ui.mTrans_GrpDecoNormal.gameObject, not hasSubAchievement)
    setactive(self.ui.mTrans_GrpProgressBar.gameObject, not hasSubAchievement)
    if hasSubAchievement then
      UIUtils.GetButtonListener(self.ui.mBtn_Detail.gameObject).onClick = function(gameObject)
        print("\230\137\147\229\188\128\229\173\144\230\136\144\229\176\177\229\136\151\232\161\168\239\188\140\231\136\182achievement_id\239\188\154" .. data.achievement_id)
        UIManager.OpenUIByParam(CS.GF2.UI.enumUIPanel.UIQuestAchievementInfoDialog, data.achievement_id)
      end
    end
  else
    setactive(self.ui.mUIRoot, false)
  end
end
