local RenameController, Super = NewClass("RenameController", BaseController)

function RenameController:OnInit()
end

function RenameController:OnReset()
end

function RenameController:OnOpenRenameView()
  UIManager.Instance:Reopen(Urls.RenameView)
end

function RenameController:OnCloseRenameView()
  UIManager.Instance:CloseByUrl(Urls.RenameView)
end

function RenameController:RequestRename(name, callback)
  ProtoManager.Instance:ReqServer("GameRequest", "OnChangeName", function()
    DataCenter.playerData.DRole.name = name
    if callback then
      callback()
    end
  end, nil, name)
end

return RenameController
