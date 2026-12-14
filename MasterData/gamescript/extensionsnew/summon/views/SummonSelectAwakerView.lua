local SummonSelectAwakerView, Super = NewClass("SummonSelectAwakerView", BaseView)
SummonSelectAwakerView.uiResCls = UI_Bag_Obtain_Awaken_TipsResource

function SummonSelectAwakerView:ctor(viewData)
  Super.ctor(self)
  self._confirmFunc = viewData.confirmFunc
  self._selectItemTid = viewData.selectItemTid
  self._poolTid = viewData.poolTid
end

function SummonSelectAwakerView:OnBuildView()
end

function SummonSelectAwakerView:RegisterNotifications()
end

function SummonSelectAwakerView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Btn_Back1, System.fn(self, self.Close))
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self._OnClickCancel))
  self:AddButtonClickListener(self.ui.Btn_Confirm, System.fn(self, self._OnClickConfirm))
end

function SummonSelectAwakerView:OnEnterView()
  Super.OnEnterView(self)
  self:_UpdateViewData()
  self:_RefreshView()
end

function SummonSelectAwakerView:OnExitView()
  Super.OnExitView(self)
end

function SummonSelectAwakerView:_OnClickCancel()
  local awakerTid = DT.Item[self._selectItemTid].SpParam[1]
  
  local function panelOpenFunc()
    local awakerBasePanelData = {}
    awakerBasePanelData.jumpPage = CommonDefine.AwakerPage.Detail
    awakerBasePanelData.specialAwakerList = {
      AwakerDataUtils.GetAwakerData(awakerTid)
    }
    UIManager.Instance:Reopen(Urls.AwakerBasePanel, awakerBasePanelData)
  end
  
  FuncJumpManager.JumpToFuncPanel(nil, panelOpenFunc)
end

function SummonSelectAwakerView:_OnClickConfirm()
  if self._confirmFunc then
    self._confirmFunc(self._selectItemTid)
  end
  self:Close()
end

function SummonSelectAwakerView:_UpdateViewData()
  self._awakerItemTidList = self:_GetAwakerItemTidList()
  if self._selectItemTid then
    if not table.contains(self._awakerItemTidList, self._selectItemTid) then
      self._selectItemTid = self._awakerItemTidList[1]
    end
  else
    self._selectItemTid = self._awakerItemTidList[1]
  end
end

function SummonSelectAwakerView:_GetAwakerItemTidList()
  local rst = DropCfgUtils.GetOneDropAwakerItemTidList(self._poolTid)
  table.sort(rst, function(a, b)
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
    return awakerCfgA.BaseSortID < awakerCfgB.BaseSortID
  end)
  return rst
end

function SummonSelectAwakerView:_SetSelectItemTid(itemTid)
  self._selectItemTid = itemTid
end

function SummonSelectAwakerView:_RefreshView()
  self:SetText(self.ui.Text_C_Title, LT.Text("Formation_SelectRole_Title_String"))
  local selfRef = self
  self._awakerTableView = self:CreateTableview(self.ui.ScrollView, function()
    return #selfRef._awakerItemTidList
  end, function(view, index)
    local cell = view:DequeueCell()
    cell = cell or view:AddChild(self.ui.UI_Awaker_Item_List)
    local itemTid = selfRef._awakerItemTidList[index]
    local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(itemTid)
    local awakerCfg = DT.AwakerConfig[awakerTid]
    local awakerData = AwakerDataUtils.GetAwakerData(awakerTid)
    
    local function showTextFunc()
      return LT.Text(awakerCfg.Name)
    end
    
    local function selectBgFunc()
      return selfRef._selectItemTid == itemTid
    end
    
    local function fullAwakenFunc()
      return ItemDataUtils.IsAwakerChipOverFlow(itemTid)
    end
    
    local function clickFunc()
      selfRef:_SetSelectItemTid(itemTid)
      if selfRef._awakerTableView then
        selfRef._awakerTableView:ReloadData()
      end
    end
    
    local function getWrongTextFunc()
      if fullAwakenFunc() then
        return ""
      end
      return LT.Text("SummonSelectAwakerOwnedLabel")
    end
    
    local function wrongBgFunc()
      if fullAwakenFunc() then
        return true
      end
      return AwakerDataUtils.HasOwnedAwaker(awakerTid)
    end
    
    local function showPotencyInfoFunc()
      return AwakerDataUtils.HasOwnedAwaker(awakerTid)
    end
    
    local itemData = {
      clickFunc = clickFunc,
      awakerData = awakerData,
      selectBgFunc = selectBgFunc,
      fullAwakenFunc = fullAwakenFunc,
      showTextFunc = showTextFunc,
      getWrongTextFunc = getWrongTextFunc,
      showPotencyInfoFunc = showPotencyInfoFunc,
      wrongBgFunc = wrongBgFunc
    }
    selfRef:AddViewComponentOnce(cell.gameObject, CompPublicAwakerListItem, itemData)
    return cell
  end, function(_, _)
    return 160, 200
  end)
  self._awakerTableView:ReloadData()
end

return SummonSelectAwakerView
