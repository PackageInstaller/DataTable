local ItemType = CommonDefine.ItemType
local PvpTeamBuildKeeperSkillItem = NewViewComponent("PvpTeamBuildKeeperSkillItem", PvpTeamBuildBaseItem)

function PvpTeamBuildKeeperSkillItem:_GetItemType()
  return ItemType.KeeperSkill
end

function PvpTeamBuildKeeperSkillItem:_RefreshExpandPart()
  local tid = self:_GetTid()
  self:SetActive(self.ui.Image_Resonance, true)
  self:SetImage(self.ui.Image_Resonance, self:_GetMainIcon(tid))
end

return PvpTeamBuildKeeperSkillItem
