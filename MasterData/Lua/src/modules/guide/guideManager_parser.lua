local this = {}
local guideConditionTpl = L_GameTpl:getGuideConditionTpl()
local guideGroupTpl = L_GameTpl:getGuideGroupTpl()
local guideConditionTypeTpl = L_GameTpl:getGuideConditionTypeTpl()
local homeBuildingTpl = L_GameTpl:getHomeBuildingTpl()
local journeyTaskTpl = L_GameTpl:getJourneyTaskTpl()
local guideScourceType = {
  guide = 0,
  fight = 1,
  task = 2,
  bingWorld = 3
}

function this:parseGuideParams(params, guideIdFilter)
  if not L_PlayerStore:isPlayerLogin() then
    return
  end
  if L_LoadingManager:isLoading() then
    return
  end
  local triggerConditions = {}
  local guideParams = params.guideParams
  guideParams = guideParams or {}
  for _, param in ipairs(guideParams) do
    if param.type then
      local conditions = guideConditionTpl:getConditionsByType(param.type)
      if conditions then
        local funcName = string.concat("parse", param.type)
        for _, condition in ipairs(conditions) do
          local csResult = 0
          if self.csConditionTypeSet[param.type] then
            csResult = AzurWorld.guideMgr:TryCheckCondition(guideConditionTpl:getId(condition), param.param)
          end
          if csResult == 2 then
            if C_MJLog.IsGuideInfoEnabled() then
              C_MJLog.LogInfo("C#执行条件成功" .. param.type, C_ELogModule.Guide)
            end
            table.insert(triggerConditions, guideConditionTpl:getId(condition))
          elseif csResult == 0 then
            local conditionValue = self:getGuideConditionValue(guideConditionTpl:getId(condition), condition)
            if self[funcName] then
              if self[funcName](conditionValue) then
                table.insert(triggerConditions, guideConditionTpl:getId(condition))
              end
            else
              local paramValue = self:convertType(param.param, guideConditionTpl:getParamType(condition))
              if conditionValue == paramValue or self:checkIsSpecialCondition(param.type, conditionValue, paramValue) then
                table.insert(triggerConditions, guideConditionTpl:getId(condition))
              end
            end
          end
        end
      end
    end
  end
  local useCache = params.callBack == nil and params.isGuideDebug ~= true and not self:isOnDebugMode()
  local scanContext = {
    guideIdFilter = guideIdFilter,
    triggerConditionSet = {},
    conditionResultCache = {},
    conditionMomentCache = {},
    hasTriggerConditions = 0 < #triggerConditions,
    cacheResults = useCache,
    shortCircuit = useCache
  }
  for _, condition in ipairs(triggerConditions) do
    scanContext.triggerConditionSet[condition] = true
  end
  local triggerGroupIds = self:checkAllGudieGroup(triggerConditions, params.callBack, scanContext)
  local perf = self._guidePerfContext
  local summaryLogToken
  if perf and perf.detail then
    summaryLogToken = perf:begin("SummaryLog")
  end
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo(string.format("@guide parseGuideParams triggerConditions=%d triggerGroupIds=%s", #triggerConditions, triggerGroupIds and table.concat(triggerGroupIds, ",") or "nil"), C_ELogModule.Guide)
  end
  if summaryLogToken then
    perf:finish(summaryLogToken)
  end
  return triggerGroupIds
end

function this:checkAllGudieGroup(triggerConditions, callback, scanContext)
  local perf = self._guidePerfContext
  local detail = perf and perf.detail
  CS.UnityEngine.Profiling.Profiler.BeginSample("guide checkAllGudieGroup")
  if perf then
    perf:trackSample("guide checkAllGudieGroup")
  end
  local triggerGroupIds = {}
  local guideGroups = guideGroupTpl:getData()
  local guideIdFilter = scanContext and scanContext.guideIdFilter
  local groupScanToken
  if detail then
    groupScanToken = perf:begin("GroupScan")
  end
  for _, group in pairs(guideGroups) do
    if detail then
      perf:count("groupsVisited")
    end
    local sourcetType = guideGroupTpl:getTriggerSource(group)
    if sourcetType == guideScourceType.guide and (guideIdFilter == nil or guideIdFilter[guideGroupTpl:getId(group)] == true) then
      local guideId = guideGroupTpl:getId(group)
      local groupToken
      if detail then
        perf:count("groupsAutomatic")
        groupToken = perf:begin("Group", guideId)
      end
      local isGuideContitionSatisfy = false
      local isGuideNeedCb = false
      if detail then
        perf:count("groupsChecked")
      end
      isGuideContitionSatisfy, isGuideNeedCb = self:checkConditionsByGuideId(guideId, triggerConditions, scanContext)
      if isGuideContitionSatisfy then
        if isGuideNeedCb then
          self._guideFinishedCallback[guideId] = callback
        end
        table.insert(triggerGroupIds, guideId)
        if detail then
          perf:count("groupsMatched")
        end
      end
      if groupToken then
        perf:finish(groupToken)
      end
    end
  end
  if groupScanToken then
    perf:finish(groupScanToken)
  end
  local sortToken
  if detail then
    sortToken = perf:begin("Sort")
  end
  table.sort(triggerGroupIds)
  if sortToken then
    perf:finish(sortToken)
  end
  CS.UnityEngine.Profiling.Profiler.EndSample()
  if perf then
    perf:untrackSample()
    perf:selectionFinished()
  end
  return triggerGroupIds
end

function this:checkConditionsByGuideId(guideId, triggerConditions, scanContext)
  local groupTd = guideGroupTpl:getTplById(guideId)
  if triggerConditions == nil then
    triggerConditions = {}
  end
  local isGuideContitionSatisfy = false
  local isGuideNeedCb = false
  if not guideGroupTpl:getIsWorking(groupTd) or L_GuideStore:isGuideComplete(guideId) and guideGroupTpl:getIsRepeat(groupTd) == false then
    return isGuideContitionSatisfy, isGuideNeedCb
  end
  local andList = guideGroupTpl:getGuideAndCondition(groupTd) or {}
  local orList = guideGroupTpl:getGuideOrCondition(groupTd) or {}
  isGuideContitionSatisfy, isGuideNeedCb = self:evalGuideAndOrBranch(andList, orList, triggerConditions, scanContext)
  if isGuideContitionSatisfy then
    local andDisable = guideGroupTpl:getGuideAndDisableCondition(groupTd) or {}
    local orDisable = guideGroupTpl:getGuideOrDisableCondition(groupTd) or {}
    if 0 < #andDisable or 0 < #orDisable then
      local disableHit, disableCb = self:evalGuideAndOrBranch(andDisable, orDisable, triggerConditions, scanContext)
      if disableHit then
        isGuideContitionSatisfy = false
      end
      isGuideNeedCb = isGuideNeedCb or disableCb
    end
  end
  return isGuideContitionSatisfy, isGuideNeedCb
end

function this:evalGuideAndOrBranch(andList, orList, triggerConditions, scanContext)
  local andRes, addAndCb = true, false
  local orRes, addOrCb = true, false
  local hasAnd = 0 < #andList
  local hasOr = 0 < #orList
  if hasAnd or hasOr then
    andRes, addAndCb = self:getAndBranchResult(andList, triggerConditions, scanContext)
  end
  if hasOr then
    orRes, addOrCb = self:getOrBranchResult(orList, triggerConditions, scanContext)
  end
  return andRes and orRes, addAndCb or addOrCb
end

function this:getAndBranchResult(conditions, triggerConditions, scanContext)
  if #conditions == 0 then
    return true, false
  end
  local conditionRes, addCallback = self:checkConditions(conditions, triggerConditions, scanContext, false)
  return not table.containsValue(conditionRes, false), addCallback
end

function this:getOrBranchResult(conditions, triggerConditions, scanContext)
  if #conditions == 0 then
    return true, false
  end
  local conditionRes, addCallback = self:checkConditions(conditions, triggerConditions, scanContext, true)
  return table.containsValue(conditionRes, true), addCallback
end

function this:getAndConditionResult(tpl, triggerConditions)
  return self:getAndBranchResult(guideGroupTpl:getGuideAndCondition(tpl) or {}, triggerConditions)
end

function this:getOrConditionResult(tpl, triggerConditions)
  return self:getOrBranchResult(guideGroupTpl:getGuideOrCondition(tpl) or {}, triggerConditions)
end

local function getGuideConditionIsMoment(conditionType, scanContext, requireTypeTpl)
  local momentCache
  if scanContext and scanContext.cacheResults then
    momentCache = scanContext.conditionMomentCache
    if momentCache == nil then
      momentCache = {}
      scanContext.conditionMomentCache = momentCache
    end
    local cached = momentCache[conditionType]
    if cached ~= nil then
      return cached, true
    end
  end
  local typeTpl = guideConditionTypeTpl:getTplById(conditionType)
  if typeTpl == nil and not requireTypeTpl then
    return nil, false
  end
  local isMoment = guideConditionTypeTpl:getIsMoment(typeTpl)
  if momentCache and typeTpl ~= nil and type(isMoment) == "boolean" then
    momentCache[conditionType] = isMoment
  end
  return isMoment, typeTpl ~= nil
end

function this:checkConditions(conditions, triggerConditions, scanContext, stopOnTrue)
  local perf = self._guidePerfContext
  local detail = perf and perf.detail
  local conditionRes = {}
  local addCallback = false
  local triggerConditionSet = scanContext and scanContext.triggerConditionSet
  local shouldShortCircuit = scanContext and scanContext.shortCircuit
  if shouldShortCircuit and scanContext.hasTriggerConditions then
    for _, condition in ipairs(conditions) do
      if triggerConditionSet[condition] then
        addCallback = true
        break
      end
    end
  end
  for _, condition in ipairs(conditions) do
    local conditionToken
    if detail then
      perf:count("conditionVisits")
      conditionToken = perf:begin("Condition", condition)
    end
    local conditionResult
    local hasResult = false
    if triggerConditionSet and triggerConditionSet[condition] or triggerConditionSet == nil and table.containsValue(triggerConditions, condition) then
      conditionResult = true
      hasResult = true
      addCallback = true
    else
      local conditionTpl = guideConditionTpl:getTplById(condition)
      if conditionTpl == nil then
        if C_MJLog.IsGuideInfoEnabled() then
          C_MJLog.LogInfo("guideCondition表没有id： " .. condition, C_ELogModule.Guide)
        end
        if detail then
          perf:missingCondition(condition)
        end
      else
        hasResult = true
        local cType = guideConditionTpl:getType(conditionTpl)
        local canCache = false
        if scanContext and scanContext.cacheResults then
          local isMoment, hasTypeTpl = getGuideConditionIsMoment(cType, scanContext)
          canCache = hasTypeTpl and not isMoment
        end
        local cachedResult = canCache and scanContext.conditionResultCache[condition]
        if canCache and cachedResult ~= nil then
          conditionResult = cachedResult
          if detail then
            perf:count(cachedResult and "resultCacheTrueHits" or "resultCacheFalseHits")
          end
        else
          if detail then
            perf:conditionEvaluated(condition, cType)
          end
          local csResult = 0
          if self.csConditionTypeSet[cType] then
            local bridgeToken
            if detail then
              perf:count("csBridgeCalls")
              bridgeToken = perf:begin("CSBridge")
            end
            csResult = AzurWorld.guideMgr:TryCheckCondition(condition, nil)
            if bridgeToken then
              perf:finish(bridgeToken)
              perf:bridgeResult(csResult)
            end
          end
          if csResult == 2 then
            conditionResult = true
          elseif csResult == 1 then
            conditionResult = false
          else
            local conditionValue = self:getGuideConditionValue(condition, conditionTpl)
            local funcName = string.concat("parse", cType)
            if self:checkIsSpecialConditionForMoment(cType, conditionValue, scanContext) then
              conditionResult = true
            elseif self[funcName] then
              conditionResult = self[funcName](conditionValue)
            else
              conditionResult = false
            end
          end
          if canCache and type(conditionResult) == "boolean" then
            scanContext.conditionResultCache[condition] = conditionResult
          end
        end
      end
    end
    if hasResult then
      table.insert(conditionRes, conditionResult)
      if detail then
        perf:conditionResult(condition, conditionResult)
      end
    end
    if conditionToken then
      perf:finish(conditionToken)
    end
    if shouldShortCircuit and (stopOnTrue and conditionResult == true or not stopOnTrue and conditionResult == false) then
      break
    end
  end
  return conditionRes, addCallback
end

local function copyGuideConditionValue(value)
  if type(value) ~= "table" then
    return value
  end
  local copy = {}
  for i, item in ipairs(value) do
    copy[i] = item
  end
  return copy
end

function this:getGuideConditionValue(conditionId, conditionTpl)
  local param = guideConditionTpl:getParam(conditionTpl)
  local paramType = guideConditionTpl:getParamType(conditionTpl)
  local paramKind = type(param)
  local canCache = paramKind ~= "table" and paramKind ~= "userdata"
  self._guideConditionValueCache = self._guideConditionValueCache or {}
  local cached = canCache and self._guideConditionValueCache[conditionId]
  local perf = self._guidePerfContext
  local detail = perf and perf.detail
  if cached and cached.param == param and cached.paramType == paramType then
    if detail then
      perf:count("configParamCacheHits")
    end
    return copyGuideConditionValue(cached.value)
  end
  local convertToken
  if detail then
    perf:count("configParamCacheMisses")
    perf:count("configConvertCalls")
    convertToken = perf:begin("ConfigConvert", paramType)
  end
  local value = self:convertType(param, paramType)
  if convertToken then
    perf:finish(convertToken)
  end
  if canCache and value ~= nil then
    self._guideConditionValueCache[conditionId] = {
      param = param,
      paramType = paramType,
      value = value
    }
    return copyGuideConditionValue(value)
  end
  self._guideConditionValueCache[conditionId] = nil
  return value
end

function this:convertType(value, targetType)
  if value == nil then
    return 0
  end
  if targetType == "string" then
    return tostring(value)
  elseif targetType == "int" then
    local converted = tonumber(value)
    if converted == nil then
      return 0
    end
    return converted
  elseif targetType == "list<int>" then
    local splitList = string.split(value, "|")
    local converted = {}
    for _, v in ipairs(splitList) do
      if not string.isEmpty(v) then
        table.insert(converted, tonumber(v))
      end
    end
    return converted
  elseif targetType == "condition" then
    local splitList = string.split(value, "|")
    local converted = {}
    for _, v in ipairs(splitList) do
      if not string.isEmpty(v) then
        table.insert(converted, tonumber(v))
      end
    end
    return converted
  else
    errorf("Unsupported target type: " .. tostring(targetType), 2)
  end
end

function this:checkIsSpecialCondition(conditionType, conditionValue, paramValue)
  if conditionType == L_Const.specialGuideCondition.range then
    if math.isEmpty(conditionValue) then
      return self.isCloseToSpecial
    end
    return false
  elseif conditionType == L_Const.specialGuideCondition.catchPet then
    if math.isEmpty(conditionValue) then
      return true
    end
    return false
  elseif conditionType == L_Const.triggerGuideType.openDressUpObtain then
    if type(conditionValue) ~= "table" or type(paramValue) ~= "table" then
      return false
    end
    local itemType = conditionValue[1]
    local itemId = conditionValue[2]
    return itemType == paramValue[1] and (itemId == 0 or itemId == paramValue[2])
  end
  return math.isEmpty(conditionValue)
end

function this:checkIsSpecialConditionForMoment(conditionType, value, scanContext)
  local isMoment = getGuideConditionIsMoment(conditionType, scanContext, true)
  if isMoment then
    return false
  end
  if conditionType == L_Const.specialGuideCondition.range then
    if math.isEmpty(value) then
      return self.isCloseToSpecial
    end
    return false
  end
  return math.isEmpty(value)
end

function this.parse1001(param)
  return AzurWorld.TaskMgr:IsFinishTask(param)
end

function this.parse1004(param)
  return AzurWorld.TaskMgr:CheckTaskNodeIsFinished(param[1], param[2])
end

function this.parse2015(param)
  return true
end

function this.parse3001(param)
  if not L_PlayerStore:isPlayerLogin() then
    return false
  end
  return C_IntegrateMgr.SystemUnlockModule:getSystemIsOpen(param)
end

function this.parse3002(param)
  if param == "pageMainCity" and (c_UIRestore.HasRestoreUI() or c_UIRestore.IsRestoring()) then
    return false
  end
  return L_UI:checkPageOpen(param)
end

function this.getOpenedProductBuildingGroupId()
  local page = L_UI:getPage("pageProduct")
  if page == nil then
    return nil
  end
  local buildingGuid = page.GuideBuildingGuid
  if buildingGuid == nil or buildingGuid == 0 then
    return nil
  end
  local serverData = L_HomeStore:getHomeBuildingByGuid(buildingGuid)
  if serverData == nil then
    return nil
  end
  local homeBuildingTpl = L_GameTpl:getHomeBuildingTpl()
  local tpl_building = homeBuildingTpl:getTplById(serverData.build_id)
  if tpl_building == nil then
    return nil
  end
  return homeBuildingTpl:getGroupId(tpl_building)
end

function this.parse3003(param)
  if not L_UI:checkPageOpen("pageProduct") then
    return false
  end
  return this.getOpenedProductBuildingGroupId() == param
end

function this.parse3004(param)
  local playerLevel = L_PlayerStore:getLv()
  return param <= playerLevel
end

function this.parse3005(param)
  if not L_CommonUtil.isValid(AzurWorldInstance) or AzurWorld.proxyCenter == nil then
    return false
  end
  local currentSceneId = AzurWorldInstance.CurWorldId
  if currentSceneId == nil then
    return false
  end
  return table.containsValue(param, currentSceneId)
end

function this.parse3006(param)
  local isHome = C_HomeUtil.IsInHome() and 1 or 0
  if L_WorldManager:getCurModule() == nil then
    return false
  end
  return param == isHome
end

function this.parse3008(param)
  return L_GuideStore:isGuideComplete(param)
end

function this.parse3007(param)
  if param == 0 then
    return true
  end
  return 0 < L_TechnologyStore:getCurTechnologyLevelById(param)
end

function this.parse3009(param)
  local vaildHeros = L_FormationStore:getCurTeamValidHeroes(L_FormationConst.FormationType.world)
  return table.count(vaildHeros) == param
end

function this.parse3010(param)
  if 0 < param then
    return L_PlayerStore:playerInMountStatus()
  end
  return not L_PlayerStore:playerInMountStatus()
end

function this.parse3011(param)
  local buildGroupId = param
  local csHomeStore = AzurWorld.HomeMgr:GetHomeStore()
  for _, homeBuildData in pairs(csHomeStore:GetBuildDatas()) do
    local tpl = homeBuildingTpl:getTplById(homeBuildData.buildId)
    if homeBuildingTpl:getGroupId(tpl) == buildGroupId then
      return true
    end
  end
  return false
end

function this.parse3012(param)
  if not L_CommonUtil.isValid(AzurWorldInstance) or AzurWorld.proxyCenter == nil then
    return false
  end
  local currentSceneId = AzurWorldInstance.CurWorldId
  if currentSceneId == nil then
    return false
  end
  return not table.containsValue(param, currentSceneId)
end

function this.parse3013(param)
  local journeyTaskId = param
  local tpl = journeyTaskTpl:getTplById(journeyTaskId)
  local taskId = tpl and tpl.taskId
  local state = AzurWorld.TaskMgr.m_Module:GetJourneyTaskState(taskId)
  local JourneyTaskState = CS.Azur.Gameplay.Task.JourneyTaskState
  return state.value__ & (JourneyTaskState.COMPLETED.value__ | JourneyTaskState.GAINED.value__) > 0
end

function this.parse3014(param)
  if L_UI:checkPageOpen("pagePetDuelMain") == false then
    return false
  end
  local pagePetDuelMainObj = L_UI:getPage("pagePetDuelMain")
  return pagePetDuelMainObj.levelId == param
end

function this.parse3017(param)
  local condId = AzurWorld.ConditionMgr:CreateCond(param, nil)
  local m = AzurWorld.ConditionMgr:CheckCond(condId)
  if m and C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("通用Condition判定通过 ", C_ELogModule.Guide)
  end
  return m
end

function this.parse3018(param)
  local id = AzurWorld.mountMgr:GetRideMountId()
  if id == 0 then
    return false
  end
  if AzurWorld.mountMgr:GetMountTypeNumberByGuid(id) ~= L_MountConst.EMountType.Kibo then
    return false
  end
  local stamina = L_SatietyStore:getPetSatiety(id)
  local max_stamina = L_SatietyStore:getPetMaxSatiety(id)
  local p = stamina / max_stamina
  local t = param / 100.0
  local value = p <= t
  return value
end

function this.parse3023(param)
  local homeLevel = C_HomeUtil.GetHomeLevel()
  return param <= homeLevel
end

function this.parse3025(param)
  local result = L_GuideManager.cacheJourneyTaskRewards[param] ~= nil
  return result
end

function this.parse3026(param)
  local result = L_GuideManager.cacheJourneyTaskCompletes[param] ~= nil
  return result
end

function this.parse3027(param)
  local result = L_GuideManager.cacheDungeonFirstWin[param] ~= nil
  return result
end

function this.parse3034(param)
  local result = true
  if CS.Lens.Gameplay.Managers.GuideManager.CheckInRealTimePetCatchState() then
    result = false
  end
  if result and CS.Lens.Gameplay.Managers.GuideManager.CheckInShowQuickItemBarState() then
    result = false
  end
  local checkItem = 0 < param
  return result == checkItem
end

function this.parse3044(param)
  return L_UI:currentPage(L_UI.groupKeys.stack) == "pageMainCity"
end

return this
