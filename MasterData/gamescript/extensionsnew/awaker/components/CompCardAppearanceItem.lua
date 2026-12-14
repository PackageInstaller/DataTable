local CompCardAppearanceItem, Super = NewViewComponent("CompCardAppearanceItem")

function CompCardAppearanceItem:ctor(uiNode, view, awakerTid, appearanceId)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Awaker_Item_CardAppearanceResource(uiNode)
  self.awakerTid = awakerTid
  self.appearanceId = appearanceId
end

function CompCardAppearanceItem:OnEnterComponent()
  local cardTid = AwakerDataUtils.GetOwnedSkillTidByType(self.awakerTid, CommonDefine.AwakerSkillType.Card_Strike)
  if cardTid then
    local isPremiumCell = self.appearanceId == CardAppearanceDataUtils.Appearance.Premium
    self.cardComp = self:AddViewComponent(self.ui.Item_Card_Base, CompCardBaseComponent, 0, cardTid, false, nil, nil, nil, nil, nil, {forcePremiumCardFace = isPremiumCell})
  end
  self:RegisterNotify(NotifyId.OnCardAppearanceChanged, self._OnCardAppearanceChanged, self)
  self:_RefreshState()
end

function CompCardAppearanceItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Select, System.fn(self, self._OnClickSelect))
end

function CompCardAppearanceItem:_OnCardAppearanceChanged(awakerTid)
  if awakerTid ~= self.awakerTid then
    return
  end
  self:_RefreshState()
end

function CompCardAppearanceItem:_RefreshState()
  local isCurrent = CardAppearanceDataUtils.GetEffectiveAppearance(self.awakerTid) == self.appearanceId
  self:SetActive(self.ui.Image_Using, isCurrent)
  self:SetActive(self.ui.Btn_Select, not isCurrent)
end

function CompCardAppearanceItem:_OnClickSelect()
  if CardAppearanceDataUtils.GetSelected(self.awakerTid) == self.appearanceId then
    return
  end
  CardAppearanceDataUtils.SetSelected(self.awakerTid, self.appearanceId)
end

return CompCardAppearanceItem
