local ItemType = CommonDefine.ItemType
local PvpTeamBuildWeaponItem = NewViewComponent("PvpTeamBuildWeaponItem", PvpTeamBuildBaseItem)

function PvpTeamBuildWeaponItem:_GetItemType()
  return ItemType.Weapon
end

function PvpTeamBuildWeaponItem:_RefreshExpandPart()
  local tid = self:_GetTid()
  self:SetActive(self.ui.Image_Weapon, true)
  self:SetImage(self.ui.Image_Weapon, self:_GetMainIcon(tid))
end

return PvpTeamBuildWeaponItem
