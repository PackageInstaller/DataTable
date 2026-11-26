local this = L_BevTree:registClass("guide.showGuideTipsCombined", L_BevTree.action)
local _guideWordsTpl = L_GameTpl:getGuideWordsTpl()
local tag = "guide"

function this:param()
  self.pageName = ""
  self.tipsKey = ""
  self.showKeys = ""
  self.showTime = 0
  self.longPressKeys = ""
  self.longPressTime = 0
  self.delayTime = 0
  self.validPages = ""
  self.skipDetect = 0
  self.inputActions = ""
  self.controlCount = -1
  self.isForce = 0
  self.gamepadPushArea = 0
end

function this:parse()
  self.pageName = self:getParam("pageName")
  self.tipsKey = self:getParam("tipsKey", true) or 0
  self.showKeys = self:getParam("showKeys")
  self.showTime = self:getParam("showTime", true) or 0
  self.longPressKeys = self:getParam("longPressKeys")
  self.longPressTime = self:getParam("longPressTime", true) or 0
  self.delayTime = self:getParam("delayTime", true) or 0
  self.validPages = self:getParam("validPages") or ""
  self.skipDetect = self:getParam("skipDetect", true) or 0
  self.skipDetect = self.skipDetect == 1
  local isForce = self:getParam("isForce", true) or 0
  self.isForce = isForce ~= 0
  self.inputActions = self:getParam("inputActions")
  self.controlCount = self:getParam("controlCount", true) or -1
  local gamepadPushArea = self:getParam("gamepadPushArea", true) or 0
  self.gamepadPushArea = gamepadPushArea ~= 0
end

function this:onEnter()
  self.guideInputToken = L_GuideManager:beginGuideInputNode(self, "interactive")
  self.guideInputContext = nil
  if self.isDestory then
    self.result = L_BevTree.taskResult.Failure
    return
  end
  if self.result == L_BevTree.taskResult.Success then
    return self.result
  end
  self.lastIsShow = false
  self.waitSuccess = false
  self.isDetectLongPress = not string.isEmpty(self.longPressKeys) and self.longPressTime > 0
  self.isDetectKeys = not string.isEmpty(self.showKeys)
  local token = self.guideInputToken
  
  function self.guideInputCheckedHandler(eventArgs)
    if token ~= nil then
      return
    end
    if not self.isDestory and not self.waitSuccess then
      self:dealKeyCorrect()
    end
  end
  
  C_ExternalManager.AddEvent(C_EExternalEventType.GuideInputChecked, self.guideInputCheckedHandler)
  if self.isDetectKeys then
    self.tempPressKeys = string.split(self.showKeys, "|")
    L_GuideManager:registerInputAction(self.tempPressKeys, token)
  end
  if self.isDetectLongPress then
    L_GuideManager:registerLongInputAction(self.longPressKeys, token)
  end
  local validPages = string.split(self.validPages, "|")
  table.insert(validPages, self.pageName)
  table.insert(validPages, "pageGuideCombinedTip")
  self.checkPages = validPages
  self.controlActions = string.split(self.inputActions, "|")
  local gamepadKey = self.tempPressKeys and self.tempPressKeys[1] or self.longPressKeys
  self.showTipData = {
    tipsKey = self.tipsKey,
    showKeys = self.tempPressKeys,
    longPressKey = self.longPressKeys,
    longPressTime = self.longPressTime,
    showTime = self.showTime,
    showPageName = self.pageName,
    validPages = validPages,
    isForce = self.isForce,
    gamepadKey = gamepadKey,
    skipDetect = self.skipDetect,
    delayTime = self.delayTime,
    gamepadIsPushArea = self.gamepadPushArea,
    checkControlSchemeChange = not self.noCheckControlSchemeChange
  }
  self.result = L_BevTree.taskResult.Running
end

function this:execute()
  if self.isDestory then
    return self.result
  end
  self:checkUIShow()
  self:checkEffectFinished()
  if self.result ~= L_BevTree.taskResult.Running then
    return self.result
  end
  if self.waitSuccess then
    return L_BevTree.taskResult.Running
  end
  if not L_GuideManager:checkPageOpen(self.pageName) then
    self.result = L_BevTree.taskResult.Running
    return L_BevTree.taskResult.Running
  end
  if not L_GuideManager:acquireGuideInputNode(self.guideInputToken) then
    return self.result
  end
  if not self.waitAction and not L_GuideManager:checkPageOpen("pageGuideCombinedTip") then
    local token = self.guideInputToken
    if self.showTime ~= nil and self.showTime > 0 then
      self.waitAction = true
      self:disposeTimer()
      self.showTimer = Timer.once(self.showTime, function()
        if token ~= self.guideInputToken or not L_GuideManager:isGuideInputNodeLive(token) then
          return
        end
        if not L_GuideManager:acceptGuideInputNode(token, nil) then
          return
        end
        self.waitAction = false
        self.waitSuccess = true
        self:closeTipPage(true)
      end)
    end
    self.guideInputContext = L_GuideManager:createGuideInputContext(token, true, "pageGuideCombinedTip")
    if self.guideInputContext then
      local closing = self.guideInputContext.closing
      
      function self.guideInputContext.closing(...)
        if token ~= self.guideInputToken or not L_GuideManager:acceptGuideInputNode(token, nil) then
          return false
        end
        self.waitSuccess = true
        return closing(...)
      end
    end
    self.showTipData.guideInputContext = self.guideInputContext
    self:setInputControl(true)
    L_UI:open("pageGuideCombinedTip", self.showTipData)
    if 0 < self.delayTime then
      L_UI:setTempTopGuideMask(true)
      self.waitDelay = true
      Timer.once(self.delayTime, function()
        if token ~= self.guideInputToken or not L_GuideManager:isGuideInputNodeLive(token) then
          return
        end
        self.waitDelay = false
        L_UI:setTempTopGuideMask(false)
        L_GuideManager:readyGuideInputNode(token)
      end, self)
    else
      L_GuideManager:readyGuideInputNode(token)
    end
  end
  if self.waitDelay then
    self.result = L_BevTree.taskResult.Running
    return self.result
  end
  if self.skipDetect then
    self.result = L_BevTree.taskResult.Running
    return self.result
  end
  if self.isDetectKeys then
    self:checkInputAction()
  else
    if self.isDetectLongPress then
      self:checkLongPressAction()
    else
    end
  end
  return self.result
end

function this:checkEffectFinished()
  if not self.waitSuccess then
    return
  end
  if not L_UI:checkPageOpen("pageGuideCombinedTip") then
    self.result = L_BevTree.taskResult.Success
  end
end

function this:checkInputAction()
  local keyCorrect = false
  if self.isDetectKeys then
    keyCorrect = L_GuideManager:isInputActionTriggered(self.guideInputToken)
  end
  if keyCorrect then
    self:dealKeyCorrect()
  end
end

function this:checkLongPressAction()
  local keyCorrect = false
  if self.isDetectLongPress then
    keyCorrect = keyCorrect or false
  end
  if keyCorrect then
    self:dealKeyCorrect()
  end
end

function this:dealKeyCorrect()
  local action = (not self.isDetectLongPress or not self.longPressKeys) and self.tempPressKeys and self.tempPressKeys[1]
  if not L_GuideManager:acceptGuideInputNode(self.guideInputToken, action) then
    return
  end
  self.bSendChecked = true
  printf("guide", "guide===输入监听完成,关闭界面")
  L_GuideManager:internalSendEvent(G_GuideClasses.GuideEvent.InputChecked, {
    guideInputContext = self.guideInputContext
  })
  self.waitSuccess = true
  self:closeTipPage(true)
end

function this:closeTipPage(graceful)
  if not L_GuideManager:canCloseGuideInputView(self.guideInputToken, "pageGuideCombinedTip", self.guideInputContext) then
    return
  end
  if not L_UI:checkPageOpen("pageGuideCombinedTip") then
    return
  end
  if graceful then
    local page = L_UI:getPage("pageGuideCombinedTip")
    if page and page.cls then
      page.cls:DoClose()
      return
    end
  end
  L_UI:close("pageGuideCombinedTip")
end

function this:dealDestroy(graceful)
  if not self.bSendChecked then
    self:closeTipPage(graceful)
  end
  if self.guideInputCheckedHandler then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.GuideInputChecked, self.guideInputCheckedHandler)
    self.guideInputCheckedHandler = nil
  end
  L_GuideManager:clearInputAction(self.guideInputToken)
  self:destory()
  L_GuideManager:releaseGuideInputNode(self.guideInputToken)
end

function this:onRequestFinish()
  if self.isDestory or self.waitSuccess then
    return
  end
  if not L_GuideManager:acceptGuideInputNode(self.guideInputToken, nil) then
    return
  end
  self.waitAction = false
  self.waitSuccess = true
  self:disposeTimer()
  self:closeTipPage(true)
end

function this:onReset()
  self.isDestory = true
  self:dealDestroy(false)
end

function this:onDestroy()
  self.isDestory = true
  self:dealDestroy(false)
end

function this:onFinish()
  self:dealDestroy(true)
  if self.isForce then
    if not self.guideInputToken then
      C_InputManager.DisableHighLevelControl()
    end
    L_GuideManager:guideInputDisable(self.guideInputToken)
  end
end

function this:destory()
  self:disposeTimer()
end

function this:disposeTimer()
  if self.showTimer ~= nil then
    Timer.remove(self.showTimer)
    self.showTimer = nil
  end
end

function this:checkUIShow()
  if self.result ~= L_BevTree.taskResult.Running then
    return
  end
  local isShow = L_GuideManager:checkCurrentAllPages(self.checkPages)
  if self.lastIsShow ~= isShow then
    self:setInputControl(isShow)
    self:syncBoardAlpha(isShow)
  end
  self.lastIsShow = isShow
end

function this:syncBoardAlpha(isShow)
  if not L_GuideManager:canCloseGuideInputView(self.guideInputToken, "pageGuideCombinedTip", self.guideInputContext) then
    return
  end
  if not L_UI:checkPageOpen("pageGuideCombinedTip") then
    return
  end
  local page = L_UI:getPage("pageGuideCombinedTip")
  if page and page.cls then
    page.cls:SetBoardAlpha(isShow and 1 or 0)
  end
end

function this:setInputControl(isControl)
  if self.isForce then
    if self.guideInputToken then
      L_GuideManager:setGuideInputActions(self.guideInputToken, isControl and (self.controlActions or {}) or {}, nil, "native")
      return
    end
    if isControl then
      if self.controlActions ~= nil and #self.controlActions > 0 then
        self.legacyInputRequest = L_GuideManager:guideLegacyInputEnable(self.tree, self.controlActions)
      end
    else
      L_GuideManager:releaseGuideLegacyInput(self.legacyInputRequest)
      self.legacyInputRequest = nil
    end
  end
end

function this:onControlSwitchReset()
  self.result = nil
  self.bSendChecked = false
  self.waitSuccess = false
  self.waitAction = false
  self.waitDelay = false
  self.lastIsShow = false
end

function this:onSuspend()
  self.isDestory = true
  self:dealDestroy(false)
end

function this:onResume()
  self.isDestory = false
  self.enableGamepad = nil
end

return this
