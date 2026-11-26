local this = L_BevTree:registClass("guide.petDuelCardDrag", L_BevTree.action)
local enumKiboArenaSystemUIState = CS.Lens.Gameplay.KiboArenaSystem.EKiboArenaSystemUIState

function this:param()
  self.effectPath = ""
  self.dimension = ""
  self.effectScale = ""
  self.offset = ""
end

function this:parse()
  self.effectPath = self:getParam("effectPath")
  self.dimension = "110|110"
  self.effectScale = self:getParam("effectScale")
  self.offset = self:getParam("offset")
  self.inputActions = "UI/Click|UI/Point|UI/Submit|GamepadUI/GamepadUI_R1"
  self.gamepadIsSelectCache = false
  self.gamepadIsDraggingCache = false
end

function this:onEnter()
  self.guideInputToken = L_GuideManager:beginGuideInputNode(self, "interactive")
  self.guideInputPrepared = false
  self.result = L_BevTree.taskResult.Running
end

function this:prepareGuideInput()
  if self.guideInputPrepared then
    return true
  end
  if self.guideInputToken and (not L_UI:checkPageShown("pagePetDuel") or not L_CommonUtil.isValid(self.tree.targetListItem)) then
    return false
  end
  if not L_GuideManager:acquireGuideInputNode(self.guideInputToken) then
    return false
  end
  self.guideInputPrepared = true
  if self.isDestroy then
    self.result = L_BevTree.taskResult.Failure
    return
  end
  if not string.isEmpty(self.inputActions) then
    local actions = string.split(self.inputActions, "|")
    L_GuideManager:setGuideInputActions(self.guideInputToken, actions, nil, "native")
  end
  local token = self.guideInputToken
  
  local function bindCurrentRun(callback)
    return function(...)
      if self.guideInputToken == token and L_GuideManager:isGuideInputNodeLive(token) then
        callback(self, ...)
      end
    end
  end
  
  self.onEvent_SummonStart = bindCurrentRun(self.onSummonStart)
  AzurWorld.KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.SummonStart, self.onEvent_SummonStart)
  self.onEvent_SummonCommit = bindCurrentRun(self.onSummonCommit)
  AzurWorld.KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.SummonCommit, self.onEvent_SummonCommit)
  self.onEvent_SummonConfirm = bindCurrentRun(self.onSummonConfirm)
  AzurWorld.KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.SummonConfirm, self.onEvent_SummonConfirm)
  self.onEvent_EnterNormal = bindCurrentRun(self.onEnterNormal)
  AzurWorld.KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.EnterNormal, self.onEvent_EnterNormal)
  self.onEvent_ShowKiboDescription = bindCurrentRun(self.onShowKiboDescription)
  AzurWorld.KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.ShowKiboDescription, self.onEvent_ShowKiboDescription)
  self.onEvent_SummonTryStart = bindCurrentRun(self.onSummonTryStart)
  AzurWorld.KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.SummonTryStart, self.onEvent_SummonTryStart)
  self.onControlSchemeChangeHandle = bindCurrentRun(self.onControlSchemeChange)
  C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self.onControlSchemeChangeHandle)
  local normalStateClass = require("modules.guide.states.petDuelCardDrag_normal")
  self.normalState = normalStateClass.new(self)
  if token then
    local onControlSchemeChange = self.normalState.onControlSchemeChange
    
    function self.normalState.onControlSchemeChange(state, ...)
      if token == self.guideInputToken and L_GuideManager:isGuideInputNodeLive(token) then
        onControlSchemeChange(state, ...)
      end
    end
  end
  local draggingStateClass = require("modules.guide.states.petDuelCardDrag_dragging")
  self.draggingState = draggingStateClass.new(self)
  self:enterNormalState()
  self.result = L_BevTree.taskResult.Running
  L_GuideManager:readyGuideInputNode(self.guideInputToken)
  return true
end

function this:execute()
  if not self:prepareGuideInput() then
    return self.result
  end
  if self.result == L_BevTree.taskResult.Running and self.curState ~= nil then
    self.curState:onUpdate()
  end
  return self.result
end

function this:onReset()
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("petDuelCardDrag onReset", C_ELogModule.Guide)
  end
  self.result = L_BevTree.taskResult.Failure
  self:doDestroy()
end

function this:onFinish()
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("petDuelCardDrag onFinish", C_ELogModule.Guide)
  end
  self:doDestroy()
end

function this:onDestroy()
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("petDuelCardDrag onDestroy", C_ELogModule.Guide)
  end
  self:doDestroy()
end

function this:onSuspend()
  self.isDestroy = true
  self:doDestroy()
end

function this:onResume()
  self.isDestroy = false
end

function this:doDestroy()
  if self.onEvent_SummonStart then
    AzurWorld.KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.SummonStart, self.onEvent_SummonStart)
    self.onEvent_SummonStart = nil
  end
  if self.onEvent_SummonCommit then
    AzurWorld.KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.SummonCommit, self.onEvent_SummonCommit)
    self.onEvent_SummonCommit = nil
  end
  if self.onEvent_SummonConfirm then
    AzurWorld.KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.SummonConfirm, self.onEvent_SummonConfirm)
    self.onEvent_SummonConfirm = nil
  end
  if self.onEvent_EnterNormal then
    AzurWorld.KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.EnterNormal, self.onEvent_EnterNormal)
    self.onEvent_EnterNormal = nil
  end
  if self.onEvent_ShowKiboDescription then
    AzurWorld.KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.ShowKiboDescription, self.onEvent_ShowKiboDescription)
    self.onEvent_ShowKiboDescription = nil
  end
  if self.onEvent_SummonTryStart then
    AzurWorld.KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.SummonTryStart, self.onEvent_SummonTryStart)
    self.onEvent_SummonTryStart = nil
  end
  if self.onControlSchemeChangeHandle then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self.onControlSchemeChangeHandle)
    self.onControlSchemeChangeHandle = nil
  end
  self:exitCurState()
  L_GuideManager:guideInputDisable(self.guideInputToken)
  if self.guideControlMouseState then
    L_GuideManager:internalSendEvent(G_GuideClasses.GuideEvent.GuideControlMouse, {
      guideInputToken = self.guideInputToken,
      key = "petDuelCardDrag",
      isShow = false
    })
  end
  if self.gamepadIsSelectCache then
    Unity.EventSystems.EventSystem.current:SetSelectedGameObject(nil)
  end
  L_GuideManager:releaseGuideInputNode(self.guideInputToken)
end

function this:onSummonStart(_, varList)
  if not L_GuideManager:isGuideInputNodeLive(self.guideInputToken) or not self.guideInputPrepared then
    return
  end
  local cardGuid = varList:GetUlong(0)
  local isDrag = varList:GetBool(1)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("petDuelCardDrag onSummonStart cardGuid: " .. tostring(cardGuid) .. " isDrag: " .. tostring(isDrag), C_ELogModule.Guide)
  end
  if self.result ~= L_BevTree.taskResult.Running then
    return
  end
  self:enterDraggingState()
end

function this:onSummonCommit(_, varList)
  if not L_GuideManager:isGuideInputNodeLive(self.guideInputToken) or not self.guideInputPrepared then
    return
  end
  local cardGuid = varList:GetUlong(0)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("petDuelCardDrag onSummonCommit cardGuid: " .. tostring(cardGuid), C_ELogModule.Guide)
  end
  if self.result ~= L_BevTree.taskResult.Running then
    return
  end
  L_GuideManager:setWorldPause(false, self.tree.param.guideId)
end

function this:onSummonConfirm(_, varList)
  local cardGuid = varList:GetUlong(0)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("petDuelCardDrag onSummonConfirm cardGuid: " .. tostring(cardGuid), C_ELogModule.Guide)
  end
  if self.result ~= L_BevTree.taskResult.Running then
    return
  end
  if not L_GuideManager:acceptGuideInputNode(self.guideInputToken, nil) then
    return
  end
  L_GuideManager:setWorldPause(true, self.tree.param.guideId)
  self.result = L_BevTree.taskResult.Success
  self:exitCurState()
end

function this:onEnterNormal(_, varList)
  if not L_GuideManager:isGuideInputNodeLive(self.guideInputToken) or not self.guideInputPrepared then
    return
  end
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("petDuelCardDrag onEnterNormal", C_ELogModule.Guide)
  end
  if self.result ~= L_BevTree.taskResult.Running then
    return
  end
  self:enterNormalState()
end

function this:onShowKiboDescription(_, varList)
  if not L_GuideManager:isGuideInputNodeLive(self.guideInputToken) or not self.guideInputPrepared then
    return
  end
  if not C_InputManager.IsEnableGamePad then
    return
  end
  local index = varList:GetInt(0)
  if index == -1 then
    return
  end
  local obj = varList:GetObject(2)
  if obj == nil then
    return
  end
  self.gamepadIsSelectCache = true
end

function this:onSummonTryStart(_, varList)
  if not L_GuideManager:isGuideInputNodeLive(self.guideInputToken) or not self.guideInputPrepared then
    return
  end
  if C_InputManager.IsEnableGamePad then
    self.gamepadIsStartCache = true
    self.gamepadStartTb = {
      index = varList:GetInt(0),
      isDrag = varList:GetBool(1),
      isQuickSummon = varList:GetBool(2)
    }
  end
end

function this:onControlSchemeChange()
  if not L_GuideManager:isGuideInputNodeLive(self.guideInputToken) or not self.guideInputPrepared then
    return
  end
  if not C_InputManager.IsEnableGamePad and enumKiboArenaSystemUIState.Summon == AzurWorld.KiboArenaSystemMgr:GetCurrentState() then
    AzurWorld.KiboArenaSystemMgr:KiboSummonCancel()
  end
end

function this:exitCurState()
  if self.curState then
    self.curState:exit("")
    self.curState = nil
  end
end

function this:enterNormalState()
  if self.curState ~= nil and self.curState.stateName == "normal" then
    return
  end
  local lastStateName = ""
  if self.curState ~= nil then
    lastStateName = self.curState.stateName
  end
  if self.curState ~= nil then
    self.curState:exit("normal")
  end
  self.curState = self.normalState
  self.curState:enter(lastStateName)
end

function this:enterDraggingState()
  if self.curState ~= nil and self.curState.stateName == "dragging" then
    return
  end
  local lastStateName = ""
  if self.curState ~= nil then
    lastStateName = self.curState.stateName
  end
  if self.curState ~= nil then
    self.curState:exit("dragging")
  end
  self.curState = self.draggingState
  self.curState:enter(lastStateName)
end

function this:showGuideControlMouse()
  if not self.guideControlMouseState then
    self.guideControlMouseState = true
    L_GuideManager:internalSendEvent(G_GuideClasses.GuideEvent.GuideControlMouse, {
      guideInputToken = self.guideInputToken,
      key = "petDuelCardDrag",
      isShow = true
    })
  end
end

return this
