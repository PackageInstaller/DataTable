local ItemType = CommonDefine.ItemType
local TAG_TOGGLE_NUM = 8
local PvpTeamSingleBuildView, Super = System.NewClass("PvpTeamSingleBuildView", PvpTeamBaseBuildView)
local Type2TitleNameKeyMap = {
  [ItemType.AwakerItem] = "PvPTeamSingleBuildAwakerTitle",
  [ItemType.Weapon] = "PvPTeamSingleBuildWeaponTitle",
  [ItemType.KeeperSkill] = "PvPTeamSingleBuildKeyTitle"
}

function PvpTeamSingleBuildView:ctor(itemType, buildIdx)
  Super.ctor(self)
  self._itemType = itemType
  self._buildIdx = buildIdx
end

function PvpTeamSingleBuildView:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:RegisterNotify(NotifyId.OnPvpTeamSingleTagChanged, self._OnSingleTagChanged, self)
  self:RegisterNotify(NotifyId.OnPvpTeamSingleSelectChanged, self._OnSingleSelectChanged, self)
end

function PvpTeamSingleBuildView:_InitBuildData()
  PvpTeamModel.Instance:InitSingleBuild(self._itemType, self._buildIdx)
end

function PvpTeamSingleBuildView:_GetContentGroup()
  return PvpTeamModel.Instance:GetSingleContentGroup()
end

function PvpTeamSingleBuildView:_GetCurSelectTid()
  return PvpTeamModel.Instance:GetSingleCurSelectTid()
end

function PvpTeamSingleBuildView:_RefreshTitle()
  self:SetText(self.ui.Text_Title, LT.Text(Type2TitleNameKeyMap[self._itemType]))
end

function PvpTeamSingleBuildView:_RefreshTagVisible()
  self:SetActive(self.ui.Image_list, self._itemType == ItemType.AwakerItem)
end

function PvpTeamSingleBuildView:_RegisterTagToggles()
  self._tagToggleList = {}
  local tagList = {
    CommonDefine.PvPBuildTagType.All
  }
  local positionList = PVPCollectionDataUtils.GetPvpPositionList()
  table.mergeArray(tagList, positionList)
  for idx = 1, TAG_TOGGLE_NUM do
    local obj = self.ui["Btn_" .. idx]
    local tag = tagList[idx]
    table.insert(self._tagToggleList, {obj = obj, tag = tag})
    if obj and tag then
      self:AddZ1ToggleValueChangedListener(obj, function(isOn)
        if isOn then
          PvpTeamModel.Instance:SetSingleCurTag(tag)
        end
      end)
    end
  end
end

function PvpTeamSingleBuildView:_RefreshTagToggles()
  local curTag = PvpTeamModel.Instance:GetSingleCurTag()
  for _, toggleData in ipairs(self._tagToggleList) do
    if toggleData.obj then
      self:SetActive(toggleData.obj, toggleData.tag ~= nil)
      if toggleData.tag then
        self:SetZ1Toggle(toggleData.obj, curTag == toggleData.tag, true)
      end
    end
  end
end

function PvpTeamSingleBuildView:_RefreshListEmptyState()
  local curSelectTid = PvpTeamModel.Instance:GetSingleCurSelectTid()
  self:SetActive(self.ui.Text_C_Empty, not curSelectTid or 0 == curSelectTid)
end

function PvpTeamSingleBuildView:_RefreshTeamInfo()
  self:SetActive(self.ui.Group_TeamInfo, false)
end

function PvpTeamSingleBuildView:_RefreshSaveBtn()
  local model = PvpTeamModel.Instance
  local oriTid = model:GetSingleOriTid()
  local curSelectTid = model:GetSingleCurSelectTid()
  local notOwnedCollection = not PVPCollectionDataUtils.HasOwnedCollection(curSelectTid)
  local isConflict = 0 ~= curSelectTid and self:_CheckConflict(curSelectTid)
  local btnState = CommonDefine.BtnType.High
  if 0 == oriTid and 0 == curSelectTid or notOwnedCollection or isConflict then
    btnState = CommonDefine.BtnType.Unclickable
  end
  self:SetButtonState(self.ui.UI_Common_Btn_Level1, btnState)
  local btnText
  if 0 == oriTid then
    btnText = LT.Text("Formation_SelectRole_Sure_Btn2")
  elseif oriTid == curSelectTid then
    btnText = LT.Text("Formation_SelectRole_Sure_Btn1")
  else
    btnText = LT.Text("Formation_SelectRole_Sure_Btn3")
  end
  self:SetButtonText(self.ui.UI_Common_Btn_Level1, btnText)
end

function PvpTeamSingleBuildView:_RefreshAwakerImage()
  self:SetActive(self.ui.Awaker_Half, false)
  self:SetActive(self.ui.Awaker_Body, true)
  local awakerTid = self:_GetSelectedAwakerId()
  local resNum = awakerTid and AwakerDataUtils.GetAwakerResNum(awakerTid, false)
  if resNum then
    self._awakerPortraitComp = self:AddViewComponentOnce(self.ui.Container_Awaker_Body, UICompAwakerPortrait, {
      awakerTid = awakerTid,
      portraitNo = resNum,
      portraitAlign = CommonDefine.PortraitAlign.Center
    })
  else
    self:RemoveViewComponentOnce(self.ui.Container_Awaker_Body, UICompAwakerPortrait)
    self._awakerPortraitComp = nil
  end
end

function PvpTeamSingleBuildView:_OnClickListItem(tid)
  PvpTeamModel.Instance:SetSingleCurSelectTid(tid)
end

function PvpTeamSingleBuildView:_IsMultiChoose(tid)
  local itemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(tid)
  return table.contains(PvpTeamModel.Instance:GetType2GroupMap()[itemCfg.Type], tid)
end

function PvpTeamSingleBuildView:_IsConflict(tid)
  return self:_CheckConflict(tid)
end

function PvpTeamSingleBuildView:_CheckConflict(collectionTid)
  local model = PvpTeamModel.Instance
  local itemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(collectionTid)
  if itemCfg.Type ~= ItemType.AwakerItem then
    return false
  end
  if not PVPCollectionDataUtils.HasOwnedCollection(collectionTid) then
    return false
  end
  if table.contains(model:GetAwakerGroup(), collectionTid) then
    return false
  end
  return PvPTeamBuildDataUtils.CheckPositionConflict(collectionTid, model:GetSingleChosenPosTids())
end

function PvpTeamSingleBuildView:_OnSingleTagChanged()
  self:_RefreshTagToggles()
  self:_RefreshList()
end

function PvpTeamSingleBuildView:_OnSingleSelectChanged()
  self:_RefreshList()
  self:_RefreshListEmptyState()
  self:_RefreshSelectInfo()
  self:_RefreshSaveBtn()
end

function PvpTeamSingleBuildView:_OnClickSaveBtn()
  local model = PvpTeamModel.Instance
  local curSelectTid = model:GetSingleCurSelectTid()
  if 0 == curSelectTid and 0 == model:GetSingleOriTid() then
    Alert.Show(10525)
    return
  end
  if not PVPCollectionDataUtils.HasOwnedCollection(curSelectTid) then
    local oriTid = model:GetSingleOriTid()
    local isOffLoad = 0 ~= oriTid and oriTid == curSelectTid
    if not isOffLoad then
      local collectionName = PvpCollectCfgUtils.GetCollectionName(curSelectTid)
      Alert.Show(10903, nil, nil, nil, LT.Textf(DT.TipsType[10903].Desc, collectionName))
      return
    end
  end
  if self:_CheckConflict(curSelectTid) then
    local tipId = 20300
    local tipConfig = DT.TipsType[tipId]
    local posTid = PvpCollectCfgUtils.GetCollectAwakerPvpPosition(curSelectTid)
    local config = PVPPositionCfgUtils.GetCfg(posTid)
    local posName = config and LT.Text(config.Name)
    Alert.Show(tipId, nil, nil, nil, LT.Textf(tipConfig.Desc, posName))
    return
  end
  local finalGroup = table.clone(model:GetType2GroupMap()[self._itemType])
  local oriTid = model:GetSingleOriTid()
  if curSelectTid == oriTid then
    finalGroup[self._buildIdx] = 0
  else
    local replaceIdx
    for idx, tid in pairs(finalGroup) do
      if tid == curSelectTid then
        replaceIdx = idx
        break
      end
    end
    if replaceIdx and finalGroup[replaceIdx] then
      finalGroup[replaceIdx] = oriTid
    end
    finalGroup[self._buildIdx] = curSelectTid
  end
  if self._itemType == ItemType.AwakerItem then
    model:SetAwakerGroup(finalGroup)
  elseif self._itemType == ItemType.Weapon then
    model:SetWeaponGroup(finalGroup)
  elseif self._itemType == ItemType.KeeperSkill then
    model:SetKeeperSkillGroup(finalGroup)
  end
  PvpTeamController.Instance:ReqUpdateTeam()
  self:Close()
end

return PvpTeamSingleBuildView
