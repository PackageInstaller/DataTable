local this = L_BevTree:registClass("guide.checkFormationNavigationSquad", L_BevTree.action)

function this:execute()
  local info = L_FormationManager:getNavigationInfo()
  if info and info.squadId == 2 then
    return L_BevTree.taskResult.Success
  end
  return L_BevTree.taskResult.Running
end

return this
