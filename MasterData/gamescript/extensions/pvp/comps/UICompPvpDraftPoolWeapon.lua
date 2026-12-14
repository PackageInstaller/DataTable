local UICompPvpDraftPoolWeapon, Super = NewViewComponent("UICompPvpDraftPoolWeapon", UICompPvpDraftPoolBase)

function UICompPvpDraftPoolWeapon:_GetCollectImage()
  return PVPCollectionDataUtils.GetWeaponCollectionPortrait(self._collectionTid)
end

function UICompPvpDraftPoolWeapon:_GetCollectName()
  return PvpCollectCfgUtils.GetCollectionPvpSkillName(self._collectionTid)
end

function UICompPvpDraftPoolWeapon:_RefreshQualityBg()
  self:SetActive(self.ui.Image_Quality, true)
end

function UICompPvpDraftPoolWeapon:_IsCanNotSelect()
  return PvpDraftModel.Instance:IsPlayerCollectionTypeFully(self._collectionTid)
end

return UICompPvpDraftPoolWeapon
