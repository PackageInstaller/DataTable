local ItemType = CommonDefine.ItemType
local PvpTeamMultiBuildView, Super = System.NewClass("PvpTeamMultiBuildView", PvpTeamBaseBuildView)

function PvpTeamMultiBuildView:OnBuildView()
  Super.OnBuildView(self)
  local awakerCompGroup = {
    self.ui.Item_Team_4,
    self.ui.Item_Team_3,
    self.ui.Item_Team_2,
    self.ui.Item_Team_1
  }
  local weaponCompGroup = {
    self.ui.Item_Weapon_4,
    self.ui.Item_Weapon_3,
    self.ui.Item_Weapon_2,
    self.ui.Item_Weapon_1
  }
  local keeperSkillCompGroup = {
    self.ui.Item_Key_2,
    self.ui.Item_Key_1
  }
  self._teamAwakerItems = {}
  for idx, uiNode in ipairs(awakerCompGroup) do
    self._teamAwakerItems[idx] = self:AddViewComponent(uiNode, PvpTeamQuickBuildAwakerItem, idx)
  end
  self._teamWeaponItems = {}
  for idx, uiNode in ipairs(weaponCompGroup) do
    self._teamWeaponItems[idx] = self:AddViewComponent(uiNode, PvpTeamQuickBuildWeaponKeeperSkillItem, ItemType.Weapon, idx)
  end
  self._teamKeeperSkillItems = {}
  for idx, uiNode in ipairs(keeperSkillCompGroup) do
    self._teamKeeperSkillItems[idx] = self:AddViewComponent(uiNode, PvpTeamQuickBuildWeaponKeeperSkillItem, ItemType.KeeperSkill, idx)
  end
end

function PvpTeamMultiBuildView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:RegisterNotify(NotifyId.OnPvpTeamMultiTagChanged, self._OnMultiTagChanged, self)
  self:RegisterNotify(NotifyId.OnPvpTeamMultiSelectChanged, self._OnMultiSelectChanged, self)
  self:RegisterNotify(NotifyId.OnPvpTeamMultiTeamChanged, self._OnMultiTeamChanged, self)
  self:RegisterNotify(NotifyId.OnPvpTeamTeamNameChanged, self._RefreshTeamName, self)
end

function PvpTeamMultiBuildView:_InitBuildData()
  PvpTeamModel.Instance:InitMultiBuild()
end

function PvpTeamMultiBuildView:_GetContentGroup()
  return PvpTeamModel.Instance:GetMultiContentGroup()
end

function PvpTeamMultiBuildView:_GetCurSelectTid()
  return PvpTeamModel.Instance:GetMultiCurSelectTid()
end

function PvpTeamMultiBuildView:_RefreshTitle()
  self:SetText(self.ui.Text_Title, LT.Text("PvPTeamMultiBuildTitle"))
end

function PvpTeamMultiBuildView:_RefreshTagVisible()
  self:SetActive(self.ui.Image_list, true)
end

function PvpTeamMultiBuildView:_RegisterTagToggles()
  self._tagToggleList = {}
  local tagList = {
    CommonDefine.PvPBuildTagType.All
  }
  local positionList = PVPCollectionDataUtils.GetPvpPositionList()
  table.mergeArray(tagList, positionList)
  table.mergeArray(tagList, {
    CommonDefine.PvPBuildTagType.Weapon,
    CommonDefine.PvPBuildTagType.KeeperSkill
  })
  for idx, tag in pairs(tagList) do
    local obj = self.ui["Btn_" .. idx]
    table.insert(self._tagToggleList, {obj = obj, tag = tag})
    if obj then
      self:AddZ1ToggleValueChangedListener(obj, function(isOn)
        if isOn then
          PvpTeamModel.Instance:SetMultiCurTag(tag)
        end
      end)
    end
  end
end

function PvpTeamMultiBuildView:_RefreshTagToggles()
  local curTag = PvpTeamModel.Instance:GetMultiCurTag()
  for _, toggleData in ipairs(self._tagToggleList) do
    if toggleData.obj then
      self:SetZ1Toggle(toggleData.obj, curTag == toggleData.tag, true)
    end
  end
end

function PvpTeamMultiBuildView:_RefreshListEmptyState()
  local curSelectTid = PvpTeamModel.Instance:GetMultiCurSelectTid()
  self:SetActive(self.ui.Text_C_Detail, not curSelectTid or 0 == curSelectTid)
end

function PvpTeamMultiBuildView:_RefreshTeamInfo()
  self:SetActive(self.ui.Group_TeamInfo, true)
  self:_RefreshTeamName()
  self:_RefreshTeamInfoItems()
end

function PvpTeamMultiBuildView:_RefreshSaveBtn()
  self:SetButtonState(self.ui.UI_Common_Btn_Level1, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.UI_Common_Btn_Level1, LT.Text("Formation_SelectRole_Sure_Btn2"))
end

function PvpTeamMultiBuildView:_RefreshAwakerImage()
  self:SetActive(self.ui.Awaker_Half, true)
  self:SetActive(self.ui.Awaker_Body, false)
  local awakerTid = self:_GetSelectedAwakerId()
  if awakerTid then
    local awakerData = AwakerDataUtils.GetAwakerData(awakerTid)
    local skinRes = AwakerSkinUtils.GetSkinResNum(awakerData.curSkin)
    self._awakerPortraitComp = self:AddViewComponentOnce(self.ui.Container_Awaker_Half, UICompAwakerPortrait, {
      awakerTid = awakerTid,
      portraitNo = skinRes,
      portraitAlign = CommonDefine.PortraitAlign.Center
    })
  else
    self:RemoveViewComponentOnce(self.ui.Container_Awaker_Half, UICompAwakerPortrait)
    self._awakerPortraitComp = nil
  end
end

function PvpTeamMultiBuildView:_OnClickListItem(tid)
  local model = PvpTeamModel.Instance
  local itemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(tid)
  local isConflict = self:_CheckConflict(tid)
  local notOwnedCollection = not PVPCollectionDataUtils.HasOwnedCollection(tid)
  if isConflict then
    local tipId = 20300
    local tipConfig = DT.TipsType[tipId]
    local posTid = PvpCollectCfgUtils.GetCollectAwakerPvpPosition(tid)
    local config = PVPPositionCfgUtils.GetCfg(posTid)
    local posName = config and LT.Text(config.Name)
    Alert.Show(tipId, nil, nil, nil, LT.Textf(tipConfig.Desc, posName))
  elseif notOwnedCollection then
    local collectionName = PvpCollectCfgUtils.GetCollectionName(tid)
    if not model:IsMultiInTeam(tid) then
      Alert.Show(10903, nil, nil, nil, LT.Textf(DT.TipsType[10903].Desc, collectionName))
    end
  end
  if table.contains(model:GetMultiType2GroupMap()[itemCfg.Type], tid) then
    model:SetMultiCurSelectTid(tid)
    model:MultiRemoveGroupByType(tid, itemCfg.Type)
    return
  end
  model:SetMultiCurSelectTid(tid)
  local isReachSelectLimitNum = model:MultiCheckEffectNumLimit(itemCfg.Type)
  if isReachSelectLimitNum or notOwnedCollection or isConflict then
    return
  end
  if not table.contains(model:GetMultiType2GroupMap()[itemCfg.Type], tid) then
    model:MultiAddGroupByType(tid, itemCfg.Type)
  end
end

function PvpTeamMultiBuildView:_IsMultiChoose(tid)
  local itemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(tid)
  return table.contains(PvpTeamModel.Instance:GetMultiType2GroupMap()[itemCfg.Type], tid)
end

function PvpTeamMultiBuildView:_IsConflict(tid)
  return self:_CheckConflict(tid)
end

function PvpTeamMultiBuildView:_RefreshTeamName()
  local teamName = PvPTeamBuildDataUtils.GetTeamNameByIdx(PvpTeamModel.Instance:GetCurTeamIdx())
  self:SetText(self.ui.Text_Team_Name, LT.Text(teamName))
end

function PvpTeamMultiBuildView:_RefreshTeamInfoItems()
  for _, item in ipairs(self._teamAwakerItems) do
    item:Refresh()
  end
  for _, item in ipairs(self._teamWeaponItems) do
    item:Refresh()
  end
  for _, item in ipairs(self._teamKeeperSkillItems) do
    item:Refresh()
  end
end

function PvpTeamMultiBuildView:_CheckConflict(collectionTid)
  local model = PvpTeamModel.Instance
  local itemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(collectionTid)
  if itemCfg.Type ~= ItemType.AwakerItem then
    return false
  end
  if not PVPCollectionDataUtils.HasOwnedCollection(collectionTid) then
    return false
  end
  if table.contains(model:GetMultiAwakerGroup(), collectionTid) then
    return false
  end
  return PvPTeamBuildDataUtils.CheckPositionConflict(collectionTid, model:GetMultiCurSelectPosGroup())
end

function PvpTeamMultiBuildView:RegisterEvents()
  Super.RegisterEvents(self)
  self:AddButtonClickListener(self.ui.Btn_Rename, System.fn(self, self._OnClickRenameBtn))
end

function PvpTeamMultiBuildView:_OnClickRenameBtn()
  PvpTeamController.Instance:OnOpenPvpTeamRenameView(PvpTeamModel.Instance:GetCurTeamIdx())
end

function PvpTeamMultiBuildView:_OnMultiTagChanged()
  self:_RefreshTagToggles()
  self:_RefreshList()
end

function PvpTeamMultiBuildView:_OnMultiSelectChanged()
  self:_RefreshList()
  self:_RefreshListEmptyState()
  self:_RefreshSelectInfo()
end

function PvpTeamMultiBuildView:_OnMultiTeamChanged()
  self:_RefreshTeamInfoItems()
  self:_RefreshList()
end

function PvpTeamMultiBuildView:_OnClickSaveBtn()
  local model = PvpTeamModel.Instance
  model:SetAwakerGroup(table.clone(model:GetMultiAwakerGroup()))
  model:SetWeaponGroup(table.clone(model:GetMultiWeaponGroup()))
  model:SetKeeperSkillGroup(table.clone(model:GetMultiKeeperSkillGroup()))
  PvpTeamController.Instance:ReqUpdateTeam()
  self:Close()
end

return PvpTeamMultiBuildView
