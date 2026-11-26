local this = {}
local GAMEPAD_SKIP_LONG_ACTION = "GamepadUI/GamepadUI_Option_Long"
local confirmActions = {
  "UI/Submit",
  "UI/Click",
  "MainInput/MainBack"
}
local modalConfirmActions = {
  "UI/Submit",
  "UI/Cancel",
  "UI/Click",
  "MainInput/MainBack",
  GAMEPAD_SKIP_LONG_ACTION
}

local function actionName(name)
  if name == nil or name == "" or name == "guide_all" or string.find(name, "/", 1, true) then
    return name
  end
  if name == "GamepadUI_Option_Long" then
    return GAMEPAD_SKIP_LONG_ACTION
  end
  local action = C_InputManager.GetAction(name)
  if action ~= nil and action.actionMap ~= nil and action.name ~= nil and action.name ~= "" and action.actionMap.name ~= nil and action.actionMap.name ~= "" then
    return action.actionMap.name .. "/" .. action.name
  end
  return (string.gsub(name, "_", "/", 1))
end

local function copyActions(actions)
  local result, seen = {}, {}
  for _, name in ipairs(actions or {}) do
    name = actionName(name)
    if name ~= "" and not seen[name] then
      seen[name] = true
      result[#result + 1] = name
    end
  end
  return result
end

function this:guideInputActionName(name)
  return actionName(name)
end

local function frame()
  return C_Time.frameCount
end

local function isButton(control)
  local controlType = control:GetType()
  while controlType ~= nil do
    if controlType.FullName == "UnityEngine.InputSystem.Controls.ButtonControl" then
      return true
    end
    controlType = controlType.BaseType
  end
  return false
end

function this:initGuideInput()
  if self._guideInputApplyPending then
    CS.UnityEngine.InputSystem.InputSystem.onBeforeUpdate("-", self._guideInputApplyPending.handle)
    self._guideInputApplyPending = nil
  end
  self._guideInputRuns = {}
  self._guideInputSerial = 0
  self._guideInputApplied = nil
  self._guideInputMouseShown = nil
  self._guideLegacyInputActions = nil
  self._guideLegacyInputActionMap = nil
  self._guideLegacyInputMouseShown = nil
  self._guideLegacyMouseOwners = nil
  self._guideLegacyInputRequest = nil
  self._guideInputSuspended = false
  self._guideInputSuspensionOwners = {}
  self._guideNetworkTipPage = nil
  self._guideNetworkTipDisposed = false
  self._guideInputSuspensionPhase = nil
  self._guideInputSuspensionApplied = false
  self._guideInputSuspensionTouchBaseline = nil
end

function this:isGuideInputSuspended()
  return self._guideInputSuspensionPhase ~= nil
end

function this:refreshGuideNetworkTipInput()
  if self._guideNetworkTipDisposed then
    return
  end
  local status = CS.Azur.Gameplay.UI.EUIStatus
  
  local function isActive(page)
    return page ~= nil and page.gameObject ~= nil and (page.gameObject.activeSelf or page.status ~= status.Closed and page.status ~= status.Hide and page.status ~= status.None)
  end
  
  local page = C_UIMgr.GetPage("pageNetCommonTip")
  if not isActive(page) then
    page = isActive(self._guideNetworkTipPage) and self._guideNetworkTipPage or nil
  end
  local changed = self._guideNetworkTipPage ~= page
  self._guideNetworkTipPage = page
  local hasOwner = next(self._guideInputRuns) ~= nil or self._guideLegacyInputRequest ~= nil or self._guideInputSuspensionPhase ~= nil
  self:setGuideInputSuspended(page ~= nil and hasOwner, "networkTip")
  if changed and self._guideInputSuspensionPhase then
    self:guardGuideInput(self._guideInputSuspensionPhase, modalConfirmActions)
  end
end

function this:setGuideInputSuspended(suspended, owner)
  owner = owner or "reconnectFailure"
  self._guideInputSuspensionOwners = self._guideInputSuspensionOwners or {}
  self._guideInputSuspensionOwners[owner] = suspended and true or nil
  suspended = next(self._guideInputSuspensionOwners) ~= nil
  if self._guideInputSuspended == suspended then
    return
  end
  self._guideInputSuspended = suspended
  self:resetGuideInputEventState()
  if suspended then
    if self._guideInputSuspensionTouchBaseline == nil then
      self._guideInputSuspensionTouchBaseline = C_ScreenTouch.GetEnabled()
    end
    self._guideInputSuspensionPhase = {
      id = self:nextGuideInputId(),
      guards = {},
      guardFrame = frame()
    }
    self:setGuideInputFocusListener(true)
    self:guardGuideInput(self._guideInputSuspensionPhase, modalConfirmActions)
  elseif self._guideInputSuspensionPhase then
    local actions = copyActions(modalConfirmActions)
    for _, name in ipairs(self._guideLegacyInputActions or {}) do
      actions[#actions + 1] = name
    end
    for _, run in pairs(self._guideInputRuns) do
      if run.phase then
        for _, name in ipairs(run.phase.owner and run.phase.owner.actions or run.phase.defaults) do
          actions[#actions + 1] = name
        end
      end
    end
    self:guardGuideInput(self._guideInputSuspensionPhase, actions)
  end
  self:applyGuideInput(true)
end

function this:applyGuideInputSuspension(force)
  local phase = self._guideInputSuspensionPhase
  local ready = self._guideInputSuspended and self._guideInputHasFocus ~= false and not next(phase.guards) and frame() > phase.guardFrame
  if self._guideNetworkTipPage and self._guideNetworkTipPage.status ~= CS.Azur.Gameplay.UI.EUIStatus.Showed then
    ready = false
  end
  local actions = ready and {
    "UI/Click",
    "UI/Point",
    "UI/Submit",
    "UI/Cancel",
    "UI/Navigate"
  } or {}
  phase.effectiveActions = copyActions(actions)
  self:setGuideNavigationBlocked(not ready)
  C_ScreenTouch.SetEnabled(true)
  local isShow = self._guideInputSuspended and self._guideInputHasFocus ~= false
  if self._guideInputMouseShown ~= isShow then
    self._guideInputMouseShown = isShow
    self._event:send(G_GuideClasses.GuideEvent.GuideControlMouse, {key = "guideClick", isShow = isShow})
  end
  local signature = "suspended:" .. tostring(phase.id) .. ":" .. table.concat(actions, "|")
  if force or self._guideInputApplied ~= signature then
    self._guideInputApplied = signature
    C_InputManager.EnableHighLevelControl(copyActions(actions), nil)
  end
  self._guideInputSuspensionApplied = true
end

function this:disposeGuideInputSuspension()
  self._guideNetworkTipDisposed = true
  self._guideNetworkTipPage = nil
  self._guideInputSuspensionOwners = {}
  self._guideInputSuspended = false
  self._guideInputSuspensionPhase = nil
  self._guideInputSuspensionApplied = false
  self._guideLegacyInputMouseShown, self._guideLegacyMouseOwners = nil, nil
  if self._guideInputScreenTouchBaseline == nil and self._guideInputSuspensionTouchBaseline ~= nil then
    C_ScreenTouch.SetEnabled(self._guideInputSuspensionTouchBaseline)
  end
  self._guideInputSuspensionTouchBaseline = nil
  self:applyGuideInput(true)
end

function this:rememberGuideLegacyMouseRequest(data)
  if not data or type(data.isShow) ~= "boolean" then
    return
  end
  local phase = self:getGuideInputPhase()
  if phase and not phase.isLegacyModal then
    return
  end
  local owners = {}
  if data.isShow then
    for _, run in pairs(self._guideInputRuns) do
      owners[run] = true
    end
  end
  if phase then
    phase.legacyMouseShown, phase.legacyMouseOwners = data.isShow, owners
  else
    self._guideLegacyInputMouseShown, self._guideLegacyMouseOwners = data.isShow, owners
  end
end

function this:resolveGuideLegacyMouse()
  if not (self._guideInputHasFocus ~= false and CS.UnityEngine.Application.isFocused) or self.inSimpleReconnecting then
    return false
  end
  if self._guideLegacyInputMouseShown ~= true then
    return false
  end
  for run in pairs(self._guideLegacyMouseOwners or {}) do
    if self._guideInputRuns[run.tree] == run then
      return true
    end
  end
  return false
end

function this:updateGuideLegacyMouse()
  local shown = self:resolveGuideLegacyMouse()
  if self:isGuideInputSuspended() then
    shown = self._guideInputSuspended and self._guideInputHasFocus ~= false
  elseif self:getGuideInputPhase() then
    self:updateGuideInputMouse()
    return
  end
  if self._guideInputMouseShown ~= shown then
    self._guideInputMouseShown = shown
    self._event:send(G_GuideClasses.GuideEvent.GuideControlMouse, {key = "guideClick", isShow = shown})
  end
end

function this:setGuideLegacyInputRequest(actions, blockedActions, run)
  local request = {
    id = self:nextGuideInputId(),
    actions = copyActions(actions),
    blockedActions = blockedActions,
    run = run
  }
  self:bindGuideLegacyInputRequest(request)
  return request
end

function this:bindGuideLegacyInputRequest(request)
  if request.run and self._guideInputRuns[request.run.tree] ~= request.run then
    self._guideLegacyInputRequest = nil
    self._guideLegacyInputActions, self._guideLegacyInputActionMap = nil, nil
    return
  end
  self._guideLegacyInputRequest = request
  self._guideLegacyInputActions, self._guideLegacyInputActionMap = request.actions, request.blockedActions
  if self:isGuideInputSuspended() and not self._guideInputSuspended then
    local pendingActions = copyActions(modalConfirmActions)
    for _, name in ipairs(request.actions) do
      pendingActions[#pendingActions + 1] = name
    end
    self:guardGuideInput(self._guideInputSuspensionPhase, pendingActions)
  end
end

function this:applyGuideLegacyInput(force)
  if self:isGuideInputSuspended() then
    self:applyGuideInputSuspension(force)
    return
  end
  if self:getGuideInputPhase() then
    self:applyGuideInput(force)
    return
  end
  local request = self._guideLegacyInputRequest
  if request and request.run and self._guideInputRuns[request.run.tree] ~= request.run then
    self._guideLegacyInputRequest = nil
    self._guideLegacyInputActions, self._guideLegacyInputActionMap = nil, nil
    request = nil
  end
  if not request then
    if self._guideInputApplied ~= nil then
      self._guideInputApplied = nil
      C_InputManager.DisableHighLevelControl()
    end
    self:updateGuideLegacyMouse()
    return
  end
  local actions = copyActions(request.actions)
  if self._guideInputSkipEnabled then
    actions[#actions + 1] = GAMEPAD_SKIP_LONG_ACTION
  end
  local signature = "legacy:" .. tostring(request.id) .. ":" .. table.concat(actions, "|")
  if force or self._guideInputApplied ~= signature then
    self._guideInputApplied = signature
    C_InputManager.EnableHighLevelControl(copyActions(actions), request.blockedActions)
  end
  self:updateGuideLegacyMouse()
end

function this:guideLegacyInputEnable(tree, actions)
  local run = self._guideInputRuns[tree]
  if not run or self:getGuideInputPhase() then
    self:applyGuideInput(true)
    return nil
  end
  local request = self:setGuideLegacyInputRequest(actions, nil, run)
  self:applyGuideInput(true)
  return request
end

function this:releaseGuideLegacyInput(request)
  if request ~= nil and self._guideLegacyInputRequest == request then
    self:guideInputDisable(nil)
  else
    self:applyGuideInput(true)
  end
end

function this:setGuideInputFocusListener(enabled)
  local application = CS.UnityEngine.Application
  if enabled then
    if self._guideInputFocusHandle then
      return
    end
    self._guideInputHasFocus = application.isFocused
    
    function self._guideInputFocusHandle(hasFocus)
      self:onGuideInputFocusChanged(hasFocus)
    end
    
    application.focusChanged("+", self._guideInputFocusHandle)
  else
    if self._guideInputFocusHandle then
      application.focusChanged("-", self._guideInputFocusHandle)
    end
    self._guideInputFocusHandle = nil
    self._guideInputHasFocus = nil
  end
end

function this:onGuideInputFocusChanged(hasFocus)
  if not self:getGuideInputPhase() and not self:isGuideInputSuspended() then
    return
  end
  self._guideInputHasFocus = hasFocus
  self:setGuideNavigationBlocked(true)
  if hasFocus and C_InputManager.IsGamepadUIForbid then
    C_InputManager.SetForbidGamepadUI(false)
  end
  for _, run in pairs(self._guideInputRuns) do
    local phase = run.phase
    if phase then
      local actions = copyActions(phase.effectiveActions)
      for _, name in ipairs(modalConfirmActions) do
        actions[#actions + 1] = name
      end
      self:guardGuideInput(phase, actions)
    end
  end
  if self._guideInputSuspensionPhase then
    self:guardGuideInput(self._guideInputSuspensionPhase, modalConfirmActions)
  end
  if hasFocus then
    local system = CS.UnityEngine.EventSystems.EventSystem.current
    local module = system and system.currentInputModule
    local uiModule = module and module:GetComponent(typeof(CS.UnityEngine.InputSystem.UI.InputSystemUIInputModule))
    if uiModule then
      for _, name in ipairs({"submit", "cancel"}) do
        local reference = uiModule[name]
        if reference and reference.action then
          reference.action:Reset()
        end
      end
    end
  end
  self:applyGuideInput(true)
end

function this:nextGuideInputId()
  self._guideInputSerial = self._guideInputSerial + 1
  return self._guideInputSerial
end

function this:attachGuideInputTree(tree)
  local run = {
    id = self:nextGuideInputId(),
    tree = tree,
    phase = nil
  }
  self._guideInputRuns[tree] = run
  self:refreshGuideNetworkTipInput()
  for _, task in ipairs(tree.tasks or {}) do
    if task.className == "guide.inputControlAction" then
      function task.execute(node)
        local phase = run.phase
        
        self:rememberGuideLegacyMouseRequest({
          isShow = node.isDisableHighLevelControl == 0
        })
        if phase and phase.isLegacyModal then
          if node.isDisableHighLevelControl == 0 then
            tree.inputActions = copyActions(string.split(node.inputActions, "|"))
            self:guideInputEnable(nil, tree.inputActions, nil)
          else
            tree.inputActions = nil
            self:guideInputDisable(nil)
          end
          return L_BevTree.taskResult.Success
        end
        if phase then
          if node.isDisableHighLevelControl == 0 then
            phase.defaults = copyActions(string.split(node.inputActions, "|"))
            tree.inputActions = phase.defaults
          else
            phase.defaults = {}
            tree.inputActions = nil
          end
          self:applyGuideInput(true)
          return L_BevTree.taskResult.Success
        end
        if self:getGuideInputPhase() then
          tree.inputActions = node.isDisableHighLevelControl == 0 and copyActions(string.split(node.inputActions, "|")) or nil
          self:applyGuideInput(true)
          return L_BevTree.taskResult.Success
        end
        if node.isDisableHighLevelControl == 0 then
          tree.inputActions = copyActions(string.split(node.inputActions, "|"))
          self:guideInputEnable(nil, tree.inputActions, nil)
        else
          tree.inputActions = nil
          self:guideInputDisable(nil)
        end
        return L_BevTree.taskResult.Success
      end
    end
  end
end

function this:getGuideInputPhase()
  local current = self._guideInputForeground
  if current and current.run.phase == current then
    return current
  end
  current = nil
  for _, run in pairs(self._guideInputRuns) do
    if run.phase and (not current or run.phase.id < current.id) then
      current = run.phase
    end
  end
  self._guideInputForeground = current
  return current
end

function this:beginGuideInputPhase(tree)
  local run = self._guideInputRuns[tree]
  if not run then
    self:attachGuideInputTree(tree)
    run = self._guideInputRuns[tree]
  end
  if run.phase then
    return
  end
  self._guideLegacyInputActions = nil
  self._guideLegacyInputActionMap = nil
  self._guideLegacyInputMouseShown = nil
  self._guideLegacyMouseOwners = nil
  self._guideLegacyInputRequest = nil
  run.phase = {
    id = self:nextGuideInputId(),
    run = run,
    defaults = {},
    nodes = {},
    owner = nil,
    blockViews = {},
    guards = {},
    blockedActions = {},
    guardFrame = frame()
  }
  if self._guideInputScreenTouchBaseline == nil then
    local baseline = self._guideInputSuspensionTouchBaseline
    if baseline == nil then
      baseline = C_ScreenTouch.GetEnabled()
    end
    self._guideInputScreenTouchBaseline = baseline
  end
  self:setGuideInputFocusListener(true)
  self:guardGuideInput(run.phase, confirmActions)
  self:applyGuideInput(true)
end

function this:endGuideInputPhase(tree)
  local run = self._guideInputRuns[tree]
  if not run or not run.phase then
    return
  end
  local phase = run.phase
  self._event:send(G_GuideClasses.GuideEvent.GuideGamepadRouletteClose, self:createGuidePhaseViewContext(tree))
  run.phase = nil
  for token in pairs(phase.nodes) do
    self:clearInputAction(token)
    token.released = true
  end
  if self._guideInputModal and self._guideInputModal.phase == phase then
    self._guideInputModal = nil
  end
  self:applyGuideInput(true)
end

function this:detachGuideInputTree(tree)
  local run = self._guideInputRuns[tree]
  if self._guideInputModal and self._guideInputModal.targetRun == run then
    self:endGuideInputModal({
      _modal = self._guideInputModal,
      discardLegacyInput = true
    })
  end
  self:endGuideInputPhase(tree)
  self._guideInputRuns[tree] = nil
  local request = self._guideLegacyInputRequest
  if request and request.run == run then
    self:releaseGuideLegacyInput(request)
  else
    self:applyGuideInput(true)
  end
end

function this:getGuideInputRun(guideId)
  local tree = self._bavTreeData[guideId]
  local run = tree and self._guideInputRuns[tree]
  return run and run.id
end

function this:isGuideInputRun(guideId, id)
  return id ~= nil and self:getGuideInputRun(guideId) == id
end

function this:beginGuideInputNode(task, role)
  local run = self._guideInputRuns[task.tree]
  local phase = run and run.phase
  if not phase or phase.isLegacyModal then
    return nil
  end
  if task.className == "guide.jumpClick" then
    role = "hint"
  end
  local token = {
    id = self:nextGuideInputId(),
    task = task,
    phase = phase,
    runId = run.id,
    role = role or "interactive",
    route = "guide",
    actions = nil,
    views = 0,
    nodeReady = false,
    viewReady = false
  }
  phase.nodes[token] = true
  return token
end

function this:isGuideInputNodeLive(token)
  if token == nil then
    return true
  end
  local phase = token.phase
  return not token.released and phase.run.id == token.runId and phase.run.phase == phase and phase.nodes[token] == true
end

function this:acquireGuideInputNode(token)
  if token == nil then
    return not self:isGuideInputSuspended() and self:getGuideInputPhase() == nil
  end
  if not self:isGuideInputNodeLive(token) then
    return false
  end
  if token.role ~= "interactive" then
    return true
  end
  local phase = token.phase
  if self:getGuideInputPhase() ~= phase or next(phase.blockViews) then
    return false
  end
  if phase.owner and phase.owner ~= token then
    return false
  end
  phase.owner = token
  return true
end

function this:setGuideInputActions(token, actions, target, route)
  if token == nil then
    self:guideInputEnable(nil, actions, nil)
    return
  end
  if not self:isGuideInputNodeLive(token) then
    return
  end
  local updated = actions and copyActions(actions) or nil
  local oldKey = token.actions and table.concat(token.actions, "|") or "<inherit>"
  local newKey = updated and table.concat(updated, "|") or "<inherit>"
  local changed = oldKey ~= newKey or token.target ~= target or route and route ~= token.route
  token.actions = updated
  token.target = target
  token.route = route or token.route
  if changed then
    self:guardGuideInput(token.phase, token.actions or confirmActions)
  end
  self:applyGuideInput(true)
end

function this:readyGuideInputNode(token)
  if token and self:isGuideInputNodeLive(token) then
    token.nodeReady = true
    self:applyGuideInput(true)
  end
end

function this:hasGuideInputGuardConflict(token)
  local guards = token.phase.guards
  if not next(guards) then
    return false
  end
  for _, name in ipairs(confirmActions) do
    if guards[name] then
      return true
    end
  end
  local controls = {}
  for _, name in ipairs(token.actions or token.phase.defaults) do
    name = actionName(name)
    if name == "guide_all" or guards[name] then
      return true
    end
    local action = C_InputManager.GetAction(name)
    if action then
      local actionControls = action.controls
      for index = 0, actionControls.Count - 1 do
        controls[actionControls[index]] = true
      end
    end
  end
  for _, guard in pairs(guards) do
    for index = 0, guard.controls.Count - 1 do
      local control = guard.controls[index]
      if controls[control] and isButton(control) and control.isPressed then
        return true
      end
    end
  end
  return false
end

function this:isGuideInputReady(token)
  return not self:isGuideInputSuspended() and self._guideInputHasFocus ~= false and self:isGuideInputNodeLive(token) and not token.accepted and token.nodeReady and (not token.requireView or token.viewReady) and token.phase.owner == token and self:getGuideInputPhase() == token.phase and not next(token.phase.blockViews) and not self:hasGuideInputGuardConflict(token) and frame() > token.phase.guardFrame and self._guideInputModal == nil
end

function this:canGuideInput(token, action, target)
  if token == nil then
    return not self:isGuideInputSuspended() and self:getGuideInputPhase() == nil
  end
  if token.role == "hint" or token.role == "observer" then
    return self:canObserveGuideInput(token, action)
  end
  if not self:isGuideInputReady(token) then
    return false
  end
  if target ~= nil and token.target ~= nil and target ~= token.target then
    return false
  end
  if action == nil then
    return true
  end
  action = actionName(action)
  for _, name in ipairs(token.actions or token.phase.defaults) do
    if actionName(name) == action or name == "guide_all" then
      return true
    end
  end
  return false
end

function this:canObserveGuideInput(token, action)
  if not (not self:isGuideInputSuspended() and self._guideInputHasFocus ~= false and self:isGuideInputNodeLive(token)) or token.accepted or self:getGuideInputPhase() ~= token.phase then
    return false
  end
  action = actionName(action)
  for _, name in ipairs(token.phase.effectiveActions or {}) do
    if action == nil or name == action then
      return true
    end
  end
  return false
end

function this:deferGuideInputApply()
  if self._guideInputApplyPending then
    return
  end
  local pending = {
    frame = frame()
  }
  
  function pending.handle()
    if self._guideInputApplyPending ~= pending or frame() <= pending.frame then
      return
    end
    CS.UnityEngine.InputSystem.InputSystem.onBeforeUpdate("-", pending.handle)
    self._guideInputApplyPending = nil
    self:applyGuideInput(true)
  end
  
  self._guideInputApplyPending = pending
  CS.UnityEngine.InputSystem.InputSystem.onBeforeUpdate("+", pending.handle)
end

function this:acceptGuideInputNode(token, action)
  if token == nil then
    return not self:isGuideInputSuspended() and self:getGuideInputPhase() == nil
  end
  if not self:isGuideInputNodeLive(token) then
    return false
  end
  if token.accepted then
    return action == nil
  end
  if self:isGuideInputSuspended() then
    return false
  end
  if action ~= nil and not self:canGuideInput(token, action) then
    return false
  end
  token.accepted = true
  if token.role == "interactive" and token.phase.owner == token then
    if token.route == "native" then
      self:deferGuideInputApply()
    end
    if token.views > 0 then
      token.phase.blockViews[token] = true
    end
    for _, name in ipairs(confirmActions) do
      token.phase.blockedActions[name] = true
    end
    if action ~= nil then
      token.phase.blockedActions[actionName(action)] = true
    end
    self:guardGuideInput(token.phase, token.actions or confirmActions)
    self:clearInputAction(token)
    self:applyGuideInput(true)
  end
  return true
end

function this:releaseGuideInputNode(token)
  if token == nil or token.released then
    return
  end
  local phase = token.phase
  if self:isGuideInputNodeLive(token) then
    if phase.owner == token then
      self:acceptGuideInputNode(token)
      phase.owner = nil
    end
    phase.nodes[token] = nil
  end
  token.released = true
  self:clearInputAction(token)
  self:applyGuideInput(true)
end

function this:createGuideInputContext(token, requireView, pageName)
  if token == nil then
    return nil
  end
  local context = {
    runId = token.runId,
    phaseId = token.phase.id,
    nodeId = token.id
  }
  context.viewId = self:nextGuideInputId()
  local contextKey = requireView == false and "__fx" or pageName or "__view"
  token.contexts = token.contexts or {}
  token.contexts[contextKey] = context
  token.phase.views = token.phase.views or {}
  local closed = false
  if requireView ~= false then
    token.requireView = true
    token.views = token.views + 1
    token.viewReady = false
    if pageName then
      token.phase.views[pageName] = context
    end
  end
  
  function context.isLive()
    return self:isGuideInputNodeLive(token) and token.contexts[contextKey] == context
  end
  
  function context.canInput(action, target)
    return context.isLive() and self:canGuideInput(token, action, target)
  end
  
  function context.accept(action)
    return context.isLive() and self:acceptGuideInputNode(token, action)
  end
  
  function context.ready(readyPageName)
    if not closed and context.isLive() then
      if requireView ~= false then
        token.viewReady = true
        pageName = readyPageName or pageName
        if pageName then
          token.phase.views[pageName] = context
        end
      end
      self:applyGuideInput(true)
    end
  end
  
  function context.closing()
    return context.accept(nil)
  end
  
  function context.closed()
    if closed then
      return
    end
    closed = true
    if requireView ~= false then
      token.views = math.max(0, token.views - 1)
      if token.views == 0 then
        token.phase.blockViews[token] = nil
      end
    end
    if pageName and token.phase.views[pageName] == context then
      token.phase.views[pageName] = nil
    end
    self:applyGuideInput(true)
  end
  
  return context
end

function this:createGuidePhaseViewContext(tree)
  local run = self._guideInputRuns[tree]
  local phase = run and run.phase
  if not phase then
    return nil
  end
  local context = {
    runId = run.id,
    phaseId = phase.id
  }
  
  function context.isLive()
    return run.phase == phase
  end
  
  function context.canInput(action, target)
    return context.isLive() and phase.owner ~= nil and self:canGuideInput(phase.owner, action, target)
  end
  
  function context.accept(action)
    return context.canInput(action)
  end
  
  function context.ready()
    self:applyGuideInput(true)
  end
  
  function context.closing()
    self:applyGuideInput(true)
  end
  
  context.closed = context.closing
  return context
end

function this:canCloseGuideInputView(token, pageName)
  if token == nil then
    return self:getGuideInputPhase() == nil
  end
  local views = token.phase.views
  local context = views and views[pageName]
  if context then
    return context.nodeId == token.id
  end
  local page = L_UI:getPage(pageName)
  local ok, options = pcall(function()
    return page and page.options
  end)
  if not ok then
    return false
  end
  context = options and options.guideInputContext
  return context ~= nil and context.nodeId == token.id
end

function this:guardGuideInput(phase, actions)
  phase.guardFrame = frame()
  for _, name in ipairs(copyActions(actions)) do
    local action = C_InputManager.GetAction(name)
    if action then
      phase.guards[name] = {
        action = action,
        controls = action.controls
      }
    end
  end
end

function this:updateGuideInput()
  self:refreshGuideNetworkTipInput()
  local phases = {}
  for _, run in pairs(self._guideInputRuns) do
    if run.phase then
      phases[#phases + 1] = run.phase
    end
  end
  if self._guideInputSuspensionPhase then
    phases[#phases + 1] = self._guideInputSuspensionPhase
  end
  for _, phase in ipairs(phases) do
    if phase then
      for name, guard in pairs(phase.guards) do
        local pressed = false
        for index = 0, guard.controls.Count - 1 do
          local control = guard.controls[index]
          if isButton(control) and control.isPressed then
            pressed = true
            break
          end
        end
        if not pressed and frame() > phase.guardFrame then
          guard.action:Reset()
          phase.guards[name] = nil
        end
      end
    end
  end
  local network = self._guideInputSuspensionPhase
  if network and not self._guideInputSuspended and not next(network.guards) and frame() > network.guardFrame then
    self._guideInputSuspensionPhase = nil
    if self._guideInputScreenTouchBaseline == nil and self._guideInputSuspensionTouchBaseline ~= nil then
      C_ScreenTouch.SetEnabled(self._guideInputSuspensionTouchBaseline)
    end
    self._guideInputSuspensionTouchBaseline = nil
    for _, run in pairs(self._guideInputRuns) do
      if run.phase then
        local actions = copyActions(run.phase.effectiveActions)
        for _, name in ipairs(run.phase.owner and run.phase.owner.actions or run.phase.defaults) do
          actions[#actions + 1] = name
        end
        for _, name in ipairs(modalConfirmActions) do
          actions[#actions + 1] = name
        end
        self:guardGuideInput(run.phase, actions)
      end
    end
  end
  self:applyGuideInput()
end

function this:setGuideNavigationBlocked(blocked)
  local system = CS.UnityEngine.EventSystems.EventSystem.current
  if blocked then
    if system ~= nil and system ~= self._guideInputEventSystem then
      self:restoreGuideNavigation()
      self._guideInputEventSystem = system
      self._guideInputNavigationValue = system.sendNavigationEvents
    end
    if system ~= nil then
      system.sendNavigationEvents = false
    end
  else
    self:restoreGuideNavigation()
  end
end

function this:restoreGuideNavigation()
  if self._guideInputEventSystem ~= nil then
    self._guideInputEventSystem.sendNavigationEvents = self._guideInputNavigationValue
  end
  self._guideInputEventSystem = nil
  self._guideInputNavigationValue = nil
end

function this:updateGuideInputMouse()
  if self:isGuideInputSuspended() then
    return
  end
  local phase = self:getGuideInputPhase()
  local isShow = phase ~= nil and self._guideInputHasFocus ~= false and self._guideInputSkipEnabled == true and self._guideInputModal == nil
  for _, action in ipairs(phase and phase.effectiveActions or {}) do
    isShow = isShow or action == "UI/Point" or action == "UI/Click"
  end
  if self._guideInputMouseShown ~= isShow then
    self._guideInputMouseShown = isShow
    self._event:send(G_GuideClasses.GuideEvent.GuideControlMouse, {key = "guideClick", isShow = isShow})
  end
end

function this:getGuideSkipPointerPhase()
  if not (not self:isGuideInputSuspended() and self._guideInputSkipEnabled) or self._guideInputHasFocus == false or self._guideInputModal then
    return nil
  end
  local phase = self:getGuideInputPhase()
  if not phase then
    return nil
  end
  for _, action in ipairs(phase.effectiveActions or {}) do
    if action == "UI/Click" or action == "guide_all" then
      return nil
    end
  end
  return phase
end

function this:applyGuideInput(force)
  if self:isGuideInputSuspended() then
    self:applyGuideInputSuspension(force)
    return
  end
  if self._guideInputApplyPending then
    return
  end
  local restoreLegacy = self._guideInputSuspensionApplied and self._guideLegacyInputActions ~= nil
  self._guideInputSuspensionApplied = false
  local phase = self:getGuideInputPhase()
  if not phase then
    self:setGuideInputFocusListener(false)
    self:restoreGuideNavigation()
    if self._guideInputScreenTouchBaseline ~= nil then
      C_ScreenTouch.SetEnabled(self._guideInputScreenTouchBaseline)
      self._guideInputScreenTouchBaseline = nil
    end
    self:applyGuideLegacyInput(force or restoreLegacy)
    return
  end
  local owner = phase.owner
  local actions, route = phase.defaults, "guide"
  if owner and not owner.accepted then
    actions = {}
    if self:isGuideInputReady(owner) then
      actions = owner.actions or phase.defaults
      route = owner.route
      phase.blockedActions = {}
    end
  else
    local source = phase.defaults
    if not owner and not next(phase.blockViews) then
      local passive
      for token in pairs(phase.nodes) do
        if token.role == "passive" and not token.accepted and token.actions ~= nil and token.nodeReady and (not passive or token.id < passive.id) then
          passive = token
        end
      end
      if passive then
        source = passive.actions
      end
    end
    actions = {}
    for _, name in ipairs(source) do
      local isConfirmation = phase.guards[name] ~= nil or phase.blockedActions[name] == true
      for _, confirm in ipairs(confirmActions) do
        isConfirmation = isConfirmation or name == confirm
      end
      if not isConfirmation then
        actions[#actions + 1] = name
      end
    end
    for _, name in ipairs(actions) do
      if name == "UI/Navigate" then
        route = "native"
      end
    end
  end
  local modal = self._guideInputModal
  if modal and modal.phase == phase then
    local armed = modal.ready and not next(phase.guards) and frame() > phase.guardFrame
    actions = armed and {"UI/Click", "UI/Point"} or {}
    if armed and modal.shortcuts then
      actions[#actions + 1] = "UI/Submit"
      actions[#actions + 1] = "UI/Cancel"
    end
    if armed and modal.navigation then
      actions[#actions + 1] = "UI/Navigate"
    end
    route = armed and modal.navigation and "native" or "guide"
  end
  if self._guideInputSkipEnabled and not modal then
    actions = copyActions(actions)
    actions[#actions + 1] = GAMEPAD_SKIP_LONG_ACTION
  end
  if self._guideInputHasFocus == false then
    actions, route = {}, "guide"
  end
  self:setGuideNavigationBlocked(route ~= "native")
  phase.effectiveActions = copyActions(actions)
  local screenTouch = phase.screenTouch
  if screenTouch == nil then
    screenTouch = self._guideInputScreenTouchBaseline
  end
  C_ScreenTouch.SetEnabled(screenTouch)
  local sorted = copyActions(actions)
  table.sort(sorted)
  local signature = tostring(phase.id) .. ":" .. table.concat(sorted, "|")
  if force or self._guideInputApplied ~= signature then
    self._guideInputApplied = signature
    C_InputManager.EnableHighLevelControl(actions, nil)
  end
  self:updateGuideInputMouse()
end

function this:guideInputEnable(token, actions, blockedActions)
  if token then
    self:setGuideInputActions(token, actions, token.target, token.route)
  elseif self:getGuideInputPhase() then
    local phase = self:getGuideInputPhase()
    if phase.isLegacyModal then
      phase.legacyInputActions = copyActions(actions)
      phase.legacyInputActionMap = blockedActions
      phase.legacyInputRequest = nil
    end
    self:applyGuideInput(true)
  else
    self:setGuideLegacyInputRequest(actions, blockedActions, nil)
    self:applyGuideInput(true)
  end
end

function this:guideInputDisable(token)
  if token then
    if self:isGuideInputNodeLive(token) and not token.accepted then
      self:setGuideInputActions(token, nil, token.target, token.route)
    else
      self:applyGuideInput(true)
    end
  elseif self:getGuideInputPhase() then
    local phase = self:getGuideInputPhase()
    if phase.isLegacyModal then
      phase.legacyInputActions = nil
      phase.legacyInputActionMap = nil
      phase.legacyInputRequest = nil
    end
    self:applyGuideInput(true)
  else
    self._guideLegacyInputActions = nil
    self._guideLegacyInputActionMap = nil
    self._guideLegacyInputRequest = nil
    self:applyGuideInput(true)
  end
end

function this:invalidateGuideInputBranch(tree, rootId)
  local run = self._guideInputRuns[tree]
  local phase = run and run.phase
  if not phase then
    return
  end
  local tokens = {}
  for token in pairs(phase.nodes) do
    local task = token.task
    while task do
      if task.id == rootId then
        tokens[#tokens + 1] = token
        break
      end
      task = task.parentId and tree:getTask(task.parentId) or nil
    end
  end
  for _, token in ipairs(tokens) do
    self:releaseGuideInputNode(token)
  end
end

function this:setGuideScreenTouch(tree, enabled)
  local run = self._guideInputRuns[tree]
  if run and run.phase then
    run.phase.screenTouch = enabled
  end
  if not self:getGuideInputPhase() then
    if self:isGuideInputSuspended() then
      self._guideInputSuspensionTouchBaseline = enabled
    else
      C_ScreenTouch.SetEnabled(enabled)
    end
  end
  self:applyGuideInput(true)
end

function this:setGuideGamepadMap(tree, mapName, enabled)
  C_InputManager.SetGamepadUIInputMap(mapName, enabled)
  self:applyGuideInput(true)
end

function this:setGuideInputSkipEnabled(enabled)
  self._guideInputSkipEnabled = enabled == true
  if not self:getGuideInputPhase() and self._guideLegacyInputActions ~= nil then
    self:applyGuideInput(true)
  else
    self:applyGuideInput(true)
  end
end

function this:beginGuideInputModal(guideId)
  local tree = self._bavTreeData[guideId]
  local run = tree and self._guideInputRuns[tree]
  local phase = self:getGuideInputPhase()
  if not run or self._guideInputModal then
    return nil
  end
  if not phase then
    local legacyActions = self._guideLegacyInputActions
    local legacyActionMap = self._guideLegacyInputActionMap
    local legacyRequest = self._guideLegacyInputRequest
    local mouseShown, mouseOwners = self._guideLegacyInputMouseShown, self._guideLegacyMouseOwners
    self:beginGuideInputPhase(tree)
    phase = run.phase
    phase.isLegacyModal = true
    phase.legacyInputActions = legacyActions
    phase.legacyInputActionMap = legacyActionMap
    phase.legacyInputRequest = legacyRequest
    phase.legacyMouseShown, phase.legacyMouseOwners = mouseShown, mouseOwners
  end
  local modal = {
    phase = phase,
    targetRun = run,
    runId = run.id,
    ready = false
  }
  self._guideInputModal = modal
  self:guardGuideInput(phase, modalConfirmActions)
  local context = {
    runId = run.id,
    phaseId = phase.id
  }
  
  function context.isLive()
    return self._guideInputModal == modal and self._guideInputRuns[tree] == run and phase.run.phase == phase
  end
  
  function context.canInput(action)
    if self:isGuideInputSuspended() then
      return false
    end
    if not (self._guideInputHasFocus ~= false and context.isLive() and modal.ready) or next(phase.guards) or frame() <= phase.guardFrame then
      return false
    end
    action = actionName(action)
    return action == nil or action == "UI/Click" or action == "UI/Point" or modal.shortcuts and (action == "UI/Submit" or action == "UI/Cancel") or modal.navigation and action == "UI/Navigate"
  end
  
  function context.ready(allowNavigation, allowShortcuts)
    if context.isLive() then
      modal.ready = true
      modal.navigation = allowNavigation ~= false
      modal.shortcuts = modal.navigation or allowShortcuts == true
      self:applyGuideInput(true)
    end
  end
  
  function context.accept()
    if not context.isLive() then
      return false
    end
    modal.ready = false
    self:guardGuideInput(phase, modalConfirmActions)
    self:applyGuideInput(true)
    return true
  end
  
  context.closing = context.accept
  
  function context.closed()
    self:endGuideInputModal(context)
  end
  
  context._modal = modal
  self:applyGuideInput(true)
  return context
end

function this:endGuideInputModal(context)
  if context and self._guideInputModal == context._modal then
    local phase = context._modal.phase
    self._guideInputModal = nil
    if phase.isLegacyModal then
      local legacyActions = phase.legacyInputActions
      local legacyActionMap = phase.legacyInputActionMap
      self:endGuideInputPhase(phase.run.tree)
      if not context.discardLegacyInput and not self:getGuideInputPhase() and legacyActions ~= nil then
        self._guideLegacyInputMouseShown, self._guideLegacyMouseOwners = phase.legacyMouseShown, phase.legacyMouseOwners
        local request = phase.legacyInputRequest
        if request then
          self:bindGuideLegacyInputRequest(request)
          self:applyGuideInput(true)
        else
          self:guideInputEnable(nil, legacyActions, legacyActionMap)
        end
      end
    else
      self:guardGuideInput(phase, modalConfirmActions)
      self:applyGuideInput(true)
    end
  end
end

return this
