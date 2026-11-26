local this = class("petPropertyHoverController")
local HoverTimerKey = "petPropertyHoverCheck"
local HoverCheckInterval = 0.05
local ScrollStableVelocity = 70
local ScrollStableDistance = 3
local _rectangleContainsScreenPoint = Unity.RectTransformUtility.RectangleContainsScreenPoint
local _worldToScreenPoint = Unity.RectTransformUtility.WorldToScreenPoint
local RuntimeDebugOverlay = CS.Lens.Gameplay.Tools.RuntimeDebug.RuntimeDebugOverlay
local GMCommandExecutorKibo = CS.Azur.Gameplay.GM.GMCommandExecutor_Kibo

local function isDebugEnabled()
  return GMCommandExecutorKibo ~= nil and GMCommandExecutorKibo.ShowPetTipsHoverArea == true
end

local function getScreenRectBounds(rectTransform)
  local rect = rectTransform.rect
  local minWorld = L_Vector3.getTransformPoint(rectTransform, rect.xMin, rect.yMin, 0)
  local maxWorld = L_Vector3.getTransformPoint(rectTransform, rect.xMax, rect.yMax, 0)
  local minScreen = _worldToScreenPoint(C_CameraManager.uiCamera, minWorld)
  local maxScreen = _worldToScreenPoint(C_CameraManager.uiCamera, maxWorld)
  return math.min(minScreen.x, maxScreen.x), math.max(minScreen.x, maxScreen.x), math.min(minScreen.y, maxScreen.y), math.max(minScreen.y, maxScreen.y)
end

local function getRectBridgeBounds(firstRect, secondRect)
  local firstMinX, firstMaxX, firstMinY, firstMaxY = getScreenRectBounds(firstRect)
  local secondMinX, secondMaxX, secondMinY, secondMaxY = getScreenRectBounds(secondRect)
  local overlapMinY = math.max(firstMinY, secondMinY)
  local overlapMaxY = math.min(firstMaxY, secondMaxY)
  if overlapMinY <= overlapMaxY then
    local gapMinX = math.min(firstMaxX, secondMaxX)
    local gapMaxX = math.max(firstMinX, secondMinX)
    if gapMinX < gapMaxX then
      return gapMinX, gapMaxX, overlapMinY, overlapMaxY
    end
  end
  local overlapMinX = math.max(firstMinX, secondMinX)
  local overlapMaxX = math.min(firstMaxX, secondMaxX)
  if overlapMinX <= overlapMaxX then
    local gapMinY = math.min(firstMaxY, secondMaxY)
    local gapMaxY = math.max(firstMinY, secondMinY)
    if gapMinY < gapMaxY then
      return overlapMinX, overlapMaxX, gapMinY, gapMaxY
    end
  end
end

local function drawDebugRect(minX, maxX, minY, maxY, r, g, b, a, label)
  if isDebugEnabled() then
    RuntimeDebugOverlay.DrawScreenRect(minX, minY, maxX, maxY, r, g, b, a, label)
  end
end

local function drawConnectedRectDebug(isBridge, index, minX, maxX, minY, maxY, debugName, r, g, b)
  if isBridge then
    drawDebugRect(minX, maxX, minY, maxY, 1, 0.35, 0, 0.28, string.format("%s.bridge%s", debugName, index))
  else
    drawDebugRect(minX, maxX, minY, maxY, r, g, b, 0.12, string.format("%s.%s", debugName, index))
  end
end

local function isInConnectedRectsWithDebug(rects, screenPosition, debugName, r, g, b)
  local previousRect
  local activeIndex = 0
  local isInside = false
  for _, rect in ipairs(rects) do
    if rect and rect.gameObject.activeInHierarchy then
      activeIndex = activeIndex + 1
      local minX, maxX, minY, maxY = getScreenRectBounds(rect)
      if isDebugEnabled() then
        drawConnectedRectDebug(false, activeIndex, minX, maxX, minY, maxY, debugName, r, g, b)
      end
      if _rectangleContainsScreenPoint(rect, screenPosition, C_CameraManager.uiCamera) then
        isInside = true
      end
      if previousRect then
        local bridgeMinX, bridgeMaxX, bridgeMinY, bridgeMaxY = getRectBridgeBounds(previousRect, rect)
        if bridgeMinX then
          if isDebugEnabled() then
            drawConnectedRectDebug(true, activeIndex - 1, bridgeMinX, bridgeMaxX, bridgeMinY, bridgeMaxY, debugName, r, g, b)
          end
          if bridgeMinX <= screenPosition.x and bridgeMaxX >= screenPosition.x and bridgeMinY <= screenPosition.y and bridgeMaxY >= screenPosition.y then
            isInside = true
          end
        end
      end
      previousRect = rect
    end
  end
  return isInside
end

function this:ctor(owner, options)
  self.owner = owner
  self.options = options
  self._checkHandler = handler(self, self.check)
  self.onCellEnterHandler = handler(self, self.onCellEnter)
  self.onCellExitHandler = handler(self, self.onCellExit)
  self._scrollCallbacks = {}
  for _, scroll in ipairs(options.scrolls or {}) do
    self:bindScroll(scroll)
  end
end

function this:bindScroll(scroll)
  local callbacks = {
    beginDrag = function()
      self:onBeginDrag()
    end,
    endDrag = function()
      self:onEndDrag(scroll)
    end
  }
  self._scrollCallbacks[scroll] = callbacks
  scroll.rectOnBeginDrag = callbacks.beginDrag
  scroll.rectOnEndDrag = callbacks.endDrag
end

function this:dispose()
  self:stop()
  if isDebugEnabled() then
    RuntimeDebugOverlay.Release()
  end
  for scroll in pairs(self._scrollCallbacks) do
    scroll.rectOnBeginDrag = nil
    scroll.rectOnEndDrag = nil
  end
  self._scrollCallbacks = nil
  self.owner = nil
  self.options = nil
end

function this:startCheck()
  L_TimerManager:newOrResetTimer(self, HoverTimerKey, self._checkHandler, HoverCheckInterval, -1, false)
end

function this:startCellCheck(cell)
  self._pendingScroll = nil
  self._lastScrollPosition = nil
  self._hoverCell = cell
  self._hoverGuid = cell.bind.guid
  self._isStaticSource = false
  local mousePosition = Unity.Input.mousePosition
  self._lastMousePosition = C_Vector2(mousePosition.x, mousePosition.y)
  self:startCheck()
end

function this:startSourceCheck()
  self._pendingScroll = nil
  self._lastScrollPosition = nil
  self._hoverCell = nil
  self._hoverGuid = nil
  self._isStaticSource = true
  local mousePosition = Unity.Input.mousePosition
  self._lastMousePosition = C_Vector2(mousePosition.x, mousePosition.y)
  self:startCheck()
end

function this:onHoverAreaChanged()
  local mousePosition = self._lastMousePosition or Unity.Input.mousePosition
  self._hoverAreaChangedMousePosition = C_Vector2(mousePosition.x, mousePosition.y)
  self:startCheck()
end

function this:stop()
  L_TimerManager:stopTimer(self, HoverTimerKey)
  if isDebugEnabled() then
    RuntimeDebugOverlay.Clear()
  end
  self._pendingScroll = nil
  self._lastScrollPosition = nil
  self._hoverCell = nil
  self._hoverGuid = nil
  self._isStaticSource = false
  self._lastMousePosition = nil
  self._hoverAreaChangedMousePosition = nil
end

function this:hide()
  self:stop()
  if L_UI:checkPageOpen("pageTipBubble") then
    L_UI:close("pageTipBubble")
  end
  self.options.hideProperty()
end

function this:canEnter(cell)
  if not L_DeviceTpl:getIsPc() or C_InputManager.IsEnableGamePad or self._isDragging or self._pendingScroll then
    return false
  end
  return not self.options.canShow or self.options.canShow(cell)
end

function this:onCellEnter(cell)
  if not (self:canEnter(cell) and cell) or math.isEmpty(cell.bind.guid) then
    return
  end
  if self._hoverCell == cell and self._hoverGuid == cell.bind.guid and self:isPrimaryPropertyShowingGuid(cell.bind.guid) then
    return
  end
  self.options.showProperty(cell)
  self:startCellCheck(cell)
end

function this:onCellExit()
end

function this:onSourceEnter()
  if not self:canEnter() then
    return
  end
  self.options.showProperty()
  self:startSourceCheck()
end

function this:onSourceExit()
end

function this:onBeginDrag()
  self._isDragging = true
  self:hide()
  for _, module in ipairs(self:getPropertyModules()) do
    module:showModuleInfoDirect(false)
  end
end

function this:onEndDrag(scroll)
  self._isDragging = false
  if self.options.onScrollEnd then
    self.options.onScrollEnd(scroll)
  end
  self._pendingScroll = scroll
  local position = scroll.content.anchoredPosition
  self._lastScrollPosition = C_Vector2(position.x, position.y)
  self:startCheck()
end

function this:isScrollStopped(scroll)
  local position = scroll.content.anchoredPosition
  local lastPosition = self._lastScrollPosition
  self._lastScrollPosition = C_Vector2(position.x, position.y)
  local velocity = scroll.velocity
  return lastPosition and math.abs(position.x - lastPosition.x) < ScrollStableDistance and math.abs(position.y - lastPosition.y) < ScrollStableDistance and math.abs(velocity.x) < ScrollStableVelocity and math.abs(velocity.y) < ScrollStableVelocity
end

function this:getPropertyModules()
  return self.options.getPropertyModules()
end

function this:getCellAtScreenPosition(screenPosition)
  local getCellLists = self.options.getCellLists
  if not getCellLists then
    return
  end
  for _, list in ipairs(getCellLists()) do
    for _, cell in ipairs(list) do
      if cell and cell.isBind and not math.isEmpty(cell.bind.guid) then
        local rect = cell:getHoverRectTransform()
        if rect and rect.gameObject.activeInHierarchy and _rectangleContainsScreenPoint(rect, screenPosition, C_CameraManager.uiCamera) then
          return cell
        end
      end
    end
  end
end

function this:getStaticSourceRects()
  if self.options.getSourceRects then
    return self.options.getSourceRects()
  end
  return {}
end

function this:isPrimaryPropertyShowingGuid(guid)
  local module = self:getPropertyModules()[1]
  local pet = module and module.pet
  return module and module:isShowModuleInfo() and pet and pet.guid == guid
end

function this:isInPropertyArea(module, screenPosition, sourceRects, debugName, r, g, b)
  if module.interactionMode ~= module.InteractionMode.Hover or not module:isShowModuleInfo() then
    return false
  end
  local rects = module:getHoverRectTransforms()
  local isInside = isInConnectedRectsWithDebug(rects, screenPosition, debugName, r, g, b)
  if rects[1] then
    for _, sourceRect in ipairs(sourceRects) do
      if isInConnectedRectsWithDebug({
        sourceRect,
        rects[1]
      }, screenPosition, debugName .. ".source", r, g, b) then
        isInside = true
      end
    end
  end
  return isInside
end

function this:isInPropertyBridge(modules, screenPosition)
  local rects = {}
  for _, module in ipairs(modules) do
    if module:isShowModuleInfo() then
      local moduleRects = module:getHoverRectTransforms()
      if moduleRects[1] then
        table.insert(rects, moduleRects[1])
      end
    end
  end
  return 1 < #rects and isInConnectedRectsWithDebug(rects, screenPosition, "Property.Bridge", 1, 0.5, 0)
end

function this:isInTipBubble(screenPosition)
  if not L_UI:checkPageOpen("pageTipBubble") then
    return false
  end
  local tipBubble = L_UI:getPage("pageTipBubble")
  local rects = tipBubble and tipBubble:getHoverRectTransforms() or {}
  return isInConnectedRectsWithDebug(rects, screenPosition, "TipBubble", 1, 0.85, 0)
end

function this:refreshOpenTipBubble()
  if not L_UI:checkPageOpen("pageTipBubble") then
    return
  end
  local tipBubble = L_UI:getPage("pageTipBubble")
  local targetRect = tipBubble and tipBubble.data and tipBubble.data[4]
  for _, module in ipairs(self:getPropertyModules()) do
    if targetRect == module.bindComponents.rect_bg then
      if module:isShowModuleInfo() then
        module:refreshGeneSkillTip()
      else
        L_UI:close("pageTipBubble")
      end
      return
    end
  end
end

function this:checkPendingScroll()
  if not self:isScrollStopped(self._pendingScroll) then
    return true
  end
  local mousePosition = Unity.Input.mousePosition
  local cell = self:getCellAtScreenPosition(C_Vector2(mousePosition.x, mousePosition.y))
  self._pendingScroll = nil
  self._lastScrollPosition = nil
  if cell then
    self:startCellCheck(cell)
  else
    self:stop()
  end
  return true
end

function this:isInHoverArea(screenPosition)
  local sourceRects = {}
  local isInSource = false
  if self._isStaticSource then
    sourceRects = self:getStaticSourceRects()
    isInSource = isInConnectedRectsWithDebug(sourceRects, screenPosition, "Source", 0, 0.8, 1)
  else
    local cell = self:getCellAtScreenPosition(screenPosition)
    if cell then
      sourceRects = {
        cell:getHoverRectTransform()
      }
      isInSource = true
    end
  end
  if isInSource then
    return true
  end
  local modules = self:getPropertyModules()
  for _, module in ipairs(modules) do
    if self:isInPropertyArea(module, screenPosition, sourceRects, "Property", 0.1, 1, 0.2) then
      return true
    end
  end
  return self:isInPropertyBridge(modules, screenPosition) or self:isInTipBubble(screenPosition)
end

function this:check()
  if not (self.owner and self.owner.isBind) or C_InputManager.IsEnableGamePad then
    self:stop()
    return
  end
  if self._pendingScroll then
    self:checkPendingScroll()
    return
  end
  local mousePosition = Unity.Input.mousePosition
  local screenPosition = C_Vector2(mousePosition.x, mousePosition.y)
  local hoverAreaChangedMousePosition = self._hoverAreaChangedMousePosition
  self._lastMousePosition = screenPosition
  if hoverAreaChangedMousePosition then
    if hoverAreaChangedMousePosition.x == screenPosition.x and hoverAreaChangedMousePosition.y == screenPosition.y then
      return
    end
    self._hoverAreaChangedMousePosition = nil
  end
  local sourceRects = {}
  local hoveredCell, hoverGuid
  local isInSource = false
  if isDebugEnabled() then
    RuntimeDebugOverlay.BeginFrame()
  end
  if self._isStaticSource then
    sourceRects = self:getStaticSourceRects()
    isInSource = isInConnectedRectsWithDebug(sourceRects, screenPosition, "Source", 0, 0.8, 1)
  else
    local cell = self._hoverCell
    hoverGuid = self._hoverGuid
    if cell and cell.isBind and cell.bind.guid == hoverGuid then
      local rect = cell:getHoverRectTransform()
      if rect and rect.gameObject.activeInHierarchy then
        table.insert(sourceRects, rect)
        isInSource = _rectangleContainsScreenPoint(rect, screenPosition, C_CameraManager.uiCamera)
        if isInSource then
          hoveredCell = cell
        end
      end
    end
    if not isInSource then
      hoveredCell = self:getCellAtScreenPosition(screenPosition)
      if hoveredCell then
        hoverGuid = hoveredCell.bind.guid
        sourceRects = {
          hoveredCell:getHoverRectTransform()
        }
        isInSource = true
        self._hoverCell = hoveredCell
        self._hoverGuid = hoverGuid
      end
    end
    isInConnectedRectsWithDebug(sourceRects, screenPosition, "Cell", 0, 0.8, 1)
  end
  local modules = self:getPropertyModules()
  local isInProperty = false
  for index, module in ipairs(modules) do
    local r, g, b = 0.1, 1, 0.2
    if 1 < index then
      r, g, b = 1, 0.1, 1
    end
    if self:isInPropertyArea(module, screenPosition, sourceRects, "Property" .. index, r, g, b) then
      isInProperty = true
    end
  end
  isInProperty = isInProperty or self:isInPropertyBridge(modules, screenPosition)
  local isInTipBubble = self:isInTipBubble(screenPosition)
  local isInside = isInSource or isInProperty or isInTipBubble
  drawDebugRect(screenPosition.x - 5, screenPosition.x + 5, screenPosition.y - 5, screenPosition.y + 5, isInside and 0 or 1, isInside and 1 or 0, 0, 0.9, isInside and "Mouse IN" or "Mouse OUT")
  if isInSource then
    if hoveredCell and not self:isPrimaryPropertyShowingGuid(hoverGuid) then
      self.options.showProperty(hoveredCell)
      self:refreshOpenTipBubble()
    end
    return
  end
  if isInProperty or isInTipBubble then
    return
  end
  self:hide()
end

return this
