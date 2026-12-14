local UICompPvpDraftEnemyInfo, Super = NewViewComponent("UICompPvpDraftEnemyInfo", UICompPvpDraftPlayerInfo)

function UICompPvpDraftEnemyInfo:OnBuildComponent()
  self._teamInfoComp = self:AddViewComponentOnce(self.ui.UI_PVP_Item_RotationTeamInfo, UICompPvpDraftEnemyTeam)
end

function UICompPvpDraftEnemyInfo:_GetPlayerData()
  return PvpDraftModel.Instance:GetEnemyPlayerData()
end

function UICompPvpDraftEnemyInfo:_GetShowCollectionTid()
  local rst = PvpDraftModel.Instance:GetEnemySelectCollectionTid()
  rst = rst or self:_GetLastCollectionTid()
  return rst
end

function UICompPvpDraftEnemyInfo:_GetAwakerPortraitExtParams()
  return {
    animationMode = true,
    rtSizeOverride = {1999, 1499}
  }
end

return UICompPvpDraftEnemyInfo
