local this = L_BevTree:registClass("sequencer", L_BevTree.composite)

function this:param()
end

function this:parse(data)
end

function this:onEnter()
  this.super.onEnter(self)
  self.finishRequested = false
end

function this:execute(childResult)
  if childResult == L_BevTree.taskResult.Failure or childResult == L_BevTree.taskResult.Running then
    return childResult
  end
  return L_BevTree.taskResult.Success
end

function this:moveNext()
  if self.lastResult == L_BevTree.taskResult.Failure or self.lastResult == L_BevTree.taskResult.Running or self.finishRequested then
    return false
  end
  self.childIndex = self.childIndex + 1
  return self.childIndex <= #self.children
end

function this:onRequestFinish()
  self.finishRequested = true
  local child = self.children[self.childIndex]
  if child and child.lastResult == L_BevTree.taskResult.Running then
    child:onRequestFinish()
  end
end

return this
