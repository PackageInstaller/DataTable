require("UI.UIBasePanel")
UIPVPRankChangeDialog = class("UIPVPRankChangeDialog", UIBasePanel)
UIPVPRankChangeDialog.__index = UIPVPRankChangeDialog
local self = UIPVPRankChangeDialog

function UIPVPRankChangeDialog:ctor(obj)
  UIPVPRankChangeDialog.super.ctor(self)
  obj.Type = UIBasePanelType.Dialog
end

function UIPVPRankChangeDialog:OnInit(root)
  self:SetRoot(root)
  self.ui = {}
  self:LuaUIBindTable(root, self.ui)
  UIUtils.GetButtonListener(self.ui.mBtn_Close.gameObject).onClick = function()
    self:OnClickGradeUpClose()
  end
end

function UIPVPRankChangeDialog:OnShowStart()
  UIPVPGlobal.IsOpenPVPRankChangeDialog = true
  local hint1 = TableData.GetHintById(120017)
  local hint2 = TableData.GetHintById(120018)
  local lastLevel = NetCmdPVPData.LastPvpLevel
  local currentLevel = NetCmdPVPData.PvpInfo.level
  UIPVPGlobal.GetRankImage(lastLevel, self.ui.mImg_IconOld, self.ui.mImg_IconBgOld)
  UIPVPGlobal.GetRankNumImage(lastLevel, self.ui.mImg_StarNumOld)
  UIPVPGlobal.GetRankImage(currentLevel, self.ui.mImg_Icon, self.ui.mImg_IconBg)
  UIPVPGlobal.GetRankNumImage(currentLevel, self.ui.mImg_StarNum)
  local currentLevelStr = UIPVPGlobal.GetLevel(currentLevel)
  local isGradeUp = lastLevel < currentLevel
  if isGradeUp then
    self.ui.mAnimator_Root:SetInteger("Level", 0)
    self.ui.mText_RankChange.text = string_format(hint1, currentLevelStr)
  else
    self.ui.mAnimator_Root:SetInteger("Level", 1)
    self.ui.mText_RankChange.text = string_format(hint2, currentLevelStr)
  end
  self:ReleaseAnimatCDTimer()
  local tmpTime = CSUIUtils.GetClipLengthByEndsWith(self.ui.mAnimator_Root, "Level")
  local animatDelayTime = 0 < tmpTime and tmpTime or 3
  local isNewLevel = NetCmdPVPData.HasNewMaxLevel
  setactive(self.ui.mTrans_TextMailTips, isNewLevel)
  setactive(self.ui.mTrans_TextNextTips, not isNewLevel)
  NetCmdPVPData.HasNewMaxLevel = false
  NetCmdPVPData:ReqGetUpgradeReward(NetCmdPVPData.PvpInfo.level, function(ret)
    if ret == ErrorCodeSuc then
      print("PVP\231\187\147\231\174\151\231\173\137\231\186\167\232\174\190\231\189\174\230\136\144\229\138\159" .. NetCmdPVPData.PvpInfo.level)
    else
      print("PVP\231\187\147\231\174\151\231\173\137\231\186\167\232\174\190\231\189\174\229\164\177\232\180\165" .. NetCmdPVPData.PvpInfo.level)
    end
  end)
end

function UIPVPRankChangeDialog:ReleaseAnimatCDTimer()
end

function UIPVPRankChangeDialog:OnHide()
  self.isHide = true
  self:ReleaseAnimatCDTimer()
end

function UIPVPRankChangeDialog:OnClickGradeUpClose()
  local isEnd = CSUIUtils.EndAnimator(self.ui.mAnimator_Root)
  if isEnd then
    UIPVPGlobal.IsOpenPVPRankChangeDialog = false
    NetCmdPVPData.PvpLevelChangeFlag = false
    UIManager.CloseUI(UIDef.UIPVPRankChangeDialog)
    MessageSys:SendMessage(CS.GF2.Message.UIEvent.PvpLevelChangePanelClose, nil)
    NetCmdPVPData:SetCurrentLevel(NetCmdPVPData.PvpInfo.level)
    if UIPVPGlobal.SeasonCallback ~= nil then
      UIPVPGlobal.SeasonCallback()
      UIPVPGlobal.SeasonCallback = nil
    end
  end
end
