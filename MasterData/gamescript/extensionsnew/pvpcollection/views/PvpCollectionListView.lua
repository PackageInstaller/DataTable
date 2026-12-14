local PVPCollectionFilterType = CommonDefine.PVPCollectionFilterType
local PvpCollectionListView, Super = System.NewClass("PvpCollectionListView", BaseView)
PvpCollectionListView.uiResCls = UI_Pvp_Panel_Collection_ListResource
local FilterTypeLabelKeyMap = {
  [PVPCollectionFilterType.All] = "PVPCollectFilterTypeName_All",
  [PVPCollectionFilterType.Chaos] = "PVPCollectFilterTypeName_Chaos",
  [PVPCollectionFilterType.Blood] = "PVPCollectFilterTypeName_Blood",
  [PVPCollectionFilterType.Dimension] = "PVPCollectFilterTypeName_Dimension",
  [PVPCollectionFilterType.Ocean] = "PVPCollectFilterTypeName_Ocean",
  [PVPCollectionFilterType.Weapon] = "PVPCollectFilterTypeName_Weapon",
  [PVPCollectionFilterType.KeeperSkill] = "PVPCollectFilterTypeName_KeeperSkill"
}

function PvpCollectionListView:ctor(filterType)
  Super.ctor(self)
  self._enterFilterType = filterType
  self._isExited = false
end

function PvpCollectionListView:OnBuildView()
  Super.OnBuildView(self)
  self:_CreateCollectionTableView()
end

function PvpCollectionListView:RegisterEvents()
  self:_RegisterFilterToggles()
  self:AddButtonClickListener(self.ui.TemporaryUnLock, System.fn(self, self._OnClickBuyCore))
end

function PvpCollectionListView:OnEnterView()
  Super.OnEnterView(self)
  self._isExited = false
  self:_BindCloseBtn()
  PvpCollectionListModel.Instance:InitFilterType(self._enterFilterType)
  self:_RefreshToggleStates()
  self:_RefreshAll()
  CommentController.Instance:ReqOnOpen()
  PVPCollectionDataUtils.ReqServerData(function()
    if self._isExited then
      return
    end
    PvpCollectionListModel.Instance:RebuildFilterListMap()
    self:_RefreshAll()
  end)
end

function PvpCollectionListView:OnExitView()
  self._isExited = true
  Super.OnExitView(self)
end

function PvpCollectionListView:_BindCloseBtn()
  self:AddViewComponent(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, function()
    self:Close()
  end)
end

function PvpCollectionListView:_RegisterFilterToggles()
  self._filterToggleObjs = {
    self.ui.Btn_All,
    self.ui.Btn_Filter_1,
    self.ui.Btn_Filter_2,
    self.ui.Btn_Filter_3,
    self.ui.Btn_Filter_4,
    self.ui.Btn_Filter_5,
    self.ui.Btn_Filter_Weapon,
    self.ui.Btn_Filter_KeeperSkill
  }
  local filterTypeList = PvpCollectionListModel.Instance:GetFilterList()
  for i, toggleObj in ipairs(self._filterToggleObjs) do
    local filterType = filterTypeList[i]
    if toggleObj and filterType then
      self:AddZ1ToggleValueChangedListener(toggleObj, function(isOn)
        if isOn then
          self:_OnFilterTypeChanged(filterType)
        end
      end)
    end
  end
end

function PvpCollectionListView:_CreateCollectionTableView()
  local baseGameObj = self.ui.UI_Pvp_Item_Cards_Base
  local sizeDelta = baseGameObj.transform.sizeDelta
  local itemW, itemH = sizeDelta.x, sizeDelta.y
  self._tableView = self:CreateTableview(self.ui.ScrollView, function()
    return #PvpCollectionListModel.Instance:GetShowList()
  end, function(view, index)
    local cell = self:DequeueCell(view, baseGameObj)
    local showList = PvpCollectionListModel.Instance:GetShowList()
    local collectTid = showList[index]
    self:AddViewComponentOnce(cell.gameObject, PvpCollectionPortraitItem, collectTid, function()
      self:_OnClickCollectionItem(collectTid, index)
    end)
    return cell
  end, function()
    return itemW, itemH
  end)
end

function PvpCollectionListView:_RefreshAll()
  self:_RefreshFilterLabel()
  self:_RefreshEmptyState()
  self:_RefreshBpState()
  self._tableView:ReloadData()
end

function PvpCollectionListView:_RefreshToggleStates()
  local filterTypeList = PvpCollectionListModel.Instance:GetFilterList()
  local curFilterType = PvpCollectionListModel.Instance:GetFilterType()
  for i, toggleObj in ipairs(self._filterToggleObjs) do
    local filterType = filterTypeList[i]
    if toggleObj then
      self:SetActive(toggleObj, nil ~= filterType)
      if filterType then
        self:SetZ1Toggle(toggleObj, curFilterType == filterType, true)
      end
    end
  end
end

function PvpCollectionListView:_RefreshFilterLabel()
  local filterType = PvpCollectionListModel.Instance:GetFilterType()
  if not filterType then
    return
  end
  local key = FilterTypeLabelKeyMap[filterType]
  if not key then
    local positionConfig = PVPPositionCfgUtils.GetCfg(filterType)
    if positionConfig and positionConfig.Name then
      key = positionConfig.Name
    end
  end
  self:SetText(self.ui.Text_Label, LT.Text(key))
end

function PvpCollectionListView:_RefreshEmptyState()
  local showList = PvpCollectionListModel.Instance:GetShowList()
  self:SetActive(self.ui.Group_Null_Black, #showList <= 0)
end

function PvpCollectionListView:_RefreshBpState()
  self:SetActive(self.ui.TemporaryUnLock, not PVPCollectionDataUtils.IsOwnedAll())
  local showTxt = BattlePassDataUtils.IsCore() and LT.Text("PVPBPUnLockTxt") or LT.Text("PVPBPLockTxt")
  self:SetText(self.ui.Txt_TemporaryUnLock, showTxt)
end

function PvpCollectionListView:_OnFilterTypeChanged(filterType)
  PvpCollectionListModel.Instance:SetFilterType(filterType)
  self:_RefreshToggleStates()
  self:_RefreshFilterLabel()
  self:_RefreshEmptyState()
  self._tableView:ReloadData()
end

function PvpCollectionListView:_OnClickCollectionItem(collectTid, index)
  PvpCollectionModel.Instance:SetSelectCollectionTid(collectTid)
  local initData = {
    showList = PvpCollectionListModel.Instance:GetShowList(),
    targetIndex = index
  }
  PvpCollectionController.Instance:OpenPvpCollectionMainView(initData)
end

function PvpCollectionListView:_OnClickBuyCore()
  BattlePassDataUtils.OpenBuyCore()
end

return PvpCollectionListView
