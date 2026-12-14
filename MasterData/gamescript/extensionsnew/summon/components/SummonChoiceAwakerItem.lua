local SummonChoiceAwakerItem, Super = NewViewComponent("SummonChoiceAwakerItem")

function SummonChoiceAwakerItem:ctor(obj, view, itemData)
  Super.ctor(self, obj, view)
  self.ui = UI_Summon_Item_OptionalLimitResource(obj)
  self._itemData = itemData
  self._itemTid = itemData.itemTid
  self._awakerTid = itemData.awakerTid
  self._awakerData = itemData.awakerData
end

function SummonChoiceAwakerItem:RegisterEvents()
  if self.ui.Btn_Click then
    self:SetLongPressButtonIntervalTime(self.ui.Btn_Click, 0.3)
    self:AddLongPressButtonListener(self.ui.Btn_Click, System.fn(self, self._OnLongPress))
    self:AddShortPressButtonListener(self.ui.Btn_Click, System.fn(self, self._OnClick))
  end
end

function SummonChoiceAwakerItem:OnEnterComponent()
  self:_RefreshText()
  self:_RefreshImage()
  self:_RefreshVisible()
  self:_RefreshPotency()
end

function SummonChoiceAwakerItem:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonChoiceAwakerItem:_RefreshText()
  local awakerCfg = DT.AwakerConfig[self._awakerTid]
  if self.ui.Text_Name then
    self:SetText(self.ui.Text_Name, LT.Text(awakerCfg.Name))
  end
  if self.ui.Text_C_Full then
    self:SetText(self.ui.Text_C_Full, LT.Text("MaxPotencyAwakerShopTips"))
  end
end

function SummonChoiceAwakerItem:_RefreshImage()
  local awakerCfg = DT.AwakerConfig[self._awakerTid]
  local icon = AwakerDataUtils.GetAwakerBust(self._awakerTid, 0)
  local quality = AwakerDataUtils.GetAwakerQualityColor(self._awakerTid)
  local schoolIcon = awakerCfg.School and AwakerDataUtils.GetSchoolIcon(awakerCfg.School) or ""
  if self.ui.Image_Awaker then
    self:SetImage(self.ui.Image_Awaker, icon)
  end
  if self.ui.Image_Quality then
    self:SetImage(self.ui.Image_Quality, quality)
  end
  if self.ui.Image_Career then
    self:SetImage(self.ui.Image_Career, schoolIcon)
  end
end

function SummonChoiceAwakerItem:_RefreshVisible()
  local maxPotency = ItemDataUtils.IsAwakerChipOverFlow(self._itemTid)
  local isOwned = AwakerDataUtils.HasOwnedAwaker(self._awakerTid)
  local conflictTips = self:_GetConflictTips()
  if self.ui.Image_Icon then
    self.ui.Image_Icon:SetActive(false)
  end
  if self.ui.Image_Awaker then
    self.ui.Image_Awaker:SetActive(true)
  end
  if self.ui.Image_Career then
    self.ui.Image_Career:SetActive(true)
  end
  if self.ui.Image_Full then
    self.ui.Image_Full:SetActive(maxPotency)
  end
  if self.ui.Image_Have then
    self.ui.Image_Have:SetActive(not conflictTips and not maxPotency and isOwned)
  end
  if self.ui.Image_Conflict then
    self.ui.Image_Conflict:SetActive(nil ~= conflictTips)
  end
  if self.ui.Text_Conflict then
    self:SetText(self.ui.Text_Conflict, conflictTips or "")
  end
  if self.ui.Image_Selected then
    self:SetActive(self.ui.Image_Selected, self:_IsSelected())
  end
  if self.ui.UI_Common_Item_Potency then
    self.ui.UI_Common_Item_Potency:SetActive(isOwned)
  end
  if self.ui.Image_Mask then
    self.ui.Image_Mask:SetActive(isOwned)
  end
end

function SummonChoiceAwakerItem:_RefreshPotency()
  if not self.ui.UI_Common_Item_Potency then
    return
  end
  local awakerData = self._awakerData or AwakerDataUtils.GetAwakerData(self._awakerTid)
  if not awakerData then
    return
  end
  self:AddViewComponentOnce(self.ui.UI_Common_Item_Potency, CompAwakerPotencyItem, {
    awakerTid = self._awakerTid,
    potency = awakerData.potency
  })
end

function SummonChoiceAwakerItem:_OnLongPress()
  SummonUiUtils.ShowAwakerDetailByItemTid(self._itemTid)
end

function SummonChoiceAwakerItem:_OnClick()
  if self._itemData.clickFunc then
    self._itemData.clickFunc()
  end
end

function SummonChoiceAwakerItem:_IsSelected()
  return self._itemData.selectBgFunc ~= nil and self._itemData.selectBgFunc() == true
end

function SummonChoiceAwakerItem:_GetConflictTips()
  if self:_IsSelected() then
    return nil
  end
  local tips = self._itemData.conflictTipsFunc and self._itemData.conflictTipsFunc()
  if not tips or "" == tips then
    return nil
  end
  return tips
end

return SummonChoiceAwakerItem
