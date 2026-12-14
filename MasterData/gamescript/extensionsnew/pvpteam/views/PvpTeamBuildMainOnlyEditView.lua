local PvpTeamBuildMainOnlyEditView = System.NewClass("PvpTeamBuildMainOnlyEditView", PvpTeamBuildMainView)

function PvpTeamBuildMainOnlyEditView:_IsChallengeBtnVisible()
  return false
end

return PvpTeamBuildMainOnlyEditView
