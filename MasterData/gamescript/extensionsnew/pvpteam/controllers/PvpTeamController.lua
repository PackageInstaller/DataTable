local PvpTeamController = NewClass("PvpTeamController", BaseController)

function PvpTeamController:OnInit()
end

function PvpTeamController:OnReset()
end

function PvpTeamController:OnOpenPvpTeamBuildMainView()
  UIManager.Instance:Reopen(Urls.PvPTeamBuildMainPanel)
end

function PvpTeamController:OnOpenPvpTeamBuildMainOnlyEditView()
  UIManager.Instance:Reopen(Urls.PvPTeamBuildMainOnlyEditPanel)
end

function PvpTeamController:OnOpenPvpTeamSingleBuildView(itemType, buildIdx)
  UIManager.Instance:Reopen(Urls.PvPTeamSingleBuildPanel, itemType, buildIdx)
end

function PvpTeamController:OnOpenPvpTeamMultiBuildView()
  UIManager.Instance:Reopen(Urls.PvPTeamMultiBuildPanel)
end

function PvpTeamController:OnOpenPvpTeamRenameView(teamIdx)
  UIManager.Instance:Reopen(Urls.PvPTeamRenamePanel, teamIdx)
end

function PvpTeamController:OnOpenPvpFriendGameTeamView(friendUid)
  UIManager.Instance:Reopen(Urls.PvPFriendGameTeamPanel, friendUid)
end

function PvpTeamController:OnOpenPvpPasswordTeamView(friendUid)
  UIManager.Instance:Reopen(Urls.PvPPasswordTeamPanel, friendUid)
end

function PvpTeamController:ReqChooseTeam(teamIdx, callback)
  PvPTeamBuildDataUtils.ReqOnChooseTeam(teamIdx, callback)
end

function PvpTeamController:ReqUpdateTeam(callback)
  local model = PvpTeamModel.Instance
  PvPTeamBuildDataUtils.ReqUpdateTeam(model:GetCurTeamIdx(), model:GetAwakerGroup(), model:GetWeaponGroup(), model:GetKeeperSkillGroup(), callback)
end

function PvpTeamController:ReqTeamRename(teamIdx, newName, callback)
  PvPTeamBuildDataUtils.ReqTeamRename(teamIdx, newName, function()
    self:Notify(NotifyId.OnPvpTeamTeamNameChanged)
    if callback then
      callback()
    end
  end)
end

function PvpTeamController:ReqChooseTeamForMatch(teamIdx, callback)
  ProtoManager.Instance:ReqServer("PvpRequest", "OnChooseTeam", function()
    if callback then
      callback()
    end
  end, function()
  end, teamIdx)
end

return PvpTeamController
