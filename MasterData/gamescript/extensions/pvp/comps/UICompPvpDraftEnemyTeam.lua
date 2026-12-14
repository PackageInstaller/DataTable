local UICompPvpDraftEnemyTeam, Super = NewViewComponent("UICompPvpDraftEnemyTeam", UICompPvpDraftPlayerTeam)

function UICompPvpDraftEnemyTeam:_GetPlayerData()
  return PvpDraftModel.Instance:GetEnemyPlayerData()
end

return UICompPvpDraftEnemyTeam
