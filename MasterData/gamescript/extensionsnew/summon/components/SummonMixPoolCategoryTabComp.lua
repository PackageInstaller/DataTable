local SummonMixPoolCategoryTabComp, Super = NewViewComponent("SummonMixPoolCategoryTabComp")
SummonMixPoolCategoryTabComp.uiResCls = UI_Summon_Item_MixPoolResource

function SummonMixPoolCategoryTabComp:ctor(uiNode, view, poolId, slot, clickFunc)
  Super.ctor(self, uiNode, view)
  self.ui = SummonMixPoolCategoryTabComp.uiResCls(uiNode)
  self._poolId = poolId
  self._slot = slot
  self._clickFunc = clickFunc
  self._itemTid = nil
  self._isSelected = false
end

function SummonMixPoolCategoryTabComp:OnEnterComponent()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnClick))
  if self.ui.Com_RedDot then
    self:SetActive(self.ui.Com_RedDot, false)
  end
  if self.ui.UI_Common_Item_Hint then
    self:SetActive(self.ui.UI_Common_Item_Hint, false)
  end
  self:_RefreshTab()
end

function SummonMixPoolCategoryTabComp:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonMixPoolCategoryTabComp:_OnClick()
  if self._clickFunc then
    self._clickFunc(self._slot)
  end
end

function SummonMixPoolCategoryTabComp:_SafeSetImage(imageGo, path)
  if not imageGo then
    return
  end
  if not SummonCategorySelectDataUtils.IsValidImagePath(path) then
    self:SetActive(imageGo, false)
    return
  end
  self:SetActive(imageGo, true)
  self:SetImage(imageGo, path)
end

function SummonMixPoolCategoryTabComp:_RefreshTab()
  if self.ui.Image_Select then
    self:SetActive(self.ui.Image_Select, self._isSelected)
  end
  if self.ui.Image_PoolSuffix then
    self:SetActive(self.ui.Image_PoolSuffix, false)
  end
  local hasAwaker = self._itemTid ~= nil
  if self.ui.Group_Awaker then
    self:SetActive(self.ui.Group_Awaker, false)
  end
  if self.ui.Group_Weapon then
    self:SetActive(self.ui.Group_Weapon, false)
  end
  if self.ui.Group_Pool then
    self:SetActive(self.ui.Group_Pool, true)
  end
  if self.ui.Group_Got then
    self:SetActive(self.ui.Group_Got, hasAwaker)
  end
  local iconPath = SummonCategorySelectDataUtils.GetSelectTypeIcon(self._poolId, self._slot)
  self:_SafeSetImage(self.ui.Image_Pool, iconPath)
end

function SummonMixPoolCategoryTabComp:UpdateTab(itemTid, isSelected)
  self._itemTid = itemTid
  self._isSelected = true == isSelected
  if self.ui then
    self:_RefreshTab()
  end
end

return SummonMixPoolCategoryTabComp
