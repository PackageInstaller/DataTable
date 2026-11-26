local this = L_BevTree:registClass("guide.checkScreenTouch", L_BevTree.action)

function this:param()
  self.detectUIName = ""
end

function this:parse()
  self.detectUIName = self:getParam("detectUIName")
end

function this:registerTouch(operator)
  if self.handler then
    C_ScreenTouch.OnUI_Touch(operator, self.handler)
  end
end

function this:onTouchEvent(gesture)
  if not L_GuideManager:isGuideInputNodeLive(self.guideInputToken) then
    return
  end
  if string.isEmpty(self.detectUIName) then
    self.result = L_BevTree.taskResult.Success
  else
    local touchObj = gesture:GetCurrentFirstPickedUIElement()
    local bFound = false
    if touchObj ~= nil then
      bFound = self:checkUITouched(touchObj)
    end
    if bFound then
      self.result = L_BevTree.taskResult.Success
      self:registerTouch("-")
    end
  end
end

function this:checkUITouched(obj)
  if obj.name == self.detectUIName then
    return true
  end
  if obj.transform.parent == nil then
    return false
  end
  if self.tree.targetListItem ~= nil and self.tree.targetListItem.name == obj.name then
    return true
  end
  return self:checkUITouched(obj.transform.parent)
end

function this:onEnter()
  self:registerTouch("-")
  self.guideInputToken = L_GuideManager:beginGuideInputNode(self, "observer")
  local token = self.guideInputToken
  
  function self.handler(gesture)
    if token == self.guideInputToken and L_GuideManager:isGuideInputNodeLive(token) then
      self:onTouchEvent(gesture)
    end
  end
  
  self:registerTouch("+")
  self.result = L_BevTree.taskResult.Running
end

function this:execute()
  return self.result
end

function this:onFinish()
  self:registerTouch("-")
  self.handler = nil
  L_GuideManager:releaseGuideInputNode(self.guideInputToken)
end

function this:onReset()
  self:onFinish()
end

function this:onDestroy()
  self:onFinish()
end

function this:onSuspend()
  self:onFinish()
end

return this
