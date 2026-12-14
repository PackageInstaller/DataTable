local SummonOptionalLimitView, Super = NewClass("SummonOptionalLimitView", BaseView)
SummonOptionalLimitView.uiResCls = UI_Summon_Popup_OptionalLimitResource

function SummonOptionalLimitView:ctor(viewData)
  Super.ctor(self)
  self._poolTid = viewData.poolTid
  self._confirmFunc = viewData.confirmFunc
  self._maxSelect = viewData.maxSelect or 1
  self._miniSelect = viewData.miniSelect or 1
  self._awakerItemTidList = viewData.awakerItemTidList or {}
  self._isCategorySelect = viewData.isCategorySelect == true
  self._slot = viewData.slot
  self._selectSet = {}
  if self._isCategorySelect and self._slot then
    local draftItemTid = SummonCategorySelectModel.Instance:GetDraftItemTid(self._slot)
    if draftItemTid then
      self._selectSet[draftItemTid] = true
    end
  end
end

function SummonOptionalLimitView:OnBuildView()
end

function SummonOptionalLimitView:RegisterNotifications()
end

function SummonOptionalLimitView:RegisterEvents()
  self:_RefreshTitle()
  if self.ui.UI_Common_Btn_Back1 then
    self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  end
  local confirmBtn = self.ui.Btn_Receive or self.ui.Btn_Confirm
  self._confirmBtn = confirmBtn
  self:AddButtonClickListener(confirmBtn, System.fn(self, self._OnClickConfirm))
  self:_RefreshConfirmBtn()
  self:BindEvent(EventMgr.Instance.OnChooseWishAwaker, System.fn(self, self._OnChooseWishAwaker))
  self:BindEvent(EventMgr.Instance.OnChooseCategorySelectAwaker, System.fn(self, self._OnChooseCategorySelectAwaker))
  self:BindEvent(EventMgr.Instance.OnCategorySelectDraftChanged, System.fn(self, self._OnCategoryDraftChanged))
end

function SummonOptionalLimitView:OnEnterView()
  Super.OnEnterView(self)
  self:_RefreshView()
end

function SummonOptionalLimitView:OnExitView()
  Super.OnExitView(self)
end

function SummonOptionalLimitView:_OnCategoryDraftChanged(poolId)
  if not self._isCategorySelect or poolId ~= self._poolTid then
    return
  end
  self:_RefreshView()
end

function SummonOptionalLimitView:_OnChooseWishAwaker()
  self:Close()
end

function SummonOptionalLimitView:_OnChooseCategorySelectAwaker()
  if self._isCategorySelect then
    self:Close()
  end
end

function SummonOptionalLimitView:_OnClickConfirm()
  if self._isCategorySelect then
    if self:_GetSelectedCount() < self._maxSelect then
      return
    end
    self:_ConfirmCategorySelection()
    return
  end
  local count = self:_GetSelectedCount()
  if count < self._maxSelect then
    return
  end
  local tipsTypeTid = "SummonType_14SelectConfirm"
  local tipsTypeCfg = DT.TipsType[tipsTypeTid]
  if not tipsTypeCfg then
    self:_DoConfirm()
    return
  end
  local nameList = self:_GetSelectedAwakerNamesList()
  local desc = LT.Textf(tipsTypeCfg.Desc, table.unpack(nameList))
  Alert.Show(tipsTypeTid, nil, System.fn(self, self._DoConfirm), nil, desc)
end

function SummonOptionalLimitView:_DoConfirm()
  local list = self:_GetSelectedItemTidList()
  if self._confirmFunc then
    self._confirmFunc(list)
  end
end

function SummonOptionalLimitView:_ConfirmCategorySelection()
  local list = self:_GetSelectedItemTidList()
  if self._confirmFunc then
    self._confirmFunc(list)
  end
  if self:_IsCategoryDraftFull() then
    self:Close()
    return
  end
  local nextSlot = SummonCategorySelectModel.Instance:GetFirstEmptySlot()
  if nextSlot then
    self:SwitchCategorySlot(nextSlot)
  end
end

function SummonOptionalLimitView:_IsCategoryDraftFull()
  local selectNum = SummonCategorySelectDataUtils.GetSelectNum(self._poolTid)
  return selectNum <= SummonCategorySelectModel.Instance:GetDraftSelectedCount() and selectNum > 0
end

function SummonOptionalLimitView:_GetConfirmBtnText()
  if self._isCategorySelect then
    if self:_IsCategoryDraftFull() then
      return LT.Text("SummonType_17FinishSelect")
    end
    return "下一步"
  end
  return "完成选择"
end

function SummonOptionalLimitView:_GetConfirmBtnType()
  if self:_GetSelectedCount() >= self._maxSelect then
    return CommonDefine.BtnType.High
  end
  return CommonDefine.BtnType.Unclickable
end

function SummonOptionalLimitView:_SortAwakerItemTidList()
  if self._isCategorySelect then
    local draftSlotMap = SummonCategorySelectModel.Instance:CopyDraftSlotMap()
    self._awakerItemTidList = SummonCategorySelectDataUtils.SortCategoryItemList(self._poolTid, self._slot, draftSlotMap, self._awakerItemTidList)
    return self._awakerItemTidList
  end
  table.sort(self._awakerItemTidList, function(a, b)
    local awakerTidA = ItemDataUtils.GetAwakerTidByItemTid(a)
    local awakerTidB = ItemDataUtils.GetAwakerTidByItemTid(b)
    local awakerCfgA = DT.AwakerConfig[awakerTidA]
    local awakerCfgB = DT.AwakerConfig[awakerTidB]
    local fullA = ItemDataUtils.IsAwakerChipOverFlow(a) and 1 or 0
    local fullB = ItemDataUtils.IsAwakerChipOverFlow(b) and 1 or 0
    if fullA ~= fullB then
      return fullA < fullB
    end
    local ownedWeightA = AwakerDataUtils.HasOwnedAwaker(awakerTidA) and 0 or 1
    local ownedWeightB = AwakerDataUtils.HasOwnedAwaker(awakerTidB) and 0 or 1
    if ownedWeightA ~= ownedWeightB then
      return ownedWeightA > ownedWeightB
    end
    local qualitSortWeightA = CommonDefine.QualitySortID[awakerCfgA.Quality]
    local qualitSortWeightB = CommonDefine.QualitySortID[awakerCfgB.Quality]
    if qualitSortWeightA ~= qualitSortWeightB then
      return qualitSortWeightA > qualitSortWeightB
    end
    local schoolTypeA = AwakerCfgUtils.GetAwakerSchoolType(awakerTidA)
    local schoolTypeB = AwakerCfgUtils.GetAwakerSchoolType(awakerTidB)
    local schoolTypeWeightA = CommonDefine.ShoolTypeSortWeight[schoolTypeA]
    local schoolTypeWeightB = CommonDefine.ShoolTypeSortWeight[schoolTypeB]
    if schoolTypeWeightA ~= schoolTypeWeightB then
      return schoolTypeWeightA > schoolTypeWeightB
    end
    local potencyLevelA = AwakerDataUtils.GetAwakerPotencyLevel(awakerTidA)
    local potencyLevelB = AwakerDataUtils.GetAwakerPotencyLevel(awakerTidB)
    if potencyLevelA ~= potencyLevelB then
      return potencyLevelA > potencyLevelB
    end
    return (awakerCfgA.BaseSortID or 0) < (awakerCfgB.BaseSortID or 0)
  end)
  return self._awakerItemTidList
end

function SummonOptionalLimitView:_IsSelected(itemTid)
  return self._selectSet[itemTid] == true
end

function SummonOptionalLimitView:_GetSelectedCount()
  local n = 0
  for _ in pairs(self._selectSet) do
    n = n + 1
  end
  return n
end

function SummonOptionalLimitView:_GetSelectedItemTidList()
  local list = {}
  for _, itemTid in ipairs(self._awakerItemTidList) do
    if self:_IsSelected(itemTid) then
      list[#list + 1] = itemTid
    end
  end
  return list
end

function SummonOptionalLimitView:_GetSelectedAwakerNamesList()
  local list = self:_GetSelectedItemTidList()
  local names = {}
  for _, itemTid in ipairs(list) do
    local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(itemTid)
    names[#names + 1] = LT.Text(AwakerCfgUtils.GetCfgField("Name", awakerTid))
  end
  return names
end

function SummonOptionalLimitView:_IsConflictItem(itemTid)
  if not self._isCategorySelect then
    return false
  end
  local draftSlotMap = SummonCategorySelectModel.Instance:CopyDraftSlotMap()
  return SummonCategorySelectDataUtils.GetConflictSlot(self._poolTid, itemTid, draftSlotMap, self._slot) ~= nil
end

function SummonOptionalLimitView:_SaveCurrentSlotDraft()
  if not self._isCategorySelect or not self._slot then
    return
  end
  local itemTid = SummonCategorySelectDataUtils.GetListItemTid(self:_GetSelectedItemTidList(), 1)
  if itemTid then
    SummonCategorySelectController.Instance:OnSelectForSlot(self._slot, itemTid)
    return
  end
  SummonCategorySelectModel.Instance:ClearSlot(self._slot)
end

function SummonOptionalLimitView:_SyncCategorySlotDraft(itemTid)
  if not (self._isCategorySelect and self._slot) or not itemTid then
    return
  end
  SummonCategorySelectController.Instance:OnSelectForSlot(self._slot, itemTid)
end

function SummonOptionalLimitView:Close(...)
  if self._isCategorySelect then
    self:_SaveCurrentSlotDraft()
  end
  Super.Close(self, ...)
end

function SummonOptionalLimitView:_OnClickAwakerItem(itemTid)
  if self._isCategorySelect and self:_IsConflictItem(itemTid) then
    local draftSlotMap = SummonCategorySelectModel.Instance:CopyDraftSlotMap()
    local tips = SummonCategorySelectDataUtils.GetConflictTips(self._poolTid, itemTid, draftSlotMap, self._slot)
    if tips then
      Alert.ShowStr(tips)
    end
    return
  end
  if self._selectSet[itemTid] then
    self._selectSet[itemTid] = nil
    if self._isCategorySelect then
      SummonCategorySelectModel.Instance:ClearSlot(self._slot)
    end
    self:_RefreshView()
    return
  end
  if self:_GetSelectedCount() >= self._maxSelect then
    if self._isCategorySelect then
      self._selectSet = {}
      self._selectSet[itemTid] = true
      self:_SyncCategorySlotDraft(itemTid)
      self:_RefreshView()
      return
    end
    Alert.Show("SummonType_14SelectLimitTips")
    return
  end
  self._selectSet[itemTid] = true
  if self._isCategorySelect then
    self:_SyncCategorySlotDraft(itemTid)
  end
  self:_RefreshView()
end

function SummonOptionalLimitView:_RefreshConfirmBtn()
  if not self._confirmBtn then
    return
  end
  self:SetButtonState(self._confirmBtn, self:_GetConfirmBtnType())
  self:SetButtonText(self._confirmBtn, self:_GetConfirmBtnText())
end

function SummonOptionalLimitView:_RefreshTitle()
  if not self.ui.Text_Title then
    return
  end
  if self._isCategorySelect then
    self:SetText(self.ui.Text_Title, LT.Textf("SummonType_17SelectTitle", SummonCategorySelectDataUtils.GetSelectTypeText(self._poolTid, self._slot)))
    return
  end
  local wishSelectNum = SummonDataUtils.GetWishAwakerSelectNum(self._poolTid)
  self:SetText(self.ui.Text_Title, LT.Textf("SummonType_14SelectTitle", wishSelectNum))
end

function SummonOptionalLimitView:_ReloadCategoryList()
  if not self._isCategorySelect then
    return
  end
  local poolId = self._poolTid
  local draftSlotMap = SummonCategorySelectModel.Instance:CopyDraftSlotMap()
  local itemTidList = SummonCategorySelectDataUtils.GetCategoryItemTidList(poolId, self._slot)
  self._awakerItemTidList = SummonCategorySelectDataUtils.SortCategoryItemList(poolId, self._slot, draftSlotMap, itemTidList)
  self._selectSet = {}
  local draftItemTid = SummonCategorySelectModel.Instance:GetDraftItemTid(self._slot)
  if draftItemTid then
    self._selectSet[draftItemTid] = true
  end
end

function SummonOptionalLimitView:SwitchCategorySlot(slot)
  if not self._isCategorySelect or not slot then
    return
  end
  self._slot = slot
  SummonCategorySelectModel.Instance:SetActiveSlot(slot)
  self:_ReloadCategoryList()
  self:_RefreshTitle()
  self:_RefreshView()
end

function SummonOptionalLimitView:_RefreshView()
  self:_SortAwakerItemTidList()
  if not self._awakerTableView then
    local owner = self.ui.ScrollView
    local baseGameObj = self.ui.UI_Summon_Item_OptionalLimit or owner.transform and owner.transform:Find("Viewport/Content") and owner.transform:Find("Viewport/Content").childCount > 0 and owner.transform:Find("Viewport/Content"):GetChild(0).gameObject or nil
    if not baseGameObj then
      return
    end
    local itemRt = baseGameObj:GetComponent(typeof(CS.UnityEngine.RectTransform))
    local itemW = itemRt and itemRt.sizeDelta.x or 120
    local itemH = itemRt and itemRt.sizeDelta.y or 150
    local selfRef = self
    self._awakerTableView = self:CreateTableview(owner, function()
      return #self._awakerItemTidList
    end, function(view, index)
      local cell = view:DequeueCell()
      cell = cell or view:AddChild(baseGameObj)
      local itemTid = self._awakerItemTidList[index]
      local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(itemTid)
      local awakerData = AwakerDataUtils.GetAwakerData(awakerTid)
      local itemData = {
        itemTid = itemTid,
        awakerTid = awakerTid,
        awakerData = awakerData,
        clickFunc = function()
          selfRef:_OnClickAwakerItem(itemTid)
        end,
        selectBgFunc = function()
          return selfRef:_IsSelected(itemTid)
        end,
        conflictTipsFunc = function()
          if not selfRef._isCategorySelect then
            return nil
          end
          local draftSlotMap = SummonCategorySelectModel.Instance:CopyDraftSlotMap()
          return SummonCategorySelectDataUtils.GetConflictTips(selfRef._poolTid, itemTid, draftSlotMap, selfRef._slot)
        end
      }
      selfRef:AddViewComponentOnce(cell.gameObject, SummonChoiceAwakerItem, itemData)
      return cell
    end, function(_, _)
      return itemW, itemH
    end)
  end
  self._awakerTableView:ReloadData()
  if self._isCategorySelect then
    local model = SummonCategorySelectModel.Instance
    local selectNum = SummonCategorySelectDataUtils.GetSelectNum(self._poolTid)
    self:SetButtonState(self.ui.Btn_Receive or self.ui.Btn_Confirm, self:_GetConfirmBtnType())
    self:SetText(self.ui.Text_Count, LT.Textf("SummonType_17SelectionProgress", model:GetDraftSelectedCount(), selectNum))
    return
  end
  local selectCount = self:_GetSelectedCount()
  if selectCount >= self._miniSelect and selectCount <= self._maxSelect then
    self:SetButtonState(self.ui.Btn_Receive or self.ui.Btn_Confirm, CommonDefine.BtnType.High)
  else
    self:SetButtonState(self.ui.Btn_Receive or self.ui.Btn_Confirm, CommonDefine.BtnType.Unclickable)
  end
  self:SetText(self.ui.Text_Count, LT.Textf("SummonOptionCountDesc", selectCount, self._maxSelect))
end

return SummonOptionalLimitView
