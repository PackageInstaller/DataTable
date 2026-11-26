local this = L_BevTree:registClass("guide.guideClick", L_BevTree.action)
local guideStuckTime = L_GameTpl:getGameConstTpl():getData("GUIDE_SKIP_BUTTON_DISPLAY_TIME", L_Const.GameTplType.int)
local _guideClickPathTpl = L_GameTpl:getGuideClickPathTpl()
local _guideWordsTpl = L_GameTpl:getGuideWordsTpl()
local tag = "guide"
local gamepadActionNameMap = {
  submit = "UI/Submit",
  rStick = "GamepadUI/Common_RStickMove",
  navSubmit = "NavigateSubmit",
  navAutoSubmit = "NavAutoSubmit"
}
local gamepadSwitchAreaEnum = {
  push = 1,
  pop = 2,
  replace = 3
}

function this:param()
  self.pageName = ""
  self.targetPath = ""
  self.guideClickPathId = 0
  self.effectPath = ""
  self.dimension = ""
  self.effectScale = ""
  self.offset = ""
  self.isShowEffectArrow = 0
  self.effectArrowDirection = 0
  self.isOnlyShowEffectArrow = 0
  self.delayPlayTime = 0
  self.headIcon = ""
  self.headDirection = 0
  self.tipsKey = ""
  self.storyTextId = ""
  self.arrowDirection = 0
  self.arrowPos = ""
  self.tipPos = ""
  self.tipOffset = ""
  self.showTime = 0
  self.skipCurTreeAfterShowTime = 0
  self.showKeys = ""
  self.longPressKeys = ""
  self.longPressTime = 0
  self.isHideMask = 0
  self.isListItem = 0
  self.isClickBlock = 0
  self.skipNotSave = 0
  self.useEventTransfer = 0
  self.inputActions = ""
  self.validPages = ""
  self.forceCloseRecoverInputOne = 0
  self.gamepadInputAction = ""
  self.gamepadSwitchAreaName = ""
  self.gamepadSwitchAreaType = 1
end

function this:parse()
  self.pageName = self:getParam("pageName")
  self.targetPath = self:getParam("targetPath")
  self.guideClickPathId = self:getParam("guideClickPathId", true) or 0
  self.effectPath = self:getParam("effectPath")
  self.effectScale = self:getParam("effectScale")
  self.offset = self:getParam("offset")
  local tempIsShowEffectArrow = self:getParam("isShowEffectArrow", true)
  self.isShowEffectArrow = tempIsShowEffectArrow ~= nil and tempIsShowEffectArrow ~= 0
  self.effectArrowDirection = self:getParam("effectArrowDirection", true) or 0
  local tempIsOnlyShowEffectArrow = self:getParam("isOnlyShowEffectArrow", true)
  self.isOnlyShowEffectArrow = tempIsOnlyShowEffectArrow ~= nil and tempIsOnlyShowEffectArrow ~= 0
  self.isListItem = self:getParam("isListItem", true)
  self.dimension = self:getParam("dimension")
  self.isUseListItem = self:getParam("isListItem", true) ~= 0
  self.isUseEventTransfer = self:getParam("useEventTransfer", true) == 0
  self.delayPlayTime = self:getParam("delayPlayTime", true) or 0
  self.isHideMask = self:getParam("isHideMask", true) ~= 0
  self.arrowDirection = self:getParam("arrowDirection", true) or 4
  self.arrowPos = self:getParam("arrowPos")
  self.tipPos = self:getParam("tipPos")
  self.tipsKey = self:getParam("tipsKey", true) or 0
  self.showKeys = self:getParam("showKeys")
  self.showTime = self:getParam("showTime", true) or 0
  local tempSkipCurTreeAfterShowTime = self:getParam("skipCurTreeAfterShowTime", true) or 0
  self.skipCurTreeAfterShowTime = 0 < tempSkipCurTreeAfterShowTime
  self.longPressKeys = self:getParam("longPressKeys")
  self.longPressTime = self:getParam("longPressTime", true) or 0
  self.delayTime = self:getParam("delayTime", true) or 0
  self.inputActions = self:getParam("inputActions")
  self.isClickBlock = self:getParam("isClickBlock", true)
  self.isClickBlock = self.isClickBlock ~= 0 and self.isClickBlock ~= nil
  self.isDestroy = false
  self.validPages = self:getParam("validPages") or ""
  self.skipNotSave = self:getParam("skipNotSave", true) or 0
  self.tipOffset = self:getParam("tipOffset")
  self.headDirection = self:getParam("headDirection", true) or 0
  self.storyTextId = self:getParam("storyTextId")
  self.headIcon = self:getParam("headIcon")
  self.forceCloseRecoverInputOne = self:getParam("forceCloseRecoverInputOne", true) ~= 0
  self.gamepadInputAction = self:getParam("gamepadInputAction")
  self.gamepadSwitchAreaName = self:getParam("gamepadAreaName")
  self.gamepadSwitchAreaType = self:getParam("gamepadAreaType", true) or gamepadSwitchAreaEnum.push
end

function this:logFailure(reason)
  if self.failureLogged or tonumber(self.tree.param.guideId) ~= 30023 then
    return
  end
  self.failureLogged = true
  local pageOpen = not string.isEmpty(self.pageName) and L_UI:checkPageOpen(self.pageName)
  local parentValid = self.parentTrans ~= nil and L_CommonUtil.isValid(self.parentTrans)
  local effectValid = self.effectGameObject ~= nil and L_CommonUtil.isValid(self.effectGameObject)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo(string.format("[GuideRace] event=guideClickFailure guideId=%s nodeId=%s reason=%s pageName=%s targetPath=%s pageOpen=%s loadingOpen=%s parentValid=%s effectValid=%s waitClick=%s waitDelay=%s isDestroy=%s", tostring(self.tree.param.guideId), tostring(self.id), tostring(reason), tostring(self.pageName), tostring(self.targetPath), tostring(pageOpen), tostring(L_UI:checkPageOpen("loading")), tostring(parentValid), tostring(effectValid), tostring(self.waitClick), tostring(self.waitDelay), tostring(self.isDestroy)), C_ELogModule.Guide)
  end
end

function this:onEnter()
  self.guideInputToken = L_GuideManager:beginGuideInputNode(self, "interactive")
  self.guideInputContext = nil
  self.failureLogged = false
  if self.isDestroy then
    self:logFailure("alreadyDestroyedOnEnter")
    self.result = L_BevTree.taskResult.Failure
    return
  end
  if self.guideClickPathId > 0 then
    local guideClickPathTpl = _guideClickPathTpl:getTplById(self.guideClickPathId)
    if guideClickPathTpl ~= nil then
      self.targetPath = _guideClickPathTpl:getPath(guideClickPathTpl)
    end
  end
  self.lastStuck = false
  self.result = L_BevTree.taskResult.Running
  self.parentTrans = nil
  self.waitClick = false
  self.waitDelay = false
  self.initGuideForGamepad = false
  self:blockAllAction()
  self:dealDetectKeys()
  self.curCheckTime = C_Time.time
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo(string.format("[GuideSkip] source=guideClick.onEnter guideId=%s isShow=false skipNotSave=nil reason=enter pageName=%s targetPath=%s", tostring(self.tree.param.guideId), tostring(self.pageName), tostring(self.targetPath)), C_ELogModule.Guide)
  end
  self:sendGuideEvent(G_GuideClasses.GuideEvent.ShowSkipGuide, {
    guideId = self.tree.param.guideId,
    isShow = false
  })
end

function this:dealDetectKeys()
  local tips = _guideWordsTpl:getWords(self.tipsKey)
  self.isDetectLongPress = not string.isEmpty(self.longPressKeys) and self.longPressTime > 0
  self.isDetectKeys = not string.isEmpty(self.showKeys)
  self.validPageTb = string.split(self.validPages, "|")
  table.insert(self.validPageTb, self.pageName)
  self.tempPressKeys = string.split(self.showKeys, "|")
  self:initKeyboardKeys()
  if self.gamepadInputAction == gamepadActionNameMap.rStick then
    self.gamepadRouletteSelected = false
    local token = self.guideInputToken
    
    function self.onGuideGamepadRouletteSelectHandler(...)
      if self.guideInputToken == token and L_GuideManager:isGuideInputNodeLive(token) then
        self:onGuideGamepadRouletteSelect(...)
      end
    end
    
    C_ExternalManager.AddEvent(C_EExternalEventType.GuideGamepadRouletteSelect, self.onGuideGamepadRouletteSelectHandler)
    local rouletteTargetPath = L_GuideManager:getRStickRouletteTargetPath()
    if rouletteTargetPath then
      self.targetPath = rouletteTargetPath
    end
  else
    self.gamepadRouletteSelected = true
  end
  self.isNavigateSubmit = false
  self.isNavigateAutoSubmit = self.gamepadInputAction == gamepadActionNameMap.navAutoSubmit
  if self.gamepadInputAction == gamepadActionNameMap.navSubmit or self.isNavigateAutoSubmit then
    self.isNavigateSubmit = true
    self.gamepadInputAction = gamepadActionNameMap.submit
  end
  if not string.isEmpty(self.gamepadInputAction) then
    self.gamepadkey = self.gamepadInputAction
  elseif not table.isEmpty(self.tempPressKeys) and not string.isEmpty(self.tempPressKeys[1]) then
    self.gamepadkey = self.tempPressKeys[1]
  else
    self.gamepadkey = self.longPressKeys
  end
  self.showTipData = {
    showTips = tips,
    showKeys = self.pressKeys or {},
    longPressKey = self.longPressKeysName,
    showTime = self.showTime,
    showEndTime = self.showTime + L_TimeUtil:getServerTime(),
    tipPos = self.tipPos,
    arrowDirection = self.arrowDirection,
    arrowPos = self.arrowPos,
    showPageName = self.pageName,
    validPages = self.validPageTb,
    tipOffset = self.tipOffset,
    headDirection = self.headDirection,
    storyTextId = self.storyTextId,
    headIcon = self.headIcon,
    gamepadkey = self.gamepadkey
  }
end

function this:checkUIShow()
  local isShow = self:checkAllPagesVisible(self.validPageTb)
  if L_CommonUtil.isValid(self.effectGameObject) then
    self.validPageTb = self.validPageTb or {}
    if self.lastIsShow ~= isShow then
      self.effectGameObject:SetActive(isShow)
    end
    self.lastIsShow = isShow
  end
  local isStuck = not self.isHideMask and C_Time.time - self.curCheckTime >= guideStuckTime
  if isStuck ~= self.lastStuck then
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo(string.format("[GuideSkip] source=guideClick.checkUIShow guideId=%s isShow=%s skipNotSave=%s elapsed=%s threshold=%s targetPagesReady=%s isHideMask=%s pageName=%s targetPath=%s inputActions=%s", tostring(self.tree.param.guideId), tostring(isStuck), tostring(self.skipNotSave), tostring(C_Time.time - self.curCheckTime), tostring(guideStuckTime), tostring(isShow), tostring(self.isHideMask), tostring(self.pageName), tostring(self.targetPath), tostring(self.inputActions)), C_ELogModule.Guide)
    end
    self:sendGuideEvent(G_GuideClasses.GuideEvent.ShowSkipGuide, {
      skipNotSave = self.skipNotSave,
      guideId = self.tree.param.guideId,
      isShow = isStuck
    })
    if not isStuck then
      self:dealHighInputAction()
    end
  end
  self.lastStuck = isStuck
  if not isShow then
    return
  end
  self:checkClickStuck()
  self:checkControlSchemeChange()
end

function this:checkClickStuck()
  local pageOpen = self:isTargetPageOpen(self.pageName)
  if not pageOpen then
    return
  end
  local page = L_UI:getPage(self.pageName)
  if page == nil or page.gameObject == nil then
    return
  end
  self.parentTrans = self:getParentTrans(page)
  if self.parentTrans == nil then
    return
  end
  if not self.parentTrans.gameObject.activeInHierarchy or not self.parentTrans.gameObject.activeSelf then
    return
  end
  if not self:isTargetButtonInteractable() then
    return
  end
  self.curCheckTime = C_Time.time
end

function this:isTargetButtonInteractable()
  local button = self.parentTrans.gameObject:GetComponentInParent(typeof(C_LButton))
  local allowed = button == nil or button:IsInteractable()
  return allowed
end

function this:execute()
  if string.isEmpty(self.effectPath) then
    printf(tag, "特效路径是空的forceClick必须配合特效使用  ID: " .. self.id)
    self:logFailure("effectPathEmpty")
    self.result = L_BevTree.taskResult.Failure
  end
  if string.find(self.effectPath, "pre_keyboardEffect") then
    printf(tag, "@guide pre_keyboardEffect没有适配多平台，需要开启使用联系相关程序")
    self:logFailure("unsupportedKeyboardEffect")
    self.result = L_BevTree.taskResult.Failure
  end
  if self.waitSkipCurTree then
    return self.result
  end
  self:checkWaitResult()
  if self.result == L_BevTree.taskResult.Success or self.result == L_BevTree.taskResult.Failure then
    return self.result
  end
  if self.waitSuccess or self.waitFailure then
    return self.result
  end
  if self.result == L_BevTree.taskResult.Running then
    self:checkUIShow()
  end
  if self.waitClick then
    if not L_GuideManager:acquireGuideInputNode(self.guideInputToken) then
      return self.result
    end
    if not L_CommonUtil.isValid(self.effectGameObject) and not self.waitDelay then
      self:dealClickFinished(true)
    end
    if self.startCheckInput then
      self:dealDetectInputAction()
    end
    return self.result
  end
  local page = L_UI:getPage(self.pageName)
  local pageOpen = self:isTargetPageOpen(self.pageName)
  if pageOpen then
    self.parentTrans = self:getParentTrans(page)
  else
    L_UI:setTempTopGuideMask(false)
    return L_BevTree.taskResult.Running
  end
  if self:shouldWaitAnimation(page) then
    if not self.isPlayingAnimation and not self.isDestroy then
      L_UI:setTempTopGuideMask(true)
    end
    self.isPlayingAnimation = true
    self.result = L_BevTree.taskResult.Running
    return L_BevTree.taskResult.Running
  end
  if not L_CommonUtil.isValid(self.parentTrans) then
    self.result = L_BevTree.taskResult.Running
    L_UI:setTempTopGuideMask(false)
    return L_BevTree.taskResult.Running
  end
  if not self.parentTrans.gameObject.activeInHierarchy or not self.parentTrans.gameObject.activeSelf then
    self.result = L_BevTree.taskResult.Running
    L_UI:setTempTopGuideMask(false)
    return L_BevTree.taskResult.Running
  end
  if not self:isTargetButtonInteractable() then
    self.result = L_BevTree.taskResult.Running
    L_UI:setTempTopGuideMask(false)
    return L_BevTree.taskResult.Running
  end
  if not L_GuideManager:acquireGuideInputNode(self.guideInputToken) then
    return self.result
  end
  self.waitClick = true
  self.waitDelay = true
  L_UI:setTempTopGuideMask(true)
  if self.delayPlayTime ~= nil and self.delayPlayTime > 0 then
    L_GuideManager:guideInputEnable(self.guideInputToken, {}, nil)
  end
  local token = self.guideInputToken
  Timer.once(self.delayPlayTime, function()
    if self.isDestroy or token ~= self.guideInputToken or not L_GuideManager:isGuideInputNodeLive(token) then
      return
    end
    L_UI:setTempTopGuideMask(false)
    if self.delayPlayTime ~= nil and self.delayPlayTime > 0 and not self:dealHighInputAction() then
      L_GuideManager:guideInputDisable(token)
    end
    if self.result == L_BevTree.taskResult.Failure then
      return self.result
    end
    self:dealEffect()
    self:dealArrowEffect()
    self:dealHighInputAction()
    self.waitDelay = false
    self.isPlayingAnimation = false
    self.startCheckInput = true
    self:checkControlSchemeChange()
    if not C_InputManager.IsEnableGamePad or self.initGuideForGamepad then
      L_GuideManager:readyGuideInputNode(token)
    end
  end, self)
  if self.refreshTimer == nil then
    self.refreshTimer = Timer.repeated(0.1, function()
      if token ~= self.guideInputToken or not L_GuideManager:isGuideInputNodeLive(token) then
        return
      end
      self:updateEffect()
    end)
  end
  return self.result
end

function this:skipCurTree()
  if not L_GuideManager:isOnDebugMode() then
    L_GuideManager:saveStepId(self.tree.param.guideId, 0)
  else
    L_GuideManager:clearAllControl()
    L_GuideManager:forceEndGuide(self.tree.param.guideId)
  end
end

function this:dealShowGuideClickTips(effectGameObject, dimension)
  if not self.showTipData or string.isEmpty(self.showTipData.showTips) and string.isEmpty(self.showTipData.storyTextId) then
    return
  end
  if not L_CommonUtil.isValid(self.parentTrans) then
    return
  end
  self.showTipData.parentTrans = self.parentTrans
  self.showTipData.effectGameobject = effectGameObject
  self.showTipData.effectSize = dimension
  if self.isNavigateAutoSubmit and C_InputManager.IsEnableGamePad then
    return
  end
  self.guideInputContext = L_GuideManager:createGuideInputContext(self.guideInputToken, true, "pageGuideClickTips")
  self.showTipData.guideInputContext = self.guideInputContext
  L_UI:open("pageGuideClickTips", self.showTipData)
end

function this:dealDetectInputAction()
  if self.result == L_BevTree.taskResult.Success or self.result == L_BevTree.taskResult.Failure then
    return
  end
  if not self.waitClick then
    return
  end
  if not self.waitAction and self.showTime ~= nil and self.showTime > 0 then
    self.waitAction = true
    self:disposeTimer()
    local token = self.guideInputToken
    self.showTimer = Timer.once(self.showTime, function()
      if token ~= self.guideInputToken or not L_GuideManager:isGuideInputNodeLive(token) then
        return
      end
      self.waitAction = false
      if self.skipCurTreeAfterShowTime then
        self.waitSkipCurTree = true
        self:skipCurTree()
        return
      end
      if self.isHideMask then
        self.waitFailure = true
      else
        if not L_GuideManager:acceptGuideInputNode(token, nil) then
          return
        end
        self.waitSuccess = true
      end
    end)
  end
  local keyCorrect = false
  if self.isDetectKeys then
    keyCorrect = L_GuideManager:isInputActionTriggered(self.guideInputToken)
  end
  if self.isDetectLongPress then
    keyCorrect = keyCorrect or false
  end
  if C_InputManager.IsEnableGamePad and not string.isEmpty(self.gamepadInputAction) then
    if self.gamepadInputAction == gamepadActionNameMap.rStick then
      keyCorrect = self.gamepadRouletteSelected
    elseif 0 < self.longPressTime then
      keyCorrect = L_GuideManager:getLongInputActionMaxTime(self.guideInputToken) > self.longPressTime
    else
      keyCorrect = L_GuideManager:isInputActionTriggered(self.guideInputToken)
    end
  end
  if keyCorrect then
    local action = (not C_InputManager.IsEnableGamePad or not self.gamepadkey) and self.tempPressKeys and self.tempPressKeys[1]
    if not L_GuideManager:acceptGuideInputNode(self.guideInputToken, action) then
      return
    end
    self.waitSuccess = true
    self.bSendEvent = true
    self:sendGuideEvent(G_GuideClasses.GuideEvent.GuideClickInputChecked)
  end
end

function this:disposeTimer()
  if self.showTimer ~= nil then
    Timer.remove(self.showTimer)
    self.showTimer = nil
  end
end

function this:closeRefreshTimer()
  if not self.refreshTimer then
    return
  end
  self.refreshTimer:destroy()
  self.refreshTimer = nil
end

function this:dealEffect()
  if self.result == L_BevTree.taskResult.Failure then
    return
  end
  if self.isDestroy then
    return
  end
  local page = L_UI:getPage(self.pageName)
  if page == nil then
    self:logFailure("pageMissingBeforeEffect")
    self.result = L_BevTree.taskResult.Failure
    return
  end
  local scale, dimension
  local offset = C_Vector2.zero
  local targetWorldPosition, targetRotation
  scale, dimension, offset, targetWorldPosition, targetRotation = L_EffectUtil.getEffectParams(self.effectScale, self.dimension, self.offset, self.parentTrans)
  local board = page.gameObject.transform:Find("board") or page.gameObject.transform:Find("Board")
  board = board or page.gameObject.transform
  self.effectGameObject = L_EffectUtil.playEffect(self.effectPath, board, scale, offset, dimension, targetWorldPosition, targetRotation)
  if L_CommonUtil.isValid(self.effectGameObject) and not self.isDestroy then
    local guideFxManager = self.effectGameObject:GetComponentInChildren(typeof(CS.Lens.Framework.UI.LGuideFxManager))
    if guideFxManager then
      self.scrollRect = self.parentTrans.gameObject:GetComponentInParent(typeof(C_LScrollRect))
      self.scrollView = self.parentTrans.gameObject:GetComponentInParent(typeof(CS.UnityEngine.UI.ScrollRect))
      self:setScrollDisable(true)
      self:changeLongPressStatus(false)
      guideFxManager.useMask = not self.isHideMask
      guideFxManager.useEventTransfer = self.isUseEventTransfer
      guideFxManager:SetGuideInputContext(L_GuideManager:createGuideInputContext(self.guideInputToken, false))
      if self.isClickBlock then
        guideFxManager:InitGuide()
      else
        guideFxManager:InitGuide(self.parentTrans.gameObject)
      end
      local token = self.guideInputToken
      
      function self.finishCallback(isDestroy)
        if token == self.guideInputToken and L_GuideManager:isGuideInputNodeLive(token) then
          self:dealClickFinished(isDestroy)
        end
      end
      
      guideFxManager:RemoveClickCheckHandler(self.finishCallback)
      guideFxManager:AddClickCheckHandler(self.finishCallback)
    end
  end
  if not self.isHideMask and not self.isDestroy then
    self:sendGuideEvent(G_GuideClasses.GuideEvent.GuideControlMouse, {key = "guideClick", isShow = true})
  end
  if tonumber(self.tree.param.guideId) == 30056 and self.pageName == "pageHomeLaborManage" then
    local diag = self.tree.guide30056Pos
    if diag then
      diag.createdAt = diag.createdAt or C_Time.time
      diag.record("effectCreated", self.id, self.parentTrans, self.effectGameObject, dimension, offset, targetWorldPosition)
    end
  end
  self:dealShowGuideClickTips(self.effectGameObject, dimension)
end

function this:dealArrowEffect()
  if self.effectGameObject == nil then
    return
  end
  L_EffectUtil.setArrowEffectParams(self.effectGameObject, self.isShowEffectArrow, self.effectArrowDirection, self.isOnlyShowEffectArrow)
end

function this:updateEffect()
  if not (self.parentTrans ~= nil and self.effectGameObject ~= nil and L_CommonUtil.isValid(self.effectGameObject)) or self.isDestroy then
    return
  end
  if not L_CommonUtil.isValid(self.parentTrans) then
    self:logFailure("targetDestroyed")
    self.result = L_BevTree.taskResult.Failure
    return
  end
  local scale, dimension
  local offset = C_Vector2.zero
  local targetWorldPosition, targetRotation
  scale, dimension, offset, targetWorldPosition, targetRotation = L_EffectUtil.getEffectParams(self.effectScale, self.dimension, self.offset, self.parentTrans)
  L_EffectUtil.setEffectParams(self.effectGameObject, scale, offset, dimension, targetWorldPosition, targetRotation)
  local guideFxManager = self.effectGameObject:GetComponentInChildren(typeof(CS.Lens.Framework.UI.LGuideFxManager))
  if guideFxManager ~= nil then
    guideFxManager:ResetMask()
  end
  if tonumber(self.tree.param.guideId) == 30056 and self.pageName == "pageHomeLaborManage" then
    local diag = self.tree.guide30056Pos
    if diag and diag.createdAt and not diag.stages.effectObserved and C_Time.time - diag.createdAt >= 1 then
      diag.record("effectObserved", self.id, self.parentTrans, self.effectGameObject, dimension, offset, targetWorldPosition)
    end
  end
end

function this:changeLongPressStatus(status)
  C_LButton.GlobalLongInteractable = status
end

function this:setScrollDisable(disable)
  if L_CommonUtil.isValid(self.scrollRect) then
    if disable then
      if self.previousDisableScroll == nil then
        self.previousDisableScroll = self.scrollRect.disableScroll
      end
      self.scrollRect.disableScroll = true
    elseif self.previousDisableScroll ~= nil then
      self.scrollRect.disableScroll = self.previousDisableScroll
    end
  end
  if L_CommonUtil.isValid(self.scrollView) then
    if disable then
      if self.previousScrollViewEnabled == nil then
        self.previousScrollViewEnabled = self.scrollView.enabled
      end
      self.scrollView.enabled = false
    elseif self.previousScrollViewEnabled ~= nil then
      self.scrollView.enabled = self.previousScrollViewEnabled
    end
  end
  if not disable then
    self.previousDisableScroll = nil
    self.previousScrollViewEnabled = nil
  end
end

function this:dealClickFinished(isDestroy)
  if self.isClickBlock then
    return
  end
  if isDestroy then
    self:logFailure("effectDestroyed")
    self.result = L_BevTree.taskResult.Failure
    if L_GuideManager:canCloseGuideInputView(self.guideInputToken, "pageGuideClickTips", self.guideInputContext) and L_UI:checkPageOpen("pageGuideClickTips") then
      L_UI:close("pageGuideClickTips")
    end
  else
    if not L_GuideManager:acceptGuideInputNode(self.guideInputToken, nil) then
      return
    end
    self.waitSuccess = true
    self:sendGuideEvent(G_GuideClasses.GuideEvent.GuideClickPass)
  end
end

function this:checkWaitResult()
  if not self.waitSuccess and not self.waitFailure then
    return
  end
  if not L_UI:checkPageOpen("pageGuideClickTips") then
    if self.waitSuccess then
      self.result = L_BevTree.taskResult.Success
    end
    if self.waitFailure then
      self:logFailure("waitFailure")
      self.result = L_BevTree.taskResult.Failure
    end
  end
end

function this:onReset()
  self.isDestroy = true
  if self.lastResult == L_BevTree.taskResult.Running then
    self:logFailure("treeReset")
  end
  self.bSendEvent = false
  self.result = L_BevTree.taskResult.Failure
  self:dealDestroy()
  self:disposeTimer()
end

function this:onDestroy()
  self.isDestroy = true
  self:doDestroy()
end

function this:doDestroy()
  self:dealDestroy()
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo(string.format("[GuideSkip] source=guideClick.doDestroy guideId=%s isShow=false skipNotSave=nil reason=destroy pageName=%s targetPath=%s", tostring(self.tree.param.guideId), tostring(self.pageName), tostring(self.targetPath)), C_ELogModule.Guide)
  end
  self:sendGuideEvent(G_GuideClasses.GuideEvent.ShowSkipGuide, {
    guideId = self.tree.param.guideId,
    isShow = false
  })
  if not self.isHideMask then
    self:sendGuideEvent(G_GuideClasses.GuideEvent.GuideControlMouse, {key = "guideClick", isShow = false})
  end
end

function this:onFinish()
  self.isDestroy = true
  self:doDestroy()
end

function this:onRequestFinish()
  if self.isDestroy or self.waitSuccess or self.waitFailure or self.waitSkipCurTree then
    return
  end
  if self.result ~= L_BevTree.taskResult.Running then
    return
  end
  self:disposeTimer()
  if not L_GuideManager:acceptGuideInputNode(self.guideInputToken, nil) then
    return
  end
  self.bSendEvent = true
  self.waitSuccess = true
  self:sendGuideEvent(G_GuideClasses.GuideEvent.GuideClickPass)
end

function this:dealDestroy()
  local ownsView = L_GuideManager:canCloseGuideInputView(self.guideInputToken, "pageGuideClickTips", self.guideInputContext)
  if L_CommonUtil.isValid(self.effectGameObject) and self.isDestroy then
    C_GameObject.DestroyImmediate(self.effectGameObject.gameObject)
  end
  if ownsView and L_UI:checkPageOpen("pageGuideClickTips") then
    L_UI:close("pageGuideClickTips")
  end
  self.bSendEvent = false
  self:clearInputActions()
  self:setScrollDisable(false)
  self:changeLongPressStatus(true)
  L_UI:setTempTopGuideMask(false)
  self:closeRefreshTimer()
  if not self.isSuspend then
    self:dealDisableHighInputAction()
  end
  if self.onGuideGamepadRouletteSelectHandler then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.GuideGamepadRouletteSelect, self.onGuideGamepadRouletteSelectHandler)
    self.onGuideGamepadRouletteSelectHandler = nil
  end
  L_GuideManager:releaseGuideInputNode(self.guideInputToken)
end

function this:blockAllAction()
  if not self.isHideMask then
    L_GuideManager:guideInputEnable(self.guideInputToken, {}, nil)
  end
end

function this:dealHighInputAction()
  if self.isDestroy then
    return
  end
  if self.guideInputToken and string.isEmpty(self.inputActions) and not self.isHideMask then
    local actions = {"UI/Click", "UI/Point"}
    local route = "target"
    if C_InputManager.IsEnableGamePad then
      local action = not string.isEmpty(self.gamepadInputAction) and self.gamepadInputAction or self.gamepadkey
      actions[#actions + 1] = not string.isEmpty(action) and action or "UI/Submit"
      route = self.isNavigateSubmit and "target" or "native"
    elseif self.isDetectKeys then
      for _, action in ipairs(self.tempPressKeys or {}) do
        actions[#actions + 1] = action
      end
      route = "native"
    elseif self.isDetectLongPress and not string.isEmpty(self.longPressKeys) then
      actions[#actions + 1] = self.longPressKeys
      route = "native"
    end
    L_GuideManager:setGuideInputActions(self.guideInputToken, actions, nil, route)
    return true
  end
  if not string.isEmpty(self.gamepadInputAction) and C_InputManager.IsEnableGamePad and not self.isHideMask then
    local actions = {}
    table.insert(actions, self.gamepadInputAction)
    L_GuideManager:setGuideInputActions(self.guideInputToken, actions, nil, self.isNavigateSubmit and "target" or "native")
    return true
  end
  if not string.isEmpty(self.inputActions) and not self.isHideMask then
    local actions = string.split(self.inputActions, "|")
    L_GuideManager:setGuideInputActions(self.guideInputToken, actions, nil, self.isDetectKeys and "native" or "target")
    return true
  end
  if string.isEmpty(self.inputActions) and not self.isHideMask and not self.forceCloseRecoverInputOne then
    L_GuideManager:guideInputDisable(self.guideInputToken)
  end
  return false
end

function this:dealDisableHighInputAction()
  if not self.isHideMask and not string.isEmpty(self.inputActions) and not self.forceCloseRecoverInputOne then
    L_GuideManager:guideInputDisable(self.guideInputToken)
  end
  if not self.isHideMask and string.isEmpty(self.inputActions) and not string.isEmpty(self.gamepadInputAction) then
    L_GuideManager:guideInputDisable(self.guideInputToken)
  end
end

function this:getParentTrans(page)
  local parentTrans
  if self.isUseListItem then
    parentTrans = self.tree.targetListItem.transform
  elseif string.isEmpty(self.targetPath) then
    parentTrans = page.transform
  else
    parentTrans = page.gameObject.transform:Find(self.targetPath)
  end
  return parentTrans
end

function this:initKeyboardKeys()
  if C_InputManager.IsEnableGamePad or self.isInitKeyboard then
    return
  end
  self.pressKeys = {}
  if self.isDetectKeys then
    L_GuideManager:registerInputAction(self.tempPressKeys, self.guideInputToken)
    printf(tag, "@guide listen events, presskey: " .. tostring(self.showKeys))
    for _, key in ipairs(self.tempPressKeys) do
      if not string.isEmpty(key) then
        local action = C_InputManager.GetAction(key)
        local str = ""
        if action ~= nil then
          str = C_InputManager.GetActionName(action)
          printf(tag, "@guide action name: " .. tostring(str))
        end
        if str ~= "" then
          table.insert(self.pressKeys, str)
        end
      end
    end
  end
  self.longPressKeysName = ""
  if self.isDetectLongPress then
    L_GuideManager:registerLongInputAction(self.longPressKeys, self.guideInputToken)
    local action = C_InputManager.GetAction(self.longPressKeys)
    local str = ""
    if action ~= nil then
      str = C_InputManager.GetActionName(action)
      printf(tag, "@guide action name: " .. tostring(str))
    end
    if str ~= "" then
      self.longPressKeysName = str
    end
    printf(tag, "@guide listen events, long presskey: " .. tostring(self.longPressKeys) .. "long press time: " .. tostring(self.longPressTime))
  end
  self.isInitKeyboard = true
end

function this:checkControlSchemeChange()
  if not ((not self.noCheckControlSchemeChange or self.enableGamepad == nil) and self.enableGamepad ~= C_InputManager.IsEnableGamePad and L_UI:checkPageOpen(self.pageName) and (L_UI:checkPageOpen("pageGuideClickTips") or self.isNavigateAutoSubmit or self.guideInputToken and self.showTipData) and L_CommonUtil.isValid(self.effectGameObject)) or not L_CommonUtil.isValid(self.parentTrans) then
    return
  end
  local guideFxManager = self.effectGameObject:GetComponentInChildren(typeof(CS.Lens.Framework.UI.LGuideFxManager))
  if not L_CommonUtil.isValid(guideFxManager) then
    return
  end
  if not L_GuideManager:acquireGuideInputNode(self.guideInputToken) then
    return
  end
  if not self.initGuideForGamepad then
    local hasInputBinding = true
    if not string.isEmpty(self.inputActions) and not self.isClickBlock and string.isEmpty(self.gamepadInputAction) then
      local inputAction = C_InputManager.GetAction(self.gamepadkey)
      hasInputBinding = C_InputManager.HasGamepadInputBinding(inputAction)
      if not hasInputBinding then
        self.gamepadkey = gamepadActionNameMap.submit
        self.gamepadInputAction = gamepadActionNameMap.submit
        self.showTipData.gamepadkey = self.gamepadkey
      end
    end
    if not string.isEmpty(self.gamepadSwitchAreaName) then
      local isReplace = self.gamepadSwitchAreaType == gamepadSwitchAreaEnum.replace
      local isPop = self.gamepadSwitchAreaType == gamepadSwitchAreaEnum.pop
      C_UIPageAreaStateMachine.instance:RequireSwitchArea(self.pageName, self.gamepadSwitchAreaName, isReplace, -1, -1, isPop)
    end
    if self.isNavigateSubmit or self.gamepadHasInput == false then
      guideFxManager:InitSubmitForGamepad(self.parentTrans.gameObject, self.isNavigateSubmit, self.isNavigateAutoSubmit)
    end
    self.initGuideForGamepad = true
  end
  if C_InputManager.IsEnableGamePad then
    local tempTb = {}
    table.insert(tempTb, self.gamepadkey)
    if self.longPressTime > 0 then
      L_GuideManager:registerLongInputAction(self.gamepadkey, self.guideInputToken)
    else
      L_GuideManager:registerInputAction(tempTb, self.guideInputToken)
    end
  elseif self.isDetectKeys and not table.isEmpty(self.tempPressKeys) then
    L_GuideManager:registerInputAction(self.tempPressKeys, self.guideInputToken)
  elseif self.isDetectLongPress and not table.isEmpty(self.longPressKeys) then
    L_GuideManager:registerLongInputAction(self.longPressKeys, self.guideInputToken)
  end
  self:dealHighInputAction()
  local needInitKeyboard = false
  if not self.isInitKeyboard then
    self:initKeyboardKeys()
    if self.isInitKeyboard then
      needInitKeyboard = true
      self.showTipData.showKeys = self.pressKeys
      self.showTipData.longPressKey = self.longPressKeysName
    end
  end
  if L_UI:checkPageOpen("pageGuideClickTips") then
    local tips = _guideWordsTpl:getWords(self.tipsKey)
    self.showTipData.showTips = tips
    local page = L_UI:getPage("pageGuideClickTips")
    page:refreshNormalTipsInfo(self.showTipData, needInitKeyboard)
  end
  self.enableGamepad = C_InputManager.IsEnableGamePad
  L_GuideManager:readyGuideInputNode(self.guideInputToken)
end

function this:onSuspend()
  self.enableGamepad = nil
  self.isDestroy = true
  self.isSuspend = true
  self:doDestroy()
end

function this:onResume()
  self.isDestroy = false
  self.isSuspend = false
  self.waitSuccess = false
  self.waitFailure = false
end

function this:onGuideGamepadRouletteSelect()
  self.gamepadRouletteSelected = true
end

function this:sendGuideEvent(eventName, data)
  if self.guideInputToken then
    data = data or {}
    data.guideInputToken = self.guideInputToken
    data.guideInputContext = self.guideInputContext
  end
  L_GuideManager:internalSendEvent(eventName, data)
end

function this:isTargetPageOpen(pageName)
  return L_GuideManager:checkPageOpen(pageName)
end

function this:checkAllPagesVisible(validPages)
  return L_GuideManager:checkCurrentAllPages(validPages)
end

function this:shouldWaitAnimation(page)
  return L_GuideManager:isPlayingEnterAnimation(page)
end

function this:clearInputActions()
  L_GuideManager:clearInputAction(self.guideInputToken)
end

return this
