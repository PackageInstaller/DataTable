local ItemType = CommonDefine.ItemType
local PvpTeamQuickBuildAwakerItem, Super = NewViewComponent("PvpTeamQuickBuildAwakerItem")

function PvpTeamQuickBuildAwakerItem:ctor(uiNode, view, idx)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Item_TeamResource(uiNode)
  self._idx = idx
end

function PvpTeamQuickBuildAwakerItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnClickItem))
end

function PvpTeamQuickBuildAwakerItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  self:SetActive(self.ui.Group_Awaken, false)
  self:SetText(self.ui.Text_Location, self._idx)
  self:Refresh()
end

function PvpTeamQuickBuildAwakerItem:Refresh()
  local tid = PvpTeamModel.Instance:GetMultiAwakerGroup()[self._idx]
  local isEmpty = 0 == tid
  self:SetActive(self.ui.Image_Thing, not isEmpty)
  self:SetImage(self.ui.Image_Awaker, (PvpCollectCfgUtils.GetCollectAwakerFormationImage(tid)))
  local nameFrameIcon
  local itemCfg = PvpCollectCfgUtils.GetItemCfgByCollectTid(tid)
  if itemCfg and itemCfg.Type == ItemType.AwakerItem then
    local posTid = PvpCollectCfgUtils.GetCollectAwakerPvpPosition(tid)
    local posConfig = PVPPositionCfgUtils.GetCfg(posTid)
    nameFrameIcon = posConfig and posConfig.CollectPositionColour
  end
  self:SetActive(self.ui.Image_Position_Frame, nil ~= nameFrameIcon)
  if nameFrameIcon then
    self:SetImage(self.ui.Image_Position_Frame, nameFrameIcon)
  end
  self:SetActive(self.ui.TemporaryUnLock, PVPCollectionDataUtils.IsUnlockByBattlePass(tid))
end

function PvpTeamQuickBuildAwakerItem:_OnClickItem()
  local tid = PvpTeamModel.Instance:GetMultiAwakerGroup()[self._idx]
  if 0 ~= tid then
    PvpTeamModel.Instance:MultiRemoveGroupByType(tid, ItemType.AwakerItem)
  end
end

return PvpTeamQuickBuildAwakerItem
