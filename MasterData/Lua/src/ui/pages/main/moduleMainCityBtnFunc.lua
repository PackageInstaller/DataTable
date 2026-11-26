local this = class("moduleMainCityBtnFunc", G_UIModuleBase)
local _systemUnlockTpl = L_GameTpl:getSystemUnlockTpl()
local _enemyTpl = L_GameTpl:getEnemyTpl()
local C_MainEntryIconManager = CS.Lens.Gameplay.UI.MainEntryIconManager
local ANIM_IN = "anim_modulemaincitybtnfunc_in"
local ANIM_OUT = "anim_modulemaincitybtnfunc_out"
local entryIconBindMap = {
  [L_SystemConst.enum.journeyTask] = "icon_journey"
}

function this.bind()
  return {
    go_btnExitDungeon = false,
    go_btnOpenMenu = true,
    go_btnControllerRoulette = false,
    go_home = true,
    go_exitHome = false,
    go_exitHomeDorm = false,
    go_topRight = true,
    go_topLeft = true,
    icon_journey = ""
  }
end

function this.methods()
  return {
    onClick_gameAct = function(self)
      L_SystemBreakManager:jumpTo(L_SystemConst.enum.gameAct)
    end,
    onClick_activity = function(self)
      L_SystemBreakManager:jumpTo(L_SystemConst.enum.activation)
    end,
    onClick_gacha = function(self)
      L_SystemBreakManager:jumpTo(L_SystemConst.enum.gacha)
    end,
    onClick_hero = function(self)
      L_SystemBreakManager:jumpTo(L_SystemConst.enum.hero)
    end,
    onClick_pet = function(self)
      L_SystemBreakManager:jumpTo(L_SystemConst.enum.pet)
    end,
    onClick_btnHome = function(self)
      C_HomeUtil.SwitchInOutHome()
    end,
    onClick_btnExitHome = function()
      C_HomeUtil.SwitchInOutHome()
    end,
    onClick_btnExitDorm = function()
      C_HomeUtil.SwitchInOutHome()
    end,
    onClick_noviceTask = function(self)
      L_UI:open("pageStarJourney")
    end,
    onClick_menu = function(self)
      L_SystemBreakManager:jumpTo(L_SystemConst.enum.mainMenu)
    end,
    onClick_exitDungeon = function(self)
      if L_WorldManager:getCurModule() == L_Const.worldModule.rogue then
        L_UI:open("pageRogueMap")
      else
        AzurWorld.DungeonMgr:ExitDungeon(true)
      end
    end,
    onClick_tutorial = function(self)
      L_UI:open("pageTutorial")
    end,
    onClick_task = function(self)
      L_SystemBreakManager:jumpTo(L_SystemConst.enum.task)
    end,
    onClick_battlePass = function(self)
      if not C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.battlePass) then
        return
      end
      L_UI:open("pageBattlePassMain")
    end,
    onClick_entrustTask = function(self)
      L_UI:open("pageDungeonEntrustEntrance")
    end,
    onClick_mall = function(self)
      if not C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.MallControlSwitch) then
        return
      end
      L_UI:open("PageShopUI")
    end
  }
end

function this:created(...)
  self.lockedSystem = self.lockedSystem or {
    [L_SystemConst.enum.activation] = {},
    [L_SystemConst.enum.gameAct] = {},
    [L_SystemConst.enum.mainMenu] = {},
    [L_SystemConst.enum.tutorial] = {},
    [L_SystemConst.enum.home] = {},
    [L_SystemConst.enum.journeyTask] = {},
    [L_SystemConst.enum.battlePass] = {},
    [L_SystemConst.enum.entrustTask] = {},
    [L_SystemConst.enum.gacha] = {},
    [L_SystemConst.enum.MallControlSwitch] = {}
  }
  this.super.created(self, ...)
  if self._inited ~= true then
    self:initOnce()
    self._inited = true
  end
end

function this:initOnce()
  self:checkIsInDungeon()
  self:checkIsInHome()
  self:checkControllerRoulette()
  self:initSystem()
  self:initRedDot()
  self:initEntryIconBind()
  self:bindPcKey()
  self:updateGamepadButtonVisibility()
  self:syncBossBattleState()
end

function this:open()
  self.systemUnlockHandleId = C_IntegrateMgr.SystemUnlockModule:listenCallFunc(C_IntegrateMgr.SystemUnlockModule.updateSystem, self.onEvent_updateSystem, self)
  self._onCutWorldComplete = self._onCutWorldComplete or handler(self, self.onEvent_switchSceneEnd)
  C_GameFlow.flowEvent:Listen(C_EGameFlowEvent.CutWorldComplete, self._onCutWorldComplete)
  L_BattleManager:addListener(L_BattleManager.event.battleStart, self.onEvent_battleStart, self)
  L_BattleManager:addListener(L_BattleManager.event.exitBattle, self.onEvent_exitBattle, self)
  self._onBattlePassFullSyncHandle = self._onBattlePassFullSyncHandle or handler(self, self.onBattlePassFullSync)
  C_BattlePassStoreEvent.instance:Listen(C_EBattlePassStoreEvent.FullInfoSync, self._onBattlePassFullSyncHandle)
  self._onJourneyTaskServerDataHandle = self._onJourneyTaskServerDataHandle or handler(self, self.onEventJourneyTaskAllExecuteOver)
  AzurWorld.JourneyMgr:RegisterEvent(C_EJourneyEvent.UpdateJourneyTaskServerData, self._onJourneyTaskServerDataHandle)
  self._onControlSchemeChangeHandle = self._onControlSchemeChangeHandle or handler(self, self.onControlSchemeChange)
  C_ExternalManager.AddEvent(C_EExternalEventType.ControlSchemeChange, self._onControlSchemeChangeHandle)
  if self._inited then
    self:checkIsInDungeon()
    self:checkIsInHome()
    self:checkControllerRoulette()
    self:updateGamepadButtonVisibility()
    self:syncBossBattleState()
  end
end

function this:syncBossBattleState()
  if C_BattleManager.IsInBossBattle() then
    self:onEvent_battleStart()
  else
    self:onEvent_exitBattle()
  end
end

function this:initEntryIconBind()
  for systemId, bindKey in pairs(entryIconBindMap) do
    C_MainEntryIconManager.BindEntry(self, systemId, bindKey)
  end
end

function this:show()
  self:bindControllerRouletteIcon()
  self:playModuleAnim(ANIM_IN)
  if self.reddotMap == nil then
    return
  end
  self:bindCSharpRedDots()
end

function this:hide()
  self:playModuleAnim(ANIM_OUT)
end

function this:playModuleAnim(clipName)
  local anim = self._moduleAnim
  if anim == nil and self.gameObject ~= nil then
    anim = self.gameObject:GetComponent(typeof(C_Animation))
    self._moduleAnim = anim
  end
  if anim == nil then
    return
  end
  anim:Stop()
  anim:Play(clipName)
end

function this:checkIsInDungeon()
  local isInDungeon = AzurWorld.DungeonMgr:CheckIsDungeonScene()
  self.bind.go_btnExitDungeon = isInDungeon
  self.bind.go_btnOpenMenu = not isInDungeon
  self.lockedSystem[L_SystemConst.enum.mainMenu].inDungeon = isInDungeon or nil
  self.bind.go_topLeft = not isInDungeon
  self.bind.go_topRight = not isInDungeon
end

function this:checkIsInHome()
  local isInHome = C_HomeUtil.IsInHome()
  self.bind.go_home = not isInHome
  self.bind.go_exitHome = isInHome
  self:checkInHomeDorm()
end

function this:initSystem()
  self.specialSystemId = self.specialSystemId or {
    L_SystemConst.enum.journeyTask,
    L_SystemConst.enum.battlePass,
    L_SystemConst.enum.activation,
    L_SystemConst.enum.gameAct,
    L_SystemConst.enum.entrustTask,
    L_SystemConst.enum.gacha,
    L_SystemConst.enum.MallControlSwitch
  }
  self.bossBattleLockSystem = self.bossBattleLockSystem or {
    L_SystemConst.enum.activation,
    L_SystemConst.enum.gameAct,
    L_SystemConst.enum.entrustTask,
    L_SystemConst.enum.battlePass,
    L_SystemConst.enum.gacha,
    L_SystemConst.enum.MallControlSwitch,
    L_SystemConst.enum.journeyTask
  }
  if not self.cacheSpecialSystemCheck then
    self.cacheIsSpecialSystem = {}
    for _, systemId in pairs(self.specialSystemId) do
      self.cacheIsSpecialSystem[systemId] = true
    end
  end
  local allSystem = {
    [L_SystemConst.enum.hero] = {
      self.bindComponents.transHero
    },
    [L_SystemConst.enum.pet] = {
      self.bindComponents.transPet
    },
    [L_SystemConst.enum.activation] = {
      self.bindComponents.transActivity
    },
    [L_SystemConst.enum.gameAct] = {
      self.bindComponents.transGameAct
    },
    [L_SystemConst.enum.gacha] = {
      self.bindComponents.transGacha
    },
    [L_SystemConst.enum.mainMenu] = {
      self.bindComponents.transMenu
    },
    [L_SystemConst.enum.tutorial] = {
      self.bindComponents.transBtnTutorial
    },
    [L_SystemConst.enum.home] = {
      self.bindComponents.transBtnHome
    },
    [L_SystemConst.enum.battlePass] = {
      self.bindComponents.transBattlePass
    },
    [L_SystemConst.enum.entrustTask] = {
      self.bindComponents.transEntrustTask
    },
    [L_SystemConst.enum.MallControlSwitch] = {
      self.bindComponents.transMall
    }
  }
  for i, v in pairs(allSystem) do
    for _, rectTrans in pairs(v) do
      rectTrans.gameObject:ActiveTrans(false)
    end
  end
  if self.systemToTrans then
    self:destroyAllLocker()
  end
  local isTeaching = AzurWorld.DungeonMgr:CheckIsInTeaching()
  self.systemToTrans = isTeaching and {
    [L_SystemConst.enum.hero] = {
      self.bindComponents.transHero
    },
    [L_SystemConst.enum.pet] = {
      self.bindComponents.transPet
    }
  } or allSystem
  C_MJLog.LogInfo(string.format("[transBattlePass] initSystem teaching=%s hasBattlePassNode=%s transNil=%s", tostring(isTeaching), tostring(self.systemToTrans[L_SystemConst.enum.battlePass] ~= nil), tostring(self.bindComponents.transBattlePass == nil)), C_ELogModule.BattlePass)
  for systemId, v in pairs(self.systemToTrans) do
    local isUnlocked = C_IntegrateMgr.SystemUnlockModule:getSystemIsOpen(systemId)
    local tpl = _systemUnlockTpl:getTplById(systemId)
    local shouldShow = tpl and _systemUnlockTpl:getButtonShow(tpl)
    if systemId == L_SystemConst.enum.battlePass then
      C_MJLog.LogInfo(string.format("[transBattlePass] initSystem firstPass locked=%s isOpen=%s buttonShow=%s", tostring(self:isSystemLockedByAny(systemId)), tostring(isUnlocked), tostring(shouldShow)), C_ELogModule.BattlePass)
    end
    if self:isSystemLockedByAny(systemId) then
    elseif isUnlocked or shouldShow then
      for _, rectTrans in pairs(v) do
        rectTrans.gameObject:ActiveTrans(true)
      end
    else
      v.locker = v.locker or C_IntegrateMgr.SystemUnlockModule:TryGenerateLocker(systemId)
      if v.locker then
        self:refreshSystem(systemId, false)
        v.locker:setCallback(self.refreshSystem, self, self.gameObject)
      end
    end
  end
  for _, systemId in pairs(self.specialSystemId) do
    self:refreshSpecialSystem(systemId)
  end
  self:updateTopRightFrameSize()
end

function this:isSystemLockedByAny(systemId)
  local t = self.lockedSystem[systemId]
  return t and next(t)
end

function this:initRedDot()
  self.reddotMap = {
    [L_ReddotManager.DotDef.Activity] = self.bindComponents.activityDot,
    [L_ReddotManager.DotDef.Pet] = self.bindComponents.petDot,
    [L_ReddotManager.DotDef.Menu] = self.bindComponents.menuDot,
    [L_ReddotManager.DotDef.JourneyTask] = self.bindComponents.noviceTaskDot,
    [L_ReddotManager.DotDef.JourneyTaskReward] = self.bindComponents.noviceNewTaskDot,
    [L_ReddotManager.DotDef.BattlePassLua] = self.bindComponents.battlePassDot,
    [L_ReddotManager.DotDef.Gacha] = self.bindComponents.gachaDot,
    [L_ReddotManager.DotDef.EntrustTaskEnter] = self.bindComponents.entrustTaskDot
  }
  for key, go in pairs(self.reddotMap) do
    L_ReddotManager:registerReddot(go, key)
  end
  self:bindCSharpRedDots()
end

function this:bindCSharpRedDots()
  if not AzurWorld.RedDotMgr then
    return
  end
  if self.bindComponents.homeDot then
    AzurWorld.RedDotMgr:BindRedDotRenderer("Home", self.bindComponents.homeDot.gameObject)
  end
  if self.bindComponents.heroDot then
    AzurWorld.RedDotMgr:BindRedDotRenderer("Hero", self.bindComponents.heroDot.gameObject)
    AzurWorld.RedDotMgr:MarkDirty("Hero")
  end
  if self.bindComponents.gameActDot then
    AzurWorld.RedDotMgr:BindRedDotRenderer("GameAct", self.bindComponents.gameActDot.gameObject)
    AzurWorld.RedDotMgr:MarkDirty("GameAct")
  end
  if self.bindComponents.mallDot then
    AzurWorld.RedDotMgr:BindRedDotRenderer("Mall_Reddot", self.bindComponents.mallDot.gameObject)
    AzurWorld.RedDotMgr:MarkDirty("Mall_Reddot")
  end
  self._csReddotBound = true
end

function this:bindPcKey()
  L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.gameAct, L_Const.AnchorType.Center, self.bindComponents.transKeyActivityMain, L_Vector3.new(0, 0, 0))
  L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.OpenGacha, L_Const.AnchorType.Center, self.bindComponents.transKeyGacha, L_Vector3.new(0, 0, 0))
  L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.openBattlePass, L_Const.AnchorType.Center, self.bindComponents.transKeyBattlePass, L_Vector3.new(0, 0, 0))
  L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.OpenEntrustTask, L_Const.AnchorType.Center, self.bindComponents.transKeyEntrustTask, L_Vector3.new(0, 0, 0))
  L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.openActivity, L_Const.AnchorType.Center, self.bindComponents.transKeyActivity, L_Vector3.new(0, 0, 0))
  L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.openMall, L_Const.AnchorType.Center, self.bindComponents.transKeyMall, L_Vector3.new(0, 0, 0))
  L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.openPet, L_Const.AnchorType.Center, self.bindComponents.transKeyPet, L_Vector3.new(0, 0, 0))
  L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.openHero, L_Const.AnchorType.Center, self.bindComponents.transKeyHero, L_Vector3.new(0, 0, 0))
  L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.tutorial, L_Const.AnchorType.Center, self.bindComponents.transKeyTutorial, L_Vector3.new(0, 0, 0))
  L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.openHome, L_Const.AnchorType.Center, self.bindComponents.transKeyHome, L_Vector3.new(0, 0, 0))
  L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.openNoviceTask, L_Const.AnchorType.Center, self.bindComponents.transKeyNoviceTask, L_Vector3.new(0, 0, 0))
  if AzurWorld.DungeonMgr:CheckIsDungeonScene() then
    L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.openMenu, L_Const.AnchorType.Bottom, self.bindComponents.transExitDungeon)
  else
    L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.openMenu, L_Const.AnchorType.Center, self.bindComponents.transKeyMenu, L_Vector3.new(0, 0, 0))
  end
  L_ShortCutManager:addShortKeyFlag(self, L_Const.settingType.openTask, L_Const.AnchorType.Center, self.bindComponents.transKeyTask, L_Vector3.new(0, 0, 0))
end

function this:onEvent_updateSystem(systemId)
  self:refreshSpecialSystem(systemId)
end

function this:onEventJourneyTaskAllExecuteOver(type, argList)
  self:refreshSpecialSystem(L_SystemConst.enum.journeyTask)
end

function this:onBattlePassFullSync()
  C_MJLog.LogInfo("[transBattlePass] onBattlePassFullSync", C_ELogModule.BattlePass)
  self:refreshSpecialSystem(L_SystemConst.enum.battlePass)
end

function this:onEvent_switchSceneEnd()
  if not L_CommonUtil.isValid(self.gameObject) then
    return
  end
  self:checkIsInDungeon()
  self:checkIsInHome()
  self:checkControllerRoulette()
  self:bindControllerRouletteIcon()
  self:initSystem()
  self:updateGamepadButtonVisibility()
end

function this:close()
  C_IntegrateMgr.SystemUnlockModule:unListenCallFunc(self.systemUnlockHandleId)
  C_GameFlow.flowEvent:Cancel(C_EGameFlowEvent.CutWorldComplete, self._onCutWorldComplete)
  L_BattleManager:removeListener(L_BattleManager.event.battleStart, self.onEvent_battleStart, self)
  L_BattleManager:removeListener(L_BattleManager.event.exitBattle, self.onEvent_exitBattle, self)
  C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self._onControlSchemeChangeHandle)
  if self._onBattlePassFullSyncHandle ~= nil then
    C_BattlePassStoreEvent.instance:Cancel(C_EBattlePassStoreEvent.FullInfoSync, self._onBattlePassFullSyncHandle)
  end
  if self._onJourneyTaskServerDataHandle ~= nil then
    AzurWorld.JourneyMgr:UnregisterEvent(C_EJourneyEvent.UpdateJourneyTaskServerData, self._onJourneyTaskServerDataHandle)
  end
end

function this:destroy(options)
  if self._onCutWorldComplete ~= nil then
    C_GameFlow.flowEvent:Cancel(C_EGameFlowEvent.CutWorldComplete, self._onCutWorldComplete)
  end
  if self._onControlSchemeChangeHandle ~= nil then
    C_ExternalManager.RemoveEvent(C_EExternalEventType.ControlSchemeChange, self._onControlSchemeChangeHandle)
  end
  C_MainEntryIconManager.UnbindOwner(self)
  L_ShortCutManager:clearShortKeyFlag(self)
  self:destroyAllLocker()
  local reddotMap = self.reddotMap or {}
  for key, go in pairs(reddotMap) do
    L_ReddotManager:unregisterReddot(go, key)
  end
  if AzurWorld.RedDotMgr then
    AzurWorld.RedDotMgr:UnBindRedDotRenderer("Home")
    AzurWorld.RedDotMgr:UnBindRedDotRenderer("Hero")
    AzurWorld.RedDotMgr:UnBindRedDotRenderer("GameAct")
    AzurWorld.RedDotMgr:UnBindRedDotRenderer("Mall_Reddot")
  end
  self._csReddotBound = false
  self._inited = false
end

function this:destroyAllLocker()
  if not self.systemToTrans then
    return
  end
  for _, v in pairs(self.systemToTrans) do
    local locker = v.locker
    if locker then
      C_IntegrateMgr.SystemUnlockModule:RemoveLocker(locker)
    end
  end
end

function this:refreshSystem(systemId, isUnlock)
  local node = self.systemToTrans and self.systemToTrans[systemId]
  if not node then
    return
  end
  local locker = node.locker
  for _, v in ipairs(node) do
    local isNeedShow = not self:isSystemLockedByAny(systemId) and (not locker or locker:tryShowOrHide(v, isUnlock))
    if isNeedShow then
      local lock = v:Find("lock")
      local unlock = v:Find("unlock")
      if lock then
        lock.gameObject:ActiveTrans(not isUnlock)
      end
      if unlock then
        unlock.gameObject:ActiveTrans(isUnlock)
      end
    end
  end
  if isUnlock and self.cacheIsSpecialSystem and self.cacheIsSpecialSystem[systemId] then
    self:refreshSpecialSystem(systemId)
  end
  self:updateTopRightFrameSize()
end

function this:refreshBossBattleButtons()
  for _, k in pairs(self.bossBattleLockSystem) do
    if self.systemToTrans and self.systemToTrans[k] then
      self:refreshSystem(k, true)
    else
      self:refreshSpecialSystem(k)
    end
  end
end

function this:checkIfShowOnBossBattle()
  return not self._hasBoss
end

function this:checkIfShowNoviceTaskBtn()
  if C_IntegrateMgr.SystemUnlockModule:getSystemIsOpen(L_SystemConst.enum.journeyTask) then
    if AzurWorld.JourneyMgr:AllTaskAndRewardComplete() then
      return false
    end
    return true
  end
  return false
end

function this:checkIfShowBattlePassBtn()
  local show = C_BattlePassStore.CheckShowBattlePass()
  C_MJLog.LogInfo(string.format("[transBattlePass] CheckShowBattlePass=%s", tostring(show)), C_ELogModule.BattlePass)
  return show
end

function this:refreshSpecialSystem(systemId)
  self.systemId2Trans = self.systemId2Trans or {
    [L_SystemConst.enum.journeyTask] = self.bindComponents.transNoviceTask,
    [L_SystemConst.enum.battlePass] = self.bindComponents.transBattlePass,
    [L_SystemConst.enum.activation] = self.bindComponents.transActivity,
    [L_SystemConst.enum.gameAct] = self.bindComponents.transGameAct,
    [L_SystemConst.enum.entrustTask] = self.bindComponents.transEntrustTask,
    [L_SystemConst.enum.gacha] = self.bindComponents.transGacha,
    [L_SystemConst.enum.MallControlSwitch] = self.bindComponents.transMall
  }
  self.systemId2CheckFunc = self.systemId2CheckFunc or {
    [L_SystemConst.enum.journeyTask] = "checkIfShowNoviceTaskBtn",
    [L_SystemConst.enum.battlePass] = "checkIfShowBattlePassBtn",
    [L_SystemConst.enum.activation] = "checkIfShowOnBossBattle",
    [L_SystemConst.enum.gameAct] = "checkIfShowOnBossBattle",
    [L_SystemConst.enum.entrustTask] = "checkIfShowOnBossBattle",
    [L_SystemConst.enum.gacha] = "checkIfShowOnBossBattle",
    [L_SystemConst.enum.MallControlSwitch] = "checkIfShowOnBossBattle"
  }
  if not self.systemId2Trans[systemId] then
    return
  end
  local onlyUnlock = C_IntegrateMgr.SystemUnlockModule:getOnlySystemUnlock(systemId)
  local checkBtn = self[self.systemId2CheckFunc[systemId]](self)
  local isTeaching = AzurWorld.DungeonMgr:CheckIsInTeaching()
  local isLocked = self:isSystemLockedByAny(systemId)
  local show = onlyUnlock and checkBtn and not isTeaching and not isLocked
  if systemId == L_SystemConst.enum.battlePass then
    local lockReasons = ""
    local lockTable = self.lockedSystem and self.lockedSystem[systemId]
    if lockTable then
      for k, v in pairs(lockTable) do
        lockReasons = lockReasons .. tostring(k) .. "=" .. tostring(v) .. ","
      end
    end
    local trans = self.systemId2Trans[systemId]
    C_MJLog.LogInfo(string.format("[transBattlePass] refreshSpecialSystem show=%s onlyUnlock=%s checkBtn=%s teaching=%s locked=%s lockReasons=[%s] goActive=%s", tostring(show), tostring(onlyUnlock), tostring(checkBtn), tostring(isTeaching), tostring(isLocked), lockReasons, tostring(trans and trans.gameObject.activeSelf)), C_ELogModule.BattlePass)
  end
  self.systemId2Trans[systemId].gameObject:ActiveTrans(show)
  self:updateTopRightFrameSize()
end

function this:activate()
  self:open()
  self:openModules()
  self:show()
  self:showModules()
end

function this:deActivate()
  self:hide()
  self:hideModules()
  self:close()
  self:closeModules()
end

function this:onEvent_battleStart()
  if not L_BattleDataManager:getShowBossHpNode() then
    return
  end
  local hasBoss = C_BattleManager.IsInBossBattle()
  if not hasBoss then
    return
  end
  self._hasBoss = true
  for _, k in ipairs(self.bossBattleLockSystem) do
    self.lockedSystem[k].inBossBattle = true
  end
  self:refreshBossBattleButtons()
  self._hasBoss = nil
end

function this:onEvent_exitBattle()
  for _, k in ipairs(self.bossBattleLockSystem) do
    self.lockedSystem[k].inBossBattle = nil
  end
  self:refreshBossBattleButtons()
end

function this:checkInHomeDorm()
  local worldCity = C_TDWorldCityTable.GetData(AzurWorld.Instance.CurWorldId)
  local isInHomeDorm = worldCity.WorldType == C_EWorldType.HomeDorm or nil
  self.lockedSystem[L_SystemConst.enum.tutorial].inDorm = isInHomeDorm
  self.lockedSystem[L_SystemConst.enum.home].inDorm = isInHomeDorm
  if L_DeviceTpl:getIsMobile() then
    self.bind.go_exitHomeDorm = isInHomeDorm == true
  end
  if isInHomeDorm then
    self.bind.go_topLeft = false
  end
end

function this:checkControllerRoulette()
  local curModule = L_WorldManager:getCurModule()
  local topRightSystems = {
    self.bindComponents.transNoviceTask,
    self.bindComponents.transActivityMain,
    self.bindComponents.transBattlePass,
    self.bindComponents.transGacha,
    self.bindComponents.transEntrustTask,
    self.bindComponents.transActivity,
    self.bindComponents.transMall,
    self.bindComponents.transPet,
    self.bindComponents.transHero
  }
  local hasTopRightSystem = false
  for _, system in ipairs(topRightSystems) do
    if system and system.gameObject.activeSelf then
      hasTopRightSystem = true
      break
    end
  end
  self.bind.go_btnControllerRoulette = C_InputManager.IsEnableGamePad and table.containsValue(L_Const.validModulesRoulette, curModule) and hasTopRightSystem
end

function this:onControlSchemeChange()
  if not L_CommonUtil.isValid(self.gameObject) then
    return
  end
  self:checkControllerRoulette()
  self:bindControllerRouletteIcon()
  self:updateGamepadButtonVisibility()
end

function this:bindControllerRouletteIcon()
  if not C_InputManager.IsEnableGamePad then
    return
  end
  local binding = self.gameObject:GetComponent(typeof(C_UIInputActionBinding))
  local area = binding and binding:FindAreaByName(C_UIInputActionBinding.DEFAULT_AREA_NAME)
  if area ~= nil then
    area:InitIconBindConfigs()
  end
end

function this:updateGamepadButtonVisibility()
  local isGamepad = C_InputManager.IsEnableGamePad
  self.lockedSystem[L_SystemConst.enum.tutorial].gamepad = isGamepad or nil
  if self.bindComponents.transBtnTutorial then
    self.bindComponents.transBtnTutorial.gameObject:ActiveTrans(not self:isSystemLockedByAny(L_SystemConst.enum.tutorial))
  end
  if self.bindComponents.transBtnTask then
    self.bindComponents.transBtnTask.gameObject:ActiveTrans(not isGamepad)
  end
end

function this:updateTopRightFrameSize()
  self:checkControllerRoulette()
  local rectFrame = self.bindComponents.rect_topRightFrame
  if rectFrame then
    local cellShortKeyRoulette = self.bindComponents.transShortKeyRoulette
    local topRightSystems = {
      self.bindComponents.transNoviceTask,
      self.bindComponents.transActivityMain,
      self.bindComponents.transBattlePass,
      self.bindComponents.transGacha,
      self.bindComponents.transEntrustTask,
      self.bindComponents.transActivity,
      self.bindComponents.transMall,
      self.bindComponents.transPet,
      self.bindComponents.transHero
    }
    local spacing = self.bindComponents.layoutGroup_TopRight.spacing
    local width = cellShortKeyRoulette.rect.width / 2
    for _, sys in ipairs(topRightSystems) do
      if sys and sys.gameObject.activeSelf then
        width = width + sys.rect.width + spacing
      end
    end
    width = math.max(150, width)
    rectFrame:SetSizeWithCurrentAnchors(0, width)
  end
end

return this
