local this = class("pageGuideSkip", G_UIPageBase)
local guideGroupTpl = L_GameTpl:getGuideGroupTpl()
local GAMEPAD_SKIP_LONG_ACTION = "GamepadUI_Option_Long"

function this.bind()
  return {
    tips = "",
    skipBtnActive = false,
    tipsActive = false,
    closeGuideActive = false,
    maskActive = false
  }
end

function this.methods()
  return {
    onClick_closeGuideBtn = function(self)
      self:onClick_closeGuideBtn()
    end,
    onClick_skipBtn = function(self)
      self:onSkipBtnClicked()
    end
  }
end

function this:preOpen()
  self._skipRequests = {}
  L_GuideManager:addListener(G_GuideClasses.GuideEvent.ShowSkipGuide, self.onShowSkipGuide, self)
  L_GuideManager:addListener(G_GuideClasses.GuideEvent.GuideEnd, self.onGuideRefresh, self)
  L_GuideManager:addListener(G_GuideClasses.GuideEvent.GuideRefresh, self.onGuideRefresh, self)
  self.onGamepadSkipLongHandle = handler(self, self.onGamepadSkipLong)
  C_InputManager.AddKeyListener(C_InputManager_KeyType.EGamepadUI_Option_Long, self.onGamepadSkipLongHandle)
  self.onControlSchemeChangeHandle = handler(self, self.onControlSchemeChange)
  C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self.onControlSchemeChangeHandle)
end

function this:close()
  self._skipPointerPress = nil
  self._skipPointerEventSystem, self._skipPointerEventData, self._skipPointerRaycasts = nil, nil, nil
  L_GuideManager:setGuideInputSkipEnabled(false)
  if self.guideModalContext then
    self.guideModalContext.closing()
  end
  L_GuideManager:removeListener(G_GuideClasses.GuideEvent.ShowSkipGuide, self.onShowSkipGuide, self)
  L_GuideManager:removeListener(G_GuideClasses.GuideEvent.GuideEnd, self.onGuideRefresh, self)
  L_GuideManager:removeListener(G_GuideClasses.GuideEvent.GuideRefresh, self.onGuideRefresh, self)
  self._skipRequests = {}
  self._nodeControlActive = false
  if self.onGamepadSkipLongHandle then
    C_InputManager.RemoveKeyListener(C_InputManager_KeyType.EGamepadUI_Option_Long, self.onGamepadSkipLongHandle)
    self.onGamepadSkipLongHandle = nil
  end
  if self.onControlSchemeChangeHandle then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self.onControlSchemeChangeHandle)
    self.onControlSchemeChangeHandle = nil
  end
  L_ShortCutManager:clearShortKeyFlag(self)
end

function this:getSkipRequest(guideId)
  self._skipRequests = self._skipRequests or {}
  local state = self._skipRequests[guideId]
  if state == nil then
    state = {nodeRequested = false, fallbackRequested = false}
    self._skipRequests[guideId] = state
  end
  return state
end

function this:findActiveSkipGuideId(preferredGuideId)
  local runningGuideIds = L_GuideManager:getRunningGuideIds()
  local runningGuideIdSet = {}
  local nodeGuideId, fallbackGuideId
  local anyNodeRequested = false
  local anyFallbackRequested = false
  
  local function preferGuideId(currentGuideId, guideId)
    if currentGuideId == nil or guideId == preferredGuideId then
      return guideId
    end
    return currentGuideId
  end
  
  for _, guideId in ipairs(runningGuideIds) do
    runningGuideIdSet[guideId] = true
    local state = self._skipRequests[guideId]
    if state then
      if state.nodeRequested then
        anyNodeRequested = true
        nodeGuideId = preferGuideId(nodeGuideId, guideId)
      end
      if state.fallbackRequested then
        anyFallbackRequested = true
        fallbackGuideId = preferGuideId(fallbackGuideId, guideId)
      end
    end
  end
  local staleGuideIds = {}
  for guideId in pairs(self._skipRequests) do
    if not runningGuideIdSet[guideId] then
      table.insert(staleGuideIds, guideId)
    end
  end
  for _, guideId in ipairs(staleGuideIds) do
    self._skipRequests[guideId] = nil
  end
  return nodeGuideId or fallbackGuideId, anyNodeRequested, anyFallbackRequested
end

function this:applySkipState(preferredGuideId, triggerSource)
  local guideId, anyNodeRequested, anyFallbackRequested = self:findActiveSkipGuideId(preferredGuideId)
  local state = guideId and self._skipRequests[guideId]
  local nodeRequested = state and state.nodeRequested or false
  local fallbackRequested = state and state.fallbackRequested or false
  local finalIsShow = anyNodeRequested or anyFallbackRequested
  local fallbackOnly = anyFallbackRequested and not anyNodeRequested
  self.bind.skipBtnActive = finalIsShow
  if not finalIsShow or self.guideId ~= guideId then
    self._skipPointerPress = nil
  end
  L_GuideManager:setGuideInputSkipEnabled(finalIsShow)
  self.bind.maskActive = anyNodeRequested
  if guideId then
    self.guideId = guideId
    local tpl = guideGroupTpl:getTplById(guideId)
    self.skipNotSave = guideGroupTpl:getIsRepeat(tpl)
  else
    self.guideId = nil
    self.skipNotSave = nil
  end
  if anyNodeRequested and not self._nodeControlActive and not L_GuideManager:getGuideInputPhase() then
    local actions = {
      "UI/Click",
      "UI/Point",
      "UI/Submit"
    }
    L_GuideManager:guideInputEnable(nil, actions, nil)
    L_GuideManager:internalSendEvent(G_GuideClasses.GuideEvent.GuideControlMouse, {key = "guideClick", isShow = true})
    self._nodeControlActive = true
  elseif not anyNodeRequested then
    self._nodeControlActive = false
  end
  local logKey = string.format("%s|%s|%s|%s|%s|%s", tostring(guideId), tostring(anyNodeRequested), tostring(anyFallbackRequested), tostring(finalIsShow), tostring(fallbackOnly), tostring(triggerSource))
  if C_MJLog.IsGuideInfoEnabled() and self._lastSkipStateLogKey ~= logKey then
    C_MJLog.LogInfo(string.format("[GuideSkip] source=pageGuideSkip.applySkipState guideId=%s nodeRequested=%s fallbackRequested=%s finalIsShow=%s triggerSource=%s nonBlockingFallback=%s selectedNodeRequested=%s selectedFallbackRequested=%s", tostring(guideId), tostring(anyNodeRequested), tostring(anyFallbackRequested), tostring(finalIsShow), tostring(triggerSource), tostring(fallbackOnly), tostring(nodeRequested), tostring(fallbackRequested)), C_ELogModule.Guide)
    self._lastSkipStateLogKey = logKey
  end
  self:refreshGamepadHint()
end

function this:onShowSkipGuide(data)
  if data == nil then
    return
  end
  local source = data.skipSource == "guideTreeTaskWatch" and "fallbackRequested" or "nodeRequested"
  if data.guideId == nil then
    for _, state in pairs(self._skipRequests or {}) do
      state[source] = data.isShow == true
    end
  else
    local state = self:getSkipRequest(data.guideId)
    state[source] = data.isShow == true
  end
  self:applySkipState(data.guideId, data.skipSource or "node")
end

function this:onSkipBtnClicked()
  if L_UI:checkPageOpen("pageCommonTip") then
    return
  end
  self._skipPointerPress = nil
  local guideId, skipNotSave = self.guideId, self.skipNotSave
  if not guideId then
    return
  end
  local runId = L_GuideManager:getGuideInputRun(guideId)
  local context = L_GuideManager:beginGuideInputModal(guideId)
  if L_GuideManager:getGuideInputPhase() and not context then
    return
  end
  self.guideModalContext = context
  self.guideModalShown, self.guideModalShortcutsReady = false, false
  self.guideModalPage, self.guideModalShortcutBinding = nil, nil
  
  local function targetIsCurrent()
    return runId == nil or L_GuideManager:isGuideInputRun(guideId, runId)
  end
  
  local function beginClose()
    if context then
      context.closing()
    end
  end
  
  if context then
    local onShown, onClosed
    
    function onShown(pageName)
      if pageName ~= "pageCommonTip" then
        return
      end
      L_UI:removeListener(L_UI.pageEvent.showed, onShown)
      if context.isLive() then
        self.guideModalShown = true
        context.ready(false, false)
        self:update()
      end
    end
    
    function onClosed(pageName)
      if pageName ~= "pageCommonTip" then
        return
      end
      L_UI:removeListener(L_UI.pageEvent.showed, onShown)
      L_UI:removeListener(L_UI.pageEvent.closed, onClosed)
      context.closed()
      if self.guideModalContext == context then
        self.guideModalContext = nil
        self.guideModalShown = false
        self.guideModalShortcutsReady = false
        self.guideModalPage, self.guideModalShortcutBinding = nil, nil
      end
    end
    
    L_UI:addListener(L_UI.pageEvent.showed, onShown)
    L_UI:addListener(L_UI.pageEvent.closed, onClosed)
  end
  local data_tip = {
    txtTitle = L_WordsTpl:getValue("notice_title_hint"),
    txtContent = L_WordsTpl:getValue("notice_guide_skip"),
    confirmCallback = function()
      if not targetIsCurrent() then
        beginClose()
        return
      end
      if context and (not (context.isLive() and context.canInput(C_InputManager.IsEnableGamePad and "UI/Submit" or "UI/Click", nil)) or not context.accept(nil)) then
        return
      end
      beginClose()
      
      local function respCb(isSuccess)
        if not isSuccess or not targetIsCurrent() then
          return
        end
        if not context and not L_GuideManager:getGuideInputPhase() then
          L_GuideManager:clearAllControl()
        end
        L_GuideManager:forceEndGuide(guideId)
        if (self.guideId == nil or self.guideId == guideId) and self.bind then
          self.bind.maskActive = false
          L_UI:close(self.pageName)
        end
      end
      
      if not L_GuideManager:isOnDebugMode() and not skipNotSave then
        L_GuideStore:req_updateGuideData(guideId, 0, respCb)
      else
        respCb(true)
      end
    end,
    cancelCallback = beginClose,
    closeCallback = beginClose,
    closeCallbackTemp = beginClose,
    pageClosedCallback = beginClose,
    overrideSortingOrder = 9520
  }
  L_GameUtil.showCommonTip(data_tip)
end

function this:findGuideModalShortcutBinding(page)
  if self.guideModalPage ~= page then
    self.guideModalPage, self.guideModalShortcutBinding = page, nil
  end
  if self.guideModalShortcutBinding then
    return self.guideModalShortcutBinding
  end
  local root = page and page.graphicRaycaster and page.graphicRaycaster.gameObject
  if not root then
    return nil
  end
  local bindings = root:GetComponentsInChildren(typeof(CS.Lens.Gameplay.UI.UIInputActionBinding), true)
  for index = 0, bindings.Length - 1 do
    local binding = bindings[index]
    if not binding.m_IsPage and binding.m_ModuleName == "moduleCommonTipSmall" and binding.runtimePageName == "pageCommonTip" then
      self.guideModalShortcutBinding = binding
      return binding
    end
  end
end

function this:isSkipPointerHit(position)
  local keyRect = self.bindComponents and self.bindComponents.keyGamepadRect
  if not L_CommonUtil.isValid(keyRect) then
    return false
  end
  local rect = keyRect.parent
  if not L_CommonUtil.isValid(rect) or not rect.gameObject.activeInHierarchy then
    return false
  end
  local button = rect:GetComponent(typeof(CS.Lens.Framework.UI.LButton))
  if not (button and button:IsActive() and button:IsInteractable()) or CS.Lens.Framework.UI.LButton.IsButtonLocked(button) then
    return false
  end
  local system = CS.UnityEngine.EventSystems.EventSystem.current
  local raycaster = self.graphicRaycaster
  if not (L_CommonUtil.isValid(system) and system.isActiveAndEnabled and raycaster) or not CS.UnityEngine.RectTransformUtility.RectangleContainsScreenPoint(rect, position, raycaster.eventCamera) then
    return false
  end
  if self._skipPointerEventSystem ~= system then
    self._skipPointerEventSystem = system
    self._skipPointerEventData = CS.UnityEngine.EventSystems.PointerEventData(system)
  end
  self._skipPointerRaycasts = self._skipPointerRaycasts or CS.System.Collections.Generic.List(CS.UnityEngine.EventSystems.RaycastResult)()
  self._skipPointerEventData.position = position
  self._skipPointerRaycasts:Clear()
  system:RaycastAll(self._skipPointerEventData, self._skipPointerRaycasts)
  if self._skipPointerRaycasts.Count == 0 then
    return false
  end
  local target = self._skipPointerRaycasts[0].gameObject
  return L_CommonUtil.isValid(target) and target.transform:IsChildOf(rect)
end

function this:isSkipPointerContextCurrent(phase, runId, guideId, system)
  return L_GuideManager:getGuideSkipPointerPhase() == phase and CS.UnityEngine.Application.isFocused and self.bind and self.bind.skipBtnActive and self.guideId == guideId and L_GuideManager:getGuideInputRun(guideId) == runId and CS.UnityEngine.EventSystems.EventSystem.current == system and not L_UI:checkPageOpen("pageCommonTip")
end

function this:handleSkipPointerGesture(phase, runId, pointerId, position, isDown, isUp)
  if isDown then
    self._skipPointerPress = nil
    local guideId = self.guideId
    local system = CS.UnityEngine.EventSystems.EventSystem.current
    if self:isSkipPointerHit(position) and self:isSkipPointerContextCurrent(phase, runId, guideId, system) then
      self._skipPointerPress = {
        phase = phase,
        runId = runId,
        guideId = guideId,
        pointerId = pointerId,
        system = system
      }
    end
  elseif isUp then
    local press = self._skipPointerPress
    self._skipPointerPress = nil
    if press and press.phase == phase and press.runId == runId and press.pointerId == pointerId and self:isSkipPointerContextCurrent(phase, runId, press.guideId, press.system) and self:isSkipPointerHit(position) and self:isSkipPointerContextCurrent(phase, runId, press.guideId, press.system) then
      self:onSkipBtnClicked()
    end
  end
end

function this:updateSkipPointer()
  local phase = L_GuideManager:getGuideSkipPointerPhase()
  if not (phase and CS.UnityEngine.Application.isFocused and self.bind and self.bind.skipBtnActive and self.guideId) or L_UI:checkPageOpen("pageCommonTip") then
    self._skipPointerPress = nil
    return
  end
  local runId = L_GuideManager:getGuideInputRun(self.guideId)
  local press = self._skipPointerPress
  if not runId or press and (press.phase ~= phase or press.runId ~= runId or press.guideId ~= self.guideId) then
    self._skipPointerPress = nil
    if not runId then
      return
    end
  end
  local input = CS.UnityEngine.Input
  if input.touchCount > 0 then
    if self._skipPointerPress and self._skipPointerPress.pointerId == -1 then
      self._skipPointerPress = nil
    end
    for index = 0, input.touchCount - 1 do
      local touch = input.GetTouch(index)
      local touchPhase = CS.UnityEngine.TouchPhase
      press = self._skipPointerPress
      if not press or press.pointerId == touch.fingerId then
        if touch.phase == touchPhase.Canceled then
          self._skipPointerPress = nil
        else
          self:handleSkipPointerGesture(phase, runId, touch.fingerId, touch.position, touch.phase == touchPhase.Began, touch.phase == touchPhase.Ended)
        end
      end
    end
  else
    if self._skipPointerPress and self._skipPointerPress.pointerId ~= -1 then
      self._skipPointerPress = nil
    end
    local position = input.mousePosition
    self:handleSkipPointerGesture(phase, runId, -1, C_Vector2(position.x, position.y), input.GetMouseButtonDown(0), input.GetMouseButtonUp(0))
  end
end

function this:update()
  self:updateSkipPointer()
  local context = self.guideModalContext
  if not (context and context.isLive()) or not self.guideModalShown then
    return
  end
  local page = L_UI:getPage("pageCommonTip")
  local binding = self:findGuideModalShortcutBinding(page)
  local machine = CS.Lens.Gameplay.UI.UIPageAreaStateMachine.instance
  local shortcutsReady = binding ~= nil and binding.isActiveAndEnabled and binding.inputEnabled and binding.runtimePageName == "pageCommonTip" and machine ~= nil and machine:IsBindingInCurrentArea(binding, false)
  if self.guideModalShortcutsReady ~= shortcutsReady then
    self.guideModalShortcutsReady = shortcutsReady
    context.ready(false, shortcutsReady)
  end
end

function this:onGamepadSkipLong(isPress)
  if not isPress then
    return
  end
  if not self.bind or not self.bind.skipBtnActive then
    return
  end
  if L_UI:checkPageOpen("pageCommonTip") then
    return
  end
  self:onSkipBtnClicked()
end

function this:onControlSchemeChange()
  self:refreshGamepadHint()
end

function this:refreshGamepadHint()
  if self.bind and self.bind.skipBtnActive and C_InputManager.IsEnableGamePad and self.bindComponents and self.bindComponents.keyGamepadRect then
    L_ShortCutManager:addShortKeyFlag(self, GAMEPAD_SKIP_LONG_ACTION, L_Const.AnchorType.Middle, self.bindComponents.keyGamepadRect, L_Vector3.new(0, 0), 1)
  else
    L_ShortCutManager:clearShortKeyFlag(self)
  end
end

function this:onClick_closeGuideBtn()
  local data_tip = {
    txtTitle = L_WordsTpl:getValue("ui_hintActivity_02"),
    txtContent = L_WordsTpl:getValue("ui_hintActivity_03"),
    confirmCallback = function()
      L_GuideManager:setGuideActive(false)
      L_GuideManager:stopAllGuide()
      if self.bind then
        self.bind.maskActive = false
      end
      L_UI:close(self.pageName)
    end,
    overrideSortingOrder = 9520
  }
  L_GameUtil.showCommonTip(data_tip)
end

function this:show()
  self._skipPointerPress = nil
  self._skipRequests = {}
  self._nodeControlActive = false
  self._lastSkipStateLogKey = nil
  self.bind.skipBtnActive = false
  self.bind.maskActive = false
  local isShowSkip = L_GameTpl:getGameConstTpl():getData("GUIDE_UI_SKIP_BUTTON_DISPLAY", L_Const.GameTplType.bool) and Unity.Debug.isDebugBuild
  self.bind.closeGuideActive = isShowSkip
  local guideIds = L_GuideManager:getRunningGuideIds()
  self.bind.tipsActive = isShowSkip and 0 < #guideIds
  self:refreshGamepadHint()
  if not self.bind.tipsActive then
    return
  end
  local idStr = table.concat(guideIds, ", ")
  self.bind.tips = idStr .. L_WordsTpl:getValue("notice_guide")
end

function this:onGuideRefresh(guideId)
  if guideId ~= nil then
    self._skipRequests[guideId] = nil
    if self.guideId == guideId then
      self.guideId = nil
    end
    self:applySkipState(guideId, "guideEnd")
  end
  if not self.bind.tipsActive then
    return
  end
  local guideIds = L_GuideManager:getRunningGuideIds()
  local idStr = table.concat(guideIds, ", ")
  self.bind.tips = idStr .. L_WordsTpl:getValue("notice_guide")
end

function this:escHandle()
end

return this
