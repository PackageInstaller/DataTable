local this = {}
local longPressTime = 0.4
local longPressTime2 = 2.4
local progressShowDelay = 0.1
local longPressInterval = L_GameConstTpl:getValue("ITEM_NUM_CHANGE_SPEED_01", true, 0.05)
local longPressInterval2 = L_GameConstTpl:getValue("ITEM_NUM_CHANGE_SPEED_02", true, 0.025)

local function isTouchOnButton(gesture, button)
  return button and button:IsActive() and button:IsInteractable() and gesture.go.transform:IsChildOf(button.transform)
end

function this:useSafeLongPress()
  return not C_InputManager.IsEnableGamePad
end

function this:configSafeLongPress(operator)
  if operator == "+" then
    if self._safeLongPressListening then
      return
    end
    self._safeLongPressTouchHandle = self._safeLongPressTouchHandle or handler(self, self.onSafeLongPressTouch)
    self._safeLongPressEndHandle = self._safeLongPressEndHandle or handler(self, self.onSafeLongPressEnd)
  elseif not self._safeLongPressListening then
    return
  else
    self._safeLongPressListening = false
  end
  local success, message = pcall(function()
    C_ScreenTouch.OnUI_Touch(operator, self._safeLongPressTouchHandle)
    C_ScreenTouch.OnUI_SafeLongTapEnd(operator, self._safeLongPressEndHandle)
    C_ScreenTouch.OnUI_TouchEnd(operator, self._safeLongPressEndHandle)
  end)
  if not success then
    C_ScreenTouch.OnUI_Touch("-", self._safeLongPressTouchHandle)
    C_ScreenTouch.OnUI_TouchEnd("-", self._safeLongPressEndHandle)
    if C_ScreenTouch.OnUI_SafeLongTapEnd then
      C_ScreenTouch.OnUI_SafeLongTapEnd("-", self._safeLongPressEndHandle)
    end
    self._safeLongPressListening = false
    error(message)
  end
  self._safeLongPressListening = operator == "+"
end

function this:onSafeLongPressTouch(gesture)
  if not (self:useSafeLongPress() and self.isBind and self.gameObject.activeInHierarchy) or not gesture.go then
    return
  end
  if self._safeLongPressFingerId ~= nil then
    return
  end
  local selectNumModule = self.modules.modulePetAttrFruitSelectNum
  if not (self.itemId and selectNumModule) or selectNumModule.controlItem ~= self then
    return
  end
  local isAdd, showProgress
  if isTouchOnButton(gesture, self.bindComponents.btn_add) then
    isAdd = true
  elseif isTouchOnButton(gesture, self.bindComponents.btn_decrease) then
    isAdd = false
  elseif isTouchOnButton(gesture, self.bindComponents.btn_fruit) then
    isAdd, showProgress = true, true
  else
    return
  end
  self._safeLongPressRepeated = false
  self:beginLongPress(isAdd, showProgress)
  self._safeLongPressFingerId = gesture.fingerId
  if not showProgress then
    self:onLongPress()
  end
end

function this:onSafeLongPressEnd(gesture)
  if gesture.fingerId == self._safeLongPressFingerId then
    self:endLongPress()
  end
end

function this:checkSafeLongPressFinger()
  if self._safeLongPressFingerId == nil then
    return true
  end
  local finger = C_ScreenTouch.instance.center:GetFinger(self._safeLongPressFingerId)
  if not (finger and not finger.safeLongTapExceeded and self:useSafeLongPress() and self.gameObject.activeInHierarchy) or (finger.position - finger.startPosition).magnitude > C_ScreenTouch.DeadZoneLongTouch then
    self:endLongPress()
    return false
  end
  return true
end

function this:setLongPressProgress(progress)
  local isPc = L_DeviceTpl:getIsPc()
  self.bind.active_longPressProgressMobile = not isPc
  self.bind.active_longPressProgressPc = isPc
  if isPc then
    self.bind.img_longPressProgressPc = progress
  else
    self.bind.img_longPressProgressMobile = progress
  end
end

function this:hideLongPressProgress()
  self.bind.active_longPressProgress = false
  self:setLongPressProgress(0)
end

function this:beginLongPress(isAdd, showProgress)
  self.showProgress = showProgress
  self.isAdd = isAdd
  if not self.timer then
    self.timer = Timer.repeated(0, self.update, self)
  end
  self.curPressTime = 0
  self.curPressCount = 0
  self:hideLongPressProgress()
end

function this:endLongPress()
  if self.timer then
    Timer.remove(self.timer)
  end
  self.timer = nil
  self._safeLongPressFingerId = nil
  self:hideLongPressProgress()
end

function this:update()
  if not self:checkSafeLongPressFinger() then
    return
  end
  local deltaTime = C_Time.deltaTime
  self.curPressTime = self.curPressTime + deltaTime
  if self.showProgress and self.curPressTime >= progressShowDelay then
    local progress = (self.curPressTime - progressShowDelay) / (longPressTime - progressShowDelay)
    self:setLongPressProgress(math.clamp(progress, 0, 1))
    self.bind.active_longPressProgress = true
  else
    self:hideLongPressProgress()
  end
  local pressCount = self:getPressCount()
  for _ = 1, pressCount - self.curPressCount do
    if not self.timer then
      break
    end
    if self._safeLongPressFingerId ~= nil then
      self._safeLongPressRepeated = true
    end
    self:onLongPress()
  end
  self.curPressCount = pressCount
end

function this:getPressCount()
  local pressCount = 0
  local x = self.curPressTime - longPressTime
  if self.curPressTime > longPressTime2 then
    local x1 = longPressTime2 - longPressTime
    local y1 = x1 / longPressInterval
    local y2 = (x - x1) / longPressInterval2 + y1
    pressCount = math.floor(y2)
  elseif self.curPressTime > longPressTime then
    local y1 = x / longPressInterval
    pressCount = math.floor(y1)
  end
  return pressCount
end

function this:onLongPress()
  local moduleSelectNum = self.modules.modulePetAttrFruitSelectNum
  if self.isAdd then
    moduleSelectNum:onBtnAdd()
  else
    moduleSelectNum:onBtnDecrease()
  end
end

return this
