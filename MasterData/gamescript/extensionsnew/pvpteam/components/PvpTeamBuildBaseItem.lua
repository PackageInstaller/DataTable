local PvpTeamBuildBaseItem, Super = NewViewComponent("PvpTeamBuildBaseItem")

function PvpTeamBuildBaseItem:ctor(uiNode, view, idx)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Item_InformationResource(uiNode)
  self._idx = idx
end

function PvpTeamBuildBaseItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnClickItem))
end

function PvpTeamBuildBaseItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self:SetActive(self.ui.Image_Weapon, false)
  self:SetActive(self.ui.Image_Resonance, false)
  self:SetActive(self.ui.Image_Awaken, false)
  self:SetActive(self.ui.Image_Name_Frame, false)
  self:SetActive(self.ui.Enlightenment_Bg, false)
  self:Refresh()
end

function PvpTeamBuildBaseItem:_GetItemType()
  return nil
end

function PvpTeamBuildBaseItem:_RefreshExpandPart()
end

function PvpTeamBuildBaseItem:_GetTid()
  local itemType = self:_GetItemType()
  return PvpTeamModel.Instance:GetType2GroupMap()[itemType][self._idx]
end

function PvpTeamBuildBaseItem:_GetMainIcon(tid)
  if not tid or 0 == tid then
    return nil
  end
  local collectCfg = DT.PVPCollect[tid]
  if collectCfg.Type == CommonDefine.PVPCollectionType.KeeperSkill and not PVPCollectionDataUtils.IsRealOwnedCollection(tid) then
    return collectCfg.UnknownDetailsImage
  end
  local awakerTid = PvpCollectCfgUtils.GetAwakerTidByCollectTid(tid)
  if awakerTid then
    return AwakerDataUtils.GetAwakerBust(awakerTid)
  end
  return collectCfg.CollectImage
end

function PvpTeamBuildBaseItem:Refresh()
  local tid = self:_GetTid()
  local isEmpty = 0 == tid
  local name = ""
  if not isEmpty then
    name = LT.Text(PvpCollectCfgUtils.GetCollectionName(tid))
  end
  self:SetText(self.ui.Text_Name, name)
  self:SetActive(self.ui.Image_Thing, not isEmpty)
  self:SetActive(self.ui.Image_Empty, isEmpty)
  self:SetActive(self.ui.TemporaryUnLock, PVPCollectionDataUtils.IsUnlockByBattlePass(tid))
  self:SetActive(self.ui.Image_NotAvail, not PVPCollectionDataUtils.IsAvailable(tid))
  self:_RefreshExpandPart()
end

function PvpTeamBuildBaseItem:_OnClickItem()
  PvpTeamController.Instance:OnOpenPvpTeamSingleBuildView(self:_GetItemType(), self._idx)
end

return PvpTeamBuildBaseItem
