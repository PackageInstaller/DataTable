local this = L_BevTree:registClass("guide.guideGamepadControlSelector", L_BevTree.composite)
local tag = this:getName()

function this:param()
  self.gamepadChild = 1
  self.otherControlChild = 2
  self.unForbidInput = 0
  self.resetFinishNode = 0
end

function this:parse()
  self.gamepadChild = self:getParam("gamepadChild", true) or 1
  self.otherControlChild = self:getParam("otherControlChild", true) or 2
  local unForbidInput = self:getParam("unForbidInput", true) or 0
  self.unForbidInput = unForbidInput ~= 0
  local resetFinishNode = self:getParam("resetFinishNode", true) or 0
  self.resetFinishNode = resetFinishNode ~= 0
end

function this:onEnter()
  self:setDescendantFlag(true)
end

function this:setDescendantFlag(value, node)
  node = node or self
  if node.children then
    for _, child in ipairs(node.children) do
      child.noCheckControlSchemeChange = value
      self:setDescendantFlag(value, child)
    end
  end
end

function this:collectSuccessActions(actions, node)
  node = node or self
  if node.taskType == L_BevTree.taskType.action and node.lastResult == L_BevTree.taskResult.Success then
    table.insert(actions, node)
  end
  if node.children then
    for _, child in ipairs(node.children) do
      self:collectSuccessActions(actions, child)
    end
  end
end

function this:resetSuccessActions(actions)
  for _, action in ipairs(actions) do
    if action.onControlSwitchReset then
      action:onControlSwitchReset()
    end
    if action.lastResult == L_BevTree.taskResult.Success then
      action.lastResult = L_BevTree.taskResult.none
    end
  end
end

function this:getDeviceChildIndex()
  if C_InputManager.IsEnableGamePad then
    return self.gamepadChild
  else
    return self.otherControlChild
  end
end

function this:canRunChildren()
  local targetIndex = self:getDeviceChildIndex()
  local prevIndex = self.childIndex
  if prevIndex ~= targetIndex then
    if self:checkIndexValid(prevIndex) then
      local successActions
      if self.resetFinishNode then
        successActions = {}
        self:collectSuccessActions(successActions)
      end
      local oldChild = self.children[prevIndex]
      L_GuideManager:invalidateGuideInputBranch(self.tree, oldChild.id)
      self.tree:suspend(oldChild, self.resetFinishNode)
      if not self.unForbidInput then
        L_GuideManager:guideInputEnable(nil, {}, nil)
      end
      if successActions then
        self:resetSuccessActions(successActions)
      end
    end
    if self:checkIndexValid(targetIndex) then
      local newChild = self.children[targetIndex]
      self.tree:resume(newChild)
    end
    self.childIndex = targetIndex
  end
  return true
end

function this:execute(childResult)
  if childResult == L_BevTree.taskResult.Success or childResult == L_BevTree.taskResult.Failure then
    return childResult
  end
  return L_BevTree.taskResult.Running
end

function this:onFinish()
  self:setDescendantFlag(false)
  for _, child in ipairs(self.children) do
    if child.lastResult == L_BevTree.taskResult.Running then
      self.tree:abort(child)
    end
  end
  local context = L_GuideManager:createGuidePhaseViewContext(self.tree)
  L_GuideManager:internalSendEvent(G_GuideClasses.GuideEvent.GuideGamepadRouletteClose, context and {guideInputContext = context} or nil)
  if not self.unForbidInput then
    L_GuideManager:guideInputDisable(nil)
  end
end

function this:onRequestFinish()
  for _, child in ipairs(self.children) do
    if child.lastResult == L_BevTree.taskResult.Running then
      child:onRequestFinish()
    end
  end
end

function this:checkIndexValid(index)
  return 1 <= index and index <= #self.children
end

return this
