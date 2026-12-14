local Screen = CS.UnityEngine.Screen
local Time = CS.UnityEngine.Time
local Mathf = CS.UnityEngine.Mathf
local Clamp = Mathf.Clamp
local Vector2 = CS.UnityEngine.Vector2
local Rect = CS.UnityEngine.Rect
local Color = CS.UnityEngine.Color
local GameObject = CS.UnityEngine.GameObject
local RectTransformUtility = CS.UnityEngine.RectTransformUtility
local ScreenPointToLocalPointInRectangle = RectTransformUtility.ScreenPointToLocalPointInRectangle
local Cursor = CS.UnityEngine.Cursor
local Application = CS.UnityEngine.Application
local RP = CS.UnityEngine.RuntimePlatform
local GetTopRoot = UIManager.GetTopRoot
local GetUICamera = UIRootMgr.GetUICamera
local T_Image = typeof(CS.UnityEngine.UI.Image)
local T_RectTransform = typeof(CS.UnityEngine.RectTransform)
local T_Texture2D = typeof(CS.UnityEngine.Texture2D)
local Abs = math.abs
local EventSystems = CS.UnityEngine.EventSystems
local EventSystem = EventSystems.EventSystem
local PointerEventData = EventSystems.PointerEventData
local RaycastResult = EventSystems.RaycastResult
local RaycastResultList = CS.System.Collections.Generic.List(RaycastResult)
local IPointerEnterHandler = typeof(EventSystems.IPointerEnterHandler)
local IPointerExitHandler = typeof(EventSystems.IPointerExitHandler)
local IPointerDownHandler = typeof(EventSystems.IPointerDownHandler)
local IPointerUpHandler = typeof(EventSystems.IPointerUpHandler)
local IPointerClickHandler = typeof(EventSystems.IPointerClickHandler)
local IBeginDragHandler = typeof(EventSystems.IBeginDragHandler)
local IDragHandler = typeof(EventSystems.IDragHandler)
local IEndDragHandler = typeof(EventSystems.IEndDragHandler)
local DEFAULT_CURSOR_PATH = "Icon/Cursor/Icon_Cursor_Default.png"
local CURSOR_DEVICE_PX = 32
local CURSOR_HOTSPOT = Vector2(0, 1)
local DRAG_THRESHOLD = 5
local ENABLE_CURSOR_LOG = false
local VirtualCursorManager = NewClass("VirtualCursorManager")

function VirtualCursorManager:ctor()
  self.screenPos = Vector2(Screen.width * 0.5, Screen.height * 0.5)
  self.cursorGo = nil
  self.cursorRt = nil
  self.isVisible = false
  self.isInited = false
  self.speed = 900
  self.deadZone = 0
  self.sensitivityPower = 1.5
  self._axisYSign = self:_ResolveAxisYSign()
  self._isConfirmDown = false
  self._pointerEventData = nil
  self._raycastResults = nil
  self._currentTarget = nil
  self._pressedTarget = nil
  self._isDragging = false
  self._lastDragScreenPos = nil
  self._dragStartPos = nil
  self._outsideClickHandlers = {}
  self._lastScreenPosX = nil
  self._lastScreenPosY = nil
  self._topRoot = nil
  self._topRootRt = nil
  self._uiCamera = nil
  self._cursorSize = nil
end

function VirtualCursorManager:Init()
  if self.isInited then
    return
  end
  self.isInited = true
  self:_CacheEventRefs()
  self:_CreateCursorVisual()
  if GamepadInputManager.Instance then
    GamepadInputManager.Instance:SetCursorManager(self)
  end
  UpdateBeat.Instance:Add(self.Update, self)
end

function VirtualCursorManager:_CacheEventRefs()
  local eventMgr = EventMgr.Instance
  self._gamepadConfirmDownEvent = eventMgr.GamepadConfirmDown
  self._gamepadConfirmUpEvent = eventMgr.GamepadConfirmUp
  self._gamepadInfoPressedEvent = eventMgr.GamepadInfoPressed
end

function VirtualCursorManager:_CreateCursorVisual()
  local topRoot = GetTopRoot()
  if not topRoot then
    Logger.Error("VirtualCursorManager:_CreateCursorVisual TopRoot not found")
    return
  end
  self.cursorGo = GameObject("VirtualCursor")
  self.cursorGo.transform:SetParent(topRoot.transform, false)
  local image = self.cursorGo:AddComponent(T_Image)
  image.color = Color(1, 1, 1, 1)
  image.raycastTarget = false
  self.cursorRt = self.cursorGo:GetComponent(T_RectTransform)
  self.cursorRt.anchorMin = Vector2(0.5, 0.5)
  self.cursorRt.anchorMax = Vector2(0.5, 0.5)
  self.cursorRt.pivot = CURSOR_HOTSPOT
  self:_ApplyCursorSprite(image)
  self.cursorGo:SetActive(false)
end

function VirtualCursorManager:_ApplyCursorSprite(image)
  local tex = ResLoadMgr.LoadAsset(DEFAULT_CURSOR_PATH, self, T_Texture2D)
  if not tex then
    Logger.Debug("VirtualCursorManager:_ApplyCursorSprite cursor texture not found at %s, fallback to white square", DEFAULT_CURSOR_PATH)
  else
    local sprite = CS.UnityEngine.Sprite.Create(tex, Rect(0, 0, tex.width, tex.height), CURSOR_HOTSPOT, 100, 0, CS.UnityEngine.SpriteMeshType.FullRect)
    image.sprite = sprite
  end
  self:_UpdateCursorSize()
end

function VirtualCursorManager:_UpdateCursorSize()
  if not self.cursorRt then
    return
  end
  local uiRootW = UIRootMgr.GetUIRootWidth()
  local screenW = Screen.width
  local ratio = uiRootW and screenW and screenW > 0 and uiRootW / screenW or 1
  local target = CURSOR_DEVICE_PX * ratio
  if not self._cursorSizeCache or Abs(self._cursorSizeCache - target) > 0.01 then
    self._cursorSizeCache = target
    self._cursorSize = Vector2(target, target)
    self.cursorRt.sizeDelta = self._cursorSize
  end
end

function VirtualCursorManager:SetPosition(screenPos)
  self.screenPos = screenPos
  self:_UpdateCursorVisual()
end

function VirtualCursorManager:_UpdateCursorVisual()
  if not self.cursorRt or not self.cursorGo.activeInHierarchy then
    return
  end
  self:_UpdateCursorSize()
  if not self._topRoot or IsNil(self._topRoot) then
    self._topRoot = GetTopRoot()
    if not self._topRoot then
      return
    end
    self._topRootRt = self._topRoot:GetComponent(T_RectTransform)
  end
  if not self._topRootRt or IsNil(self._topRootRt) then
    self._topRootRt = self._topRoot:GetComponent(T_RectTransform)
  end
  if not self._uiCamera or IsNil(self._uiCamera) then
    self._uiCamera = GetUICamera()
  end
  local ok, localPos = ScreenPointToLocalPointInRectangle(self._topRootRt, self.screenPos, self._uiCamera)
  if ok then
    self.cursorRt.anchoredPosition = localPos
  end
end

function VirtualCursorManager:_ProcessAxis(value)
  local absValue = Abs(value)
  if absValue < self.deadZone then
    return 0
  end
  local normalized = (absValue - self.deadZone) / (1 - self.deadZone)
  normalized = Mathf.Pow(normalized, self.sensitivityPower)
  return value > 0 and normalized or -normalized
end

function VirtualCursorManager:_ResolveAxisYSign()
  local platform = Application.platform
  local sign = 1
  if platform == RP.OSXEditor or platform == RP.OSXPlayer then
    sign = -1
  end
  return sign
end

function VirtualCursorManager:MoveBy(axisX, axisY)
  axisX = self:_ProcessAxis(axisX)
  axisY = self:_ProcessAxis(axisY)
  local dt = Time.deltaTime
  local x = Clamp(self.screenPos.x + axisX * self.speed * dt, 0, Screen.width)
  local y = Clamp(self.screenPos.y + self._axisYSign * axisY * self.speed * dt, 0, Screen.height)
  self.screenPos = Vector2(x, y)
end

function VirtualCursorManager:Update()
  if not self.isVisible then
    return
  end
  if self._lastScreenPosX and self._lastScreenPosX == self.screenPos.x and self._lastScreenPosY and self._lastScreenPosY == self.screenPos.y then
    return
  end
  self._lastScreenPosX = self.screenPos.x
  self._lastScreenPosY = self.screenPos.y
  self:_UpdateCursorVisual()
  self:_UpdateHoverTarget()
  if self._isConfirmDown then
    self:_UpdateDrag()
  end
end

function VirtualCursorManager:_GetPointerEventData()
  local eventSystem = EventSystem.current
  if not eventSystem then
    return nil
  end
  if not self._pointerEventData then
    self._pointerEventData = PointerEventData(eventSystem)
  end
  self._pointerEventData.position = self.screenPos
  self._pointerEventData.button = PointerEventData.InputButton.Left
  return self._pointerEventData
end

function VirtualCursorManager:_RaycastTarget()
  local pointerData = self:_GetPointerEventData()
  if not pointerData then
    return nil
  end
  if not self._raycastResults then
    self._raycastResults = RaycastResultList()
  end
  self._raycastResults:Clear()
  local eventSystem = EventSystem.current
  if not eventSystem then
    return nil
  end
  eventSystem:RaycastAll(pointerData, self._raycastResults)
  if 0 == self._raycastResults.Count then
    pointerData.pointerCurrentRaycast = RaycastResult()
    return nil
  end
  local result = self._raycastResults[0]
  pointerData.pointerCurrentRaycast = result
  return result.gameObject
end

function VirtualCursorManager:_ExecutePointerEvent(target, pointerData, interfaceType, methodName, isClick)
  if not target then
    return
  end
  local handlers = target:GetComponentsInParent(interfaceType)
  if not handlers then
    return
  end
  local count = handlers.Length
  if 0 == count then
    return
  end
  local firstHandler = handlers[0]
  if not firstHandler or IsNil(firstHandler) then
    return
  end
  local handlerGo = firstHandler.gameObject
  if not handlerGo or IsNil(handlerGo) then
    return
  end
  local isDrag = "OnBeginDrag" == methodName or "OnDrag" == methodName or "OnEndDrag" == methodName
  if ENABLE_CURSOR_LOG and (isClick or isDrag) then
    Logger.Debug("[VirtualCursor] %s handlers count=%d target=%s handlerGo=%s", methodName, count, self:_SafeGoName(target), self:_SafeGoName(handlerGo))
  end
  for i = 0, count - 1 do
    local handler = handlers[i]
    if handler and not IsNil(handler) then
      local handlerGameObject = handler.gameObject
      if handlerGameObject and not IsNil(handlerGameObject) and handlerGameObject == handlerGo then
        if ENABLE_CURSOR_LOG and (isClick or isDrag) then
          local btn = handler:GetComponent(typeof(CS.UnityEngine.UI.Button))
          local z1btn = handler:GetComponent(typeof(CS.Z1Client.Z1Button))
          local interactable = "nil"
          if btn and not IsNil(btn) then
            interactable = tostring(btn.IsInteractable and btn:IsInteractable())
          end
          Logger.Debug("[VirtualCursor]   handler[%d] go=%s type=%s active=%s button=%s z1button=%s interactable=%s", i, self:_SafeGoName(handlerGameObject), tostring(handler:GetType()), tostring(handlerGameObject and not IsNil(handlerGameObject) and handlerGameObject.activeInHierarchy), tostring(nil ~= btn), tostring(nil ~= z1btn), interactable)
        end
        handler[methodName](handler, pointerData)
      end
    end
  end
end

function VirtualCursorManager:_SafeGoName(go)
  if not go or IsNil(go) then
    return "nil"
  end
  return go.name
end

function VirtualCursorManager:_UpdateHoverTarget()
  local target = self:_RaycastTarget()
  if self._currentTarget and IsNil(self._currentTarget) then
    self._currentTarget = nil
  end
  if target and IsNil(target) then
    target = nil
  end
  if target == self._currentTarget then
    return
  end
  local pointerData = self:_GetPointerEventData()
  if not pointerData then
    return
  end
  if ENABLE_CURSOR_LOG then
    Logger.Debug("[VirtualCursor] Hover change: %s -> %s", self:_SafeGoName(self._currentTarget), self:_SafeGoName(target))
  end
  if not self._isConfirmDown then
    if self._currentTarget and not IsNil(self._currentTarget) then
      self:_ExecutePointerEvent(self._currentTarget, pointerData, IPointerExitHandler, "OnPointerExit")
    end
    if target and not IsNil(target) then
      self:_ExecutePointerEvent(target, pointerData, IPointerEnterHandler, "OnPointerEnter")
    end
  end
  self._currentTarget = target
end

function VirtualCursorManager:_IsChildOfTarget(child, parent)
  if not child or not parent then
    return false
  end
  local parentTf = parent.transform
  local childTf = child.transform
  if childTf == parentTf then
    return true
  end
  return childTf:IsChildOf(parentTf)
end

function VirtualCursorManager:RegisterOutsideClick(owner, callback)
  if not owner or IsNil(owner) or not callback then
    return
  end
  self:UnregisterOutsideClick(owner)
  table.insert(self._outsideClickHandlers, {owner = owner, callback = callback})
end

function VirtualCursorManager:UnregisterOutsideClick(owner)
  if not owner then
    return
  end
  local handlers = self._outsideClickHandlers
  for i = #handlers, 1, -1 do
    if handlers[i].owner == owner then
      table.remove(handlers, i)
      break
    end
  end
end

function VirtualCursorManager:_NotifyOutsideClick()
  local handlers = self._outsideClickHandlers
  if not handlers or 0 == #handlers then
    return
  end
  for i = #handlers, 1, -1 do
    local entry = handlers[i]
    if not entry.owner or IsNil(entry.owner) or not entry.owner.activeInHierarchy then
      table.remove(handlers, i)
    end
  end
  local top = handlers[#handlers]
  if not top then
    return
  end
  local target = self:_RaycastTarget()
  local isInside = self:_IsChildOfTarget(target, top.owner)
  if not isInside then
    if ENABLE_CURSOR_LOG then
      Logger.Debug("[VirtualCursor] OutsideClick top=%s target=%s", self:_SafeGoName(top.owner), self:_SafeGoName(target))
    end
    top.callback(false)
  end
end

function VirtualCursorManager:_UpdateDrag()
  if not self._pressedTarget then
    return
  end
  if IsNil(self._pressedTarget) then
    self._pressedTarget = nil
    self._isDragging = false
    return
  end
  local pointerData = self:_GetPointerEventData()
  if not pointerData then
    return
  end
  if not self._isDragging then
    if not self._dragStartPos then
      return
    end
    local dx = self.screenPos.x - self._dragStartPos.x
    local dy = self.screenPos.y - self._dragStartPos.y
    local sqrMag = dx * dx + dy * dy
    if ENABLE_CURSOR_LOG then
      Logger.Debug("[VirtualCursor] Drag check target=%s sqrMag=%s threshold=%s", self:_SafeGoName(self._pressedTarget), tostring(sqrMag), tostring(DRAG_THRESHOLD * DRAG_THRESHOLD))
    end
    if sqrMag < DRAG_THRESHOLD * DRAG_THRESHOLD then
      return
    end
    self._isDragging = true
    self._lastDragScreenPos = self.screenPos
    self:_ExecutePointerEvent(self._pressedTarget, pointerData, IBeginDragHandler, "OnBeginDrag")
  end
  local lastPos = self._lastDragScreenPos or self.screenPos
  local deltaX = self.screenPos.x - lastPos.x
  local deltaY = self.screenPos.y - lastPos.y
  if 0 ~= deltaX or 0 ~= deltaY then
    pointerData.delta = Vector2(deltaX, deltaY)
    self:_ExecutePointerEvent(self._pressedTarget, pointerData, IDragHandler, "OnDrag")
  end
  self._lastDragScreenPos = self.screenPos
end

function VirtualCursorManager:OnConfirmDown()
  self._isConfirmDown = true
  self._isDragging = false
  self._lastDragScreenPos = nil
  self._dragStartPos = Vector2(self.screenPos.x, self.screenPos.y)
  self._gamepadConfirmDownEvent:Dispatch(self.screenPos)
  self:_NotifyOutsideClick()
  local target = self:_RaycastTarget()
  if not target then
    if ENABLE_CURSOR_LOG then
      Logger.Debug("[VirtualCursor] OnConfirmDown no target")
    end
    return
  end
  if ENABLE_CURSOR_LOG then
    Logger.Debug("[VirtualCursor] OnConfirmDown target=%s", self:_SafeGoName(target))
  end
  self._pressedTarget = target
  local pointerData = self:_GetPointerEventData()
  pointerData.pointerPress = target
  pointerData.rawPointerPress = target
  self:_ExecutePointerEvent(target, pointerData, IPointerDownHandler, "OnPointerDown")
end

function VirtualCursorManager:OnConfirmUp()
  self._isConfirmDown = false
  self._gamepadConfirmUpEvent:Dispatch(self.screenPos)
  local pointerData = self:_GetPointerEventData()
  if not pointerData then
    return
  end
  local target = self:_RaycastTarget()
  if self._pressedTarget and IsNil(self._pressedTarget) then
    self._pressedTarget = nil
  end
  if target and IsNil(target) then
    target = nil
  end
  if ENABLE_CURSOR_LOG then
    Logger.Debug("[VirtualCursor] OnConfirmUp target=%s pressed=%s", self:_SafeGoName(target), self:_SafeGoName(self._pressedTarget))
  end
  if target and self._pressedTarget then
    pointerData.pointerPress = self._pressedTarget
    if self._isDragging then
      self:_ExecutePointerEvent(self._pressedTarget, pointerData, IEndDragHandler, "OnEndDrag")
    end
    self:_ExecutePointerEvent(self._pressedTarget, pointerData, IPointerUpHandler, "OnPointerUp")
    if target == self._pressedTarget and not self._isDragging then
      self:_ExecutePointerEvent(target, pointerData, IPointerClickHandler, "OnPointerClick", true)
    end
  elseif self._pressedTarget and self._isDragging then
    pointerData.pointerPress = nil
    pointerData.rawPointerPress = nil
    pointerData.pointerDrag = nil
    self:_ExecutePointerEvent(self._pressedTarget, pointerData, IEndDragHandler, "OnEndDrag")
  end
  pointerData.pointerPress = nil
  pointerData.rawPointerPress = nil
  self._pressedTarget = nil
  self._isDragging = false
  self._lastDragScreenPos = nil
  self._dragStartPos = nil
end

function VirtualCursorManager:TransferPressToCurrentTarget()
  local pointerData = self:_GetPointerEventData()
  if not pointerData then
    return
  end
  if self._pressedTarget and not IsNil(self._pressedTarget) then
    if ENABLE_CURSOR_LOG then
      Logger.Debug("[VirtualCursor] TransferPress: PointerUp oldTarget=%s", self:_SafeGoName(self._pressedTarget))
    end
    self:_ExecutePointerEvent(self._pressedTarget, pointerData, IPointerUpHandler, "OnPointerUp")
  end
  local target = self:_RaycastTarget()
  if target and not IsNil(target) then
    if ENABLE_CURSOR_LOG then
      Logger.Debug("[VirtualCursor] TransferPress: newTarget=%s", self:_SafeGoName(target))
    end
    self._pressedTarget = target
    pointerData.pointerPress = target
    pointerData.rawPointerPress = target
  else
    self._pressedTarget = nil
    pointerData.pointerPress = nil
    pointerData.rawPointerPress = nil
  end
  self._isDragging = false
  self._dragStartPos = Vector2(self.screenPos.x, self.screenPos.y)
  self._lastDragScreenPos = nil
end

function VirtualCursorManager:OnInfo()
  self._gamepadInfoPressedEvent:Dispatch(self.screenPos)
end

function VirtualCursorManager:Show()
  self.isVisible = true
  if self.cursorGo then
    self.cursorGo:SetActive(true)
  end
  Cursor.visible = false
  self._lastScreenPosX = nil
  self._lastScreenPosY = nil
  if self.cursorRt and not IsNil(self.cursorRt) then
    self.cursorRt:SetAsLastSibling()
  end
  self:_RefreshCachedRefs()
end

function VirtualCursorManager:_RefreshCachedRefs()
  self._topRoot = GetTopRoot()
  if self._topRoot and not IsNil(self._topRoot) then
    self._topRootRt = self._topRoot:GetComponent(T_RectTransform)
  else
    self._topRoot = nil
    self._topRootRt = nil
  end
  self._uiCamera = GetUICamera()
end

function VirtualCursorManager:Hide()
  if self._pressedTarget and not IsNil(self._pressedTarget) then
    local pointerData = self:_GetPointerEventData()
    if pointerData then
      if ENABLE_CURSOR_LOG then
        if self._isDragging then
          Logger.Debug("[VirtualCursor] Hide while dragging, force PointerUp+EndDrag target=%s", self:_SafeGoName(self._pressedTarget))
        else
          Logger.Debug("[VirtualCursor] Hide while pressed, force PointerUp target=%s", self:_SafeGoName(self._pressedTarget))
        end
      end
      self:_ExecutePointerEvent(self._pressedTarget, pointerData, IPointerUpHandler, "OnPointerUp")
      if self._isDragging then
        self:_ExecutePointerEvent(self._pressedTarget, pointerData, IEndDragHandler, "OnEndDrag")
      end
    end
  end
  self.isVisible = false
  self._isConfirmDown = false
  self._pressedTarget = nil
  self._isDragging = false
  self._lastDragScreenPos = nil
  self._dragStartPos = nil
  self._currentTarget = nil
  if self.cursorGo then
    self.cursorGo:SetActive(false)
  end
  Cursor.visible = true
end

function VirtualCursorManager:Dispose()
  UpdateBeat.Instance:Remove(self.Update, self)
  if self.cursorGo then
    DestroyImmediate(self.cursorGo)
    self.cursorGo = nil
  end
  Cursor.visible = true
  self.isInited = false
end

VirtualCursorManager.Instance = VirtualCursorManager()
return VirtualCursorManager
