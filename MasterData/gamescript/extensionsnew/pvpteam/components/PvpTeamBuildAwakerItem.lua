local ItemType = CommonDefine.ItemType
local PvpTeamBuildAwakerItem = NewViewComponent("PvpTeamBuildAwakerItem", PvpTeamBuildBaseItem)

function PvpTeamBuildAwakerItem:_GetItemType()
  return ItemType.AwakerItem
end

function PvpTeamBuildAwakerItem:_RefreshExpandPart()
  local tid = self:_GetTid()
  self:SetActive(self.ui.Image_Awaken, true)
  self:SetImage(self.ui.Image_Awaken, self:_GetMainIcon(tid))
  local nameFrameIcon = PVPCollectionDataUtils.GetCollectionNameFrameImage(PvpTeamModel.Instance:GetAwakerGroup()[self._idx])
  self:SetActive(self.ui.Image_Name_Frame, nil ~= nameFrameIcon)
  if nameFrameIcon then
    self:SetImage(self.ui.Image_Name_Frame, nameFrameIcon)
  end
  if self.ui.Image_AwakerFavor then
    local awakerTid = PvpCollectCfgUtils.GetCollectAwakerTid(tid)
    self:SetActive(self.ui.Image_AwakerFavor, FavorabilityVisualUtils.IsPremiumCardFaceUnlocked(awakerTid, nil, false))
  end
end

return PvpTeamBuildAwakerItem
