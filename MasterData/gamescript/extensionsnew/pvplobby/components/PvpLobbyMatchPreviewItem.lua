local PvpLobbyMatchPreviewItem, Super = NewViewComponent("PvpLobbyMatchPreviewItem")

function PvpLobbyMatchPreviewItem:ctor(uiNode, view, data)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Pvp_Item_lineupResource(uiNode)
  self._awakerData = data.awakerData
  self._collectTid = data.awakerData.tid
  self._curSkin = data.awakerData.curSkin
  self._isMine = data.isMine
end

function PvpLobbyMatchPreviewItem:OnEnterComponent()
  Super.OnEnterComponent(self)
  local awakerId = PvpCollectCfgUtils.GetAwakerTidByCollectTid(self._collectTid)
  if awakerId then
    local skinRes = AwakerSkinUtils.GetSkinResNum(self._curSkin)
    self:AddViewComponent(self.ui.Container_Awaker, UICompAwakerPortrait, {
      awakerTid = awakerId,
      portraitNo = skinRes,
      portraitAlign = CommonDefine.PortraitAlign.Center
    })
  end
  self.ui.Image_Awaken:SetActive(false)
  local awakerConfig = AwakerDataUtils.GetAwakerConfig(awakerId)
  if awakerConfig then
    local posConfig = PVPPositionCfgUtils.GetCfg(awakerConfig.PVPPosition)
    if posConfig and posConfig.CollectPositionColour then
      self:SetImage(self.ui.Image_Positioning_Frame, posConfig.CollectPositionColour)
    end
  end
  if self.ui.Image_AwakerFavor then
    local showFavor = false
    if awakerId and (self._isMine or self._awakerData.likeLevel) then
      local favorData = self._awakerData.likeLevel and self._awakerData or nil
      showFavor = FavorabilityVisualUtils.IsPremiumCardFaceUnlocked(awakerId, favorData, not self._isMine)
    end
    self:SetActive(self.ui.Image_AwakerFavor, showFavor)
  end
end

function PvpLobbyMatchPreviewItem:OnExitComponent()
  if self.ui.Container_Awaker then
    self:RemoveViewComponentOnce(self.ui.Container_Awaker, UICompAwakerPortrait)
  end
  Super.OnExitComponent(self)
end

return PvpLobbyMatchPreviewItem
