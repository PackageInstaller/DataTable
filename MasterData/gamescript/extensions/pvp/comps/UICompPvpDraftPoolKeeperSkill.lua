local UICompPvpDraftPoolKeeperSkill, Super = NewViewComponent("UICompPvpDraftPoolKeeperSkill", UICompPvpDraftPoolBase)

function UICompPvpDraftPoolKeeperSkill:_GetCollectImage()
  return PvpCollectCfgUtils.GetCfgField("DetailsImage", self._collectionTid)
end

function UICompPvpDraftPoolKeeperSkill:_GetCollectName()
  return PvpCollectCfgUtils.GetCollectionPvpSkillName(self._collectionTid)
end

function UICompPvpDraftPoolKeeperSkill:_RefreshQualityBg()
  self:SetActive(self.ui.Image_Quality, true)
end

function UICompPvpDraftPoolKeeperSkill:_IsCanNotSelect()
  return PvpDraftModel.Instance:IsPlayerCollectionTypeFully(self._collectionTid)
end

return UICompPvpDraftPoolKeeperSkill
