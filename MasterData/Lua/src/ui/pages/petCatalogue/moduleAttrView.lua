local this = class("moduleAttrView", G_UIModuleBase)
local _elementTypeTpl = L_GameTpl:getElementTypeTpl()
local petElementColor = {
  [1] = "#EE8580",
  [2] = "#E59E5E",
  [3] = "#D6BB7F",
  [4] = "#8DD583",
  [5] = "#78D0CE",
  [6] = "#76B4E9",
  [7] = "#6B76E6",
  [8] = "#DFCB47",
  [9] = "#8A6CD3"
}
local AttrElementColor = {
  [1] = "#F5D0D1",
  [2] = "#F4DCC8",
  [3] = "#EFE4CF",
  [4] = "#E1F2DD",
  [5] = "#C1EBEA",
  [6] = "#D0EFFD",
  [7] = "#EBECFF",
  [8] = "#F9EACA",
  [9] = "#E3D7FF"
}
local timeInterval = 0.02
local attrLayoutDuration = 0.45
local attrScrollDuration = 0.2

local function getHorizontalBounds(rectTransform, relativeTo)
  local rect = rectTransform.rect
  local left = relativeTo:InverseTransformPoint(rectTransform:TransformPoint(C_Vector3(rect.xMin, 0, 0))).x
  local right = relativeTo:InverseTransformPoint(rectTransform:TransformPoint(C_Vector3(rect.xMax, 0, 0))).x
  return left, right
end

function this:ctor(...)
  this.super.ctor(self, ...)
  self.data = {curExpandIdx = 0}
end

function this.bind()
  return {
    list_element = {
      moduleName = "pages/petCatalogue/cellPetCatalogElement"
    }
  }
end

function this.methods()
  return {}
end

function this:open()
  if CS.Lens.Gameplay.Utility.ResolutionUtility.CheckSuperWidthScreen() then
    self.bindComponents.rect_listContent.pivot = C_Vector2(0.5, 0.5)
  else
    self.bindComponents.rect_listContent.pivot = C_Vector2(0, 0.5)
  end
end

function this:close(options)
  self:stopElementAttrRebound()
  this.super.close(self, options)
end

function this:refresh()
  self:stopElementAttrRebound()
  self.data.curExpandIdx = nil
  self.bind.list_element:clear()
  local elementList = {}
  local eleData = _elementTypeTpl.data
  for eid, eData in pairs(eleData) do
    if eData.elementiconography[1] and not string.isEmpty(eData.elementiconography[1]) then
      local eleLv = L_CatalogStore:getElementLv(eid)
      local _, color = C_ColorUtility.TryParseHtmlString(petElementColor[eid])
      local tpl = _elementTypeTpl:getTplById(eid)
      table.insert(elementList, {
        elementId = eid,
        img_bg = _elementTypeTpl:getElementiconography(tpl, 1),
        img_icon = _elementTypeTpl:getElementiconography(tpl, 2),
        color_bgMask = color,
        color_decTxt = color,
        color_attrBg = AttrElementColor[eid],
        txtLevel = L_WordsTpl:getValue("ui_iconography_level_word") .. eleLv,
        delayTimer = timeInterval * eid,
        clickCb = function(idx)
          self:expandAttr(idx)
        end
      })
    end
  end
  table.sort(elementList, function(a, b)
    return a.elementId < b.elementId
  end)
  for i = 1, #elementList do
    elementList[i].idx = i
  end
  self.bind.list_element:insert_array(elementList)
end

function this:expandAttr(idx)
  if self.attrScrollState then
    return
  end
  local item = self.bind.list_element:getItemCls(idx)
  if not item then
    return
  end
  L_UI:open("pageBlank", {
    timeClose = attrLayoutDuration + attrScrollDuration
  })
  local isExpand = self.data.curExpandIdx ~= idx
  self:elementAttrRebound(isExpand and idx or nil)
  if not isExpand then
    item:setExpand(false)
    self.data.curExpandIdx = nil
  else
    if not math.isEmpty(self.data.curExpandIdx) then
      local oldItem = self.bind.list_element:getItemCls(self.data.curExpandIdx)
      if oldItem then
        oldItem:setExpand(false)
      end
    end
    item:setExpand(true)
    self.data.curExpandIdx = idx
  end
end

function this:showView()
  for i, v in ipairs(self.bind.list_element:getItemCls()) do
    v:playAnim_In()
  end
end

function this:elementAttrRebound(index)
  local scrollView = self.bindComponents.scrollView
  local content = self.bindComponents.rect_listContent
  local pivot = content.pivot
  local position = content.anchoredPosition
  self.attrScrollState = {
    movementType = scrollView.movementType,
    pivot = pivot
  }
  scrollView:StopMovement()
  scrollView.movementType = CS.UnityEngine.UI.ScrollRect.MovementType.Unrestricted
  local left = position.x - content.rect.width * pivot.x
  content.pivot = C_Vector2(0, pivot.y)
  content.anchoredPosition = C_Vector2(left, position.y)
  L_TimerManager:newOrResetTimer(self, "elementAttrRebound", function()
    self:scrollExpandedAttrIntoView(index)
  end, attrLayoutDuration)
end

function this:update()
end

function this:scrollExpandedAttrIntoView(index)
  local state = self.attrScrollState
  if not state then
    return
  end
  local content = self.bindComponents.rect_listContent
  local viewport = self.bindComponents.rect_viewport
  Unity.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(content)
  local viewRect = viewport.rect
  local contentLeft, contentRight = getHorizontalBounds(content, viewport)
  local contentWidth = contentRight - contentLeft
  local offset = 0
  if contentWidth <= viewRect.width then
    offset = viewRect.xMin + (viewRect.width - contentWidth) * state.pivot.x - contentLeft
  else
    local cell = index and self.bind.list_element:getItemCls(index)
    if cell then
      local cellLeft, cellRight = getHorizontalBounds(cell.bindComponents.rect_cell, viewport)
      if cellRight - cellLeft > viewRect.width then
        offset = viewRect.xMin - cellLeft
      elseif cellRight > viewRect.xMax then
        offset = viewRect.xMax - cellRight
      elseif cellLeft < viewRect.xMin then
        offset = viewRect.xMin - cellLeft
      end
    end
    offset = math.clamp(offset, viewRect.xMax - contentRight, viewRect.xMin - contentLeft)
  end
  if math.abs(offset) <= 0.01 then
    self:stopElementAttrRebound()
    return
  end
  self.tween = content:DOAnchorPosX(content.anchoredPosition.x + offset, attrScrollDuration):SetEase(Tweening.Ease.OutCubic):OnComplete(function()
    self.tween = nil
    self:stopElementAttrRebound()
  end)
end

function this:stopElementAttrRebound()
  L_TimerManager:stopTimer(self, "elementAttrRebound")
  if L_CommonUtil.isValid(self.tween) then
    self.tween:Kill()
    self.tween = nil
  end
  local state = self.attrScrollState
  if not state then
    return
  end
  self.attrScrollState = nil
  local content = self.bindComponents.rect_listContent
  local position = content.anchoredPosition
  local left = position.x - content.rect.width * content.pivot.x
  content.pivot = state.pivot
  content.anchoredPosition = C_Vector2(left + content.rect.width * state.pivot.x, position.y)
  self.bindComponents.scrollView:StopMovement()
  self.bindComponents.scrollView.movementType = state.movementType
end

return this
