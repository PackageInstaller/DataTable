local this = L_BevTree:registClass("guide.showInfoWindow", L_BevTree.action)
local pageType = {default = 0, typeOne = 1}
local pageTypeToPageName = {
  [pageType.default] = "pageGuideInfoWindow",
  [pageType.typeOne] = "pageGuideBossInfo"
}

function this:param()
  self.guidePic = ""
  self.tutorialId = 0
  self.showTime = 0
  self.pageType = 0
end

function this:parse()
  self.guidePic = self:getParam("guidePic")
  self.tutorialId = self:getParam("tutorialId", true) or 0
  self.showTime = self:getParam("showTime", true) or 0
  self.pageType = self:getParam("pageType", true) or 0
  self.pageName = pageTypeToPageName[self.pageType]
end

function this:onEnter()
  self.guideInputToken = L_GuideManager:beginGuideInputNode(self, "interactive")
  self.guideInputContext = nil
  self.tutorialInputContext = nil
  self.tutorialComplete = false
  self.waitTutorial = false
  self.waitGuideInfoClose = false
  self.showInfoGuidPic = nil
  self.isDestroy = false
  L_GuideManager:addListener(G_GuideClasses.GuideEvent.TutotialGuideEnd, self.onTutotialGuideEnd, self)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("guide.showInfoWindow onEnter = " .. tostring(self.tree.param.guideId), C_ELogModule.Guide)
  end
  self.mainTutorialKeyHandler = self.mainTutorialKeyHandler or handler(self, self.onTutotialGuideEnd)
  if string.isEmpty(self.guidePic) and self.tutorialId == 0 then
    self.result = L_BevTree.taskResult.Failure
  else
    self.result = L_BevTree.taskResult.Running
  end
end

function this:execute()
  if self.isDestroy then
    return self.result
  end
  if self.result == L_BevTree.taskResult.Running then
    if self.waitGuideInfoClose then
      return self.result
    end
    if self.waitTutorial then
      return self.result
    end
    if not L_GuideManager:acquireGuideInputNode(self.guideInputToken) then
      return self.result
    end
    if self.tutorialId ~= 0 and not self.tutorialComplete then
      self:dealTutorial()
      return self.result
    end
    if not string.isEmpty(self.guidePic) or self.showInfoGuidPic ~= nil then
      self:dealOpenGuideInfoWindow()
    elseif self.tutorialComplete then
      L_GuideManager:acceptGuideInputNode(self.guideInputToken, nil)
      self.result = L_BevTree.taskResult.Success
    end
  end
  return self.result
end

function this:onTutotialGuideEnd(isPress)
  if self.guideInputToken then
    if not L_GuideManager:isGuideInputNodeLive(self.guideInputToken) then
      return
    end
    if type(isPress) == "boolean" then
      if isPress then
        L_GuideManager:internalSendEvent(G_GuideClasses.GuideEvent.TutotialGuideEnd, {
          guideInputContext = self.guideInputContext,
          requestClose = true
        })
      end
      return
    end
    if type(isPress) ~= "table" or isPress.guideInputContext ~= self.guideInputContext or isPress.requestClose then
      return
    end
    self:disposeTimer()
    self.waitTutorial = false
    self.tutorialComplete = true
    if isPress.isTimeout then
      if L_GuideManager:acceptGuideInputNode(self.guideInputToken, nil) then
        self.result = L_BevTree.taskResult.Success
      end
    else
      L_GuideManager:releaseGuideInputNode(self.guideInputToken)
      self.guideInputToken = L_GuideManager:beginGuideInputNode(self, "interactive")
      self.guideInputContext = nil
    end
    return
  end
  self:disposeTimer()
  if not self.isDestroy then
    self:dealOpenGuideInfoWindow()
  end
  self.waitTutorial = false
end

function this:dealTutorial()
  self.waitTutorial = true
  local token = self.guideInputToken
  self.guideInputContext = L_GuideManager:createGuideInputContext(token, true, "moduleTutorialUnlock")
  self.tutorialInputContext = self.guideInputContext
  if token then
    L_GuideManager:setGuideInputActions(token, {
      "MainInput/MainTutorial",
      "UI/Click",
      "UI/Point",
      "UI/Submit"
    }, nil, "guide")
    
    function self.mainTutorialKeyHandler(isPress)
      if token == self.guideInputToken and L_GuideManager:isGuideInputNodeLive(token) then
        self:onTutotialGuideEnd(isPress)
      end
    end
  end
  local args = CS.Lens.Gameplay.UI.ModuleTutorialEventArgs()
  args.luaTable = {
    guideInputContext = self.guideInputContext,
    tutorialId = self.tutorialId,
    showTime = self.showTime,
    guideId = self.tree.param.guideId,
    mainTutorialKeyHandler = self.mainTutorialKeyHandler
  }
  C_ExternalManager.DispatchEvent(C_EExternalEventType.GuideTutorialStart, args)
  local tutorialTpl = L_GameTpl:getTutorialTpl()
  local tutorialConfig = tutorialTpl:getTplById(self.tutorialId)
  self.showInfoGuidPic = tutorialTpl:getGuidePicId(tutorialConfig)
  self:disposeTimer()
  L_GuideManager:readyGuideInputNode(token)
  if token == nil then
    self.tutorialTimer = Timer.once(self.showTime, function()
      if token ~= self.guideInputToken or self.isDestroy then
        return
      end
      self.result = L_BevTree.taskResult.Success
      self.waitTutorial = false
    end)
  end
end

function this:dealOpenGuideInfoWindow()
  if not L_GuideManager:acquireGuideInputNode(self.guideInputToken) then
    return
  end
  local status = L_UI:getPageStatus(self.pageName)
  if not status or status == "closed" then
    L_GuideManager:setWorldPause(true, self.tree.param.guideId)
    local pic = string.split(self.guidePic, "|")
    if self.showInfoGuidPic ~= nil then
      pic = self.showInfoGuidPic
    end
    local token = self.guideInputToken
    local actionMap = self.pageType == pageType.typeOne and "PageGuideBossInfo/" or "PageGuideInfoWindow/"
    if token then
      L_GuideManager:setGuideInputActions(token, {
        "UI/Click",
        "UI/Point",
        "UI/Submit",
        "UI/Cancel",
        actionMap .. "CloseGuideInfoWindow",
        actionMap .. "ShowPreviousGuideInfo",
        actionMap .. "ShowNextGuideInfo"
      }, nil, "guide")
    end
    self.guideInputContext = L_GuideManager:createGuideInputContext(token, true, self.pageName)
    local context = self.guideInputContext
    L_UI:open(self.pageName, {
      pics = pic,
      guideInputContext = context,
      finishCallback = function()
        if token ~= self.guideInputToken or not L_GuideManager:isGuideInputNodeLive(token) then
          return
        end
        if not L_GuideManager:acceptGuideInputNode(token, nil) then
          return
        end
        self.waitGuideInfoClose = false
        self.result = L_BevTree.taskResult.Success
      end
    })
    self.waitGuideInfoClose = true
    L_GuideManager:readyGuideInputNode(token)
  end
end

function this:doDestroy()
  self:dispose()
  L_GuideManager:removeListener(G_GuideClasses.GuideEvent.TutotialGuideEnd, self.onTutotialGuideEnd)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("guide.showInfoWindow doDestroy = " .. tostring(self.tree.param.guideId), C_ELogModule.Guide)
  end
  local args = CS.Lens.Gameplay.UI.ModuleTutorialEventArgs()
  args.luaTable = {
    guideInputContext = self.tutorialInputContext,
    guideId = self.tree.param.guideId
  }
  C_ExternalManager.DispatchEvent(C_EExternalEventType.GuideTutorialEnd, args)
end

function this:onDestroy()
  self:doDestroy()
end

function this:onReset()
  self:doDestroy()
end

function this:onFinish()
  if self.tutorialInputContext then
    self:doDestroy()
  else
    self:dispose()
  end
end

function this:onSuspend()
  self:doDestroy()
end

function this:onResume()
  self.isDestroy = false
end

function this:dispose()
  self.isDestroy = true
  if self.waitGuideInfoClose and L_GuideManager:canCloseGuideInputView(self.guideInputToken, self.pageName, self.guideInputContext) and L_UI:checkPageOpen(self.pageName) then
    L_UI:close(self.pageName)
  end
  L_GuideManager:removeListener(G_GuideClasses.GuideEvent.TutotialGuideEnd, self.onTutotialGuideEnd, self)
  L_GuideManager:setWorldPause(false, self.tree.param.guideId)
  self:disposeTimer()
  L_GuideManager:releaseGuideInputNode(self.guideInputToken)
end

function this:disposeTimer()
  if self.tutorialTimer ~= nil then
    Timer.remove(self.tutorialTimer)
    self.tutorialTimer = nil
  end
end

return this
