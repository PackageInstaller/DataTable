local ItemType = CommonDefine.ItemType
local PvpTeamBuildMainView, Super = System.NewClass("PvpTeamBuildMainView", BaseView)
PvpTeamBuildMainView.uiResCls = UI_Pvp_Team_MainResource

function PvpTeamBuildMainView:ctor()
  Super.ctor(self)
  self._teamToggleGroup = {
    1,
    2,
    3,
    4,
    5
  }
end

function PvpTeamBuildMainView:OnBuildView()
  Super.OnBuildView(self)
  self._awakerCompGroup = {
    self.ui.UI_Pvp_Item_Information_5,
    self.ui.UI_Pvp_Item_Information_4,
    self.ui.UI_Pvp_Item_Information_3,
    self.ui.UI_Pvp_Item_Information_2
  }
  self._weaponCompGroup = {
    self.ui.UI_Pvp_Item_Information_10,
    self.ui.UI_Pvp_Item_Information_9,
    self.ui.UI_Pvp_Item_Information_8,
    self.ui.UI_Pvp_Item_Information_6
  }
  self._keeperSkillCompGroup = {
    self.ui.UI_Pvp_Item_Information_1,
    self.ui.UI_Pvp_Item_Information_7
  }
  self._awakerItems = {}
  for idx, uiNode in ipairs(self._awakerCompGroup) do
    self._awakerItems[idx] = self:AddViewComponent(uiNode, PvpTeamBuildAwakerItem, idx)
  end
  self._weaponItems = {}
  for idx, uiNode in ipairs(self._weaponCompGroup) do
    self._weaponItems[idx] = self:AddViewComponent(uiNode, PvpTeamBuildWeaponItem, idx)
  end
  self._keeperSkillItems = {}
  for idx, uiNode in ipairs(self._keeperSkillCompGroup) do
    self._keeperSkillItems[idx] = self:AddViewComponent(uiNode, PvpTeamBuildKeeperSkillItem, idx)
  end
  self:_InitDragSwap()
end

function PvpTeamBuildMainView:RegisterNotifications()
  self:RegisterNotify(NotifyId.OnPvpTeamDataChanged, self._OnTeamDataChanged, self)
  self:RegisterNotify(NotifyId.OnPvpTeamTeamNameChanged, self._RefreshTeamName, self)
  self:BindEvent(EventMgr.Instance.PVPTeamUpdate, System.fn(self, self._OnPvpTeamUpdate))
  self:BindEvent(EventMgr.Instance.PvPMatchEnded, System.fn(self, self._OnPvpMatchEnded))
end

function PvpTeamBuildMainView:RegisterEvents()
  for _, teamIdx in pairs(self._teamToggleGroup) do
    self:AddZ1ToggleValueChangedListener(self.ui["Toggle_" .. teamIdx], function(isOn)
      if isOn then
        self:_OnTeamToggleChanged(teamIdx)
      end
    end)
  end
  self:AddButtonClickListener(self.ui.Btn_Rename, System.fn(self, self._OnClickRenameBtn))
  self:AddButtonClickListener(self.ui.Btn_Quick_Build, System.fn(self, self._OnClickQuickBuildBtn))
  self:AddButtonClickListener(self.ui.Btn_Challenge, System.fn(self, self._OnClickChallengeBtn))
  self:AddButtonClickListener(self.ui.TemporaryUnLock, System.fn(self, self._OnClickBuyCore))
  self:AddButtonClickListener(self.ui.Btn_Copy, System.fn(self, self._OnClickCopyBtn))
  self:AddButtonClickListener(self.ui.Btn_Paste, System.fn(self, self._OnClickPasteBtn))
end

function PvpTeamBuildMainView:OnEnterView()
  Super.OnEnterView(self)
  self:AddViewComponent(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, function()
    self:_OnClickCloseBtn()
  end)
  PvpTeamModel.Instance:SetCurTeamIdx(PvPTeamBuildDataUtils.GetLastChooseTeam() or 1)
  self:_RefreshAll()
end

function PvpTeamBuildMainView:OnExitView()
  self:_UnInitDragSwap()
  Super.OnExitView(self)
end

function PvpTeamBuildMainView:_RefreshAll()
  self:_RefreshTeamToggles()
  self:_RefreshTeamName()
  self:_RefreshGroupItems()
  self:_RefreshBattlePass()
  self:_RefreshBottomBtns()
end

function PvpTeamBuildMainView:_RefreshTeamToggles()
  local curTeamIdx = PvpTeamModel.Instance:GetCurTeamIdx()
  for _, teamIdx in pairs(self._teamToggleGroup) do
    self:SetZ1Toggle(self.ui["Toggle_" .. teamIdx], teamIdx == curTeamIdx, true)
  end
end

function PvpTeamBuildMainView:_RefreshTeamName()
  local teamName = PvPTeamBuildDataUtils.GetTeamNameByIdx(PvpTeamModel.Instance:GetCurTeamIdx())
  self:SetText(self.ui.Text_Team_Name, LT.Text(teamName))
end

function PvpTeamBuildMainView:_RefreshGroupItems()
  for _, item in ipairs(self._awakerItems) do
    item:Refresh()
  end
  for _, item in ipairs(self._weaponItems) do
    item:Refresh()
  end
  for _, item in ipairs(self._keeperSkillItems) do
    item:Refresh()
  end
end

function PvpTeamBuildMainView:_RefreshBattlePass()
  self:SetActive(self.ui.TemporaryUnLock, not PVPCollectionDataUtils.IsOwnedAll())
  local showTxt = BattlePassDataUtils.IsCore() and LT.Text("PVPBPUnLockTxt") or LT.Text("PVPBPLockTxt")
  self:SetText(self.ui.Txt_TemporaryUnLock, showTxt)
end

function PvpTeamBuildMainView:_RefreshBottomBtns()
  self:SetButtonState(self.ui.Btn_Quick_Build, CommonDefine.BtnType.High)
  self:SetActive(self.ui.Btn_Challenge, self:_IsChallengeBtnVisible())
  if self:_IsChallengeBtnVisible() then
    self:_RefreshChallengeBtn()
  end
  self:SetActive(self.ui.Btn_Copy, true)
  self:SetActive(self.ui.Btn_Paste, true)
end

function PvpTeamBuildMainView:_RefreshChallengeBtn()
  self:SetButtonState(self.ui.Btn_Challenge, self:_GetChallengeBtnState())
  self:SetButtonText(self.ui.Btn_Challenge, self:_GetChallengeBtnText())
end

function PvpTeamBuildMainView:_IsChallengeBtnVisible()
  return true
end

function PvpTeamBuildMainView:_OnClickCloseBtn()
  self:Close()
end

function PvpTeamBuildMainView:_OnClickChallengeBtn()
  local model = PvpTeamModel.Instance
  if model:IsNeedUnlockBattlePass() then
    Alert.Show(100018, nil, function()
      BattlePassDataUtils.OpenBuyCore()
    end)
    return
  end
  if not model:IsCanChallenge() then
    Alert.ShowStr(LT.Text("PvPTeamBuildChallengeNotFullTips"))
    return
  end
  local param = {
    pvpType = PvpMatchModel.Instance:GetPvpType(),
    onlyHuman = not PvpMatchModel.Instance:GetIsMatchMachine(),
    speedFirst = PvpMatchModel.Instance:GetIsSpeedFirst()
  }
  PvpController.Instance:ReqOnMatch(param)
end

function PvpTeamBuildMainView:_GetChallengeBtnState()
  local model = PvpTeamModel.Instance
  if model:IsNeedUnlockBattlePass() then
    return CommonDefine.BtnType.Unclickable
  end
  if not model:IsCanChallenge() then
    return CommonDefine.BtnType.Unclickable
  end
  return CommonDefine.BtnType.High
end

function PvpTeamBuildMainView:_GetChallengeBtnText()
  return LT.Text("PvPChallengeBtnText")
end

function PvpTeamBuildMainView:_OnTeamToggleChanged(teamIdx)
  PvpTeamModel.Instance:SetCurTeamIdx(teamIdx)
  PvpTeamController.Instance:ReqChooseTeam(teamIdx)
  self:_RefreshTeamToggles()
end

function PvpTeamBuildMainView:_OnClickRenameBtn()
  PvpTeamController.Instance:OnOpenPvpTeamRenameView(PvpTeamModel.Instance:GetCurTeamIdx())
end

function PvpTeamBuildMainView:_OnClickQuickBuildBtn()
  PvpTeamController.Instance:OnOpenPvpTeamMultiBuildView()
end

function PvpTeamBuildMainView:_OnClickBuyCore()
  BattlePassDataUtils.OpenBuyCore()
end

function PvpTeamBuildMainView:_OnClickCopyBtn()
  PvPTeamBuildDataUtils.GetTeamShareContentByTeamIdx(PvpTeamModel.Instance:GetCurTeamIdx())
  Alert.Show(10173)
end

function PvpTeamBuildMainView:_OnClickPasteBtn()
  PvPTeamBuildDataUtils.PasteTeamFromClipboard()
end

function PvpTeamBuildMainView:_OnTeamDataChanged()
  self:_RefreshAll()
end

function PvpTeamBuildMainView:_OnPvpTeamUpdate()
  PvpTeamModel.Instance:UpdateShowTeam()
end

function PvpTeamBuildMainView:_OnPvpMatchEnded()
  self:Close()
end

function PvpTeamBuildMainView:_InitDragSwap()
  self._dragCtrl = DragSwapController(self.ui.uiNode)
  self._dragCtrl:AddGroup(self._awakerCompGroup, {
    getTid = function(idx)
      return PvpTeamModel.Instance:GetType2GroupMap()[ItemType.AwakerItem][idx]
    end,
    onSwap = function(fromIdx, toIdx)
      self:_TrySwap(ItemType.AwakerItem, fromIdx, toIdx)
    end
  })
  self._dragCtrl:AddGroup(self._weaponCompGroup, {
    getTid = function(idx)
      return PvpTeamModel.Instance:GetType2GroupMap()[ItemType.Weapon][idx]
    end,
    onSwap = function(fromIdx, toIdx)
      self:_TrySwap(ItemType.Weapon, fromIdx, toIdx)
    end
  })
  self._dragCtrl:AddGroup(self._keeperSkillCompGroup, {
    getTid = function(idx)
      return PvpTeamModel.Instance:GetType2GroupMap()[ItemType.KeeperSkill][idx]
    end,
    onSwap = function(fromIdx, toIdx)
      self:_TrySwap(ItemType.KeeperSkill, fromIdx, toIdx)
    end
  })
  self._dragCtrl:Init()
end

function PvpTeamBuildMainView:_UnInitDragSwap()
  if self._dragCtrl then
    self._dragCtrl:UnInit()
    self._dragCtrl = nil
  end
end

function PvpTeamBuildMainView:_TrySwap(itemType, fromIdx, toIdx)
  local model = PvpTeamModel.Instance
  local group = table.clone(model:GetType2GroupMap()[itemType])
  group[fromIdx], group[toIdx] = group[toIdx], group[fromIdx]
  if itemType == ItemType.AwakerItem then
    model:SetAwakerGroup(group)
  elseif itemType == ItemType.Weapon then
    model:SetWeaponGroup(group)
  elseif itemType == ItemType.KeeperSkill then
    model:SetKeeperSkillGroup(group)
  end
  PvPTeamBuildDataUtils.ReqUpdateTeam(model:GetCurTeamIdx(), model:GetAwakerGroup(), model:GetWeaponGroup(), model:GetKeeperSkillGroup())
end

return PvpTeamBuildMainView
