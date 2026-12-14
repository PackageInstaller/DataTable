local Input = CS.UnityEngine.Input
local GetAxis = Input.GetAxis
local GetKey = Input.GetKey
local GetJoystickNames = Input.GetJoystickNames
local KeyCode = CS.UnityEngine.KeyCode
local Time = CS.UnityEngine.Time
local Vector2 = CS.UnityEngine.Vector2
local Abs = math.abs
local Application = CS.UnityEngine.Application
local RP = CS.UnityEngine.RuntimePlatform
local supportGamepad = Application.platform == RP.WindowsEditor or Application.platform == RP.WindowsPlayer or Application.platform == RP.Android
local GamepadInputManager, Super = System.NewClass("GamepadInputManager", Manager, IUpdater)

function GamepadInputManager:ctor()
  Super.ctor(self)
  self._connectionCheckInterval = 0.5
  self._connectionCheckTimer = 0
  self._lastMousePos = {x = 0, y = 0}
end

function GamepadInputManager:Awake(binder)
  Super.Awake(self)
  self.binder = binder
  self.cursorManager = nil
  self.isConnected = false
  self._buttonConfig = {
    {
      name = "Confirm",
      keyCode = KeyCode.JoystickButton0
    },
    {
      name = "Cancel",
      keyCode = KeyCode.JoystickButton1
    },
    {
      name = "Info",
      keyCode = KeyCode.JoystickButton2
    }
  }
  self._backKeyCode = KeyCode.JoystickButton3
  self._isBackDown = false
  binder:BindEvent(EventMgr.Instance.TouchBeginEvent, function()
    if self.cursorManager then
      self.cursorManager:Hide()
    end
  end)
end

function GamepadInputManager:SetCursorManager(cursorMgr)
  self.cursorManager = cursorMgr
end

function GamepadInputManager:IsConnected()
  return self.isConnected
end

function GamepadInputManager:_LogDebugState()
  local names = GetJoystickNames()
  local x = GetAxis("Horizontal")
  local y = GetAxis("Vertical")
  local a = GetKey(KeyCode.JoystickButton0)
  local b = GetKey(KeyCode.JoystickButton1)
  local btnX = GetKey(KeyCode.JoystickButton2)
  Logger.Debug(string.format("[GamepadDebug] support=%s, connected=%s, joystickCount=%d, axis=(%.3f,%.3f), buttons(A/B/X)=%s/%s/%s, cursorMgr=%s, cursorVisible=%s", tostring(supportGamepad), tostring(self.isConnected), names.Length, x, y, tostring(a), tostring(b), tostring(btnX), tostring(self.cursorManager ~= nil), tostring(self.cursorManager and self.cursorManager.isVisible)))
end

function GamepadInputManager:_CheckConnection()
  local names = GetJoystickNames()
  local connected = names.Length > 0
  if connected ~= self.isConnected then
    self.isConnected = connected
    if self.cursorManager and not connected then
      self.cursorManager:Hide()
    end
  end
end

function GamepadInputManager:_CheckMouseActivity()
  local mousePos = Input.mousePosition
  local dx = mousePos.x - self._lastMousePos.x
  local dy = mousePos.y - self._lastMousePos.y
  if (Abs(dx) > 1 or Abs(dy) > 1) and self.cursorManager and self.cursorManager.isVisible then
    self.cursorManager:Hide()
  end
  self._lastMousePos.x = mousePos.x
  self._lastMousePos.y = mousePos.y
end

function GamepadInputManager:Update()
  if not supportGamepad then
    return
  end
  self._connectionCheckTimer = self._connectionCheckTimer + Time.deltaTime
  if self._connectionCheckTimer >= self._connectionCheckInterval then
    self._connectionCheckTimer = 0
    self:_CheckConnection()
  end
  self:_CheckMouseActivity()
  local x = GetAxis("Horizontal")
  local y = GetAxis("Vertical")
  if self.cursorManager and not self.cursorManager.isVisible and (Abs(x) > 0.01 or Abs(y) > 0.01) then
    local mp = Input.mousePosition
    self.cursorManager:SetPosition(Vector2(mp.x, mp.y))
    self.cursorManager:Show()
  end
  if self.cursorManager and self.cursorManager.isVisible then
    self.cursorManager:MoveBy(x, y)
  end
  self:_CheckButtons()
  self:_CheckBackButton()
end

function GamepadInputManager:_CheckButtons()
  if not self.cursorManager or not self.cursorManager.isVisible then
    return
  end
  for _, btn in ipairs(self._buttonConfig) do
    local isDown = GetKey(btn.keyCode)
    local wasDown = self["_is" .. btn.name .. "Down"] or false
    if isDown and not wasDown then
      self:_OnButtonDown(btn.name)
    elseif not isDown and wasDown then
      self:_OnButtonUp(btn.name)
    end
    self["_is" .. btn.name .. "Down"] = isDown
  end
end

function GamepadInputManager:_OnButtonDown(name)
  if not self.cursorManager then
    return
  end
  if "Confirm" == name then
    self.cursorManager:OnConfirmDown()
  elseif "Cancel" == name then
    EventMgr.Instance.GamepadCancel:Dispatch()
  elseif "Info" == name then
    self.cursorManager:OnInfo()
  end
end

function GamepadInputManager:_OnButtonUp(name)
  if "Confirm" == name then
    self.cursorManager:OnConfirmUp()
  end
end

function GamepadInputManager:_CheckBackButton()
  local isDown = GetKey(self._backKeyCode)
  local wasDown = self._isBackDown
  if isDown and not wasDown then
    EventMgr.Instance.GamepadBack:Dispatch()
  end
  self._isBackDown = isDown
end

function GamepadInputManager:OnDestroy()
  Super.OnDestroy(self)
end

return GamepadInputManager
