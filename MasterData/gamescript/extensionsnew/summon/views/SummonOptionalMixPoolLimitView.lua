local SummonOptionalMixPoolLimitView, Super = NewClass("SummonOptionalMixPoolLimitView", SummonOptionalLimitView)
SummonOptionalMixPoolLimitView.uiResCls = UI_Summon_Popup_OptionalMixPoolLimitResource

function SummonOptionalMixPoolLimitView:ctor(viewData)
  viewData = viewData or {}
  viewData.isCategorySelect = true
  Super.ctor(self, viewData)
  self._categoryTabList = {}
end

function SummonOptionalMixPoolLimitView:RegisterEvents()
  Super.RegisterEvents(self)
  self:_RefreshCategoryTabs()
end

function SummonOptionalMixPoolLimitView:_RefreshView()
  Super._RefreshView(self)
  self:_RefreshCategoryTabs()
end

function SummonOptionalMixPoolLimitView:_RefreshCategoryTabs()
  if not self.ui.Group_Pool or not self.ui.Item_MixPool then
    return
  end
  local itemGo = self.ui.Item_MixPool
  self:SetActive(itemGo, false)
  local selectNum = SummonCategorySelectDataUtils.GetSelectNum(self._poolTid)
  local model = SummonCategorySelectModel.Instance
  for slot = 1, selectNum do
    local tab = self._categoryTabList[slot]
    if not tab then
      local gameObj = self:Instantiate(itemGo, self.ui.Group_Pool.transform)
      self:SetActive(gameObj, true)
      tab = self:AddViewComponent(gameObj, SummonMixPoolCategoryTabComp, self._poolTid, slot, System.fn(self, self._OnClickCategoryTab))
      self._categoryTabList[slot] = tab
    else
      self:SetActive(tab.ui.uiNode, true)
    end
    tab:UpdateTab(model:GetDraftItemTid(slot), slot == self._slot)
  end
  for slot = selectNum + 1, #self._categoryTabList do
    local tab = self._categoryTabList[slot]
    if tab then
      self:SetActive(tab.ui.uiNode, false)
    end
  end
end

function SummonOptionalMixPoolLimitView:_OnClickCategoryTab(slot)
  if slot == self._slot then
    return
  end
  local selectedTid = SummonCategorySelectDataUtils.GetListItemTid(self:_GetSelectedItemTidList(), 1)
  if selectedTid then
    SummonCategorySelectController.Instance:OnSelectForSlot(self._slot, selectedTid)
  end
  self:SwitchCategorySlot(slot)
end

return SummonOptionalMixPoolLimitView
