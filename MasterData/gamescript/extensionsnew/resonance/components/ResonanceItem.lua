local ResonanceItem, Super = NewViewComponent("ResonanceItem")

function ResonanceItem:ctor(uiNode, view, resonanceConfig, showClick)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Chaper_Item_Level_VibesResource(uiNode)
  self._resonanceConfig = resonanceConfig
  self._showClick = showClick
end

function ResonanceItem:OnEnterComponent()
  self:_RefreshEliteVisual()
  self.ui.Group_Senior:SetActive(false)
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnClick))
  self:AddRedPoint(self.ui.RedDot, RedDotDefine.DynamicRedDotID.ResonanceRedDot, {
    resonanceTid = self._resonanceConfig.ID,
    useExtraItem = false
  })
  self:_RefreshAll()
end

function ResonanceItem:RegisterNotifications()
  Super.RegisterNotifications(self)
  self:RegisterNotify(NotifyId.OnResonanceSelectChanged, self._OnResonanceSelectChanged, self)
  self:RegisterNotify(NotifyId.OnResonanceDataChanged, self._OnResonanceDataChanged, self)
end

function ResonanceItem:_OnResonanceSelectChanged()
  self:_RefreshSelected()
end

function ResonanceItem:_OnResonanceDataChanged()
  self:_RefreshIcon()
  self:_RefreshState()
  self:_RefreshText()
end

function ResonanceItem:_RefreshAll()
  self:_RefreshIcon()
  self:_RefreshState()
  self:_RefreshSelected()
  self:_RefreshText()
end

function ResonanceItem:_RefreshIcon()
  local tId = self._resonanceConfig.ID
  self:SetImage(self.ui.Group_Unclickable_Icon, ResonanceModel.Instance:GetResonanceUnlockIcon(tId))
  self:SetImage(self.ui.Group_Normal_Icon, ResonanceModel.Instance:GetResonanceIcon(tId))
  self:SetImage(self.ui.Group_High_Icon, ResonanceModel.Instance:GetResonanceUnactionIcon(tId))
end

function ResonanceItem:_RefreshState()
  local tId = self._resonanceConfig.ID
  self.ui.Group_Unclickable:SetActive(not ResonanceDataUtils.IsResonanceUnLocked(tId))
  self.ui.Group_Normal:SetActive(ResonanceDataUtils.IsResonanceActive(tId))
  self.ui.Group_High:SetActive(not ResonanceDataUtils.IsResonanceActive(tId) and ResonanceDataUtils.IsResonanceUnLocked(tId))
end

function ResonanceItem:_RefreshSelected()
  self.ui.Group_Click:SetActive(ResonanceModel.Instance:GetSelectResonanceID() == self._resonanceConfig.ID)
end

function ResonanceItem:_RefreshText()
  self:SetText(self.ui.Text_Name, ResonanceModel.Instance:GetResonanceLevelProgress(self._resonanceConfig.ID))
end

function ResonanceItem:_RefreshEliteVisual()
  local resonanceType = ResonanceModel.Instance:GetResonanceType(self._resonanceConfig.ID)
  local isElite = resonanceType == CommonDefine.ResonanceType.Elite
  local groupUnClickQualit = self.ui.Group_Unclickable.transform:Find("Image_Quality")
  local groupNormalQualit = self.ui.Group_Normal.transform:Find("Image_Quality")
  local groupHighQualit = self.ui.Group_High.transform:Find("Image_Quality")
  if groupUnClickQualit then
    groupUnClickQualit.gameObject:SetActive(isElite)
  end
  if groupNormalQualit then
    groupNormalQualit.gameObject:SetActive(isElite)
  end
  if groupHighQualit then
    groupHighQualit.gameObject:SetActive(isElite)
  end
  self.ui.bg_Normal_Square:SetActive(isElite)
  self.ui.bg_Normal_Circle:SetActive(not isElite)
  self.ui.bg_Click_Square:SetActive(isElite and self._showClick)
  self.ui.bg_Click_Circle:SetActive(not isElite and self._showClick)
  self.ui.bg_Unclickable_Square:SetActive(isElite)
  self.ui.bg_Unclickable_Circle:SetActive(not isElite)
  self.ui.bg_High_Square:SetActive(isElite)
  self.ui.bg_High_Circle:SetActive(not isElite)
end

function ResonanceItem:_OnClick()
  ResonanceModel.Instance:SetSelectResonanceID(self._resonanceConfig.ID)
end

return ResonanceItem
