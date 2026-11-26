local this = L_BevTree:registClass("guide.showGamepadRouletteSwitcher", L_BevTree.action)

function this:param()
  self.rouletteSwitchType = 1
  self.rouletteIndex = 0
  self.rouletteId = 0
end

function this:parse()
  self.rouletteIndex = self:getParam("rouletteIndex", true) or -1
  self.rouletteSwitchType = self:getParam("rouletteSwitchType", true) or G_GuideClasses.rouletteEnum.quickRoulette
  self.rouletteId = self:getParam("rouletteId", true) or -1
end

function this:onEnter()
  self.tipOpenGeneration = (self.tipOpenGeneration or 0) + 1
  self.tipOpenRequest = nil
  self.tipOpenFailed = false
  self.finishRequested = false
  self.isCleaningUp = false
  self.guideInputToken = L_GuideManager:beginGuideInputNode(self, "interactive")
  self.guideInputContext = nil
  self.waitRouletteReady = false
  self.rouletteOpenFailed = false
  if self.isDestory then
    self.result = L_BevTree.taskResult.Failure
    return
  end
  if self.guideInputToken == nil and L_UI:checkPageOpen(G_GuideClasses.rouletteMap[self.rouletteSwitchType].name) then
    self:onGuideInputChecked()
  else
    local token = self.guideInputToken
    
    function self.guideInputCheckedHandler()
      if token == nil then
        self:onGuideInputChecked()
      end
    end
    
    C_ExternalManager.AddEvent(C_EExternalEventType.GuideInputChecked, self.guideInputCheckedHandler)
    local validPages = {}
    for _, v in pairs(G_GuideClasses.rouletteMap) do
      table.insert(validPages, v.name)
    end
    local gamepadKey = "MainInput_ControllerQuickRoulette"
    local showKeys = {}
    table.insert(showKeys, gamepadKey)
    self.showTipData = {
      tipsKey = 57,
      showKeys = showKeys,
      validPages = validPages,
      isForce = true,
      gamepadKey = gamepadKey
    }
    L_GuideManager:setGuideInputActions(self.guideInputToken, showKeys, nil, "native")
    self.result = L_BevTree.taskResult.Running
  end
end

function this:execute()
  if self.isDestory then
    return self.result
  end
  if self.result ~= L_BevTree.taskResult.Running then
    return self.result
  end
  if self.tipOpenFailed then
    self.result = L_BevTree.taskResult.Failure
    L_GuideManager:endGuide(self.tree.param.guideId, true)
    return self.result
  end
  if self.finishRequested then
    if not L_GuideManager:canCloseGuideInputView(self.guideInputToken, "pageGuideCombinedTip", self.guideInputContext) or not L_UI:checkPageOpen("pageGuideCombinedTip") then
      self.result = L_BevTree.taskResult.Success
    end
    return self.result
  end
  if self.waitRouletteReady then
    if self.rouletteOpenFailed then
      self.result = L_BevTree.taskResult.Failure
      L_GuideManager:endGuide(self.tree.param.guideId, true)
      return self.result
    end
    local page = L_UI:getPage("pageControllerRouletteSwitcher")
    if page and L_UI:checkPageShown("pageControllerRouletteSwitcher") and not L_UI:checkPagePlayingAnim(page) and not L_UI:checkPageOpen("pageGuideCombinedTip") then
      self.result = L_BevTree.taskResult.Success
    end
    return self.result
  end
  if not L_GuideManager:acquireGuideInputNode(self.guideInputToken) then
    return self.result
  end
  if self.guideInputToken and L_UI:checkPageOpen(G_GuideClasses.rouletteMap[self.rouletteSwitchType].name) then
    L_GuideManager:readyGuideInputNode(self.guideInputToken)
    self:onGuideInputChecked()
    return self.result
  end
  if (not self.tipOpenRequest or not self.tipOpenRequest.pending) and not L_UI:checkPageOpen("pageGuideCombinedTip") then
    local token = self.guideInputToken
    self.guideInputContext = L_GuideManager:createGuideInputContext(token, true, "pageGuideCombinedTip")
    local request = {
      generation = self.tipOpenGeneration,
      token = token,
      context = self.guideInputContext,
      options = self.showTipData,
      pending = true
    }
    self.tipOpenRequest = request
    if self.guideInputContext then
      local isLive = self.guideInputContext.isLive
      
      function self.guideInputContext.isLive()
        return not request.cancelled and isLive()
      end
      
      local closing = self.guideInputContext.closing
      
      function self.guideInputContext.closing(...)
        if not self:isTipRequestCurrent(request) then
          return false
        end
        if not self.waitRouletteReady then
          self:onGuideInputChecked()
        end
        return closing(...)
      end
    end
    self.showTipData.guideInputContext = self.guideInputContext
    L_UI:open("pageGuideCombinedTip", self.showTipData, function(success)
      request.pending = false
      local current = self:isTipRequestCurrent(request)
      if not (success and current) or self.finishRequested then
        if not self:closeTipPage(false, request) and request.context then
          request.context.closed()
        end
        if current and not success then
          self.tipOpenFailed = true
        end
        if self.tipOpenRequest == request then
          self.tipOpenRequest = nil
        end
      end
    end)
    L_GuideManager:readyGuideInputNode(token)
  end
  return self.result
end

function this:dealDestroy()
  self.isCleaningUp = true
  local request = self.tipOpenRequest
  if request then
    request.cancelled = true
  end
  if not self:closeTipPage(false, request) and request and request.context then
    request.context.closed()
  end
  self.tipOpenRequest = nil
  if self.guideInputCheckedHandler then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.GuideInputChecked, self.guideInputCheckedHandler)
    self.guideInputCheckedHandler = nil
  end
  L_GuideManager:guideInputDisable(self.guideInputToken)
  L_GuideManager:releaseGuideInputNode(self.guideInputToken)
end

function this:onReset()
  self.isDestory = true
  self:dealDestroy()
end

function this:onDestroy()
  self.isDestory = true
  self:dealDestroy()
end

function this:onFinish()
  self:dealDestroy()
end

function this:onSuspend()
  self.isDestory = true
  self:dealDestroy()
end

function this:onResume()
  self.isDestory = false
end

function this:onRequestFinish()
  if self.isDestory or self.isCleaningUp or self.finishRequested or self.result ~= L_BevTree.taskResult.Running then
    return
  end
  if not L_GuideManager:acceptGuideInputNode(self.guideInputToken, nil) then
    return
  end
  self.finishRequested = true
  self:closeTipPage(true)
end

function this:isTipRequestCurrent(request)
  return self.tipOpenRequest == request and self.tipOpenGeneration == request.generation and self.guideInputToken == request.token and not request.cancelled and not self.isDestory and not self.isCleaningUp and L_GuideManager:isGuideInputNodeLive(request.token)
end

function this:closeTipPage(graceful, request)
  request = request or self.tipOpenRequest
  if not request then
    return false
  end
  local page = L_UI:getPage("pageGuideCombinedTip")
  local ok, options = pcall(function()
    local value = page and page.options
    return value and (value.table or value)
  end)
  if not ok or not options then
    return false
  end
  local context = options.guideInputContext
  if request.context then
    local expected = request.context
    if not context or context.runId ~= expected.runId or context.phaseId ~= expected.phaseId or context.nodeId ~= expected.nodeId or context.viewId ~= expected.viewId then
      return false
    end
  elseif options ~= request.options then
    return false
  end
  if not L_UI:checkPageOpen("pageGuideCombinedTip") then
    return false
  end
  if graceful and page and page.cls then
    page.cls:DoClose()
    return true
  end
  L_UI:close("pageGuideCombinedTip")
  return true
end

function this:onGuideInputChecked()
  if self.isDestory or self.isCleaningUp or self.finishRequested then
    return
  end
  if not L_GuideManager:acceptGuideInputNode(self.guideInputToken, nil) then
    return
  end
  local request = self.tipOpenRequest
  if request and request.pending and not L_UI:checkPageOpen("pageGuideCombinedTip") then
    request.cancelled = true
    if request.context then
      request.context.closed()
    end
  end
  local guideRouletteId
  if self.rouletteId > 0 then
    guideRouletteId = self.rouletteId
  end
  if L_UI:checkPageOpen("pageControllerRouletteSwitcher") then
    L_GuideManager:internalSendEvent(G_GuideClasses.GuideEvent.GuideGamepadRouletteUpdate, {
      guideInputContext = self.guideInputToken and L_GuideManager:createGuidePhaseViewContext(self.tree) or nil,
      guideTargetIndex = self.rouletteIndex
    })
  else
    local token = self.guideInputToken
    L_UI:open("pageControllerRouletteSwitcher", {
      guideTb = {
        guideInputContext = self.guideInputToken and L_GuideManager:createGuidePhaseViewContext(self.tree) or nil,
        guideTargetIndex = self.rouletteIndex,
        guideSwitchName = G_GuideClasses.rouletteMap[self.rouletteSwitchType].name,
        guideOnlyGamepad = G_GuideClasses.rouletteMap[self.rouletteSwitchType].onlyGamepad,
        guideRouletteId = guideRouletteId
      }
    }, function(success)
      if not (not success and token ~= nil and token == self.guideInputToken and L_GuideManager:isGuideInputNodeLive(token)) or self.isDestory or self.isCleaningUp or self.finishRequested then
        return
      end
      self.rouletteOpenFailed = true
    end)
  end
  if self.guideInputToken then
    self.waitRouletteReady = true
    self.result = L_BevTree.taskResult.Running
  else
    self.result = L_BevTree.taskResult.Success
  end
end

return this
