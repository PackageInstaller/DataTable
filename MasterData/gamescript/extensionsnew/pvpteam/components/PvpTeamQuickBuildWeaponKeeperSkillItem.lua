local ItemType = CommonDefine.ItemType
local PvpTeamQuickBuildWeaponKeeperSkillItem, Super = NewViewComponent("PvpTeamQuickBuildWeaponKeeperSkillItem")

function PvpTeamQuickBuildWeaponKeeperSkillItem:ctor(uiNode, view, itemType, idx)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Item_KeyResource(uiNode)
  self._itemType = itemType
  self._idx = idx
end

function PvpTeamQuickBuildWeaponKeeperSkillItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnClickItem))
end

function PvpTeamQuickBuildWeaponKeeperSkillItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self:Refresh()
end

function PvpTeamQuickBuildWeaponKeeperSkillItem:_GetTid()
  return PvpTeamModel.Instance:GetMultiType2GroupMap()[self._itemType][self._idx]
end

function PvpTeamQuickBuildWeaponKeeperSkillItem:_GetMainIcon(tid)
  local collectCfg = DT.PVPCollect[tid]
  if not collectCfg then
    return nil
  end
  if collectCfg.Type == CommonDefine.PVPCollectionType.KeeperSkill and not PVPCollectionDataUtils.IsRealOwnedCollection(tid) then
    return collectCfg.UnknownDetailsImage
  end
  local awakerTid = PvpCollectCfgUtils.GetAwakerTidByCollectTid(tid)
  if awakerTid then
    return AwakerDataUtils.GetAwakerBust(awakerTid)
  end
  return collectCfg.CollectImage
end

function PvpTeamQuickBuildWeaponKeeperSkillItem:Refresh()
  local tid = self:_GetTid()
  local isEmpty = 0 == tid
  self:SetActive(self.ui.Image_Thing, not isEmpty)
  local mainIcon = self:_GetMainIcon(tid)
  self:SetImage(self.ui.Image_Key, mainIcon)
  self:SetImage(self.ui.Image_Weapon, mainIcon)
  if self._itemType == ItemType.Weapon then
    self:SetActive(self.ui.Image_Weapon_Mask, not isEmpty)
  elseif self._itemType == ItemType.KeeperSkill then
    self:SetActive(self.ui.Image_Key, not isEmpty)
  end
  self:SetActive(self.ui.TemporaryUnLock, PVPCollectionDataUtils.IsUnlockByBattlePass(tid))
end

function PvpTeamQuickBuildWeaponKeeperSkillItem:_OnClickItem()
  local tid = self:_GetTid()
  if 0 ~= tid then
    PvpTeamModel.Instance:MultiRemoveGroupByType(tid, self._itemType)
  end
end

return PvpTeamQuickBuildWeaponKeeperSkillItem
