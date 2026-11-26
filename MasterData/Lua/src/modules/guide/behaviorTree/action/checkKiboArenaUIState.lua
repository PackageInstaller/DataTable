local this = L_BevTree:registClass("guide.checkKiboArenaUIState", L_BevTree.action)

function this:param()
  self.kiboArenaUIState = 1
  self.isReverse = 0
end

function this:parse()
  self.kiboArenaUIState = self:getParam("kiboArenaUIState", true)
  self.isReverse = self:getParam("isReverse", true) ~= 0
end

function this:execute()
  local isMatchState = self.kiboArenaUIState == C_KiboArenaSystemMgr:GetCurrentState().value__
  local isSuccess = isMatchState ~= self.isReverse
  if isSuccess then
    return L_BevTree.taskResult.Success
  else
    return L_BevTree.taskResult.Failure
  end
end

return this
