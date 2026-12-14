local UICompSummonCategorySelect, Super = NewViewComponent("UICompSummonCategorySelect")
UICompSummonCategorySelect.uiResCls = UI_Summon_Panel_SelectLimitResource
local GROUP_AWAKER_SCALE = 0.9

function UICompSummonCategorySelect:ctor(uiNode, view, poolCfg)
  Super.ctor(self, uiNode, view)
  self.ui = UICompSummonCategorySelect.uiResCls(uiNode)
  self._awakerItemList = {}
  self.poolCfg = poolCfg
end

function UICompSummonCategorySelect:OnEnterComponent()
  if self.ui.Group_Awaker then
    CS.Framework.TransformUtil.SetLocalScale(self.ui.Group_Awaker.transform, GROUP_AWAKER_SCALE, GROUP_AWAKER_SCALE, GROUP_AWAKER_SCALE)
  end
  self:AddButtonClickListener(self.ui.Btn_Choose, System.fn(self, self._OnClickChoose))
  self:SetButtonText(self.ui.Btn_Choose, LT.Text("SummonSelectAwakeBtnTips"))
  self:SetButtonState(self.ui.Btn_Choose, CommonDefine.BtnType.High)
  self:RegisterLocalNotify(NotifyId.OnSummonPoolListChanged, self._OnSummonDataChanged, self)
  self:RefreshAll()
end

function UICompSummonCategorySelect:OnExitComponent()
  Super.OnExitComponent(self)
end

function UICompSummonCategorySelect:_OnSummonDataChanged()
  self:_RefreshSelectedAwakerBySlot(self.poolCfg and self.poolCfg.ID)
end

function UICompSummonCategorySelect:RefreshAll()
  local isChoosed = self:IsChoosedAwaker()
  self:SetActive(self.ui.Btn_Choose, not isChoosed)
  self:SetButtonState(self.ui.Btn_Choose, CommonDefine.BtnType.High)
  self:SetButtonText(self.ui.Btn_Choose, LT.Text("SummonSelectAwakeBtnTips"))
  if self.ui.Group_SelectedAwaker then
    self:SetActive(self.ui.Group_SelectedAwaker, isChoosed)
  end
  self:BindDesc()
  self:_RefreshSelectedAwakerBySlot(self.poolCfg and self.poolCfg.ID)
end

function UICompSummonCategorySelect:BindDesc()
  if self.ui.Group_SelectTip then
    self:SetActive(self.ui.Group_SelectTip, not self:IsChoosedAwaker())
  end
  if not self.ui.Text_SelectAwake then
    return
  end
  local selectNum = SummonCategorySelectDataUtils.GetSelectNum(self.poolCfg and self.poolCfg.ID)
  if not self:IsChoosedAwaker() then
    self:SetText(self.ui.Text_SelectAwake, LT.Textf("SummonType_17SelectTips", selectNum))
  else
    self:SetText(self.ui.Text_SelectAwake, "")
  end
  if self.ui.Group_Title then
    self:SetActive(self.ui.Group_Title, self:IsChoosedAwaker())
  end
  if self.ui.Text_C_Title then
    self:SetText(self.ui.Text_C_Title, LT.Text("SummonType_17SelectedDesc"))
  end
end

function UICompSummonCategorySelect:_RefreshSelectedAwakerBySlot(poolId)
  if not poolId or not self:IsChoosedAwaker() then
    self:SetActive(self.ui.Group_SelectedAwaker, false)
    return
  end
  self:SetActive(self.ui.Group_SelectedAwaker, true)
  self:SetActive(self.ui.UI_Summon_Item_SelectLimit, false)
  local itemGo = self.ui.UI_Summon_Item_SelectLimit
  local selectNum = SummonCategorySelectDataUtils.GetSelectNum(poolId)
  for slot = 1, selectNum do
    local itemTid = SummonCategorySelectDataUtils.GetConfirmedSlotItemTid(poolId, slot)
    local item = self._awakerItemList[slot]
    if not item then
      local gameObj = self:Instantiate(itemGo, itemGo.transform.parent)
      self:SetActive(gameObj, true)
      item = self:AddViewComponent(gameObj, SummonSelectLimitItemComp, itemTid, true)
      self._awakerItemList[slot] = item
    else
      self:SetActive(item.ui.uiNode, true)
      item:UpdateItemTid(itemTid)
    end
  end
  for slot = selectNum + 1, #self._awakerItemList do
    local item = self._awakerItemList[slot]
    if item and item.ui then
      self:SetActive(item.ui.uiNode, false)
    end
  end
end

function UICompSummonCategorySelect:Show()
  self:SetActive(self.ui.uiNode, true)
  self:RefreshAll()
end

function UICompSummonCategorySelect:Hide()
  self:SetActive(self.ui.uiNode, false)
end

function UICompSummonCategorySelect:_OnClickChoose()
  SummonCategorySelectController.Instance:OnOpenSelectPopup(self.poolCfg and self.poolCfg.ID)
end

function UICompSummonCategorySelect:IsChoosedAwaker()
  return SummonDataUtils.HasConfirmedSelection(self.poolCfg and self.poolCfg.ID)
end

function UICompSummonCategorySelect:RefreshSelected()
  self:_RefreshSelectedAwakerBySlot(self.poolCfg and self.poolCfg.ID)
end

return UICompSummonCategorySelect
