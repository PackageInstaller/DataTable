local PvpReplayRoundController, Super = NewClass("PvpReplayRoundController", BaseController)

function PvpReplayRoundController:OnInit()
end

function PvpReplayRoundController:OnReset()
end

function PvpReplayRoundController:OpenPvpReplayRoundView(replayPlayer)
  UIManager.Instance:Reopen(Urls.PvpReplayRoundView, replayPlayer)
end

return PvpReplayRoundController
