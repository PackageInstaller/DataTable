local this = L_BevTree:registClass("guide.checkShowOrHide", L_BevTree.action)
local guideUIPathResolver = require("modules.guide.guideUIPathResolver")

function this:param()
  self.pageName = ""
  self.targetPath = ""
  self.isDetectHide = false
  self.isQuickCheck = 0
end

function this:parse()
  self.pageName = self:getParam("pageName")
  self.targetPath = self:getParam("targetPath")
  local isDetectHide = self:getParam("isDetectHide", true) or 0
  self.isDetectHide = isDetectHide ~= 0
  local isQuickCheck = self:getParam("isQuickCheck", true) or 0
  self.isQuickCheck = isQuickCheck ~= 0
end

function this:onEnter()
  self.pathResolver = self.pathResolver or guideUIPathResolver.new()
  self.pathResolver:reset()
  self.lastCheckLogState = nil
end

function this:execute()
  local reason, path, itemIndex
  if L_GuideManager:checkPageOpen(self.pageName) then
    local page = L_UI:getPage(self.pageName)
    local node, waitingForList
    node, waitingForList, reason, path, itemIndex = self:findTargetNode(page.gameObject.transform)
    if waitingForList then
      return self:logCheckResult(L_BevTree.taskResult.Running, reason, path, itemIndex)
    end
    local visible = false
    if node == nil then
      reason = reason or "targetMissing"
    else
      local visibleReason
      visible, visibleReason = self:isNodeVisible(node)
      reason = reason or visibleReason
    end
    if not (not self.isDetectHide or visible) or not self.isDetectHide and visible then
      return self:logCheckResult(L_BevTree.taskResult.Success, reason, path, itemIndex)
    end
  else
    reason = "pageNotReady"
  end
  if self.isQuickCheck then
    return self:logCheckResult(L_BevTree.taskResult.Failure, reason, path, itemIndex)
  end
  return self:logCheckResult(L_BevTree.taskResult.Running, reason, path, itemIndex)
end

function this:findTargetNode(root)
  local node, waitingForList, hiddenAncestor, reason, path, itemIndex = self.pathResolver:find(root, self.targetPath, true)
  return node or hiddenAncestor, waitingForList, reason, path, itemIndex
end

function this:logCheckResult(result, reason, path, itemIndex)
  if C_MJLog.IsGuideInfoEnabled() then
    local state = table.concat({
      tostring(result),
      tostring(reason),
      path or self.targetPath,
      tostring(itemIndex)
    }, "|")
    if self.lastCheckLogState ~= state then
      self.lastCheckLogState = state
      local resultName = result == L_BevTree.taskResult.Success and "Success" or result == L_BevTree.taskResult.Failure and "Failure" or "Running"
      pcall(C_MJLog.LogInfo, string.format("[GuideShowOrHide] guideId=%s nodeId=%s result=%s reason=%s page=%s path=%s itemIndex=%s", tostring(self.tree.param.guideId), tostring(self.id - 1), resultName, tostring(reason), self.pageName, path or self.targetPath, tostring(itemIndex)), C_ELogModule.Guide)
    end
  end
  return result
end

local function overlapsOnAxis(bottomLeftX, bottomLeftY, topLeftX, topLeftY, topRightX, topRightY, bottomRightX, bottomRightY, rootCenterX, rootCenterY, rootWidth, rootHeight, axisX, axisY)
  local p1 = bottomLeftX * axisX + bottomLeftY * axisY
  local p2 = topLeftX * axisX + topLeftY * axisY
  local p3 = topRightX * axisX + topRightY * axisY
  local p4 = bottomRightX * axisX + bottomRightY * axisY
  local targetMin = math.min(p1, p2, p3, p4)
  local targetMax = math.max(p1, p2, p3, p4)
  local rootCenter = rootCenterX * axisX + rootCenterY * axisY
  local rootRadius = (rootWidth * math.abs(axisX) + rootHeight * math.abs(axisY)) * 0.5
  return targetMax >= rootCenter - rootRadius and targetMin <= rootCenter + rootRadius
end

function this:isNodeVisible(node)
  if node == nil or not node.gameObject.activeInHierarchy then
    return false, "inactive"
  end
  local scale = node.lossyScale
  if scale.x == 0 or scale.y == 0 then
    return false, "zeroScale"
  end
  local uiRoot = L_UI:getRoot()
  if uiRoot == nil then
    return false, "uiRootMissing"
  end
  local uiRootRect = uiRoot:GetComponent(typeof(C_RectTransform))
  if uiRootRect == nil then
    return false, "uiRootRectMissing"
  end
  local rootRect = uiRootRect.rect
  local rootMinX, rootMaxX = rootRect.xMin, rootRect.xMax
  local rootMinY, rootMaxY = rootRect.yMin, rootRect.yMax
  local nodeRect = node:GetComponent(typeof(C_RectTransform))
  if nodeRect == nil then
    local positionInRoot = uiRoot:InverseTransformPoint(node.position)
    local visible = rootMinX <= positionInRoot.x and rootMaxX >= positionInRoot.x and rootMinY <= positionInRoot.y and rootMaxY >= positionInRoot.y
    return visible, visible and "visible" or "outsideUIRoot"
  end
  local rect = nodeRect.rect
  local minX, maxX = rect.xMin, rect.xMax
  local minY, maxY = rect.yMin, rect.yMax
  local bottomLeft = uiRoot:InverseTransformPoint(nodeRect:TransformPoint(minX, minY, 0))
  local topLeft = uiRoot:InverseTransformPoint(nodeRect:TransformPoint(minX, maxY, 0))
  local topRight = uiRoot:InverseTransformPoint(nodeRect:TransformPoint(maxX, maxY, 0))
  local bottomRight = uiRoot:InverseTransformPoint(nodeRect:TransformPoint(maxX, minY, 0))
  local bottomLeftX, bottomLeftY = bottomLeft.x, bottomLeft.y
  local topLeftX, topLeftY = topLeft.x, topLeft.y
  local topRightX, topRightY = topRight.x, topRight.y
  local bottomRightX, bottomRightY = bottomRight.x, bottomRight.y
  local targetMinX = math.min(bottomLeftX, topLeftX, topRightX, bottomRightX)
  local targetMaxX = math.max(bottomLeftX, topLeftX, topRightX, bottomRightX)
  local targetMinY = math.min(bottomLeftY, topLeftY, topRightY, bottomRightY)
  local targetMaxY = math.max(bottomLeftY, topLeftY, topRightY, bottomRightY)
  if rootMinX > targetMaxX or rootMaxX < targetMinX or rootMinY > targetMaxY or rootMaxY < targetMinY then
    return false, "outsideUIRoot"
  end
  if rootMinX <= targetMinX and rootMaxX >= targetMaxX and rootMinY <= targetMinY and rootMaxY >= targetMaxY then
    return true, "visible"
  end
  local rootCenterX, rootCenterY = (rootMinX + rootMaxX) * 0.5, (rootMinY + rootMaxY) * 0.5
  local rootWidth, rootHeight = rootRect.width, rootRect.height
  local visible = overlapsOnAxis(bottomLeftX, bottomLeftY, topLeftX, topLeftY, topRightX, topRightY, bottomRightX, bottomRightY, rootCenterX, rootCenterY, rootWidth, rootHeight, bottomLeftY - topLeftY, topLeftX - bottomLeftX) and overlapsOnAxis(bottomLeftX, bottomLeftY, topLeftX, topLeftY, topRightX, topRightY, bottomRightX, bottomRightY, rootCenterX, rootCenterY, rootWidth, rootHeight, bottomLeftY - bottomRightY, bottomRightX - bottomLeftX)
  return visible, visible and "visible" or "outsideUIRoot"
end

return this
