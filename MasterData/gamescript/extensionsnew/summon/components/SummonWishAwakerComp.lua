local SummonWishAwakerComp, Super = NewViewComponent("SummonWishAwakerComp")
SummonWishAwakerComp.uiResCls = UI_Summon_Panel_SelectLimitResource

function SummonWishAwakerComp:ctor(uiNode, view, poolCfg)
  Super.ctor(self, uiNode, view)
  self.ui = SummonWishAwakerComp.uiResCls(uiNode)
  self._awakerItemList = {}
  self._poolCfg = poolCfg
end

function SummonWishAwakerComp:OnEnterComponent()
  self:AddButtonClickListener(self.ui.Btn_Choose, System.fn(self, self._OnClickChoose))
  self:SetButtonState(self.ui.Btn_Choose, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Choose, LT.Text("SummonSelectAwakeBtnTips"))
  self:_RefreshView()
end

function SummonWishAwakerComp:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonWishAwakerComp:Show()
  self.ui.uiNode:SetActive(true)
end

function SummonWishAwakerComp:Hide()
  self.ui.uiNode:SetActive(false)
end

function SummonWishAwakerComp:Refresh()
  self:_RefreshView()
end

function SummonWishAwakerComp:_RefreshView()
  local isChoosed = self:_IsChoosedAwaker()
  self.ui.Btn_Choose:SetActive(not isChoosed)
  if self.ui.Group_SelectedAwaker then
    self.ui.Group_SelectedAwaker:SetActive(isChoosed)
  end
  self:_RefreshDesc()
  self:_RefreshSelectedAwakerList()
end

function SummonWishAwakerComp:_RefreshDesc()
  if self.ui.Group_SelectTip then
    self.ui.Group_SelectTip:SetActive(true)
  end
  if self.ui.Group_SelectedAwaker then
    self.ui.Group_SelectedAwaker:SetActive(true)
  end
  if self.ui.Group_Title then
    self.ui.Group_Title:SetActive(self:_IsChoosedAwaker())
  end
  local selectNum = SummonDataUtils.GetWishAwakerSelectNum(self._poolCfg and self._poolCfg.ID)
  if not self:_IsChoosedAwaker() then
    self:SetText(self.ui.Text_SelectAwake, LT.Textf("SummonType_14SelectTips", selectNum))
  else
    self:SetText(self.ui.Text_SelectAwake, LT.Textf("SummonType_14SelectUpTips", selectNum))
  end
end

function SummonWishAwakerComp:_RefreshSelectedAwakerList()
  local function hideAllSlotItem()
    for i = 1, #self._awakerItemList do
      local item = self._awakerItemList[i]
      
      if item and item.ui then
        item.ui.uiNode:SetActive(false)
      end
    end
  end
  
  local id2SummonData = SummonDataUtils.GetId2SummonData(self._poolCfg and self._poolCfg.ID)
  if not id2SummonData then
    if self.ui.Group_SelectedAwaker then
      self.ui.Group_SelectedAwaker:SetActive(false)
    end
    hideAllSlotItem()
    return
  end
  if self.ui.Group_SelectedAwaker then
    self.ui.Group_SelectedAwaker:SetActive(true)
  end
  self.ui.UI_Summon_Item_SelectLimit:SetActive(false)
  local list = self:_GetSortedSelectedAwakerItemTidList(id2SummonData)
  local itemGo = self.ui.UI_Summon_Item_SelectLimit
  for i = 1, #list do
    local itemTid = list[i]
    local item = self._awakerItemList[i]
    if not item then
      local gameObj = self:Instantiate(itemGo, itemGo.transform.parent)
      gameObj:SetActive(true)
      item = self:AddViewComponent(gameObj, SummonSelectLimitItemComp, itemTid)
      self._awakerItemList[i] = item
    else
      item.ui.uiNode:SetActive(true)
      item:UpdateItemTid(itemTid)
    end
  end
  for i = #list + 1, #self._awakerItemList do
    local item = self._awakerItemList[i]
    if item and item.ui then
      item.ui.uiNode:SetActive(false)
    end
  end
end

function SummonWishAwakerComp:_GetSortedSelectedAwakerItemTidList(id2SummonData)
  if not id2SummonData or type(id2SummonData) ~= "table" then
    return {}
  end
  if not id2SummonData.selectedAwakerTidMap then
    return {}
  end
  local list = {}
  for itemTid, _ in pairs(id2SummonData.selectedAwakerTidMap) do
    if itemTid and (DT.Item[itemTid] or {}).BaseSortID then
      list[#list + 1] = itemTid
    end
  end
  table.sort(list, function(a, b)
    local sortA = DT.Item[a] and DT.Item[a].BaseSortID or 0
    local sortB = DT.Item[b] and DT.Item[b].BaseSortID or 0
    return sortA < sortB
  end)
  return list
end

function SummonWishAwakerComp:_IsChoosedAwaker()
  local id2SummonData = SummonDataUtils.GetId2SummonData(self._poolCfg and self._poolCfg.ID)
  return id2SummonData and table.next(id2SummonData) ~= nil
end

function SummonWishAwakerComp:_OnClickChoose()
  local awakerItemTidList = SummonDataUtils.GetWishAwakerChoiceItemTidList(self._poolCfg and self._poolCfg.ID)
  local selectNum = SummonDataUtils.GetWishAwakerSelectNum(self._poolCfg and self._poolCfg.ID)
  local selfRef = self
  local viewData = {
    poolTid = self._poolCfg and self._poolCfg.ID,
    awakerItemTidList = awakerItemTidList,
    maxSelect = selectNum,
    miniSelect = selectNum,
    confirmFunc = function(itemTidList)
      selfRef:_ChooseMultiAwakerTargets(self._poolCfg and self._poolCfg.ID, itemTidList)
    end
  }
  UIManager.Instance:Reopen(Urls.SummonSelectLimitPanel, viewData)
end

function SummonWishAwakerComp:_ChooseMultiAwakerTargets(summonId, awakerTidList)
  SummonDataUtils.ReqChooseMultiAwakerTargets(summonId, awakerTidList, function()
    Logger.Info("SummonWishAwakerComp:ChooseMultiAwakerTargets Success")
  end)
end

return SummonWishAwakerComp
