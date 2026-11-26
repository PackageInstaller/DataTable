local this = L_BevTree:registClass("guide.findTargetCellItem", L_BevTree.action)
local guideStuckTime = L_GameTpl:getGameConstTpl():getData("GUIDE_SKIP_BUTTON_DISPLAY_TIME", L_Const.GameTplType.int)

function this:param()
  self.pageName = ""
  self.guideSerializeId = 0
  self.inputActions = ""
  self.guideParam = 0
  self.isExecuteOnly = 0
end

function this:parse()
  self.pageName = self:getParam("pageName")
  self.guideSerializeId = self:getParam("guideSerializeId", true)
  self.guideParam = self:getParam("guideParam", true)
  self.inputActions = self:getParam("inputActions")
  local tempIsExecuteOnly = self:getParam("isExecuteOnly", true)
  self.isExecuteOnly = tempIsExecuteOnly ~= nil and tempIsExecuteOnly ~= 0
end

function this:onEnter()
  self.guideInputToken = L_GuideManager:beginGuideInputNode(self, "passive")
  if tonumber(self.tree.param.guideId) == 30056 and self.pageName == "pageHomeLaborManage" then
    self.guide30056TargetLogged = false
    self.tree.guide30056Pos = nil
  end
  self.lastStuck = false
  self.curCheckTime = C_Time.time
  self:dealHighInputAction()
  self.result = L_BevTree.taskResult.Running
end

function this:onFinish()
  self:dealDisableHighInputAction()
  L_GuideManager:releaseGuideInputNode(self.guideInputToken)
end

function this:onReset()
  self:onFinish()
end

function this:onDestroy()
  self:onFinish()
end

function this:onSuspend()
  self:onFinish()
end

function this:dealHighInputAction()
  if not string.isEmpty(self.inputActions) then
    local actions = string.split(self.inputActions, "|")
    L_GuideManager:guideInputEnable(self.guideInputToken, actions, nil)
    L_GuideManager:readyGuideInputNode(self.guideInputToken)
    return true
  end
  return false
end

function this:dealDisableHighInputAction()
  if not string.isEmpty(self.inputActions) then
    L_GuideManager:guideInputDisable(self.guideInputToken)
  end
end

function this:logGuide30056Target(targetItem)
  if tonumber(self.tree.param.guideId) ~= 30056 or self.pageName ~= "pageHomeLaborManage" or self.guideSerializeId ~= 10 or self.guideParam ~= 3 or self.guide30056TargetLogged or not C_MJLog.IsGuideInfoEnabled() then
    return
  end
  self.guide30056TargetLogged = true
  local ok = pcall(function()
    local methods = typeof(C_MJLog):GetMethods(60)
    local methodIndex, logInfo = 0
    for i = 0, methods.Length - 1 do
      local method = methods[i]
      if method.Name == "LogInfo" and method.IsGenericMethodDefinition then
        if method:GetGenericArguments().Length == 8 and method:GetParameters().Length == 11 then
          logInfo = xlua.get_generic_method(C_MJLog, "LogInfo", methodIndex)(CS.System.String, CS.System.String, CS.System.String, CS.System.String, CS.System.String, CS.System.String, CS.System.String, CS.System.String)
          break
        end
        methodIndex = methodIndex + 1
      end
    end
    assert(logInfo, "Guide30056Pos LogInfo overload unavailable")
    
    local function path(trans)
      local names = {}
      for _ = 1, 64 do
        if not L_CommonUtil.isValid(trans) then
          break
        end
        table.insert(names, 1, trans.name)
        trans = trans.parent
      end
      return 0 < #names and table.concat(names, "/") or "none"
    end
    
    local function snapshot(trans)
      if not L_CommonUtil.isValid(trans) then
        return "none"
      end
      local rect = trans:GetComponent(typeof(C_RectTransform))
      local center = trans.position
      if rect then
        center = rect:TransformPoint(C_Vector3((0.5 - rect.pivot.x) * rect.rect.width, (0.5 - rect.pivot.y) * rect.rect.height, 0))
      end
      local canvas = trans:GetComponentInParent(typeof(C_Canvas))
      local rootCanvas = canvas and canvas.rootCanvas or nil
      local camera = canvas and canvas.worldCamera or nil
      if not L_CommonUtil.isValid(camera) and L_CommonUtil.isValid(rootCanvas) then
        camera = rootCanvas.worldCamera
      end
      local canProject = canvas and (L_CommonUtil.isValid(camera) or canvas.renderMode == CS.UnityEngine.RenderMode.ScreenSpaceOverlay or rootCanvas and rootCanvas.renderMode == CS.UnityEngine.RenderMode.ScreenSpaceOverlay)
      local screen = canProject and C_RectTransformUtility.WorldToScreenPoint(camera, center) or nil
      return string.format("active=%s/%s pivot=%s size=%s anchored=%s scale=%s worldPivot=%s worldCenter=%s screenCenter=%s canvas=%s mode=%s camera=%s", tostring(trans.gameObject.activeSelf), tostring(trans.gameObject.activeInHierarchy), tostring(rect and rect.pivot), tostring(rect and rect.rect.size), tostring(rect and rect.anchoredPosition), tostring(trans.lossyScale), tostring(trans.position), tostring(center), tostring(screen), path(canvas and canvas.transform), tostring(canvas and canvas.renderMode), tostring(camera and camera.name)), screen, center, camera, canProject
    end
    
    local diag = {
      selectedId = targetItem:GetInstanceID(),
      selectedPath = path(targetItem.transform),
      selectedAt = C_Time.time,
      stages = {},
      count = 0
    }
    
    function diag.record(stage, nodeId, targetTrans, effectObject, dimension, offset, computedCenter)
      if tonumber(self.tree.param.guideId) ~= 30056 or self.pageName ~= "pageHomeLaborManage" then
        return
      end
      if diag.failed or diag.count >= 3 or diag.stages[stage] or not C_MJLog.IsGuideInfoEnabled() then
        return
      end
      diag.stages[stage], diag.count = true, diag.count + 1
      local recorded = pcall(function()
        local targetText, targetScreen = snapshot(targetTrans)
        local effectTrans = L_CommonUtil.isValid(effectObject) and effectObject.transform or nil
        local effectText, effectScreen, _, effectCamera, canProject = snapshot(effectTrans)
        local cell = targetTrans:GetComponentInParent(typeof(CS.Lens.Framework.UI.LTableViewCell))
        local content = targetTrans:Find("content")
        local contentText = snapshot(content)
        local visual = effectTrans and effectTrans:Find("root/scaleNode") or nil
        local visualText = snapshot(visual)
        local expectedScreen
        if canProject and computedCenter and offset and L_CommonUtil.isValid(effectTrans.parent) then
          local expectedWorld = computedCenter + effectTrans.parent:TransformVector(C_Vector3(offset.x, offset.y, 0))
          expectedScreen = C_RectTransformUtility.WorldToScreenPoint(effectCamera, expectedWorld)
        end
        logInfo("[Guide30056Pos] guideId=30056 stage={0} node={1} identity={2} target={3} config={4} effect={5} delta={6} time={7}", tostring(stage), tostring(nodeId), string.format("selectedId=%s selectedPath=%s boundId=%s boundPath=%s cellId=%s sibling=%s", tostring(diag.selectedId), diag.selectedPath, tostring(targetTrans.gameObject:GetInstanceID()), path(targetTrans), tostring(cell and cell.id), tostring(targetTrans:GetSiblingIndex())), targetText .. " content={" .. contentText .. "}", string.format("dimension=%s offset=%s computedCenter=%s", tostring(dimension), tostring(offset), tostring(computedCenter)), effectText .. " visual={" .. visualText .. "}", string.format("targetToEffect=%s expectedScreen=%s error=%s", tostring(targetScreen and effectScreen and effectScreen - targetScreen), tostring(expectedScreen), tostring(expectedScreen and effectScreen and effectScreen - expectedScreen)), string.format("elapsed=%.3f frame=%s", C_Time.time - diag.selectedAt, tostring(C_Time.frameCount)), C_ELogModule.Guide, true)
      end)
      if not recorded then
        diag.failed = true
        C_MJLog.LogWarning("[Guide30056Pos] position snapshot failed; diagnostics disabled for this run", C_ELogModule.Guide)
      end
    end
    
    self.tree.guide30056Pos = diag
    diag.record("targetFound", self.id, targetItem.transform)
  end)
  if not ok then
    C_MJLog.LogWarning("[Guide30056Pos] target snapshot initialization failed; diagnostics disabled for this run", C_ELogModule.Guide)
  end
end

function this:execute()
  if self.result ~= L_BevTree.taskResult.Running then
    return L_BevTree.taskResult.Running
  end
  local page = L_UI:getPage(self.pageName)
  if page == nil then
    self:checkUIShow()
    return L_BevTree.taskResult.Running
  end
  if self.canFind == nil then
    self.canFind = page.cls:CheckCanFindTargetCellItem(self.guideSerializeId, self.guideParam)
    if self.canFind == false then
      return L_BevTree.taskResult.Failure
    end
  end
  local targetItem = page.cls:FindTargetCellItem(self.guideSerializeId, self.guideParam)
  if self.isExecuteOnly then
    return L_BevTree.taskResult.Success
  end
  if targetItem == nil then
    self:checkUIShow()
    return L_BevTree.taskResult.Running
  end
  self.tree.targetListItem = targetItem
  if not L_CommonUtil.isValid(self.tree.targetListItem) then
    self:checkUIShow()
    return L_BevTree.taskResult.Running
  end
  if tonumber(self.tree.param.guideId) == 30056 and self.pageName == "pageHomeLaborManage" then
    self:logGuide30056Target(targetItem)
  end
  return L_BevTree.taskResult.Success
end

function this:checkUIShow()
  local isStuck = C_Time.time - self.curCheckTime >= guideStuckTime
  if string.isEmpty(self.inputActions) then
    if isStuck then
      L_GuideManager:clearAllControl()
      L_GuideManager:forceEndGuide(self.tree.param.guideId)
    end
    return
  end
  if isStuck ~= self.lastStuck then
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo(string.format("[GuideSkip] source=findTargetCellItem.checkUIShow guideId=%s isShow=%s skipNotSave=%s elapsed=%s threshold=%s pageName=%s inputActions=%s", tostring(self.tree.param.guideId), tostring(isStuck), tostring(self.skipNotSave), tostring(C_Time.time - self.curCheckTime), tostring(guideStuckTime), tostring(self.pageName), tostring(self.inputActions)), C_ELogModule.Guide)
    end
    L_GuideManager:internalSendEvent(G_GuideClasses.GuideEvent.ShowSkipGuide, {
      skipNotSave = self.skipNotSave,
      guideId = self.tree.param.guideId,
      isShow = isStuck
    })
    if not isStuck then
      self:dealHighInputAction()
    end
  end
  self.lastStuck = isStuck
end

return this
