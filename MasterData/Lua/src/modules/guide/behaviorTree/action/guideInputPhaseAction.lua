local this = L_BevTree:registClass("guide.guideInputPhaseAction", L_BevTree.action)

function this:param()
  self.operation = 1
end

function this:parse()
  self.operation = self:getParam("operation", true)
end

function this:execute()
  if self.operation == 1 then
    L_GuideManager:beginGuideInputPhase(self.tree)
  elseif self.operation == 2 then
    L_GuideManager:endGuideInputPhase(self.tree)
  else
    C_MJLog.LogError("guideInputPhaseAction: invalid operation " .. tostring(self.operation), C_ELogModule.Guide)
    return L_BevTree.taskResult.Failure
  end
  return L_BevTree.taskResult.Success
end

return this
