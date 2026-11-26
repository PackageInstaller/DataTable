local this = L_BevTree:registClass("guide.checkCloseWindow", L_BevTree.action)

function this:param()
  self.windowName = ""
  self.isReverse = 0
  self.isQuickCheck = 0
  self.enableNativeInput = 0
  self.inputActions = ""
end

function this:parse()
  self.windowName = self:getParam("windowName")
  local isReverse = self:getParam("isReverse", true) or 0
  self.isReverse = isReverse ~= 0
  local isQuickCheck = self:getParam("isQuickCheck", true) or 0
  self.isQuickCheck = isQuickCheck ~= 0
  local enableNativeInput = self:getParam("enableNativeInput", true) or 0
  self.enableNativeInput = enableNativeInput ~= 0
  self.inputActions = self:getParam("inputActions") or ""
end

function this:onEnter()
  local nativePageSeen = self.nativeInputSuspended and self.nativePageSeen or false
  self.nativePageClosing = false
  self.nativeRewardDetailClosing = false
  self:clearNativeInput()
  self.nativePageSeen = nativePageSeen
  self.nativeInputWaiting = self.enableNativeInput and not self.isReverse and not self.isQuickCheck and not string.isEmpty(self.windowName) and not string.isEmpty(self.inputActions)
  if self.isReverse or self.nativeInputWaiting then
    L_UI:addListener(L_UI.pageEvent.closed, self.onPageClosed, self)
  end
  if self.nativeInputWaiting then
    L_UI:addListener(L_UI.pageEvent.reqClose, self.onNativePageClosing, self)
    L_UI:addListener(L_UI.pageEvent.hided, self.onNativePageUnavailable, self)
    L_UI:addListener(L_UI.pageEvent.showed, self.onNativePageShown, self)
  end
  self.result = L_BevTree.taskResult.Running
end

function this:releaseNativeInput()
  local token = self.guideInputToken
  self.guideInputToken = nil
  self.nativeInputReady = false
  self.nativeInputPageName = nil
  if token then
    L_GuideManager:releaseGuideInputNode(token)
  end
end

function this:clearNativeInput()
  if self.isReverse or self.nativeInputWaiting then
    L_UI:removeListener(L_UI.pageEvent.closed, self.onPageClosed, self)
  end
  if self.nativeInputWaiting then
    L_UI:removeListener(L_UI.pageEvent.reqClose, self.onNativePageClosing, self)
    L_UI:removeListener(L_UI.pageEvent.hided, self.onNativePageUnavailable, self)
    L_UI:removeListener(L_UI.pageEvent.showed, self.onNativePageShown, self)
  end
  self.nativeInputWaiting = false
  self.nativeInputSuspended = false
  self:releaseNativeInput()
end

function this:onDestroy()
  self:clearNativeInput()
end

function this:onFinish()
  self:clearNativeInput()
end

function this:onReset()
  self:clearNativeInput()
end

function this:onSuspend()
  local nativeInputWaiting = self.nativeInputWaiting
  self:clearNativeInput()
  self.nativeInputSuspended = nativeInputWaiting
end

function this:isNativeRewardDetailPage(pageName)
  return self.nativeInputWaiting and self.windowName == "pageReward" and self.nativePageSeen and pageName == "pageInfoTip"
end

function this:onNativePageUnavailable(pageName)
  if pageName == self.windowName or self:isNativeRewardDetailPage(pageName) then
    self:releaseNativeInput()
  end
end

function this:onNativePageClosing(pageName)
  if pageName == self.windowName then
    self.nativePageClosing = true
  elseif self:isNativeRewardDetailPage(pageName) then
    self.nativeRewardDetailClosing = true
  else
    return
  end
  self:releaseNativeInput()
end

function this:onNativePageShown(pageName)
  if pageName == self.windowName then
    self.nativePageClosing = false
  elseif self:isNativeRewardDetailPage(pageName) then
    self.nativeRewardDetailClosing = false
  end
end

function this:onPageClosed(pageName)
  if self.isReverse and pageName ~= self.windowName then
    self.result = L_BevTree.taskResult.Success
  elseif self.nativeInputWaiting and pageName == self.windowName then
    self.result = L_BevTree.taskResult.Success
    self:releaseNativeInput()
  elseif self:isNativeRewardDetailPage(pageName) then
    self.nativeRewardDetailClosing = false
    self:releaseNativeInput()
  end
end

function this:updateNativeInput()
  local st = L_UI:getPageStatus(self.windowName)
  if self.nativePageSeen and (st == nil or st == "closed") then
    self.result = L_BevTree.taskResult.Success
    self:releaseNativeInput()
    return
  end
  local inputPageName
  if L_GuideManager:checkPageOpen(self.windowName) then
    self.nativePageSeen = true
    inputPageName = self.windowName
  elseif self:isNativeRewardDetailPage("pageInfoTip") and not self.nativeRewardDetailClosing and L_UI:currentPage(L_UI.groupKeys.stack) == "pageInfoTip" and L_GuideManager:checkPageOpen("pageInfoTip") then
    inputPageName = "pageInfoTip"
  end
  if self.nativePageClosing or not inputPageName then
    self:releaseNativeInput()
    return
  end
  if not self.guideInputToken or not L_GuideManager:isGuideInputNodeLive(self.guideInputToken) then
    self:releaseNativeInput()
    self.guideInputToken = L_GuideManager:beginGuideInputNode(self, "interactive")
  end
  local token = self.guideInputToken
  if token and L_GuideManager:acquireGuideInputNode(token) and (not self.nativeInputReady or self.nativeInputPageName ~= inputPageName) then
    local actions = string.split(self.inputActions, "|")
    if inputPageName == "pageInfoTip" and self:isNativeRewardDetailPage(inputPageName) then
      actions[#actions + 1] = "UI/Navigate"
      actions[#actions + 1] = "UI/Cancel"
      actions[#actions + 1] = "MainInput/MainBack"
      actions[#actions + 1] = "GamepadUI/GamepadUI_East"
    end
    L_GuideManager:setGuideInputActions(token, actions, nil, "native")
    self.nativeInputPageName = inputPageName
    self.nativeInputReady = true
    L_GuideManager:readyGuideInputNode(token)
  end
end

function this:execute()
  if self.nativeInputWaiting then
    if self.result == L_BevTree.taskResult.Running then
      self:updateNativeInput()
    end
    return self.result
  end
  if not self.isReverse and not string.isEmpty(self.windowName) then
    local st = L_UI:getPageStatus(self.windowName)
    if st == nil or st == "hided" or st == "closed" then
      self.result = L_BevTree.taskResult.Success
    end
  end
  if self.isQuickCheck and not self.isReverse and self.result ~= L_BevTree.taskResult.Success then
    self.result = L_BevTree.taskResult.Failure
  end
  return self.result
end

return this
