local this = L_BevTree:registClass("guide.resetKiboArenaCardSelect", L_BevTree.action)

function this:param()
end

function this:parse()
end

function this:onEnter()
  AzurWorld.KiboArenaSystemMgr:Dispatch(C_EKiboArenaSystemEvent.RefreshCardListSelect)
end

function this:execute()
  return L_BevTree.taskResult.Success
end

return this
