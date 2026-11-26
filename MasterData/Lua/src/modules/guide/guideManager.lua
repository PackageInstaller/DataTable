local manager = class("guide.guideManager")
local tag = "guide"
manager:importPartialClass(require("modules.guide.guideManager_parser"))
manager:importPartialClass(require("modules.guide.guideManager_checker"))
manager:importPartialClass(require("modules.guide.guideManager_input"))
manager:importPartialClass(require("modules.guide.guideManager_extension"))
manager:importPartialClass(require("modules.guide.guideManager_gamepad"))
local guideGroupTpl = L_GameTpl:getGuideGroupTpl()
local guideTpl = L_GameTpl:getGuideTpl()
local guideTreeTaskWatch = require("modules.guide.guideTreeTaskWatch")
local isShowSkip = L_GameTpl:getGameConstTpl():getData("GUIDE_UI_SKIP_BUTTON_DISPLAY", L_Const.GameTplType.bool)
local formationHpExemptGuideIds = {
  [30138] = true,
  [30139] = true,
  [30140] = true,
  [30141] = true,
  [30142] = true,
  [30143] = true,
  [30144] = true,
  [30145] = true,
  [30146] = true,
  [30147] = true,
  [30148] = true,
  [50001] = true,
  [50002] = true,
  [50003] = true,
  [50004] = true,
  [50005] = true,
  [50006] = true,
  [50007] = true,
  [50008] = true,
  [50009] = true,
  [50010] = true,
  [50011] = true,
  [50012] = true,
  [50013] = true,
  [50014] = true,
  [50015] = true
}

function manager:ctor()
  self:initGuideInput()
  self._event = require("core.event").new()
  
  function self._updateHandler()
    self:update()
  end
  
  self._bavTreeData = {}
  self._guideWorldPauseOwners = {}
  self._isGuideWorldPaused = false
  self._guideStatus = {}
  self._guideFinishedCallback = {}
  self._localGuideIdCache = {}
  self.isNotForceCastSkill = false
  self.guideTpl = {}
  self.isActive = true
  self.isDebugActive = false
  self.blockStatus = false
  self.guideBlockUis = L_GameTpl:getGameConstTpl():getData("GUIDE_UI_BLACKLIST", L_Const.GameTplType.list_string)
  self.behaviorWaitCache = {}
  self.restartCache = {}
  self.isDetectSkill = false
  self.checkRangeInterval = 10
  self.checkRangeCount = 0
  self.pageActivityNDaySignOpened = false
  self.jumpToFuncStatus = true
  self.transferToFuncStatus = true
  self.curCheckHeroPageModuleName = ""
  self.cacheJourneyTaskRewards = {}
  self.cacheJourneyTaskCompletes = {}
  self.cacheDungeonFirstWin = {}
  self.csConditionTypeSet = {}
  self.guideJsonConfigs = {}
  self._guideConditionValueCache = {}
end

function manager:onUINetworkTipChanged(pageName)
  if pageName ~= "pageNetCommonTip" then
    return
  end
  self:refreshGuideNetworkTipInput()
  self:applyGuideInput(true)
end

function manager:onUIShowed(pageName)
  self:onUINetworkTipChanged(pageName)
  if pageName == "pageActivityNDaySign" and self:isGuideOnRunning() then
    L_UI:close("pageActivityNDaySign")
  end
  self:updateBlockStatus(pageName, true)
  if pageName == "pageMainCity" then
    if c_UIRestore.IsRestoring() then
      return
    end
    self:tryTriggerGuideByParams()
  elseif pageName == "pageDungeonEntrustEntrance" then
    self:dealUIGuide(pageName)
  end
end

function manager:onUIClosed(pageName)
  self:onUINetworkTipChanged(pageName)
  if pageName == "pageActivityNDaySign" then
    self.pageActivityNDaySignOpened = true
  end
  self:updateBlockStatus(pageName, false)
  local pageConfig = L_UI:getPageConfig(pageName)
  if pageName == "loading" or pageConfig and pageConfig.group == CS.Azur.Gameplay.EUIGroup.Stack and pageConfig.mode == CS.Azur.Gameplay.EUIMode.Coexist and L_UI:currentPage(L_UI.groupKeys.stack) == "pageMainCity" then
    self:tryTriggerGuideByParams()
  end
end

function manager:initialize()
  self._guideNetworkTipDisposed = false
  self:stopAllGuide(true)
  self:addEventListener()
  self:enableUpdate()
  self:refreshGuideNetworkTipInput()
end

function manager:onGuideInputAction(param)
  if self:isGuideInputSuspended() then
    return
  end
  self:onEventInputActionHandle(param)
end

function manager:addEventListener()
  self.inputActionHandle = self.inputActionHandle or handler(self, self.onGuideInputAction)
  C_ExternalManager.AddEvent(C_EExternalEventType.TriggerInputAction, self.inputActionHandle)
  L_UI:addListener(L_UI.pageEvent.showed, self.onUIShowed, self)
  L_UI:addListener(L_UI.pageEvent.closed, self.onUIClosed, self)
  L_UI:addListener(L_UI.pageEvent.preOpen, self.onUINetworkTipChanged, self)
  L_UI:addListener(L_UI.pageEvent.opened, self.onUINetworkTipChanged, self)
  L_UI:addListener(L_UI.pageEvent.hided, self.onUINetworkTipChanged, self)
  L_UI:addListener(L_UI.pageEvent.reqClose, self.onUINetworkTipChanged, self)
  self.guideHandle = self.guideHandle or handler(self, self.startGuideHandle)
  C_ExternalManager.AddEvent(C_EExternalEventType.TriggerGuideById, self.guideHandle)
  L_UI:addListener(L_UI.pageEvent.opened, self.dealUIGuide, self)
  L_UI:addListener(L_UI.pageEvent.firstOpen, self.dealUIGuideFirstOpen, self)
  self.onEvent_systemUnlock = handler(self, self.onSystemUnlock)
  C_SystemUnlockEvent.instance:Listen(C_ESystemUnlockEvent.SystemUnlockGuideEvent, self.onEvent_systemUnlock)
  self._onCutWorldComplete = handler(self, self.onSwitchSceneEnd)
  C_GameFlow.flowEvent:Listen(C_EGameFlowEvent.CutWorldComplete, self._onCutWorldComplete)
  L_PlayerStore:listenCallFunc(L_PlayerStore.event.playerLevelUp, self.onPlayerLevelUp, self)
  self.onEvent_homeBuildSync = handler(self, self.onHomeBuildingSync)
  C_HomeStoreEvent.instance:Listen(C_EHomeStoreEvent.HomeBuildSync, self.onEvent_homeBuildSync)
  self.onEvent_homeLevelBaseSync = handler(self, self.onHomeLevelBaseSync)
  C_HomeStoreEvent.instance:Listen(C_EHomeStoreEvent.HomeLevelBaseSync, self.onEvent_homeLevelBaseSync)
  self.onEvent_homeBuildProductGuideSync = handler(self, self.onHomeBuildProductGuide)
  C_HomeStoreEvent.instance:Listen(C_EHomeStoreEvent.HomeBuildProductGuide, self.onEvent_homeBuildProductGuideSync)
  self.onEvent_journeyTaskReward = handler(self, self.onJourneyTaskReward)
  AzurWorld.JourneyMgr:RegisterEvent(C_EJourneyEvent.UpdateJourneyTaskRewarding, self.onEvent_journeyTaskReward)
  self.onEvent_journeyTaskComplete = handler(self, self.onJourneyTaskComplete)
  AzurWorld.JourneyMgr:RegisterEvent(C_EJourneyEvent.UpdateJourneyTaskCompleted, self.onEvent_journeyTaskComplete)
  L_TechnologyStore:listenCallFunc(L_TechnologyStore.event.refresh, self.onTechnologyRefresh, self)
  self.onEvent_OnSceneLoadStart = handler(self, self.onSceneLoadStart)
  C_WorldEvent.instance:Listen(C_EWorldEvent.OnSceneLoadStart, self.onEvent_OnSceneLoadStart)
  self.onEvent_FullReconnected = handler(self, self.onReconnected)
  L_Net:RegisterGameConnectEvent(C_EGameConnectStatus.FullReconnected, self.onEvent_FullReconnected)
  self.onEvent_OnReconnecting = handler(self, self.onReconnecting)
  L_Net:RegisterGameConnectEvent(C_EGameConnectStatus.Reconnecting, self.onEvent_OnReconnecting)
  self.onEvent_OnReconnectFailure = handler(self, self.onReconnectFailure)
  L_Net:RegisterGameConnectEvent(C_EGameConnectStatus.ReconnectFailure, self.onEvent_OnReconnectFailure)
  self.onEvent_OnSimpleReconnected = handler(self, self.onSimpleReconnected)
  L_Net:RegisterGameConnectEvent(C_EGameConnectStatus.SimpleReconnected, self.onEvent_OnSimpleReconnected)
  self.onEvent_OnInGame = handler(self, self.onInGame)
  L_Net:RegisterGameConnectEvent(C_EGameConnectStatus.InGame, self.onEvent_OnInGame)
  self._onEvent_storyStartHandle = self._onEvent_storyStartHandle or handler(self, self._onEvent_storyStart)
  self._onEvent_storyEndHandle = self._onEvent_storyEndHandle or handler(self, self._onEvent_storyEnd)
  C_StoryEvent.instance:Listen(C_EStoryEvent.StoryStart, self._onEvent_storyStartHandle)
  C_StoryEvent.instance:Listen(C_EStoryEvent.StoryEnd, self._onEvent_storyEndHandle)
  self.onEvent_HeroAllDead = self.onEvent_HeroAllDead or handler(self, self.onHeroAllDead)
  AzurWorld.playerMgr:RegisterEvent(C_EPlayerEvent.EFormationAllDead, self.onEvent_HeroAllDead)
  self.onEvent_CollectionToolRefresh = self.onEvent_CollectionToolRefresh or handler(self, self.onCollectionToolRefresh)
  C_CollectionToolStoreEvent.instance:Listen(C_ECollectionToolStoreEvent.CollectStatusChange, self.onEvent_CollectionToolRefresh)
  self.onEvent_DungeonFirstWin = self.onEvent_DungeonFirstWin or handler(self, self.onDungeonFirstWin)
  C_DungeonEntrustEvent.instance:Listen(C_EDungeonEntrustEvents.DungeonFirstWin, self.onEvent_DungeonFirstWin)
  L_HeroManager:addListener(L_HeroManager.event.curModuleChanged, self.onHeroPageCurModuleChanged, self)
  L_ProductStore:listenCallFunc(L_ProductStore.event.productFinishGuide, self.onProductFinishGuide, self)
  L_PetManager:addListener(L_PetManager.event.petBoxHaveCanMutationPetGuide, self.onPetBoxHaveCanMutationPetGuide, self)
  self.syncMountServDataHandle = self.syncMountServDataHandle or handler(self, self.satietyValueRefresh)
  AzurWorld.mountMgr:RegisterEvent(C_EMountEvent.ESyncMountRouletteServerData, self.syncMountServDataHandle)
  L_ShopStore:listenCallFunc(L_ShopStore.event.onOpenShopPage, self.onPageShopOpened, self)
  self.onTriggerGuideByParamsFromCSharpHandle = self.onTriggerGuideByParamsFromCSharpHandle or handler(self, self.onTriggerGuideByParamsFromCSharp)
  C_GuideEvent.instance:Listen(C_EGuideEvents.TriggerGuideByParamsFromCSharp, self.onTriggerGuideByParamsFromCSharpHandle)
  self.onPlayerToOutStuckHandle = self.onPlayerToOutStuckHandle or handler(self, self.onPlayerToOutStuck)
  C_GuideEvent.instance:Listen(C_EGuideEvents.PlayerToOutStuck, self.onPlayerToOutStuckHandle)
  self.onHeroAnimChangedEnterHandle = self.onHeroAnimChangedEnterHandle or handler(self, self.onHeroAnimChangedEnter)
  C_GuideEvent.instance:Listen(C_EGuideEvents.HeroAnimStateChangedEnter, self.onHeroAnimChangedEnterHandle)
  self.onOpenKiboArenaFilterHandle = self.onOpenKiboArenaFilterHandle or handler(self, self.onOpenKiboArenaFilter)
  C_GuideEvent.instance:Listen(C_EGuideEvents.OpenKiboArenaFilter, self.onOpenKiboArenaFilterHandle)
  self.onOpenDressUpObtainHandle = self.onOpenDressUpObtainHandle or handler(self, self.onOpenDressUpObtain)
  C_GuideEvent.instance:Listen(C_EGuideEvents.OpenDressUpObtain, self.onOpenDressUpObtainHandle)
  self.onObtainHomeDormSceneHandle = self.onObtainHomeDormSceneHandle or handler(self, self.onObtainHomeDormScene)
  C_GuideEvent.instance:Listen(C_EGuideEvents.ObtainHomeDormScene, self.onObtainHomeDormSceneHandle)
  self.onSwitchPetPageHandle = self.onSwitchPetPageHandle or handler(self, self.onSwitchPetPage)
  C_ExternalManager.AddEvent(C_EExternalEventType.SwitchPetPage, self.onSwitchPetPageHandle)
  self.quickItemBarShowHandle = self.quickItemBarShowHandle or handler(self, self.onQuickItemBarShow)
  C_ExternalManager.AddEvent(C_EExternalEventType.QuickItemBarShow, self.quickItemBarShowHandle)
  if AzurWorld.guideMgr == nil then
    C_MJLog.LogError("guide addEventListener: AzurWorld.guideMgr为nil，C#侧trigger未注册", C_ELogModule.Guide)
  else
    AzurWorld.guideMgr:RegisterEventListeners()
    self.csConditionTypeSet = {}
    local csConditionTypes = AzurWorld.guideMgr:GetRegisteredConditionTypes()
    for i = 0, csConditionTypes.Count - 1 do
      self.csConditionTypeSet[csConditionTypes[i]] = true
    end
  end
end

function manager:onPetBoxHaveCanMutationPetGuide()
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.petBoxHaveCanMutationPet,
        param = 0
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:onQuickItemBarShow()
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("onQuickItemBarShow", C_ELogModule.Guide)
  end
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.onQuickItemBarShow,
        param = 0
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:onProductFinishGuide(buildGroupId, sendProductList)
  for i = 1, #sendProductList do
    local list = {}
    table.insert(list, buildGroupId)
    table.insert(list, sendProductList[i])
    local collectionParams = {
      guideParams = {
        {
          type = L_Const.triggerGuideType.homeBuildProduct,
          param = list
        }
      }
    }
    self:tryTriggerGuideByParams(collectionParams)
  end
end

function manager:onPageShopOpened(pageId)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo(string.format("ShopPageOpened  %s", pageId), C_ELogModule.Guide)
    C_MJLog.LogInfo(string.format("ShopPageOpened  %s", pageId), C_ELogModule.Guide)
  end
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.openShopPage,
        param = pageId
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:onSwitchPetPage(args)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo(string.format("ShopSwitchPetPage  %s", args.objIndex), C_ELogModule.Guide)
  end
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.switchPetPage,
        param = args.objIndex
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:onHeroAnimChangedEnter(_, varList)
end

function manager:onTriggerGuideByParamsFromCSharp(_, varList)
  local typeId = varList:GetInt(0)
  local paramType = varList:GetInt(1)
  local param
  if paramType == 1 then
    param = varList:GetInt(2)
  else
    C_MJLog.LogError(string.format("TriggerGuideByParamsFromCSharp unsupported paramType: %s", paramType), C_ELogModule.Guide)
    return
  end
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo(string.format("TriggerGuideByParamsFromCSharp typeId %s paramType %s param %s", typeId, paramType, param), C_ELogModule.Guide)
  end
  local params = {
    guideParams = {
      {type = typeId, param = param}
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:onOpenKiboArenaFilter(_, varList)
  local value = varList:GetInt(0)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo(string.format("OpenKiboArenaFilter %s", value), C_ELogModule.Guide)
  end
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.openKiboArenaFilter,
        param = value
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:onOpenDressUpObtain(_, varList)
  local resType = varList:GetInt(0)
  local itemId = varList:GetInt(1)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo(string.format("OpenDressUpObtain resType %s itemId %s", resType, itemId), C_ELogModule.Guide)
  end
  local param = string.format("%d|%d", resType, itemId)
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.openDressUpObtain,
        param = param
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:onObtainHomeDormScene(_, varList)
  local itemId = varList:GetUint(0)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo(string.format("ObtainHomeDormScene itemId %s", itemId), C_ELogModule.Guide)
  end
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.obtainHomeDormScene,
        param = itemId
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:satietyValueRefresh(_, par)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("饱食度刷新", C_ELogModule.Guide)
  end
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.satietyValueChanged,
        param = 0
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:onHeroPageCurModuleChanged(changedInfo)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("HeroPageCurModuleChanged changedInfo: moduleName-> " .. changedInfo.moduleName .. " status-> " .. tostring(changedInfo.status), C_ELogModule.Guide)
  end
  if changedInfo.status then
    self.curCheckHeroPageModuleName = changedInfo.moduleName
  elseif self.curCheckHeroPageModuleName == changedInfo.moduleName then
    self.curCheckHeroPageModuleName = ""
  end
end

function manager:onHeroAllDead()
  self:stopAllGuide(true)
end

function manager:onPlayerToOutStuck()
  local cancelledGuideIds = {}
  for guideId in pairs(self._bavTreeData) do
    cancelledGuideIds[guideId] = true
  end
  for _, guideId in ipairs(self.restartCache) do
    cancelledGuideIds[guideId] = true
  end
  self.restartCache = {}
  self:stopAllGuide(true)
  local waitCache = {}
  for _, treeData in ipairs(self.behaviorWaitCache) do
    if not cancelledGuideIds[treeData.guideId] then
      table.insert(waitCache, treeData)
    end
  end
  self.behaviorWaitCache = waitCache
  for guideId in pairs(cancelledGuideIds) do
    self._guideFinishedCallback[guideId] = nil
  end
  if L_UI:checkPageOpen("pageGuideSkip") then
    L_UI:close("pageGuideSkip")
  end
end

function manager:onCollectionToolRefresh(_, varList)
  local isCollection = varList:GetBool(0)
  local toolTypeId = varList:GetInt(1)
  if isCollection then
    local collectionParams = {
      guideParams = {
        {
          type = L_Const.triggerGuideType.collection,
          param = tostring(toolTypeId)
        }
      }
    }
    self:tryTriggerGuideByParams(collectionParams)
  end
end

function manager:onDungeonFirstWin(_, varList)
  local dungeonId = varList:GetUint(0)
  local _dungeonEntrustTpl = L_GameTpl:getDungeonEntrustTpl()
  local tpl = _dungeonEntrustTpl:getTplByDungeonId(dungeonId)
  local id = _dungeonEntrustTpl:getId(tpl)
  self.cacheDungeonFirstWin[id] = true
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.dungeonFirstWin,
        param = id
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:_onEvent_storyStart()
  self:stopAllGuide()
end

function manager:_onEvent_storyEnd()
  self:restartAllGuide()
end

function manager:onReconnected()
  self._guideReconnectEpoch = (self._guideReconnectEpoch or 0) + 1
  local epoch = self._guideReconnectEpoch
  self._guideFullReconnectInputPending = false
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("GuideManager onReconnected", C_ELogModule.Guide)
  end
  self.inSimpleReconnecting = false
  self:stopAllGuide(true)
  Timer.once(0.1, function()
    if epoch ~= self._guideReconnectEpoch then
      return
    end
    self._guideFullReconnectInputPending = true
    self:tryResumeFullReconnectInput()
  end)
end

function manager:tryResumeFullReconnectInput()
  if not self._guideFullReconnectInputPending or c_UIRestore.IsRestoring() then
    return
  end
  local loading = C_UIMgr.GetPage("loading")
  local status = CS.Azur.Gameplay.UI.EUIStatus
  if loading ~= nil and loading.gameObject ~= nil and loading.status ~= status.Closed and loading.status ~= status.Hide and loading.status ~= status.None then
    return
  end
  local epoch = self._guideReconnectEpoch
  self._guideFullReconnectInputPending = false
  self:restartAllGuide()
  self:tryTriggerGuideByParams()
  if epoch ~= self._guideReconnectEpoch then
    return
  end
  self:setGuideInputSuspended(false)
end

function manager:onSimpleReconnected()
  self._guideReconnectEpoch = (self._guideReconnectEpoch or 0) + 1
  self._guideFullReconnectInputPending = false
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("GuideManager onSimpleReconnected", C_ELogModule.Guide)
  end
  self.inSimpleReconnecting = false
  self:setGuideInputSuspended(false)
end

function manager:onReconnectFailure()
  self._guideReconnectEpoch = (self._guideReconnectEpoch or 0) + 1
  self._guideFullReconnectInputPending = false
  self:setGuideInputSuspended(true)
end

function manager:onReconnecting()
  self._guideReconnectEpoch = (self._guideReconnectEpoch or 0) + 1
  self._guideFullReconnectInputPending = false
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("GuideManager onReconnecting", C_ELogModule.Guide)
  end
  self.inSimpleReconnecting = true
end

function manager:onInGame()
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("GuideManager onInGame", C_ELogModule.Guide)
  end
  self.inSimpleReconnecting = false
end

function manager:onFormationRefresh(fType)
  if fType == L_FormationConst.FormationType.world then
    self:tryTriggerGuideByParams()
  end
end

function manager:onSceneLoadStart()
  if self._ESyncFormationServerDataHandler ~= nil then
    AzurWorld.formationMgr:UnregisterEvent(C_EFormationEvent.ESyncFormationServerData, self._ESyncFormationServerDataHandler)
  end
  self._ESyncFormationServerDataHandler = handler(self, self.onFormationRefresh)
  AzurWorld.formationMgr:RegisterEvent(C_EFormationEvent.ESyncFormationServerData, self._ESyncFormationServerDataHandler)
end

function manager:onPlayerLevelUp()
  self:tryTriggerGuideByParams()
end

function manager:onTechnologyRefresh()
  self:tryTriggerGuideByParams()
end

function manager:onSwitchSceneEnd()
  local sceneId = AzurWorldInstance.CurWorldId
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.switchScene,
        param = tostring(sceneId)
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:onSystemUnlock(_, args)
  local systemId = args:GetInt(0)
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.funcUnlock,
        param = tostring(systemId)
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:onHomeBuildingSync()
  self:tryTriggerGuideByParams()
end

function manager:onHomeLevelBaseSync(_, args)
  local lv = args:GetUint(1)
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.homeLvUpgrade,
        param = lv
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:onHomeBuildProductGuide(_, args)
  local groupId = args:GetInt(0)
  local productId = args:GetUint(1)
  local list = {}
  table.insert(list, groupId)
  table.insert(list, productId)
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.homeBuildProduct,
        param = list
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:onJourneyTaskReward(_, args)
  local count = args:GetInt(0)
  for i = 1, count do
    local journeyTaskId = args:GetInt(i)
    self.cacheJourneyTaskRewards[journeyTaskId] = true
    local params = {
      guideParams = {
        {
          type = L_Const.triggerGuideType.journeyTaskRewarding,
          param = journeyTaskId
        }
      }
    }
    self:tryTriggerGuideByParams(params)
  end
end

function manager:onJourneyTaskComplete(_, args)
  local count = args:GetInt(0)
  for i = 1, count do
    local journeyTaskId = args:GetInt(i)
    self.cacheJourneyTaskCompletes[journeyTaskId] = true
    local params = {
      guideParams = {
        {
          type = L_Const.triggerGuideType.journeyTaskComplete,
          param = journeyTaskId
        }
      }
    }
    self:tryTriggerGuideByParams(params)
  end
end

function manager:dealUIGuideFirstOpen(pageName)
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.firstOpenPage,
        param = pageName
      }
    }
  }
  self:tryTriggerGuideByParams(params)
end

function manager:dealUIGuide(pageName)
  if table.containsValue(self.guideBlockUis, pageName) then
    return
  end
  if c_UIRestore.IsRestoring() then
    return
  end
  local params = {
    guideParams = {
      {
        type = L_Const.triggerGuideType.uiOpen,
        param = pageName
      }
    }
  }
  self:tryTriggerGuideByParams(params)
  if pageName == "pageProduct" then
    local groupId = self.getOpenedProductBuildingGroupId()
    if groupId ~= nil then
      local buildParams = {
        guideParams = {
          {
            type = L_Const.triggerGuideType.buildType,
            param = tostring(groupId)
          }
        }
      }
      self:tryTriggerGuideByParams(buildParams)
    end
  end
end

function manager:triggerGuideByParams(params, guideIdFilter)
  params = params or table.empty
  CS.UnityEngine.Profiling.Profiler.BeginSample("guide triggerGuideByParams parseGuideParams")
  local guidGroupIds = self:parseGuideParams(params, guideIdFilter)
  CS.UnityEngine.Profiling.Profiler.EndSample()
  if not guidGroupIds then
    return
  end
  CS.UnityEngine.Profiling.Profiler.BeginSample("guide triggerGuideByParams start guide")
  for _, groupId in ipairs(guidGroupIds) do
    self:startGuide(groupId)
  end
  CS.UnityEngine.Profiling.Profiler.EndSample()
end

function manager:tryTriggerGuideByParams(params)
  if params and params.callBack ~= nil then
    self:triggerGuideByParams(params)
    return
  end
  if not self.tempParseParmas then
    self.tempParseParmas = {
      hasGlobal = false,
      paramMap = {}
    }
  end
  if params and params.guideParams and #params.guideParams > 0 then
    for _, p in ipairs(params.guideParams) do
      if p.type then
        local typeKey = p.type
        local paramKey = p.param
        if type(paramKey) == "table" then
          if C_MJLog.IsGuideDebugEnabled() then
            C_MJLog.LogDebug("[GuideManager tryTriggerGuideByParams] type: " .. tostring(typeKey) .. " paramKey: " .. table.concat(paramKey, "#"), C_ELogModule.Guide)
          end
        elseif C_MJLog.IsGuideDebugEnabled() then
          C_MJLog.LogDebug("[GuideManager tryTriggerGuideByParams] type: " .. tostring(typeKey) .. " paramKey: " .. tostring(paramKey), C_ELogModule.Guide)
        end
        local typeMap = self.tempParseParmas.paramMap[typeKey]
        if not typeMap then
          typeMap = {}
          self.tempParseParmas.paramMap[typeKey] = typeMap
        end
        typeMap[paramKey] = true
      end
    end
  else
    self.tempParseParmas.hasGlobal = true
  end
  self.triggerGuideDirtySign = true
end

function manager:startGuideHandle(param)
  CS.UnityEngine.Profiling.Profiler.BeginSample("guide startGuideHandle")
  if param.guideId then
    self._guideFinishedCallback[param.guideId] = param.callBack
    local isGuideContitionSatisfy = false
    local isGuideNeedCb = false
    isGuideContitionSatisfy, isGuideNeedCb = self:checkConditionsByGuideId(param.guideId)
    if not isGuideContitionSatisfy then
      if C_MJLog.IsGuideInfoEnabled() then
        C_MJLog.LogInfo("@guide guide condition not satisfied, actively trigger callback function" .. tostring(param.guideId), C_ELogModule.Guide)
      end
      if param.callBack ~= nil then
        param.callBack()
      end
      return
    end
    local ignoreGuideClosed = false
    local tpl = guideGroupTpl:getTplById(param.guideId)
    if tpl ~= nil then
      local triggerSourceId = guideGroupTpl:getTriggerSource(tpl)
      ignoreGuideClosed = triggerSourceId == 1 or triggerSourceId == 3
    end
    self:startGuide(param.guideId, ignoreGuideClosed)
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("C# guide event start guideId: " .. param.guideId, C_ELogModule.Guide)
    end
  end
  if param.guideParams then
    local temp = {
      callBack = param.callBack,
      guideParams = {}
    }
    for i = 0, param.guideParams.Count - 1 do
      table.insert(temp.guideParams, param.guideParams[i])
      if C_MJLog.IsGuideInfoEnabled() then
        C_MJLog.LogInfo("C# guide event start type: " .. param.guideParams[i].type .. " param: " .. param.guideParams[i].param, C_ELogModule.Guide)
      end
    end
    self:tryTriggerGuideByParams(temp)
  end
  CS.UnityEngine.Profiling.Profiler.EndSample()
end

function manager:updateBlockStatus(pageName, bShow)
  self.blockStatus = self:isBlockPageOpened(pageName, bShow)
end

function manager:getTpl()
  if table.isEmpty(self.guideTpl) then
    self.guideTpl = L_GameTpl:getGuideGroupTpl()
  end
  return self.guideTpl
end

function manager:setGuideStatus(guideType, isRunning)
  self._guideStatus[guideType] = isRunning
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("setGuideStatus:" .. tostring(isRunning), C_ELogModule.Guide)
  end
end

function manager:getAllGuideStatus()
  for _, v in pairs(self._guideStatus) do
    if v == true then
      return true
    end
  end
  return false
end

function manager:setGuideDebug(isDebugActive)
  if not isDebugActive and self:isGuideOnRunning(self.debugGuideId) then
    return
  end
  self.isDebugActive = isDebugActive
end

function manager:isOnDebugMode()
  return self.isDebugActive
end

function manager:forceEndGuide(guideId)
  self:endGuide(guideId)
end

function manager:clearAllControl()
  if self:getGuideInputPhase() then
    self:applyGuideInput(true)
    return
  end
  L_GuideManager:internalSendEvent(G_GuideClasses.GuideEvent.GuideControlMouse, {key = "guideClick", isShow = false})
  self:guideInputDisable(nil)
  self:setGuideScreenTouch(nil, true)
  L_UI:setTempTopGuideMask(false)
  self:setForceNotCastSkill(false)
  C_UIMgr.ResumePriorityQueue()
  self:changeTransferToFuncStatus(true)
  self:changeJumpToFuncStatus(true)
  self:clearWorldPause("clearAllControl")
end

function manager:getInputName(keyText)
  local guideIconTpl = L_GameTpl:getGuideIconTpl()
  local tpl = guideIconTpl:getTplByKeyCode(keyText)
  local keyShow = keyText
  if tpl ~= nil and not string.isEmpty(guideIconTpl:getDisName(tpl)) then
    keyShow = guideIconTpl:getDisName(tpl)
  elseif C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("guide input name cfg is not configured, check guideIconTpl, " .. tostring(keyText), C_ELogModule.Guide)
  end
  return keyShow
end

function manager:restartAllGuide()
  for _, guideId in ipairs(self.restartCache) do
    self:startGuide(guideId)
  end
  self.restartCache = {}
end

function manager:dispose()
  self._guideReconnectEpoch = (self._guideReconnectEpoch or 0) + 1
  self._guideFullReconnectInputPending = false
  self:disposeGuideInputSuspension()
  L_GuideManager:stopAllGuide(true)
  self:disableUpdate()
  self._bavTreeData = {}
  self._guideWorldPauseOwners = {}
  self._isGuideWorldPaused = false
  self._guideStatus = {}
  self._guideFinishedCallback = {}
  self._localGuideIdCache = {}
  self.restartCache = {}
  self.isNotForceCastSkill = false
  self.pageActivityNDaySignOpened = false
  self.jumpToFuncStatus = true
  self.transferToFuncStatus = true
  self.inSimpleReconnecting = false
  self.curCheckHeroPageModuleName = ""
  self.guideJsonConfigs = {}
  self.cacheJourneyTaskRewards = {}
  self.cacheJourneyTaskCompletes = {}
  self.cacheDungeonFirstWin = {}
  self._guideConditionValueCache = {}
  L_UI:removeListener(L_UI.pageEvent.showed, self.onUIShowed, self)
  L_UI:removeListener(L_UI.pageEvent.closed, self.onUIClosed, self)
  L_UI:removeListener(L_UI.pageEvent.preOpen, self.onUINetworkTipChanged, self)
  L_UI:removeListener(L_UI.pageEvent.opened, self.onUINetworkTipChanged, self)
  L_UI:removeListener(L_UI.pageEvent.hided, self.onUINetworkTipChanged, self)
  L_UI:removeListener(L_UI.pageEvent.reqClose, self.onUINetworkTipChanged, self)
  if self.inputActionHandle ~= nil then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.TriggerInputAction, self.inputActionHandle)
  end
  if self.guideHandle ~= nil then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.TriggerGuideById, self.guideHandle)
  end
  L_UI:removeListener(L_UI.pageEvent.opened, self.dealUIGuide, self)
  L_UI:removeListener(L_UI.pageEvent.firstOpen, self.dealUIGuideFirstOpen, self)
  C_IntegrateMgr.SystemUnlockModule:unListenCallFunc(self.systemUnlockHandleId)
  L_PlayerStore:unListenCallFunc(L_PlayerStore.event.playerLevelUp, self.onPlayerLevelUp, self)
  if self.onEvent_homeBuildSync ~= nil then
    C_HomeStoreEvent.instance:Cancel(C_EHomeStoreEvent.HomeBuildSync, self.onEvent_homeBuildSync)
  end
  if self.onEvent_homeLevelBaseSync ~= nil then
    C_HomeStoreEvent.instance:Cancel(C_EHomeStoreEvent.HomeLevelBaseSync, self.onEvent_homeLevelBaseSync)
  end
  if self.onEvent_homeBuildProductGuideSync ~= nil then
    C_HomeStoreEvent.instance:Cancel(C_EHomeStoreEvent.HomeBuildProductGuide, self.onEvent_homeBuildProductGuideSync)
  end
  if self.onEvent_journeyTaskReward ~= nil then
    AzurWorld.JourneyMgr:UnregisterEvent(C_EJourneyEvent.UpdateJourneyTaskRewarding, self.onEvent_journeyTaskReward)
  end
  if self.onEvent_journeyTaskComplete ~= nil then
    AzurWorld.JourneyMgr:UnregisterEvent(C_EJourneyEvent.UpdateJourneyTaskCompleted, self.onEvent_journeyTaskComplete)
  end
  L_TechnologyStore:unListenCallFunc(L_TechnologyStore.event.refresh, self.onTechnologyRefresh, self)
  if self.onEvent_OnSceneLoadStart ~= nil then
    C_WorldEvent.instance:Cancel(C_EWorldEvent.OnSceneLoadStart, self.onEvent_OnSceneLoadStart)
  end
  if self._ESyncFormationServerDataHandler ~= nil then
    AzurWorld.formationMgr:UnregisterEvent(C_EFormationEvent.ESyncFormationServerData, self._ESyncFormationServerDataHandler)
    self._ESyncFormationServerDataHandler = nil
  end
  if self.onEvent_FullReconnected ~= nil then
    L_Net:UnregisterGameConnectEvent(C_EGameConnectStatus.FullReconnected, self.onEvent_FullReconnected)
  end
  if self.onEvent_OnSimpleReconnected ~= nil then
    L_Net:UnregisterGameConnectEvent(C_EGameConnectStatus.SimpleReconnected, self.onEvent_OnSimpleReconnected)
  end
  if self.onEvent_OnReconnecting ~= nil then
    L_Net:UnregisterGameConnectEvent(C_EGameConnectStatus.Reconnecting, self.onEvent_OnReconnecting)
  end
  if self.onEvent_OnReconnectFailure ~= nil then
    L_Net:UnregisterGameConnectEvent(C_EGameConnectStatus.ReconnectFailure, self.onEvent_OnReconnectFailure)
  end
  if self.onEvent_OnInGame ~= nil then
    L_Net:UnregisterGameConnectEvent(C_EGameConnectStatus.InGame, self.onEvent_OnInGame)
  end
  if self._onEvent_storyStartHandle ~= nil then
    C_StoryEvent.instance:Cancel(C_EStoryEvent.StoryStart, self._onEvent_storyStartHandle)
  end
  if self._onEvent_storyEndHandle ~= nil then
    C_StoryEvent.instance:Cancel(C_EStoryEvent.StoryEnd, self._onEvent_storyEndHandle)
  end
  if self.onEvent_HeroAllDead ~= nil then
    AzurWorld.playerMgr:UnregisterEvent(C_EPlayerEvent.EFormationAllDead, self.onEvent_HeroAllDead)
  end
  if self._onCutWorldComplete ~= nil then
    C_GameFlow.flowEvent:Cancel(C_EGameFlowEvent.CutWorldComplete, self._onCutWorldComplete)
  end
  if self.onEvent_CollectionToolRefresh ~= nil then
    C_CollectionToolStoreEvent.instance:Cancel(C_ECollectionToolStoreEvent.CollectStatusChange, self.onEvent_CollectionToolRefresh)
  end
  if self.onEvent_DungeonFirstWin ~= nil then
    C_DungeonEntrustEvent.instance:Cancel(C_EDungeonEntrustEvents.DungeonFirstWin, self.onEvent_DungeonFirstWin)
  end
  if self.onTriggerGuideByParamsFromCSharpHandle ~= nil then
    C_GuideEvent.instance:Cancel(C_EGuideEvents.TriggerGuideByParamsFromCSharp, self.onTriggerGuideByParamsFromCSharpHandle)
  end
  if self.onPlayerToOutStuckHandle ~= nil then
    C_GuideEvent.instance:Cancel(C_EGuideEvents.PlayerToOutStuck, self.onPlayerToOutStuckHandle)
  end
  if self.onHeroAnimChangedEnterHandle ~= nil then
    C_GuideEvent.instance:Cancel(C_EGuideEvents.HeroAnimStateChangedEnter, self.onHeroAnimChangedEnterHandle)
  end
  if self.onOpenKiboArenaFilterHandle ~= nil then
    C_GuideEvent.instance:Cancel(C_EGuideEvents.OpenKiboArenaFilter, self.onOpenKiboArenaFilterHandle)
  end
  if self.onOpenDressUpObtainHandle ~= nil then
    C_GuideEvent.instance:Cancel(C_EGuideEvents.OpenDressUpObtain, self.onOpenDressUpObtainHandle)
  end
  if self.onObtainHomeDormSceneHandle ~= nil then
    C_GuideEvent.instance:Cancel(C_EGuideEvents.ObtainHomeDormScene, self.onObtainHomeDormSceneHandle)
  end
  L_HeroManager:removeListener(L_HeroManager.event.curModuleChanged, self.onHeroPageCurModuleChanged, self)
  L_ProductStore:unListenCallFunc(L_ProductStore.event.productFinishGuide, self.onProductFinishGuide, self)
  L_PetManager:removeListener(L_PetManager.event.petBoxHaveCanMutationPetGuide, self.onPetBoxHaveCanMutationPetGuide, self)
  AzurWorld.mountMgr:UnregisterEvent(C_EMountEvent.ESyncMountRouletteServerData, self.syncMountServDataHandle)
  L_ShopStore:unListenCallFunc(L_ShopStore.event.onOpenShopPage, self.onPageShopOpened, self)
  C_ExternalManager.RemoveEvent(C_EExternalEventType.SwitchPetPage, self.onSwitchPetPageHandle)
  if self.quickItemBarShowHandle ~= nil then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.QuickItemBarShow, self.quickItemBarShowHandle)
  end
  if AzurWorld.guideMgr ~= nil then
    AzurWorld.guideMgr:UnregisterEventListeners()
  end
  self.csConditionTypeSet = {}
end

function manager:startGuide(guideId, ignoreGuideClosed)
  if not self:checkCanRunGuide(guideId, ignoreGuideClosed) then
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("@guide startGuide blocked by checkCanRunGuide, guideId: " .. tostring(guideId), C_ELogModule.Guide)
    end
    self:setGuideDebug(false)
    return
  end
  local config = self:getTpl():getTplById(guideId)
  if not self:getTpl():getIsWorking(config) then
    self:setGuideDebug(false)
    return
  end
  if config then
    local isInBattle = C_BattleManager.IsInBattle(C_EntityManager.MainPlayer)
    if self:getTpl():getIsBattle(config) and not isInBattle then
      if C_MJLog.IsGuideInfoEnabled() then
        C_MJLog.LogInfo(string.format("id: %d仅在战斗中触发", guideId), C_ELogModule.Guide)
      end
      self:setGuideDebug(false)
      return
    end
    if self:getTpl():getIsNoBattle(config) and isInBattle then
      if C_MJLog.IsGuideInfoEnabled() then
        C_MJLog.LogInfo(string.format("id: %d仅在非战斗中触发", guideId), C_ELogModule.Guide)
      end
      self:setGuideDebug(false)
      return
    end
    local path = L_Config:getPathByHash(config.bavTreePath)
    if not string.isEmpty(path) then
      local jsonHandle = self.guideJsonConfigs[path]
      if jsonHandle == nil then
        jsonHandle = C_LuaUtility.LoadRawTextSync(path)
        self.guideJsonConfigs[path] = jsonHandle
      end
      if not string.isEmpty(jsonHandle) then
        local isReplacingGuide = self:dealPriority(guideId)
        if C_MJLog.IsGuideInfoEnabled() then
          C_MJLog.LogInfo("start guide guideId:" .. guideId, C_ELogModule.Guide)
        end
        L_UI:setGlobleMask("guide", false)
        local bevTree = L_BevTree:generateBevTree()
        bevTree:initialize(jsonHandle, {guideId = guideId})
        self:attachGuideInputTree(bevTree)
        bevTree.jsonPath = path
        guideTreeTaskWatch.setupForTree(bevTree)
        self._bavTreeData[guideId] = bevTree
        if table.count(self._bavTreeData) == 1 and not isReplacingGuide then
          self:OnGuideNumFromZeroToOne()
        end
        self:dealGuideInBattle(guideId)
      end
    end
  end
end

function manager:checkCanRunGuide(guideId, ignoreGuideClosed)
  if guideId == nil then
    return false
  end
  if self._bavTreeData[guideId] then
    return false
  end
  if not self:checkCommonCanRunGuide(ignoreGuideClosed, formationHpExemptGuideIds[guideId] == true) then
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("@guide blocked[" .. tostring(guideId) .. "]: common gate, guideActive=" .. tostring(self.guideActive) .. " storyPlaying=" .. tostring(AzurWorld.StoryMgr.IsPlaying), C_ELogModule.Guide)
    end
    return false
  end
  if self:checkGuideType(guideId) then
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("@guide blocked[" .. tostring(guideId) .. "]: same type running", C_ELogModule.Guide)
    end
    return false
  end
  if not self:triggerScene(guideId) then
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("@guide blocked[" .. tostring(guideId) .. "]: triggerScene", C_ELogModule.Guide)
    end
    return false
  end
  if not self:isPlayableSatisfy(guideId) then
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("@guide blocked[" .. tostring(guideId) .. "]: playable", C_ELogModule.Guide)
    end
    return false
  end
  self:updateBlockStatus()
  if self.blockStatus then
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("@guide blocked[" .. tostring(guideId) .. "]: blockStatus(黑名单界面)", C_ELogModule.Guide)
    end
    if L_LoadingManager:isLoading() then
      table.insert(self.behaviorWaitCache, {guideId = guideId})
    end
    return false
  end
  local tpl = guideGroupTpl:getTplById(guideId)
  if not self:isOnDebugMode() and L_GuideStore:isGuideComplete(guideId) and guideGroupTpl:getIsRepeat(tpl) == false then
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("@guide blocked[" .. tostring(guideId) .. "]: already completed", C_ELogModule.Guide)
    end
    if self._guideFinishedCallback[guideId] then
      self._guideFinishedCallback[guideId]()
    end
    self._guideFinishedCallback[guideId] = nil
    return false
  end
  return true
end

function manager:checkCommonCanRunGuide(ignoreGuideClosed, ignoreFormationHp)
  if ignoreFormationHp ~= true and self:checkFormationHp() then
    return false
  end
  if AzurWorld.StoryMgr.IsPlaying then
    return false
  end
  if C_CameraManager.IsCurrentCamera(C_ECameraType.UltimateSkill) then
    return false
  end
  if not self:canStartGuide() and not ignoreGuideClosed then
    return false
  end
  return true
end

function manager:checkPauseBehaviorTreeRunning()
  if AzurWorld.StoryMgr.IsPlaying then
    return true
  end
  if C_CameraManager.IsCurrentCamera(C_ECameraType.UltimateSkill) then
    return true
  end
  return false
end

function manager:checkFormationHp()
  if C_KiBoDuelLuaWrapper:IsInKiBoDuel() then
    return false
  end
  local heroDic = L_PlayerManager:getAllHeroCsEntity()
  for i, v in pairs(heroDic) do
    if not C_EntityManager.IsEntityDead(v.data.entityId) and v.data.aliveProperty.hp > 0 then
      return false
    end
  end
  return true
end

function manager:checkGuideType(guideId)
  local tpl = guideGroupTpl:getTplById(guideId)
  local guideType = guideGroupTpl:getGuideType(tpl)
  local curPriority = guideGroupTpl:getGuidePriority(tpl)
  for runningGuideId, _ in pairs(self._bavTreeData) do
    local runningTpl = guideGroupTpl:getTplById(runningGuideId)
    local runningGuideType = guideGroupTpl:getGuideType(runningTpl)
    if runningGuideType == guideType then
      local canBeInterrupted = guideGroupTpl:getIsBreak(runningTpl)
      local runningPriority = guideGroupTpl:getGuidePriority(runningTpl)
      if not canBeInterrupted and curPriority <= runningPriority then
        return true
      end
    end
  end
  return false
end

function manager:dealPriority(guideId)
  local tpl = guideGroupTpl:getTplById(guideId)
  local guideType = guideGroupTpl:getGuideType(tpl)
  local curPriority = guideGroupTpl:getGuidePriority(tpl)
  local interruptedGuideIds = {}
  local runningGuideCount = table.count(self._bavTreeData)
  for runningGuideId, _ in pairs(self._bavTreeData) do
    local runningTpl = guideGroupTpl:getTplById(runningGuideId)
    local runningGuideType = guideGroupTpl:getGuideType(runningTpl)
    if runningGuideType == guideType then
      local canBeInterrupted = guideGroupTpl:getIsBreak(runningTpl)
      local runningPriority = guideGroupTpl:getGuidePriority(runningTpl)
      if canBeInterrupted or curPriority > runningPriority then
        table.insert(interruptedGuideIds, runningGuideId)
      end
    end
  end
  table.sort(interruptedGuideIds)
  local isReplacingGuide = 0 < #interruptedGuideIds and #interruptedGuideIds == runningGuideCount
  for _, interruptedGuideId in ipairs(interruptedGuideIds) do
    L_GuideStore:updateGuideData(interruptedGuideId, 0)
    self:endGuideTree(interruptedGuideId, true, isReplacingGuide)
    self:saveInterruptedGuide(interruptedGuideId)
  end
  return isReplacingGuide
end

function manager:saveInterruptedGuide(guideId)
  L_GuideStore:req_updateGuideData(guideId, 0, function(success)
    if success then
      self:saveMutualGuides(guideId)
      if C_MJLog.IsGuideInfoEnabled() then
        C_MJLog.LogInfo(string.format("[GuideInterrupt] save success guideId=%s step=0", tostring(guideId)), C_ELogModule.Guide)
      end
    else
      C_MJLog.LogError(string.format("[GuideInterrupt] save failed guideId=%s step=0", tostring(guideId)), C_ELogModule.Guide)
    end
  end)
end

function manager:dealGuideInBattle(guideId)
  local isInBattle = C_BattleManager.IsInBattle(C_EntityManager.MainPlayer)
  local tpl = guideGroupTpl:getTplById(guideId)
  local isBattleGuide = tpl and guideGroupTpl:getIsBattleGuide(tpl) ~= 0
  self:setWorldPause(isInBattle and isBattleGuide, guideId)
end

function manager:isBlockPageOpened(pName, bShow)
  for _, pageName in pairs(self.guideBlockUis) do
    local page = L_UI:getPage(pageName)
    if pageName == pName and bShow then
      return true
    end
    if page then
      return true
    end
  end
  return false
end

function manager:enableUpdate()
  C_UpdateSource.AddUpdateEventHandler(self._updateHandler, "guideManager.update")
end

function manager:disableUpdate()
  C_UpdateSource.RemoveUpdateEventHandler(self._updateHandler)
end

function manager:update()
  self:tryResumeFullReconnectInput()
  self:updateGuideInput()
  if not string.isEmpty(self.curCheckHeroPageModuleName) then
    local param = {
      guideParams = {
        {
          type = L_Const.triggerGuideType.heroPageCurModuleChanged,
          param = self.curCheckHeroPageModuleName
        }
      }
    }
    self:tryTriggerGuideByParams(param)
    self.curCheckHeroPageModuleName = ""
  end
  if self:checkPauseBehaviorTreeRunning() then
    return
  end
  if not self:isOnDebugMode() then
    self:delayTriggerGuide()
  end
  self:checkWaitCache()
  local timeScale = C_Time.deltaTime
  for _, tree in pairs(self._bavTreeData) do
    if tree then
      tree:onUpdate(timeScale)
      if tree.isFinish then
        self:endGuideInputPhase(tree)
      end
      guideTreeTaskWatch.afterGuideTreeTick(tree)
    end
  end
  if table.count(self._bavTreeData) > 0 then
    if not L_UI:checkPageOpen("pageGuideSkip") then
      L_UI:open("pageGuideSkip")
    else
      self:internalSendEvent(G_GuideClasses.GuideEvent.GuideRefresh)
    end
  elseif L_UI:checkPageOpen("pageGuideSkip") then
    L_UI:close("pageGuideSkip")
  end
  if self.checkRangeCount < self.checkRangeInterval then
    self.checkRangeCount = self.checkRangeCount + 1
  else
    self.checkRangeCount = 0
    self.isCloseToSpecial = self:checkRangeEntities()
  end
end

function manager:delayTriggerGuide()
  if not self.triggerGuideDirtySign or #self.restartCache > 0 then
    return
  end
  CS.UnityEngine.Profiling.Profiler.BeginSample("guide triggerGuideByParams check")
  local canRunGuide = self:checkCommonCanRunGuide(nil, true)
  local guideIdFilter
  if canRunGuide and self:checkFormationHp() then
    guideIdFilter = formationHpExemptGuideIds
  end
  CS.UnityEngine.Profiling.Profiler.EndSample()
  if canRunGuide then
    local pending = self.tempParseParmas
    if not pending then
      self:triggerGuideByParams(nil, guideIdFilter)
    else
      local mergedGuideParams = {}
      local paramMap = pending.paramMap or {}
      for typeKey, paramSet in pairs(paramMap) do
        for paramKey, _ in pairs(paramSet) do
          table.insert(mergedGuideParams, {type = typeKey, param = paramKey})
        end
      end
      if 0 < #mergedGuideParams then
        self:triggerGuideByParams({guideParams = mergedGuideParams}, guideIdFilter)
      elseif pending.hasGlobal then
        self:triggerGuideByParams(nil, guideIdFilter)
      else
        self:triggerGuideByParams(nil, guideIdFilter)
      end
    end
  end
  self.tempParseParmas = nil
  self.triggerGuideDirtySign = false
end

function manager:checkWaitCache()
  if not self.blockStatus and #self.behaviorWaitCache > 0 then
    for _, treeData in ipairs(self.behaviorWaitCache) do
      if self._bavTreeData[treeData.guideId] then
        printf(treeData.guideId .. " 已经加载过了")
      else
        self:startGuide(treeData.guideId)
      end
    end
    self.behaviorWaitCache = {}
  end
end

function manager:internalSendEvent(eventName, ...)
  if eventName == G_GuideClasses.GuideEvent.GuideControlMouse then
    local data = (...)
    local phase = self:getGuideInputPhase()
    if data and data.guideInputToken and not self:isGuideInputNodeLive(data.guideInputToken) then
      return
    end
    if data and data.key == "guideClick" then
      self:rememberGuideLegacyMouseRequest(data)
    end
    if phase then
      self:updateGuideInputMouse()
      return
    end
    if data and data.key == "guideClick" then
      local resolved = {}
      for key, value in pairs(data) do
        resolved[key] = value
      end
      if self:isGuideInputSuspended() then
        resolved.isShow = self._guideInputSuspended and self._guideInputHasFocus ~= false
      else
        resolved.isShow = self:resolveGuideLegacyMouse()
      end
      self._guideInputMouseShown = resolved.isShow
      self._event:send(eventName, resolved)
      return
    end
  end
  self._event:send(eventName, ...)
end

function manager:addListener(eventName, func, register, obj, priority)
  self._event:register(eventName, func, register, obj, priority)
end

function manager:removeListener(eventName, func)
  self._event:unRegister(eventName, func)
end

function manager:endGuideTree(guideId, isSkipTrigger, isReplacingGuide)
  local preGuideData = self._bavTreeData[guideId]
  if preGuideData then
    self:detachGuideInputTree(preGuideData)
    guideTreeTaskWatch.teardownForTree(preGuideData)
    self._bavTreeData[guideId] = nil
    preGuideData:onDestroy()
    if table.count(self._bavTreeData) == 0 and not isReplacingGuide then
      self:OnGuideNumFromOneToZero()
    end
    if self._guideFinishedCallback[guideId] then
      self._guideFinishedCallback[guideId]()
    end
    self._guideFinishedCallback[guideId] = nil
    self._localGuideIdCache[guideId] = true
    self:setGuideNavigationGo(nil)
    self:onEndSendEvent(guideId)
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("结束了了行为树：" .. tostring(guideId), C_ELogModule.Guide)
    end
    if guideId == 20007 then
      C_InputManager.SetCameraFollowMouse(false)
    end
    if not isSkipTrigger then
      if not self.isDebugActive then
        self:tryTriggerGuideByParams()
      end
      self:setGuideDebug(false)
    end
  end
  if guideId ~= nil then
    self:setWorldPause(false, guideId)
  end
end

function manager:isLocalGuideCompleted(guideId)
  return self._localGuideIdCache[guideId] == true
end

function manager:endGuide(guideId, isSkipTrigger)
  self:endGuideTree(guideId, isSkipTrigger)
  if guideId == nil then
    self:clearWorldPause("endGuideWithoutId")
  end
end

function manager:onEndSendEvent(guideId)
  self:internalSendEvent(G_GuideClasses.GuideEvent.GuideEnd, guideId)
  local args = CS.Lens.Gameplay.Modules.BigWorld.CommonIntDriveArgs()
  args.intVal = guideId
  C_DriveManager.DispatchDrive(C_EExternalDrive.DoGuideEnd, args)
end

function manager:isBattleGuideRunning()
  local tpl
  for guideId, tree in pairs(self._bavTreeData) do
    tpl = guideGroupTpl:getTplById(guideId)
    local isBattleGuide = guideGroupTpl:getIsBattleGuide(tpl)
    if isBattleGuide ~= 0 then
      return true
    end
  end
  return false
end

function manager:isGuideOnRunning(guideId)
  if guideId then
    return self._bavTreeData[guideId] ~= nil
  end
  return table.count(self._bavTreeData) > 0
end

function manager:getCurrentGuide()
  local res = {}
  for _, tree in pairs(self._bavTreeData) do
    table.insert(res, tree)
  end
  return res
end

function manager:saveStepId(guideId, step, isSkipTrigger)
  L_GuideStore:req_updateGuideData(guideId, step, function(success)
    if success then
      if step == 0 then
        self:saveMutualGuides(guideId)
        self:endGuide(guideId, isSkipTrigger)
      end
      if C_MJLog.IsGuideInfoEnabled() then
        C_MJLog.LogInfo(tostring(guideId) .. " 保存了步骤id:" .. step, C_ELogModule.Guide)
      end
    end
  end)
end

function manager:saveMutualGuides(id)
  local groupTpl = guideGroupTpl:getTplById(id)
  if groupTpl then
    local mutualIds = guideGroupTpl:getMutualExclusion(groupTpl)
    if #mutualIds == 0 then
      return
    end
    for k, mutualId in ipairs(mutualIds) do
      if not L_GuideStore:isGuideComplete(mutualId, true) then
        local ids = {}
        local tpls = guideTpl:getGroup(mutualId)
        for _, tpl in ipairs(tpls) do
          table.insert(ids, guideTpl:getId(tpl))
        end
        table.insert(ids, 0)
        Timer.once(0.5 * k, function()
          self:saveMutualSteps(mutualId, ids)
        end, self)
      end
    end
  end
end

function manager:saveMutualSteps(guideId, steps)
  if #steps == 0 then
    return
  end
  local step = steps[1]
  table.remove(steps, 1)
  L_GuideStore:req_updateGuideData(guideId, step, function(success)
    if success then
      self:saveMutualSteps(guideId, steps)
      if C_MJLog.IsGuideInfoEnabled() then
        C_MJLog.LogInfo("互斥引导 " .. tostring(guideId) .. " 保存了步骤id:" .. step, C_ELogModule.Guide)
      end
    end
  end)
end

function manager:getGuideBevData()
  return self._bavTreeData
end

function manager:getRunningGuideIds()
  local res = {}
  for k, _ in pairs(self._bavTreeData) do
    table.insert(res, k)
  end
  return res
end

function manager:getIsDetectSkill()
  return self.isDetectSkill
end

function manager:setIsDetectSkill(isDetect)
  self.isDetectSkill = isDetect
end

function manager:clear()
  self.guideActive = false
end

function manager:setForceNotCastSkill(isActive)
  self.isNotForceCastSkill = isActive
end

function manager:OnGuideNumFromZeroToOne()
  self:changeJumpToFuncStatus(false)
  self:changeTransferToFuncStatus(false)
  C_UIMgr.PausePriorityQueue()
end

function manager:OnGuideNumFromOneToZero()
  self:changeJumpToFuncStatus(true)
  self:changeTransferToFuncStatus(true)
  C_UIMgr.ResumePriorityQueue()
end

function manager:changeJumpToFuncStatus(status)
  if self.jumpToFuncStatus == status then
    return
  end
  self.jumpToFuncStatus = status
  L_JumpMgr:lockJump(not self.jumpToFuncStatus, "notice_guide_ban_jump")
end

function manager:changeTransferToFuncStatus(status)
  if self.transferToFuncStatus == status then
    return
  end
  self.transferToFuncStatus = status
end

function manager:checkIsDisableMapTransfer()
  if self.transferToFuncStatus == false then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("notice_guide_ban_transmit"))
    return true
  end
  return false
end

function manager:getIsNotForceCastSkill()
  return self.isNotForceCastSkill
end

local function createGuideNoParamPerfContext(detail)
  local perf = {
    detail = detail == true,
    counters = {},
    rows = {},
    rowsByKind = {},
    stack = {},
    tokens = {}
  }
  for i = 1, 16 do
    perf.tokens[i] = {}
  end
  
  function perf:getRow(kind, id)
    local byId = self.rowsByKind[kind]
    if not byId then
      byId = {}
      self.rowsByKind[kind] = byId
    end
    local key = id == nil and "__all" or id
    local row = byId[key]
    if not row then
      row = {
        kind = kind,
        id = id,
        calls = 0,
        totalMs = 0,
        maxMs = 0,
        evaluations = 0,
        trueResults = 0,
        falseResults = 0,
        nilResults = 0,
        missing = 0
      }
      row.marker = kind == "Total" and "GuidePerf.NoParamScan.AllIncomplete" or "GuidePerf." .. kind .. (id ~= nil and "." .. tostring(id) or "")
      byId[key] = row
      table.insert(self.rows, row)
    end
    return row
  end
  
  function perf:count(key, amount)
    self.counters[key] = (self.counters[key] or 0) + (amount or 1)
  end
  
  function perf:begin(kind, id)
    local row = self:getRow(kind, id)
    local depth = #self.stack + 1
    local token = self.tokens[depth] or {}
    self.tokens[depth] = token
    token.row = row
    token.legacy = false
    CS.UnityEngine.Profiling.Profiler.BeginSample(row.marker)
    token.started = self.clock.Elapsed.TotalMilliseconds
    self.stack[depth] = token
    row.calls = row.calls + 1
    return token
  end
  
  function perf:finish(token)
    if not token or self.stack[#self.stack] ~= token then
      error("GuidePerf sample order mismatch")
    end
    local elapsed = self.clock.Elapsed.TotalMilliseconds - token.started
    local row = token.row
    row.totalMs = row.totalMs + elapsed
    row.maxMs = math.max(row.maxMs, elapsed)
    self.stack[#self.stack] = nil
    CS.UnityEngine.Profiling.Profiler.EndSample()
  end
  
  function perf:trackSample()
    local depth = #self.stack + 1
    local token = self.tokens[depth] or {}
    self.tokens[depth] = token
    token.row = nil
    token.legacy = true
    self.stack[depth] = token
  end
  
  function perf:untrackSample()
    if not self.stack[#self.stack] or not self.stack[#self.stack].legacy then
      error("GuidePerf legacy sample order mismatch")
    end
    self.stack[#self.stack] = nil
  end
  
  function perf:selectionFinished()
    if self.selectionToken then
      self:finish(self.selectionToken)
      self.selectionToken = nil
      self.selectionComplete = true
    end
  end
  
  function perf:closeSamples()
    while #self.stack > 0 do
      self.stack[#self.stack] = nil
      CS.UnityEngine.Profiling.Profiler.EndSample()
    end
    self.clock:Stop()
  end
  
  function perf:conditionEvaluated(id, conditionType)
    local row = self:getRow("Condition", id)
    if row.evaluations == 0 then
      self:count("uniqueEvaluatedConditions")
    end
    row.evaluations = row.evaluations + 1
    row.conditionType = conditionType
    self:count("actualEvaluations")
  end
  
  function perf:conditionResult(id, value)
    local row = self:getRow("Condition", id)
    if value == true then
      row.trueResults = row.trueResults + 1
    elseif value == false then
      row.falseResults = row.falseResults + 1
    else
      row.nilResults = row.nilResults + 1
    end
  end
  
  function perf:bridgeResult(value)
    self:count("csReturn" .. tostring(value))
  end
  
  function perf:missingCondition(id)
    self:getRow("Condition", id).missing = self:getRow("Condition", id).missing + 1
    self:count("missingConditions")
  end
  
  for _, kind in ipairs({
    "Total",
    "Selection",
    "GroupScan",
    "Sort",
    "CSBridge",
    "SummaryLog"
  }) do
    perf:getRow(kind)
  end
  if perf.detail then
    for _, group in pairs(guideGroupTpl:getData()) do
      perf:getRow("Group", guideGroupTpl:getId(group))
    end
    local conditionTpl = L_GameTpl:getGuideConditionTpl()
    for _, condition in pairs(conditionTpl.data) do
      local row = perf:getRow("Condition", conditionTpl:getId(condition))
      row.conditionType = conditionTpl:getType(condition)
      perf:getRow("ConfigConvert", conditionTpl:getParamType(condition))
    end
  end
  perf.clock = C_Stopwatch.StartNew()
  return perf
end

local function guidePerfCsvCell(value)
  return "\"" .. tostring(value == nil and "" or value):gsub("\"", "\"\"") .. "\""
end

local function guidePerfCacheEntries(cache)
  local count = 0
  if type(cache) == "table" then
    for _ in pairs(cache) do
      count = count + 1
    end
  end
  return count
end

local function reportGuideNoParamPerf(perf, ids, runNumber)
  local mode = perf.detail and "detail" or "total"
  local total = perf:getRow("Total").totalMs
  local selection = perf:getRow("Selection").totalMs
  local actual = perf.counters.actualEvaluations or 0
  local unique = perf.counters.uniqueEvaluatedConditions or 0
  local repeated = math.max(0, actual - unique)
  local output = {}
  
  local function csv(...)
    local cells = {}
    for i = 1, select("#", ...) do
      cells[i] = guidePerfCsvCell(select(i, ...))
    end
    table.insert(output, table.concat(cells, ","))
  end
  
  csv("section", "key", "id", "condition_type", "calls", "total_ms_inclusive", "max_ms", "evaluations", "true", "false", "nil", "missing", "value")
  
  local function meta(key, value)
    csv("metadata", key, "", "", "", "", "", "", "", "", "", "", value)
  end
  
  meta("client_branch", "1.0")
  meta("mode", mode)
  meta("run_number", runNumber)
  meta("completed_guides", 0)
  meta("scan_count", 1)
  meta("current_module", L_WorldManager:getCurModule())
  meta("current_stack_page", L_UI:currentPage(L_UI.groupKeys.stack))
  meta("guide_info_log_enabled", C_MJLog.IsGuideInfoEnabled())
  meta("config_cache_present", perf.configCachePresent)
  meta("config_cache_entries_before", perf.configCacheEntriesBefore)
  meta("config_cache_entries_after", perf.configCacheEntriesAfter)
  meta("config_cache_start_state", not perf.configCachePresent and "absent" or perf.configCacheEntriesBefore == 0 and "empty" or "populated")
  meta("selected_count", #ids)
  meta("selected_ids", table.concat(ids, "|"))
  meta("selection_ms", string.format("%.6f", selection))
  meta("parse_return_ms_including_existing_log", string.format("%.6f", total))
  meta("nested_times_are_not_additive", true)
  meta("detail_includes_instrumentation_overhead", perf.detail)
  meta("event_condition_evaluations", 0)
  meta("event_parameter_conversions", 0)
  meta("tree_start_update_and_watch", "not_executed")
  if perf.detail then
    perf.counters.repeatedEvaluations = repeated
    local counterKeys = {
      "groupsVisited",
      "groupsAutomatic",
      "groupsChecked",
      "groupsMatched",
      "conditionVisits",
      "actualEvaluations",
      "uniqueEvaluatedConditions",
      "repeatedEvaluations",
      "missingConditions",
      "csBridgeCalls",
      "csReturn0",
      "csReturn1",
      "csReturn2",
      "configConvertCalls",
      "resultCacheTrueHits",
      "resultCacheFalseHits",
      "configParamCacheHits",
      "configParamCacheMisses"
    }
    local knownKeys = {}
    for _, key in ipairs(counterKeys) do
      knownKeys[key] = true
    end
    for key in pairs(perf.counters) do
      if not knownKeys[key] then
        table.insert(counterKeys, key)
      end
    end
    table.sort(counterKeys)
    for _, key in ipairs(counterKeys) do
      csv("counter", key, "", "", "", "", "", "", "", "", "", "", perf.counters[key] or 0)
    end
    meta("repeated_evaluation_ratio", 0 < actual and string.format("%.6f", repeated / actual) or "0")
  end
  table.sort(perf.rows, function(a, b)
    if a.kind ~= b.kind then
      return a.kind < b.kind
    end
    return tostring(a.id or "") < tostring(b.id or "")
  end)
  for _, row in ipairs(perf.rows) do
    if 0 < row.calls then
      csv("sample", row.kind, row.id or "", row.conditionType or "", row.calls, string.format("%.6f", row.totalMs), string.format("%.6f", row.maxMs), row.evaluations, row.trueResults, row.falseResults, row.nilResults, row.missing, "")
    end
  end
  local summary = string.format("[GuidePerf] mode=%s run=%d completed=0 scans=1 selection=%.6fms parseReturn=%.6fms selected=%d ids=%s", mode, runNumber, selection, total, #ids, table.concat(ids, ","))
  if perf.detail then
    summary = summary .. string.format(" evaluations=%d unique=%d repeated=%d bridgeCalls=%d conversions=%d", actual, unique, repeated, perf.counters.csBridgeCalls or 0, perf.counters.configConvertCalls or 0)
    summary = summary .. string.format(" resultCacheHits(true/false)=%d/%d configCacheHits=%d configCacheMisses=%d", perf.counters.resultCacheTrueHits or 0, perf.counters.resultCacheFalseHits or 0, perf.counters.configParamCacheHits or 0, perf.counters.configParamCacheMisses or 0)
    for _, kind in ipairs({"Group", "Condition"}) do
      local hot = {}
      for _, row in ipairs(perf.rows) do
        if row.kind == kind and 0 < row.calls then
          table.insert(hot, row)
        end
      end
      table.sort(hot, function(a, b)
        if a.totalMs ~= b.totalMs then
          return a.totalMs > b.totalMs
        end
        return a.id < b.id
      end)
      for i = 1, math.min(10, #hot) do
        local row = hot[i]
        summary = summary .. string.format([[

[GuidePerf] top%s[%d] id=%s type=%s calls=%d evaluations=%d total=%.6fms max=%.6fms true=%d false=%d]], kind, i, tostring(row.id), tostring(row.conditionType or ""), row.calls, row.evaluations, row.totalMs, row.maxMs, row.trueResults, row.falseResults)
      end
    end
  end
  local ok, pathOrError = pcall(function()
    local folder = CS.UnityEngine.Application.persistentDataPath .. "/GuidePerf"
    CS.System.IO.Directory.CreateDirectory(folder)
    local stamp = CS.System.DateTime.Now:ToString("yyyyMMdd_HHmmss_fff")
    local path = folder .. "/guide_no_param_" .. stamp .. "_" .. mode .. "_" .. tostring(runNumber) .. ".csv"
    CS.System.IO.File.WriteAllText(path, table.concat(output, "\r\n") .. "\r\n")
    return path
  end)
  CS.UnityEngine.Debug.Log(summary .. (ok and [[

[GuidePerf] CSV=]] .. pathOrError or [[

[GuidePerf] CSV export failed: ]] .. tostring(pathOrError)))
  return {
    mode = mode,
    selectionMs = selection,
    totalMs = total,
    ids = ids,
    counters = perf.counters,
    rows = perf.rows,
    csvPath = ok and pathOrError or nil
  }
end

function manager:debugGuideNoParamPerf(detail)
  if self._guidePerfContext then
    CS.UnityEngine.Debug.LogWarning("[GuidePerf] A scan is already being measured.")
    return
  end
  if not L_PlayerStore:isPlayerLogin() or L_LoadingManager:isLoading() then
    CS.UnityEngine.Debug.LogWarning("[GuidePerf] Enter the game and wait for loading to finish before testing.")
    return
  end
  local perf = createGuideNoParamPerfContext(detail)
  perf.configCachePresent = type(self._guideConditionValueCache) == "table"
  perf.configCacheEntriesBefore = guidePerfCacheEntries(self._guideConditionValueCache)
  local data = L_GuideStore.data
  local guideDataMap, mutualCompleteMap = data.guideDataMap, data.mutualCompleteMap
  data.guideDataMap, data.mutualCompleteMap = {}, {}
  self._guidePerfContext = perf
  local ok, idsOrError = xpcall(function()
    local totalToken = perf:begin("Total")
    perf.selectionToken = perf:begin("Selection")
    local ids = self:parseGuideParams({})
    if perf.selectionComplete and type(ids) == "table" then
      perf:finish(totalToken)
    end
    return ids
  end, debug.traceback)
  data.guideDataMap, data.mutualCompleteMap = guideDataMap, mutualCompleteMap
  self._guidePerfContext = nil
  if ok and perf.selectionComplete and type(idsOrError) == "table" then
    perf.clock:Stop()
    perf.configCacheEntriesAfter = guidePerfCacheEntries(self._guideConditionValueCache)
    self._guidePerfRunNumber = (self._guidePerfRunNumber or 0) + 1
    self._guidePerfLastResult = reportGuideNoParamPerf(perf, idsOrError, self._guidePerfRunNumber)
    return self._guidePerfLastResult
  end
  perf:closeSamples()
  CS.UnityEngine.Debug.LogError("[GuidePerf] No valid measurement was recorded: " .. tostring(idsOrError))
end

function manager:debugGuideCondition(conditionId, param)
  local params = {
    guideParams = {
      {type = conditionId, param = param}
    }
  }
  local guidGroupIds = self:parseGuideParams(params)
  if not guidGroupIds then
    return
  end
  for _, groupId in ipairs(guidGroupIds) do
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("@guide 筛选出的引导组：" .. tostring(groupId), C_ELogModule.Guide)
    end
  end
end

function manager:resetLocalGuide(guideId)
  if type(guideId) ~= "number" or guideId <= 0 or guideId % 1 ~= 0 then
    return false, "请输入有效的 guide_group ID"
  end
  if not L_PlayerStore:isPlayerLogin() or L_LoadingManager:isLoading() then
    return false, "请进入游戏并等待加载完成后再重置引导"
  end
  if not L_GuideStore.data.setHasInitSync then
    return false, "引导数据尚未同步完成，请稍后重试"
  end
  if not guideGroupTpl:getTplById(guideId) then
    return false, "guide_group 中不存在 ID: " .. tostring(guideId)
  end
  if self:isOnDebugMode() then
    return false, "请结束当前引导调试后再重置本地完成状态"
  end
  if self:isGuideOnRunning(guideId) then
    return false, "该引导正在运行，请结束后再重置"
  end
  self._localGuideIdCache[guideId] = nil
  self.isRangeGuidesComplete = false
  L_GuideStore:resetLocalGuideData(guideId)
  self:tryTriggerGuideByParams()
  return true, string.format("引导 %d 的本地完成记录已清除，满足正常条件后可再次触发", guideId)
end

function manager:debugGuide(guideId)
  if guideId == nil then
    return
  end
  self.debugGuideId = guideId
  self:setGuideDebug(true)
  self:testGuide(guideId)
end

function manager:debugCSGuide(guideId, guideType, guideParams)
  local dataWrap = {}
  if guideId ~= 0 then
    dataWrap = {guideId = guideId}
  else
    dataWrap = {
      guideParams = {
        {type = guideType, param = guideParams}
      }
    }
  end
  self:startGuideHandle(dataWrap)
end

function manager:testGuide(guideId)
  local isGuideContitionSatisfy = false
  local isGuideNeedCb = false
  isGuideContitionSatisfy, isGuideNeedCb = self:checkConditionsByGuideId(guideId)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("@guide Check if the guiding configuration conditions are met.：" .. tostring(isGuideContitionSatisfy), C_ELogModule.Guide)
  end
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("@guide Whether the conditions for guiding code handwriting are met.：" .. tostring(self:checkCanRunGuide(guideId)), C_ELogModule.Guide)
  end
  local config = self:getTpl():getTplById(guideId)
  if config then
    local path = L_Config:getPathByHash(config.bavTreePath)
    if not string.isEmpty(path) then
      local jsonHandle = C_LuaUtility.LoadRawTextSync(path)
      if not string.isEmpty(jsonHandle) then
        if C_MJLog.IsGuideInfoEnabled() then
          C_MJLog.LogInfo("开始引导 guideId:" .. guideId)
        end
        local bevTree = L_BevTree:generateBevTree()
        bevTree:initialize(jsonHandle, {guideId = guideId})
        self:attachGuideInputTree(bevTree)
        bevTree.jsonPath = path
        guideTreeTaskWatch.setupForTree(bevTree)
        self._bavTreeData[guideId] = bevTree
        if table.count(self._bavTreeData) == 1 then
          self:OnGuideNumFromZeroToOne()
        end
        self:dealGuideInBattle(guideId)
      end
    end
  elseif C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("@guide No configuration file was found.", C_ELogModule.Guide)
  end
end

function manager:canStartGuide()
  return self.guideActive
end

function manager:setGmGuideState(state)
  self._tempGuideState = state
end

function manager:getGmGuideState()
  return self._tempGuideState
end

function manager:setGuideActive(isActive)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("@guide setGuideActive called: " .. tostring(isActive) .. " guideActive=" .. tostring(self.guideActive), C_ELogModule.Guide)
  end
  
  local function rspCb()
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("@guide setGuideActive rspCb fired", C_ELogModule.Guide)
    end
    L_PlayerStore:getPlayerBaseInfo().skip_guide = isActive and 0 or 1
    self.guideActive = isActive
    if C_MJLog.IsGuideInfoEnabled() then
      C_MJLog.LogInfo("guide 引导状态修改" .. tostring(self.guideActive), C_ELogModule.Guide)
    end
    if isActive then
      L_GuideManager:startAllGuide()
    else
      L_GuideManager:stopAllGuide()
    end
  end
  
  L_PlayerStore:req_skipGuide(isActive and 0 or 1, rspCb)
end

function manager:startAllGuide()
  local active = L_PlayerStore:getPlayerBaseInfo().skip_guide
  self.guideActive = active == nil or tonumber(active) == 0
end

function manager:stopAllGuide(isClearAll)
  if C_MJLog.IsGuideInfoEnabled() then
    C_MJLog.LogInfo("stop all guide" .. tostring(isClearAll), C_ELogModule.Guide)
  end
  local bavTreeData = self._bavTreeData
  self._bavTreeData = {}
  for guideId, tree in pairs(bavTreeData) do
    if tree then
      self:detachGuideInputTree(tree)
      guideTreeTaskWatch.teardownForTree(tree)
      tree:onReset()
    end
    if guideId == 30015 then
      self:saveStepId(30015, 0)
    end
    if not isClearAll and guideId ~= 30015 then
      table.insert(self.restartCache, guideId)
    end
  end
  self:clearAllControl()
  self._guideStatus = {}
  self.isDetectSkill = false
  self.isNotForceCastSkill = false
  self.checkRangeCount = 0
end

return manager
