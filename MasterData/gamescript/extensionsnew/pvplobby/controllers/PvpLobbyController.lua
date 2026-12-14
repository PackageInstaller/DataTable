local PvpLobbyController = NewClass("PvpLobbyController", BaseController)

function PvpLobbyController:OnInit()
end

function PvpLobbyController:OnReset()
end

function PvpLobbyController:OnOpenPvpLobbyMainView()
  UIManager.Instance:Reopen(Urls.MainPanelPVP)
end

function PvpLobbyController:OnOpenPvpLobbyMatchingView()
  UIManager.Instance:Reopen(Urls.PvPMatchingPanel)
end

function PvpLobbyController:OnOpenPvpLobbyMatchRstView()
  UIManager.Instance:Reopen(Urls.PvPMatchRstPanel)
end

function PvpLobbyController:OnOpenPvpLobbyFightRecordView()
  UIManager.Instance:Reopen(Urls.PVPFightRecordPanel)
end

function PvpLobbyController:OnOpenPvpLobbyRankView()
  UIManager.Instance:Reopen(Urls.PVPRankPanel)
end

function PvpLobbyController:ReqMatchQueueCount(onSuccess)
  ProtoManager.Instance:ReqServer("PvpRequest", "OnGetMatchQueueCount", function(data)
    if onSuccess then
      onSuccess(data)
    end
  end)
end

return PvpLobbyController
