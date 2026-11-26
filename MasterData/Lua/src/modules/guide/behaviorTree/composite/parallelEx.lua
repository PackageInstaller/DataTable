local this = L_BevTree:registClass("guide.parallelEx", L_BevTree.composite)
this.policy = {
  any = 1,
  all = 2,
  count = 3
}
this.completePolicy = {
  abort = 1,
  wait = 2,
  keep = 3
}
local resultNames = {
  [L_BevTree.taskResult.Success] = "Success",
  [L_BevTree.taskResult.Failure] = "Failure",
  [L_BevTree.taskResult.Running] = "Running",
  [L_BevTree.taskResult.Abort] = "Abort"
}

local function getResultName(result)
  return resultNames[result] or tostring(result)
end

function this:ctor(params)
  this.super.ctor(self, params)
  self.executingResults = {}
end

function this:param()
  self.successPolicy = 1
  self.successCount = 1
  self.failurePolicy = 2
  self.failureCount = 1
  self.abortPolicy = 1
  self.waitTimeout = 0
  self.enableLog = 0
end

function this:parse()
  self.successPolicy = self:getParam("successPolicy", true) or this.policy.any
  self.successCount = self:getParam("successCount", true) or 1
  self.failurePolicy = self:getParam("failurePolicy", true) or this.policy.all
  self.failureCount = self:getParam("failureCount", true) or 1
  self.abortPolicy = self:getParam("abortPolicy", true) or this.completePolicy.abort
  self.waitTimeout = self:getParam("waitTimeout", true) or 0
  self.enableLog = (self:getParam("enableLog", true) or 0) ~= 0
end

function this:canRunParallelChildren()
  return true
end

function this:logf(event, fmt, ...)
  if not self.enableLog then
    return
  end
  local detail = select("#", ...) > 0 and string.format(fmt, ...) or fmt or ""
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo(string.format("[ParallelEx] event=%s guideId=%s nodeId=%s frame=%s %s", tostring(event), tostring(self.tree.param.guideId), tostring(self.id), tostring(self.tree.currentFrame), detail), C_ELogModule.Guide)
  end
end

function this:onEnter()
  for i, v in ipairs(self.children) do
    if self.executingResults[i] then
      self.executingResults[i] = L_BevTree.taskResult.none
    else
      table.insert(self.executingResults, L_BevTree.taskResult.none)
    end
  end
  self.childIndex = 0
  self.pendingResult = L_BevTree.taskResult.none
  self.hasNotified = false
  self.waitStartTime = 0
  self:logf("enter", "childCount=%s", tostring(#self.children))
end

function this:countResults()
  local successNum, failureNum, finishedNum = 0, 0, 0
  for i = 1, #self.children do
    local result = self.executingResults[i]
    if result == L_BevTree.taskResult.Success then
      successNum = successNum + 1
      finishedNum = finishedNum + 1
    elseif result == L_BevTree.taskResult.Failure or result == L_BevTree.taskResult.Abort then
      failureNum = failureNum + 1
      finishedNum = finishedNum + 1
    end
  end
  return successNum, failureNum, finishedNum
end

function this:checkPolicy(policy, num, needCount)
  if policy == this.policy.any then
    return 1 <= num
  elseif policy == this.policy.all then
    return num >= #self.children
  elseif policy == this.policy.count then
    return num >= math.max(needCount or 1, 1)
  end
  return false
end

function this:hasRunningChild()
  for i = 1, #self.children do
    if self.executingResults[i] == L_BevTree.taskResult.Running then
      return true
    end
  end
  return false
end

function this:execute(childResult)
  self.executingResults[self.childIndex] = childResult
  if self.pendingResult == L_BevTree.taskResult.none then
    self:resolveResult()
  end
  if self.pendingResult == L_BevTree.taskResult.none then
    return L_BevTree.taskResult.Running
  end
  return self:dealPendingResult()
end

function this:resolveResult()
  local successNum, failureNum, finishedNum = self:countResults()
  if self:checkPolicy(self.failurePolicy, failureNum, self.failureCount) then
    self.pendingResult = L_BevTree.taskResult.Failure
  elseif self:checkPolicy(self.successPolicy, successNum, self.successCount) then
    self.pendingResult = L_BevTree.taskResult.Success
  elseif finishedNum >= #self.children then
    self.pendingResult = L_BevTree.taskResult.Failure
    self:logf("fallbackFailure", "successNum=%s failureNum=%s", tostring(successNum), tostring(failureNum))
  end
  if self.pendingResult ~= L_BevTree.taskResult.none then
    local child = self.children[self.childIndex]
    self:logf("resolved", "childId=%s childClass=%s result=%s", tostring(child and child.id), tostring(child and child.__cname), getResultName(self.pendingResult))
  end
end

function this:dealPendingResult()
  if self.abortPolicy == this.completePolicy.abort then
    return self.pendingResult
  end
  if not self:hasRunningChild() then
    return self.pendingResult
  end
  if self.abortPolicy == this.completePolicy.keep then
    return L_BevTree.taskResult.Running
  end
  if not self.hasNotified then
    self.hasNotified = true
    self.waitStartTime = self.tree.time
    self:notifyChildrenFinish()
  end
  if self.waitTimeout > 0 and self.tree.time - self.waitStartTime >= self.waitTimeout then
    self:logf("waitTimeout", "timeout=%s", tostring(self.waitTimeout))
    return self.pendingResult
  end
  return L_BevTree.taskResult.Running
end

function this:notifyChildrenFinish()
  for _, child in ipairs(self.children) do
    if child.lastResult == L_BevTree.taskResult.Running then
      self:logf("requestFinish", "childId=%s childClass=%s", tostring(child.id), tostring(child.__cname))
      child:onRequestFinish()
    end
  end
end

function this:moveNext()
  if self.pendingResult ~= L_BevTree.taskResult.none and (self.abortPolicy == this.completePolicy.abort or not self:hasRunningChild()) then
    return false
  end
  self.childIndex = self.childIndex + 1
  while self.childIndex <= #self.children and self.executingResults[self.childIndex] ~= L_BevTree.taskResult.none and self.executingResults[self.childIndex] ~= L_BevTree.taskResult.Running do
    self.childIndex = self.childIndex + 1
  end
  return self.childIndex <= #self.children
end

function this:onFinish()
  for _, child in ipairs(self.children) do
    if child.lastResult == L_BevTree.taskResult.Running then
      self:logf("abortChild", "childId=%s childClass=%s", tostring(child.id), tostring(child.__cname))
      self.tree:abort(child)
    end
  end
end

return this
