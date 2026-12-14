local SummonPanel_CategorySelect = {}

function SummonPanel_CategorySelect:OnBind()
  self:BindEvent(EventMgr.Instance.OnChooseCategorySelectAwaker, System.fn(self, SummonPanel_CategorySelect._OnChooseCategorySelectAwaker))
end

function SummonPanel_CategorySelect:_OnChooseCategorySelectAwaker(summonId, _)
  if self._categorySelectPoolCfg and self._categorySelectPoolCfg.ID == summonId then
    SummonPanel_CategorySelect.RefreshPanel(self)
    self:_RefreshShow(self._categorySelectPoolCfg)
    self:_RefreshOnceSummonBtn()
    self:_RefreshBindVisible()
    if self._categorySelectComp then
      self._categorySelectComp:RefreshSelected()
    end
  end
end

function SummonPanel_CategorySelect:BeginPoolShow(_, poolCfg, poolData)
  self._categorySelectPoolCfg = poolCfg
  SummonPanel_CategorySelect.RefreshPanel(self)
end

function SummonPanel_CategorySelect:HideCategorySelectComp()
  if self._categorySelectComp then
    self:RemoveViewComponentOnce(self.ui.UI_Summon_Panel_SelectLimit, UICompSummonCategorySelect)
    self._categorySelectComp = nil
  end
  if not self._wishAwakerComp then
    self:SetActive(self.ui.UI_Summon_Panel_SelectLimit, false)
  end
end

function SummonPanel_CategorySelect:RefreshPanel()
  if not self._categorySelectPoolCfg or self._categorySelectPoolCfg.Type ~= CommonDefine.SummonPoolType.CategorySelect then
    SummonPanel_CategorySelect.HideCategorySelectComp(self)
    return
  end
  if not self._categorySelectComp then
    local comp = self:AddViewComponent(self.ui.UI_Summon_Panel_SelectLimit, UICompSummonCategorySelect, self._categorySelectPoolCfg)
    self._categorySelectComp = comp
  else
    self._categorySelectComp.poolCfg = self._categorySelectPoolCfg
    self._categorySelectComp:RefreshSelected()
  end
  self._categorySelectComp:Show()
end

function SummonPanel_CategorySelect:GetCategorySelectDesc(poolId, desc1)
  if SummonDataUtils.HasConfirmedSelection(poolId) then
    return desc1 or ""
  end
  return LT.Text("SummonType_17SummonDesc2")
end

function SummonPanel_CategorySelect:GetTypeDesc(poolId, showText)
  if SummonDataUtils.HasConfirmedSelection(poolId) then
    return showText
  end
  local selectNum = SummonCategorySelectDataUtils.GetSelectNum(poolId)
  return LT.Textf("SummonType_17SummonDesc1", selectNum)
end

return SummonPanel_CategorySelect
