local ItemType = CommonDefine.ItemType
local PvpTeamBaseBuildView, Super = System.NewClass("PvpTeamBaseBuildView", BaseView)
PvpTeamBaseBuildView.uiResCls = UI_Pvp_Panel_FormationResource

function PvpTeamBaseBuildView:ctor()
  Super.ctor(self)
end

function PvpTeamBaseBuildView:OnBuildView()
  Super.OnBuildView(self)
  self:_CreateListTableView()
end

function PvpTeamBaseBuildView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Detail, System.fn(self, self._OnClickDetailBtn))
  self:AddButtonClickListener(self.ui.Btn_Card_Click, System.fn(self, self._OnClickCardBtn))
  self:AddButtonClickListener(self.ui.TemporaryUnLock, System.fn(self, self._OnClickBuyCore))
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Level1, System.fn(self, self._OnClickSaveBtn))
  self:_RegisterTagToggles()
end

function PvpTeamBaseBuildView:OnEnterView()
  Super.OnEnterView(self)
  self:AddViewComponent(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, function()
    self:Close()
  end)
  self:_InitBuildData()
  self:_RefreshBuildAll()
end

function PvpTeamBaseBuildView:_CreateListTableView()
  local sizeDelta = self.ui.UI_Pvp_Item_Enchantment.transform.sizeDelta
  local itemW, itemH = sizeDelta.x, sizeDelta.y
  self._tableView = self:CreateTableview(self.ui.ScrollView_Goods, function()
    return #self:_GetContentGroup()
  end, function(view, index)
    local cell = self:DequeueCell(view, self.ui.UI_Pvp_Item_Enchantment)
    local tidGroup = self:_GetContentGroup()[index]
    if tidGroup then
      local itemDataGroup = self:_CreateCellItemDataGroup(tidGroup)
      self:AddViewComponentOnce(cell.gameObject, PvpTeamSelectGroupItem, itemDataGroup)
    end
    return cell
  end, function()
    return itemW, itemH
  end)
end

function PvpTeamBaseBuildView:_RefreshBuildAll()
  self:SetActive(self.ui.Text_Label, false)
  self:SetActive(self.ui.Image_Mask, false)
  self:SetActive(self.ui.Group_Awaken, false)
  self:_RefreshTitle()
  self:_RefreshTagVisible()
  self:_RefreshTagToggles()
  self:_RefreshList()
  self:_RefreshSelectInfo()
  self:_RefreshTeamInfo()
  self:_RefreshSaveBtn()
  self:_RefreshBattlePass()
end

function PvpTeamBaseBuildView:_RefreshList()
  self:SetActive(self.ui.Group_Null_Black, 0 == #self:_GetContentGroup())
  self:_RefreshListEmptyState()
  self._tableView:ReloadData()
end

function PvpTeamBaseBuildView:_RefreshSelectInfo()
  local curSelectTid = self:_GetCurSelectTid()
  self:SetActive(self.ui.Image_Enlightenment, self:_CheckCollectType(curSelectTid, {
    ItemType.AwakerItem
  }))
  local positionTid = PvpCollectCfgUtils.GetCollectAwakerPvpPosition(curSelectTid)
  local positionConfig = PVPPositionCfgUtils.GetCfg(positionTid)
  if positionConfig then
    self:SetImage(self.ui.Image_Positioning, positionConfig.CollectDetailsPositionIcon)
  end
  local awakerTid = self:_GetSelectedAwakerId()
  local awakerName = awakerTid and LT.Text(DT.AwakerConfig[awakerTid].Name) or ""
  self:SetText(self.ui.Text_Awaker_Name, awakerName)
  local isCardType = self:_CheckCollectType(curSelectTid, {
    ItemType.Weapon,
    ItemType.KeeperSkill
  })
  self:SetActive(self.ui.Item_Card_Base, isCardType)
  if isCardType then
    local itemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(curSelectTid)
    local skillId = itemCfg.PVPSkill[1]
    if self._cardComp then
      self._cardComp.binder:teardown()
      self._cardComp = nil
    end
    self._cardComp = self.binder:BindComponent(CardBaseComponent(self.ui.Item_Card_Base, 0, skillId))
  end
  self:_RefreshAwakerImage()
end

function PvpTeamBaseBuildView:_RefreshBattlePass()
  self:SetActive(self.ui.TemporaryUnLock, not PVPCollectionDataUtils.IsOwnedAll())
  local showTxt = BattlePassDataUtils.IsCore() and LT.Text("PVPBPUnLockTxt") or LT.Text("PVPBPLockTxt")
  self:SetText(self.ui.Txt_TemporaryUnLock, showTxt)
end

function PvpTeamBaseBuildView:_CheckCollectType(collectTid, typeGroup)
  local itemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(collectTid)
  return nil ~= itemCfg and table.contains(typeGroup, itemCfg.Type)
end

function PvpTeamBaseBuildView:_GetSelectedAwakerId()
  local curSelectTid = self:_GetCurSelectTid()
  if not self:_CheckCollectType(curSelectTid, {
    ItemType.AwakerItem
  }) then
    return nil
  end
  return PvpCollectCfgUtils.GetAwakerTidByCollectTid(curSelectTid)
end

function PvpTeamBaseBuildView:_OnClickDetailBtn()
  local curSelectTid = self:_GetCurSelectTid()
  PvpCollectionModel.Instance:SetSelectCollectionTid(curSelectTid)
  local panelData = {
    targetIndex = 1,
    showList = {curSelectTid},
    targetTab = CommonDefine.PVPCollectionDetailTab.Detail
  }
  PvpCollectionController.Instance:OpenPvpCollectionMainView(panelData)
end

function PvpTeamBaseBuildView:_OnClickCardBtn()
  local itemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(self:_GetCurSelectTid())
  local skillId = itemCfg.PVPSkill[1]
  local panelData = {cardUid = 0, cardTid = skillId}
  UIManager.Instance:Reopen(Urls.CardFeatureInfoPanel, panelData)
end

function PvpTeamBaseBuildView:_OnClickBuyCore()
  BattlePassDataUtils.OpenBuyCore()
end

function PvpTeamBaseBuildView:_InitBuildData()
end

function PvpTeamBaseBuildView:_GetContentGroup()
  return {}
end

function PvpTeamBaseBuildView:_GetCurSelectTid()
  return 0
end

function PvpTeamBaseBuildView:_RefreshTitle()
end

function PvpTeamBaseBuildView:_RefreshTagVisible()
end

function PvpTeamBaseBuildView:_RegisterTagToggles()
end

function PvpTeamBaseBuildView:_RefreshTagToggles()
end

function PvpTeamBaseBuildView:_RefreshListEmptyState()
end

function PvpTeamBaseBuildView:_RefreshTeamInfo()
end

function PvpTeamBaseBuildView:_RefreshSaveBtn()
end

function PvpTeamBaseBuildView:_RefreshAwakerImage()
end

function PvpTeamBaseBuildView:_OnClickSaveBtn()
end

function PvpTeamBaseBuildView:_CreateCellItemDataGroup(tidGroup)
  local itemDataGroup = {}
  for _, tid in ipairs(tidGroup) do
    local itemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(tid)
    local collectCfg = DT.PVPCollect[tid]
    local itemData = {
      tid = tid,
      nameFunc = function()
        return PvpCollectCfgUtils.GetCollectionName(tid)
      end,
      mainIconFunc = function()
        local isKeeperSkillCollection = itemCfg.Type == CommonDefine.ItemType.KeeperSkill
        local notOwnedCollection = not PVPCollectionDataUtils.IsRealOwnedCollection(tid)
        if isKeeperSkillCollection and notOwnedCollection then
          return collectCfg.UnknownDetailsImage
        end
        local awakerTid = PvpCollectCfgUtils.GetAwakerTidByCollectTid(tid)
        if awakerTid then
          return AwakerDataUtils.GetAwakerBust(awakerTid)
        end
        return collectCfg.CollectImage
      end,
      clickFunc = function()
        self:_OnClickListItem(tid)
      end,
      isChooseFunc = function()
        return self:_GetCurSelectTid() == tid
      end,
      isMultiChooseFunc = function()
        return self:_IsMultiChoose(tid)
      end,
      isConflictFunc = function()
        return self:_IsConflict(tid)
      end,
      itemTypeFunc = function()
        return itemCfg.Type
      end,
      nameFrameIconFunc = function()
        return PVPCollectionDataUtils.GetCollectionNameFrameImage(tid)
      end,
      showNotOwnedIconFunc = function()
        return not PVPCollectionDataUtils.HasOwnedCollection(tid)
      end,
      isUnlockByBattlePassFunc = function()
        return PVPCollectionDataUtils.IsUnlockByBattlePass(tid)
      end
    }
    table.insert(itemDataGroup, itemData)
  end
  return itemDataGroup
end

function PvpTeamBaseBuildView:_OnClickListItem(tid)
end

function PvpTeamBaseBuildView:_IsMultiChoose(tid)
  return false
end

function PvpTeamBaseBuildView:_IsConflict(tid)
  return false
end

return PvpTeamBaseBuildView
