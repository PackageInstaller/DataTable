local cls = class("pagePetDuelMain", G_UIPageBase)
table.merge(cls, require("ui.pages.petDuelOutside.petDuelEditCore"))
local _petTpl = L_GameTpl:getPetTpl()
local _heroTpl = L_GameTpl:getHeroTpl()
local _unitTpl = L_GameTpl:getUnitTpl()
local _heroInterimTpl = L_GameTpl:getHeroInterimTpl()
local _kiboDuelChapterTpl = L_GameTpl:getKiBoDuelChapterTpl()
local _kiBoDuelTpl = L_GameTpl:getKiboDuelTpl()
local _elementTpl = L_GameTpl:getElementTypeTpl()
local _trialPetTpl = L_GameTpl:getTrialPetTpl()
local _kiboDuelGroupTpl = L_GameTpl:getKiBoDuelGroupTpl()
local _gameConstTpl = L_GameTpl:getGameConstTpl()
local _dungeonTpl = L_GameTpl:getDungeonTpl()
local _kiboDuelpvpTpl = L_GameTpl:getKiboDuelPvpTpl()
local _kiboDuelMapTpl = L_GameTpl:getKiboDuelMapTpl()
local MaxFormationNum = _gameConstTpl:getData("KIBO_DUEL_ARENA_MODE_FORMATION_NUM", L_Const.GameTplType.int)
local _scenePrefabPath = "Program/UIScene/PetDuel/pre_petDuelScene_ui_01.prefab"
local PET_RIGHT_AREA = "petRightArea"
local PET_LEFT_AREA = "petLeftArea"
local TIP_AREA = "Tip"
local modeDefaultMapId = {
  [1] = 0,
  [2] = 0
}
local changeMapResult = {
  Succ = 1,
  Fail = 2,
  CheckFail = 3,
  Cancel = 4
}
local HERO_AREA = "heroArea"
local PET_LEFT_AREA = "petLeftArea"
local PET_RIGHT_AREA = "petRightArea"

function cls.bind()
  return {
    list_playerPetMain = {
      moduleName = "pages/petDuelOutside/cellIconPetDuelEntranceNew"
    },
    list_enemyPet = {
      moduleName = "pages/petDuelOutside/cellIconPetDuelEntranceNew"
    },
    modulePetDuelRecElement_prepare = {
      moduleName = "pages/petDuelOutside/modulePetDuelRecElement"
    },
    active_recELement_prepare = true,
    active_prepareBoard = true,
    active_heroGrid = false,
    leftHeroGrid = {
      moduleName = "modulePages/cellIconUnit"
    },
    module_petDuelPetEdit = {
      type = "toggleModule",
      modulePetDuelPetEdit = {
        assetName = "UI/Pages/PetDuelOutside/modulePetDuelPetEdit",
        moduleName = "pages/petDuelOutside/modulePetDuelPetEdit"
      }
    },
    module_petDuelPetEditName = "",
    active_blockClickWhenAnimation = false,
    module_kiboDuelPlayerInfo = {
      moduleName = "pages/petDuelOutside/moduleKiboDuelPlayerInfo"
    },
    module_kiboDuelEnemyInfo = {
      moduleName = "pages/petDuelOutside/moduleKiboDuelPlayerInfo"
    },
    txt_enemyTalk = "",
    active_rootMatchNode = false,
    txt_matchTime = "",
    active_matchSucRoot = false,
    txt_startGameCounter = "",
    active_startGameRoot = false,
    active_multiBg = false,
    txt_btn = "",
    active_btnBlack = false,
    txt_cancel = "",
    active_btnCancelMatch = false,
    txt_duelTip = "",
    active_btnInvalid = false,
    module_playerReady = {
      moduleName = "pages/petDuelOutside/modulePlayerReady"
    },
    module_enemyReady = {
      moduleName = "pages/petDuelOutside/modulePlayerReady"
    },
    module_changeMap = {
      moduleName = "pages/petDuelOutside/moduleKiboDuelMapChange"
    }
  }
end

function cls.methods()
  return {
    onClick_setFormation = function(self)
      if self.isPlayingAnimation then
        return
      end
      if not self:checkCanEditFormation() then
        return
      end
      if self.ready then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_22"))
        return
      end
      self.bindComponents.playerCardsAnim:Play("anim_PetDuelMain_playerContent_out")
      self.bindComponents.EnemyTalkAnim:Play("anim_PetDuelMain_EnemyTalk_out")
      L_AudioUtil.playSound("Play_SFX_System_QiboBattle_03_SetupCard_In")
      self.isPlayingAnimation = true
      Timer.once(0.3, function()
        self:openPetEditModule()
      end, self, self.gameObject)
      Timer.once(0.6, function()
        self.isPlayingAnimation = false
      end, self, self.gameObject)
    end,
    onClick_startDuel = function(self)
      print("[ArenaEnterDbg] onClick_startDuel mode:" .. tostring(self.mode) .. " gameMode:" .. tostring(self.gameMode) .. " dungeonId:" .. tostring(self.dungeonId))
      if C_MultiTeam.IsInMultiTeam() then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_84"))
        return
      end
      if self.isPlayingAnimation then
        return
      end
      if self.mode == L_PetConst.PetDuelFormationType.pvpMatch then
        self:onStartMatch()
      elseif self.mode == L_PetConst.PetDuelFormationType.pvpInvite then
        self:onReady()
      elseif self.mode == L_PetConst.PetDuelFormationType.Teach then
        self.startBtnClickCall()
      else
        self:onBtnStartDuel()
      end
    end,
    onclick_cancel = function(self)
      if self.mode == L_PetConst.PetDuelFormationType.pvpMatch then
        self:onCancelMatch()
      elseif self.mode == L_PetConst.PetDuelFormationType.pvpInvite then
        self:onCancelReady()
      end
    end,
    onClick_btnChangeHero = function(self)
      if self.isPlayingAnimation then
        return
      end
      if not self:checkCanEditFormation() then
        return
      end
      if self.ready then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_22"))
        return
      end
      self:onBtnChangeHero(true)
    end,
    onClick_emptyArea = function(self)
      self:onClickEmpty()
    end,
    onClick_saveHeroEdit = function(self)
      self:onBtnChangeHero(false)
    end
  }
end

function cls:_initCallbacks()
  function self._onClick_prepareFormation(cell)
    if self.isPlayingAnimation then
      return
    end
    if C_KiboDuelSystemMgr:IsTrialDuel(self.levelId) then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_duel_block_formation"))
      return
    end
    if self.ready then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_22"))
      return
    end
    self.bindComponents.playerCardsAnim:Play("anim_PetDuelMain_playerContent_out")
    self.bindComponents.EnemyTalkAnim:Play("anim_PetDuelMain_EnemyTalk_out")
    L_AudioUtil.playSound("Play_SFX_System_QiboBattle_03_SetupCard_In")
    self.isPlayingAnimation = true
    Timer.once(0.3, function()
      self:openPetEditModule(cell.bind.slotId)
    end, self, self.gameObject)
    Timer.once(0.87, function()
      self.isPlayingAnimation = false
    end, self, self.gameObject)
  end
  
  function self._onClick_previewFormation()
    self:checkCanEditFormation()
  end
end

function cls:preOpen(options)
  cls.super.preOpen(self, options)
  self:_initCallbacks()
  if not L_UI:getPage("pageKiboDuelPVPEntrance") and not L_UI:getPage("pageFormationMain") then
    self.curAudioBg = L_AudioUtil.playSound("Play_Music_GamePlay_Qibo_Ring_PVP_Interface")
  end
  self.startBtnClickCall = options and options.startBtnClickCall or nil
  self.mode = options and options.mode or nil
  self.dontBack2RootWhenClose = options and options.dontBack2RootWhenClose or false
  self.saveAndStay = options and options.saveAndStay or false
  C_PetDuelArenaManager.SetCurIsRankMode(options and options.isRank)
  self.isRank = options and options.isRank
  local curChallengeLevelId = L_PetDuelStore:getCurChallengeLevelId()
  self.isFailureJumpFormationLocked = not options.failure_jump or C_KiboDuelSystemMgr:IsTrialDuel(curChallengeLevelId) or _kiBoDuelTpl:isKiboLock(curChallengeLevelId) or L_PetDuelStore:getIsTrailPetLevel()
  if not options.levelId then
    self.gameMode = options.gameMode or L_PetConst.PetDuelGameType.Arena
    if options.mode and (options.mode == L_PetConst.PetDuelFormationType.pvpMatch or options.mode == L_PetConst.PetDuelFormationType.pvpInvite) then
      self:handlepvpEntry(options)
      if options.mode and options.mode == L_PetConst.PetDuelFormationType.pvpMatch then
        self:handlepvpMatchEntry(options)
      elseif options.mode and options.mode == L_PetConst.PetDuelFormationType.pvpInvite then
        self:handlepvpInviteEntry(options)
      end
    else
      self:handleFormationEntry(options)
    end
  else
    self:handleDuelListEntry(options)
  end
  self:RegisterEventListeners()
  if self.hideCallback then
    self.hideCallback(true)
  end
  C_UISceneManager.SetUISceneEntryType(C_EUISceneType.PetDuel)
end

function cls:handleFormationEntry(options)
  self.isSubFormation = true
  if options.isSubFormation then
    self.closeCallback = options.callback
    self.hideCallback = options.setShowCallBack
    self.setSelectTabIdCallBack = options.setSelectTabIdCallBack
  end
  if options.changeHero then
    self.jumpToChangeHero = true
  end
  if options.failure_jump then
    self.levelId = L_PetDuelStore:getCurChallengeLevelId()
    self.kiBoDuelCfg = _kiBoDuelTpl:getTplById(self.levelId)
    self.gameMode = _kiBoDuelTpl:getDuelMode(self.kiBoDuelCfg)
  end
  L_PetDuelStore:setCurChallengeLevelId(self.levelId)
  self.levelType = self.isFailureJumpFormationLocked and L_Const.kiBoDuelLevelType.mix or L_Const.kiBoDuelLevelType.player
  self:initPrepareFormation()
  if self.jumpToChangeHero then
    self.jumpToChangeHero = false
    self:onBtnChangeHero(true)
  else
    self:openPetEditModule()
  end
  C_UIMgr.CloseCutin()
end

function cls:handlepvpEntry(options)
  L_UI:close("pageShortcutGuidePc")
  self.equalMode = false
  self.levelId = 20001
  self.dungeonId = _kiBoDuelTpl:getDungeonId(_kiBoDuelTpl:getTplById(self.levelId))
  L_PetDuelStore:setCurChallengeLevelId(self.levelId)
  self.levelType = L_Const.kiBoDuelLevelType.player
  self.bindComponents.EnemyTalk.gameObject:SetActive(false)
  self.modules.module_kiboDuelPlayerInfo:initModule_playerSelf(true)
  self.bHeroModLoaded = false
  self.bind.active_prepareBoard = true
  self.bind.active_recELement_prepare = false
  self:openPetDuelScene()
end

function cls:handlepvpMatchEntry(options)
  self.mode = L_PetConst.PetDuelFormationType.pvpMatch
  C_PetDuelArenaManager.SetCurKiboArenaMode(C_EKiboArenaMode.pvpMatch)
  self.bNpcModLoaded = true
  self.bind.txt_btn = L_WordsTpl:getValue("residual_code_moduleviewteamready_01")
  self.bind.txt_cancel = L_WordsTpl:getValue("residual_code_moduleviewteamready_02")
end

function cls:handlepvpInviteEntry(options)
  self.dungeonId = 0
  self.bNpcModLoaded = false
  self.mode = L_PetConst.PetDuelFormationType.pvpInvite
  C_PetDuelArenaManager.SetCurKiboArenaMode(C_EKiboArenaMode.pvpInvite)
  self:initMapId2DungeonId()
  self.enemyPlayerId = C_PetDuelArenaManager.GetPetDuelArenaPvpEnemyPlayerId()
  self.selectMapIds = {
    [L_PetConst.PetDuelGameType.Battle] = modeDefaultMapId[L_PetConst.PetDuelGameType.Battle],
    [L_PetConst.PetDuelGameType.Arena] = modeDefaultMapId[L_PetConst.PetDuelGameType.Arena]
  }
  L_PetDuelStore:changePetDuelMap(self.selectMapIds[self.gameMode])
  self.modules.module_enemyReady:initModule(L_PetConst.PetDuelPlayerState.unReady, self.enemyPlayerId)
  self.modules.module_playerReady:initModule(L_PetConst.PetDuelPlayerState.unReady, L_PlayerStore:getPlayerId())
  self.modules.module_changeMap:initModule(self.selectMapIds[self.gameMode], function()
    if self.enemyUIStatus == L_PetConst.PetDuelPlayerState.MapEdit then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_24"))
      return
    end
    if self.ready then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_22"))
      return
    end
    self.modules.module_playerReady:setPlayerState(L_PetConst.PetDuelPlayerState.MapEdit)
    L_UI:open("pagePetDuelChangeMap", {
      mapId = self.selectMapIds[self.gameMode],
      gameMode = self.gameMode,
      callback = function(id, dungeonId)
        if id == self.selectMapIds[self.gameMode] then
          return
        end
        C_PetDuelArenaManager.ReqChangeMap(dungeonId, false)
        self.changeMapTarget = dungeonId
      end,
      close_callback = function()
        self.modules.module_playerReady:setPlayerState(L_PetConst.PetDuelPlayerState.unReady)
      end
    })
  end)
  self.modules.module_changeMap:setActive(true)
  self.bind.txt_btn = L_WordsTpl:getValue("residual_code_moduleviewteamready_03")
  self.bind.txt_cancel = L_WordsTpl:getValue("residual_code_moduleviewteamready_04")
  if self.enemyPlayerId then
    self.modules.module_kiboDuelEnemyInfo:initModule_pvpEnemy(self.enemyPlayerId)
  end
end

function cls:initMapId2DungeonId()
  local dungeonData = _dungeonTpl:getKiboArenaPvpDungeonData()
  self.mapId2dungeonId = {}
  self.dungeonId2mapId = {}
  self.mapId2dungeonId[0] = 0
  self.dungeonId2mapId[0] = 0
  for _, dungeon in pairs(dungeonData) do
    local pvpId = _dungeonTpl:getgameplayID(dungeon)
    local conf = _kiboDuelpvpTpl:getTplById(pvpId)
    if conf ~= nil then
      local mapId = _kiboDuelpvpTpl:getMap(conf)
      self.mapId2dungeonId[mapId] = dungeon.id
      self.dungeonId2mapId[dungeon.id] = mapId
    end
  end
end

function cls:handleDuelListEntry(options)
  self.mode = L_PetConst.PetDuelFormationType.Normal
  C_PetDuelArenaManager.SetCurKiboArenaMode(C_EKiboArenaMode.pve)
  self.levelId = options.levelId
  self.dungeonId = _kiBoDuelTpl:getDungeonId(_kiBoDuelTpl:getTplById(self.levelId))
  self.isRestore = options.isRestore
  self.levelMode = options.levelMode
  self.restorePage = options.pageName
  L_PetDuelStore:setCurChallengeLevelId(self.levelId)
  self.kiBoDuelCfg = _kiBoDuelTpl:getTplById(self.levelId)
  if not self.kiBoDuelCfg then
    errorf("kiBoDuelCfg is nil, levelId: " .. tostring(self.levelId))
  end
  self.levelType = _kiBoDuelTpl:getLevelType(self.kiBoDuelCfg)
  self.gameMode = _kiBoDuelTpl:getDuelMode(self.kiBoDuelCfg)
  self.bind.txt_btn = L_WordsTpl:getValue("ui_kiboDuel_41")
  self.bHeroModLoaded = false
  self.bNpcModLoaded = false
  self.modules.modulePetDuelRecElement_prepare:initModule(self.levelId)
  self.modules.modulePetDuelRecElement_prepare:setRecLevel(self.levelId)
  self.bind.active_prepareBoard = true
  local levelTalk = _kiBoDuelTpl:getLevelTalk(self.kiBoDuelCfg)
  if self.bindComponents.EnemyTalk then
    self.bindComponents.EnemyTalk.gameObject:SetActive(not string.isEmpty(levelTalk))
  end
  self.bind.txt_enemyTalk = levelTalk
  self:initDuelDetail()
  self:openPetDuelScene()
end

function cls:RegisterEventListeners()
  L_PetStore:listenCallFunc(L_PetStore.event.closePetBox, self.onClosePetBox, self)
  self.onSyncPvpMatchSucessHandler = self.onSyncPvpMatchSucessHandler or handler(self, self.onSyncPvpMatchSucess)
  C_KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.SyncPvpMatchSucess, self.onSyncPvpMatchSucessHandler)
  self.onSyncPvpMatchCancelHandler = self.onSyncPvpMatchCancelHandler or handler(self, self.onSyncPvpMatchCancel)
  C_KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.SyncPvpMatchCancel, self.onSyncPvpMatchCancelHandler)
  self.onSyncPvpLeaveRoomHandler = self.onSyncPvpLeaveRoomHandler or handler(self, self.onSyncPvpLeaveRoom)
  C_KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.SyncPvpLeaveRoom, self.onSyncPvpLeaveRoomHandler)
  self.onSyncPvpChangeMapReqHandler = self.onSyncPvpChangeMapReqHandler or handler(self, self.onSyncPvpChangeMapReq)
  C_KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.SyncPvpChangeMapReq, self.onSyncPvpChangeMapReqHandler)
  self.onSyncPvpChangeMapReplyHandler = self.onSyncPvpChangeMapReplyHandler or handler(self, self.onSyncPvpChangeMapReply)
  C_KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.SyncPvpChangeMapReply, self.onSyncPvpChangeMapReplyHandler)
  self.onSyncPvpChangeUIStatusHandler = self.onSyncPvpChangeUIStatusHandler or handler(self, self.onSyncPvpChangeUIStatus)
  C_KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.SyncPvpChangeUIStatus, self.onSyncPvpChangeUIStatusHandler)
  self.onSyncPvpChangeFormationHandler = self.onSyncPvpChangeFormationHandler or handler(self, self.onSyncPvpChangeFormation)
  C_KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.SyncPvpChangeFormation, self.onSyncPvpChangeFormationHandler)
  self.onSyncPvpChangeHeroHandler = self.onSyncPvpChangeHeroHandler or handler(self, self.onSyncPvpChangeHero)
  C_KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.SyncPvpChangeHero, self.onSyncPvpChangeHeroHandler)
  self.onKiboArenaRankActivityEndHandler = self.onKiboArenaRankActivityEndHandler or handler(self, self.onKiboArenaRankActivityEnd)
  C_KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.KiboArenaRankActivityEnd, self.onKiboArenaRankActivityEndHandler)
  AzurWorld.HUDMgr:SetAllVisible(false, "pagePetDuelMain")
end

function cls:unRegisterEventListeners()
  L_PetStore:unListenCallFunc(L_PetStore.event.closePetBox, self.onClosePetBox, self)
  C_KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.SyncPvpMatchSucess, self.onSyncPvpMatchSucessHandler)
  C_KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.SyncPvpMatchCancel, self.onSyncPvpMatchCancelHandler)
  C_KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.SyncPvpLeaveRoom, self.onSyncPvpLeaveRoomHandler)
  C_KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.SyncPvpChangeMapReq, self.onSyncPvpChangeMapReqHandler)
  C_KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.SyncPvpChangeMapReply, self.onSyncPvpChangeMapReplyHandler)
  C_KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.SyncPvpChangeUIStatus, self.onSyncPvpChangeUIStatusHandler)
  C_KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.SyncPvpChangeFormation, self.onSyncPvpChangeFormationHandler)
  C_KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.SyncPvpChangeHero, self.onSyncPvpChangeHeroHandler)
  C_KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.KiboArenaRankActivityEnd, self.onKiboArenaRankActivityEndHandler)
  AzurWorld.HUDMgr:SetAllVisible(true, "pagePetDuelMain")
end

function cls:onTopBarRefresh()
  self:initCommonTopModule()
end

function cls:initCommonTopModule()
  C_IntegrateMgr.TopBarModule:SetTopBarCloseFunc(handler(self, self.escHandle))
  C_IntegrateMgr.TopBarModule:SetTopBarMainBtnFunc(handler(self, self.backToMainHandle))
  if self.isSubFormation then
    C_IntegrateMgr.TopBarModule:SetTopBarBackName(L_WordsTpl:getValue("ui_systemMessage_17"))
  end
  self:refreshTopBarButtons()
end

function cls:refreshTopBarButtons()
  local inEdit = self.bind.module_petDuelPetEditName == "modulePetDuelPetEdit" or self.bind.active_heroGrid
  C_IntegrateMgr.TopBarModule:SetTopBarCloseBtnVisible(not inEdit)
  C_IntegrateMgr.TopBarModule:SetTopBarMainBtnVisible(inEdit)
end

function cls:initDuelDetail()
  self.modules.module_kiboDuelPlayerInfo:initModule_playerSelf(false)
  self.modules.module_kiboDuelEnemyInfo:initModule_npcEnmey(self.levelId)
end

function cls:switchPage(isFormation)
  self.bind.active_prepareBoard = true
  self.isFormationPage = false
  self:SetNpcHeroModelShow(true)
  if self.gameMode == L_PetConst.PetDuelGameType.Arena then
    self:checkStartMatchCondition()
  end
  self:checkStartDuelCondition()
  L_ProfilerUtil.BeginSample("switchPage.refreshPlayerFormationInfo")
  self:refreshPlayerFormationInfo()
  L_ProfilerUtil.EndSample()
end

function cls:SetNpcHeroModelShow(isShow)
  if self.npcParent then
    L_CommonUtil.setObjActive(self.npcParent.gameObject, isShow)
  end
end

function cls:initPrepareFormation()
  local isArena = self.gameMode == L_PetConst.PetDuelGameType.Arena
  self:initFormationData(isArena)
  if isArena then
    self.selectFormationSlotId = L_PetDuelStore:getCurPetDuelArenaFormationSlot()
  else
    self.selectFormationSlotId = L_PetDuelStore:getCurPetDuelFormationSlot()
  end
  if self.selectFormationSlotId == L_Const.kiBoDuelBlockSlot or self.selectFormationSlotId < 1 or self.selectFormationSlotId > 5 then
    self.selectFormationSlotId = 1
  end
  if self.levelId then
    if C_KiboDuelSystemMgr:IsTrialDuel(self.levelId) then
      self.selectFormationSlotId = L_Const.kiBoDuelBlockSlot
      self:initTrialFormation(L_Const.kiBoDuelBlockSlot)
    elseif _kiBoDuelTpl:isKiboLock(self.levelId) then
      self.selectFormationSlotId = L_Const.kiBoDuelBlockSlot
      if isArena then
        self:refreshLockArenaFormationInfo(L_Const.kiBoDuelBlockSlot)
      else
        self:refreshLockFormationInfo(L_Const.kiBoDuelBlockSlot)
      end
    elseif L_PetDuelStore:getIsTrailPetLevel() then
      self.selectFormationSlotId = L_Const.kiBoDuelBlockSlot
      self:refreshEmptyFormationInfo(L_Const.kiBoDuelBlockSlot)
    end
  end
  self:applyFormationSlot()
  self:repeatCheck()
  self.selectSlotId = 1
  self.selectHeroGuid = -1
end

function cls:openPetEditModule(selectSlotId)
  self._petEditContext = {
    isPetEdit = true,
    selectSlotId = selectSlotId,
    saveAndStay = self.saveAndStay
  }
  self.bind.active_prepareBoard = false
  self:SetNpcHeroModelShow(false)
  self.modules.module_playerReady:setPlayerState(L_PetConst.PetDuelPlayerState.Formation)
  self.bind.module_petDuelPetEditName = "modulePetDuelPetEdit"
  self:refreshTopBarButtons()
end

function cls:closePetEditModule()
  self.bind.module_petDuelPetEditName = ""
end

function cls:onModuleEditExit(saved, slotId)
  if slotId then
    self.selectFormationSlotId = slotId
  end
  self:closePetEditModule()
  self:refreshTopBarButtons()
  self.modules.module_playerReady:setPlayerState(L_PetConst.PetDuelPlayerState.unReady)
  self.isPlayingAnimation = true
  self:switchPage(false)
  self.bindComponents.playerCardsAnim:Play("anim_PetDuelMain_playerContent_in1")
  L_AudioUtil.playSound("Play_SFX_System_QiboBattle_VS")
  Timer.once(0.6, function()
    self.isPlayingAnimation = false
    if self.bindComponents and self.bindComponents.playerCardsAnim then
      self.bindComponents.playerCardsAnim:Play("anim_PetDuelMain_playerContent_reset")
    end
  end, self, self.gameObject)
end

function cls:refreshHeroShow(bSwitch)
  local curHeroGuid = self.curFormationHeroData[self.selectFormationSlotId]
  if 0 < curHeroGuid and curHeroGuid == self.selectHeroGuid then
    return
  end
  if curHeroGuid <= 0 and 0 >= self.selectHeroGuid then
    self.selectHeroGuid = L_HeroStore:getDefaultHeroGuid()
  end
  if 0 >= self.selectHeroGuid then
    self.selectHeroGuid = self.curFormationHeroData[self.selectFormationSlotId]
  end
  self.curFormationHeroData[self.selectFormationSlotId] = self.selectHeroGuid
  self:refreshHeroModel(bSwitch)
end

function cls:refreshHeroModel(bSwitch)
  if self.isSubFormation then
    return
  end
  local heroCfg, heroGuid
  if self.selectFormationSlotId == L_Const.kiBoDuelBlockSlot and not bSwitch and C_KiboDuelSystemMgr:IsTrialDuel(self.levelId) then
    heroGuid = self.selectHeroGuid
    heroCfg = _heroTpl:getTplById(self.selectHeroGuid)
  else
    local heroInfo = L_HeroStore:getHero(self.selectHeroGuid)
    if not heroInfo then
      errorf("英雄数据不存在 heroGuid = " .. tostring(self.selectHeroGuid))
      return
    else
      heroGuid = L_HeroStore:getHeroConfigId(heroInfo)
      heroCfg = _heroTpl:getTplById(L_HeroStore:getHeroConfigId(heroInfo))
    end
  end
  self.selectHeroConfigId = heroGuid
  local clothingId = AzurWorld.heroMgr:GetUsingClothingId(self.selectHeroGuid, heroCfg.id)
  local heroClothingTpl = L_GameTpl:getHeroClothingTpl()
  local unitID = heroClothingTpl:getUnitId(heroClothingTpl:getTplById(clothingId))
  if not unitID then
    return
  end
  local unit = _unitTpl:getTplById(unitID)
  local path = _unitTpl:getModel(unit, 1)
  path = L_GameUtil.getAvatarModelPathByUnitId(unitID, L_Const.avatarModelIndex.UnitModel)
  local isPlayerHero = heroCfg.id == L_GameUtil.getDefaultHeroId(L_Const.sexType.male) or heroCfg.id == L_GameUtil.getDefaultHeroId(L_Const.sexType.female)
  if isPlayerHero then
    local sex = heroCfg.id == L_GameUtil.getDefaultHeroId(L_Const.sexType.male) and L_Const.sexType.male or L_Const.sexType.female
    local avatarData = L_PlayerStore:getPlayerModData(sex)
    path = L_GameUtil.getMainHeroPath(sex, avatarData:GetClothId())
  end
  
  local function loadHeroCallback()
    self.characterAnchorFit = self.heroParent:GetComponent(typeof(CS.Lens.Gameplay.UI.CharacterAnchorFit))
    if bSwitch then
      self.characterAnchorFit.followTrans = self.bindComponents.modelHeadRoot_edit
    else
      self.characterAnchorFit.followTrans = self.bindComponents.playerModelHeadRoot
    end
    if self.jumpToChangeHero then
      self.jumpToChangeHero = false
      self:onBtnChangeHero(true)
    end
    self:findHeroModel()
    self:SetCharacterPosition()
    self.isLoadingHero = false
    self.bHeroModLoaded = true
    if self.bHeroModLoaded and self.bNpcModLoaded and not self.binit then
      self.binit = true
      self:loadModelCallBack()
    elseif self.bHeroModLoaded and not self.binit and self.isSubFormation then
      self.binit = true
      Timer.once(0.1, function()
        C_UIMgr.CloseCutin()
      end, self, self.gameObject)
    end
    if bSwitch then
      self:loadEffectModel(heroGuid, self.heroParent, _heroTpl:getKiBoDuelFormationHeroTransOffset(heroCfg))
      L_AudioUtil.playSound("Play_SFX_System_QiboBattle_07_SetupCharacter_Select")
    end
  end
  
  self.isLoadingHero = true
  L_UIModelMgr:LoadHeroModelAsync(path, _heroTpl:getKiBoDuelFormationHeroTransOffset(heroCfg), _heroTpl:getKiBoDuelFormationHeroTransEuler(heroCfg), _heroTpl:getKiBoDuelHeroPrepareTransScale(heroCfg), function(go)
    self.biologyData = L_CommonUtil.getModComponent(typeof(C_BiologyAvatar), go)
    if self.biologyData then
      self.biologyData.isSync = true
    end
    local isPlayerHero = self.selectHeroGuid == L_HeroStore:getDefaultHeroGuid()
    if self.entity then
      self.entity:onDestroy()
    end
    local needAnimaList = {"KiboDuelUi"}
    self.entity = L_EntityManager:generateSimpleHero(heroGuid, go, isPlayerHero, nil, needAnimaList, C_EEntityEntranceType.PetDuel)
    self.entity.playableAnimator:Play("KiboDuelUi")
    loadHeroCallback()
  end, self.heroParent)
end

function cls:SetCharacterPosition()
  if self.heroModel == nil then
    return
  end
  if self.characterAnchorFit then
    local initPos, initRotate, initScale, configHeight
    local heroCfg = _heroTpl:getTplById(self.selectHeroConfigId)
    if heroCfg == nil then
      return
    end
    if not self.bind.active_heroGrid then
      configHeight = _heroTpl:getKiBoDuelHeroPrepareTransYOffset(heroCfg).y
      initPos = _heroTpl:getKiBoDuelHeroPrepareTransXZOffset(heroCfg)
      initRotate = _heroTpl:getKiBoDuelHeroPrepareTransEuler(heroCfg)
      initScale = _heroTpl:getKiBoDuelHeroPrepareTransScale(heroCfg)
    else
      configHeight = _heroTpl:getKiBoDuelFormationHeroTransYOffset(heroCfg).y
      initPos = _heroTpl:getKiBoDuelFormationHeroTransXZOffset(heroCfg)
      initRotate = _heroTpl:getKiBoDuelFormationHeroTransEuler(heroCfg)
      initScale = _heroTpl:getKiBoDuelFormationHeroTransScale(heroCfg)
    end
    if L_DeviceTpl:getIsMobile() then
      configHeight = configHeight + 0.1
    end
    self.characterAnchorFit:SetModelHeight(configHeight)
    L_Vector3.setLocalPos(self.heroModel.transform, initPos)
    L_Vector3.setRot(self.heroModel.transform, initRotate)
    L_Vector3.setScale(self.heroModel.transform, initScale)
  end
end

function cls:loadNpcEffectModel(heroCfgId, heroParent, heroPos)
  local tpl = _heroTpl:getTplById(heroCfgId)
  local elementId = _heroTpl:getElement(tpl)
  if elementId ~= self.lastNpcElementId then
    self:recycleNpcEffectModel()
    self.lastNpcElementId = elementId
  end
  if not L_CommonUtil.isValid(self.heroNpcSwitchEft) then
    local tpl_ele = _elementTpl:getTplById(elementId)
    local path = _elementTpl:getAdmissioneffects(tpl_ele)
    self.heroNpcSwitchEft = L_ResPool:syncGameObject(path)
    self.heroNpcSwitchEft.transform:SetParent(heroParent)
    L_Vector3.setLocalPos(self.heroNpcSwitchEft.transform, heroPos)
  else
    self.heroNpcSwitchEft:ActiveTrans(false)
  end
  self.heroNpcSwitchEft:ActiveTrans(true)
end

function cls:recycleNpcEffectModel()
  if L_CommonUtil.isValid(self.heroNpcSwitchEft) then
    C_GameObject.Destroy(self.heroNpcSwitchEft)
  end
  self.heroNpcSwitchEft = nil
end

function cls:loadEffectModel(heroCfgId, heroParent, heroPos)
  local tpl = _heroTpl:getTplById(heroCfgId)
  local elementId = _heroTpl:getElement(tpl)
  if elementId ~= self.lastElementId then
    self:recycleEffectModel()
    self.lastElementId = elementId
  end
  if not L_CommonUtil.isValid(self.heroSwitchEft) then
    local tpl_ele = _elementTpl:getTplById(elementId)
    local path = _elementTpl:getAdmissioneffects(tpl_ele)
    self.heroSwitchEft = L_ResPool:syncGameObject(path)
    self.heroSwitchEft.transform:SetParent(heroParent)
    L_Vector3.setLocalPos(self.heroSwitchEft.transform, heroPos)
  else
    self.heroSwitchEft:ActiveTrans(false)
  end
  self.heroSwitchEft:ActiveTrans(true)
end

function cls:recycleEffectModel()
  if L_CommonUtil.isValid(self.heroSwitchEft) then
    C_GameObject.Destroy(self.heroSwitchEft)
  end
  self.heroSwitchEft = nil
end

function cls:getFormationData()
  local formationType = L_FormationConst.FormationType.world
  local posData = L_FormationManager:getFormationPosData(formationType)
  local data = {}
  for i, guid in pairs(posData) do
    if not math.isEmpty(guid) then
      data[guid] = i
    end
  end
  return data
end

function cls:sortHeroUidList()
  table.sort(self.heroUidList, function(a, b)
    local heroDataA = L_HeroStore:getHero(a)
    local heroDataB = L_HeroStore:getHero(b)
    local heroGuidA = L_HeroStore:getHeroConfigId(heroDataA)
    local heroGuidB = L_HeroStore:getHeroConfigId(heroDataB)
    return heroGuidA < heroGuidB
  end)
end

function cls:getAllHeroList()
  local list = {}
  for i, v in pairs(L_HeroStore:getAllHero()) do
    local id = L_HeroStore:getHeroGuid(v)
    table.insert(list, id)
  end
  return list
end

function cls:refreshHeroList()
  self.heroUidList = self:getAllHeroList()
  self._heroId2FormationData = self:getFormationData()
  if self.modeController == nil then
    self.modeController = require("ui.pages.HeroPanel.controller.heroListModeController").new()
  end
  self:sortHeroUidList()
  local dataArray = {}
  
  local function onClickHeroCell(cell)
    if self.selectHeroGuid ~= cell.bind.guid then
      L_AudioUtil.playSound("Play_SFX_System_UI_CHAR_Role_Choose")
      local heroInfo = L_HeroStore:getHero(cell.bind.guid)
      L_HeroVoiceManager:playHeroVoice(string.format("Play_VO_System_%s_Forming", L_HeroStore:getHeroConfigId(heroInfo)))
    end
    self.selectHeroGuid = cell.bind.guid
    self:refreshHeroShow(true)
    self:setHeroListActive()
  end
  
  for _, uid in ipairs(self.heroUidList) do
    local heroInfo = L_HeroStore:getHero(uid)
    local heroItem = L_ItemTplManager:getHeroItem(L_HeroStore:getHeroConfigId(heroInfo))
    local data = {
      itemType = L_Const.resType.hero,
      guid = L_HeroStore:getHeroGuid(heroInfo),
      star = L_HeroStore:getHeroStar(heroInfo),
      lv = L_HeroStore:getHeroLevel(heroInfo),
      ignorePet = true,
      quality = heroItem.quality,
      callback = onClickHeroCell
    }
    table.insert(dataArray, data)
  end
  self.bind.leftHeroGrid:clear()
  self.bind.leftHeroGrid:insert_array(dataArray)
  self:setHeroListActive()
end

function cls:setHeroListActive()
  for i, v in pairs(self.modules.leftHeroGrid) do
    v:setSelectState(v.bind.guid == self.selectHeroGuid)
  end
end

function cls:onClickEmpty()
end

function cls:onBtnChangeHero(isChangeHero)
  if isChangeHero and self.bind.module_petDuelPetEditName == "modulePetDuelPetEdit" then
    return
  end
  self.bind.active_heroGrid = isChangeHero
  self.bind.active_prepareBoard = not isChangeHero
  self:SetNpcHeroModelShow(not isChangeHero)
  self:refreshTopBarButtons()
  if self.root then
    self:changeModeBg(not isChangeHero)
  end
  if self.isSubFormation and self.hideCallback then
    self.hideCallback(not isChangeHero)
  end
  self:refreshHeroList()
  if not isChangeHero then
    if self.characterAnchorFit then
      self.characterAnchorFit.followTrans = self.bindComponents.playerModelHeadRoot
    end
    self:saveFormationInfoNew(true)
    self:applyFormationSlot()
    self.modules.module_playerReady:setPlayerState(L_PetConst.PetDuelPlayerState.unReady)
    self.isPlayingAnimation = true
    self:switchPage(false)
    self.bindComponents.playerCardsAnim:Play("anim_PetDuelMain_playerContent_in1")
    Timer.once(0.6, function()
      self.isPlayingAnimation = false
      if self.bindComponents and self.bindComponents.playerCardsAnim then
        self.bindComponents.playerCardsAnim:Play("anim_PetDuelMain_playerContent_reset")
      end
    end, self, self.gameObject)
    self.modules.module_playerReady:setPlayerState(L_PetConst.PetDuelPlayerState.unReady)
    if C_UIPageAreaStateMachine.instance.CurrentState and C_UIPageAreaStateMachine.instance.CurrentState.areaName == HERO_AREA then
      C_UIPageAreaStateMachine.instance:Pop()
    end
  else
    if self.characterAnchorFit then
      self.characterAnchorFit.followTrans = self.bindComponents.modelHeadRoot_edit
    end
    self.bindComponents.heroEditBGAnim:Play("anim_commonbg_in3")
    self.bindComponents.root_heroEditAnim:Play("anim_root_heroEdit")
    if self.root then
      self.bindComponents.SceneRootAnim:Play("anim_petDuelScene_SceneRoot_in1")
    end
    L_AudioUtil.playSound("Play_SFX_System_QiboBattle_06_SetupCharacter_In")
    self.modules.module_playerReady:setPlayerState(L_PetConst.PetDuelPlayerState.Formation)
    C_UIPageAreaStateMachine.instance:PushArea(self.pageName, HERO_AREA, 0, 0)
  end
  self:findHeroModel()
  self:SetCharacterPosition()
end

function cls:findHeroModel()
  if not self.heroParent then
    return
  end
  local childCount = self.heroParent.childCount
  if 0 < childCount then
    for i = 0, childCount - 1 do
      local child = self.heroParent:GetChild(i)
      if L_CommonUtil.compareLayer(child.gameObject, L_Const.layer.character) and child.gameObject.activeSelf then
        self.heroModel = child.gameObject
      end
    end
  end
end

function cls:findNpcModel()
  if not self.npcParent then
    return
  end
  local childCount = self.npcParent.childCount
  if 0 < childCount then
    for i = 0, childCount - 1 do
      local child = self.npcParent:GetChild(i)
      if L_CommonUtil.compareLayer(child.gameObject, L_Const.layer.character) and child.gameObject.activeSelf then
        self.npcModel = child.gameObject
      end
    end
  end
end

function cls:onSyncPvpMatchSucess()
  self.enemyPlayerId = C_PetDuelArenaManager.GetPetDuelArenaPvpEnemyPlayerId()
  self.bind.txt_btn = L_WordsTpl:getValue("ui_kiboDuel_41")
  self.match = false
  L_AudioUtil.stopSound(self.curAudio)
  self.curAudio = nil
  L_AudioUtil.playSound("Play_SFX_System_QiboBattle_22_Matched")
  self.bindComponents.PrepareRoot_upLayerAnim:Play("anim_PrepareRoot_upLayer_out")
  L_TimerManager:newOrResetTimer(self, "cancelMatchDelay", function()
    self.bind.active_btnCancelMatch = false
    self.bind.active_btnBlack = true
    self.bind.active_rootMatchNode = false
    self.bind.active_multiBg = false
  end, 0.233, 1)
  L_TimerManager:stopTimer(self, "petDuelPvpMatch")
  self.bind.active_matchSucRoot = true
end

function cls:onSyncPvpMatchCancel()
  self:handleCancelMatch()
  L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_44"))
end

function cls:onSyncPvpLeaveRoom()
  if self.mode == L_PetConst.PetDuelFormationType.pvpMatch or self.mode == L_PetConst.PetDuelFormationType.pvpInvite then
    self.isCallClose = true
    L_UI:close("pagePetDuelMain")
  end
end

function cls:onSyncPvpChangeMapReq(id, data)
  local dungeonId = data:GetInt(0)
  local playerId = data:GetInt(1)
  local preId = self.selectMapIds[self.gameMode]
  local nextId = self.dungeonId2mapId[dungeonId]
  if playerId == self.enemyPlayerId then
    self.isReqSender = false
    local preMapName = preId == 0 and L_WordsTpl:getValue("ui_kiboDuel_60") or _kiboDuelMapTpl:getName(_kiboDuelMapTpl:getTplById(preId))
    local nextMapName = nextId == 0 and L_WordsTpl:getValue("ui_kiboDuel_60") or _kiboDuelMapTpl:getName(_kiboDuelMapTpl:getTplById(nextId))
    L_UI:open("pageKiboDuelInviteWaiting", {
      playerId = playerId,
      title = L_WordsTpl:getValue("ui_kiboDuel_40"),
      content = L_WordsTpl:getValue("ui_kiboDuel_83", {
        [0] = preMapName,
        [1] = nextMapName
      }),
      showMode = 4,
      acceptAction = function()
        C_PetDuelArenaManager.ReqReplyMapChange(dungeonId, true)
      end,
      cancelAction = function()
        C_PetDuelArenaManager.ReqReplyMapChange(dungeonId, false)
      end
    })
  elseif playerId == L_PlayerStore:getPlayerId() then
    self.isReqSender = true
    local preMapName = preId == 0 and L_WordsTpl:getValue("ui_kiboDuel_60") or _kiboDuelMapTpl:getName(_kiboDuelMapTpl:getTplById(preId))
    local nextMapName = nextId == 0 and L_WordsTpl:getValue("ui_kiboDuel_60") or _kiboDuelMapTpl:getName(_kiboDuelMapTpl:getTplById(nextId))
    L_UI:open("pageKiboDuelInviteWaiting", {
      playerId = L_PlayerStore:getPlayerId(),
      title = L_WordsTpl:getValue("ui_kiboDuel_25"),
      content = L_WordsTpl:getValue("ui_kiboDuel_83", {
        [0] = preMapName,
        [1] = nextMapName
      }),
      showMode = 3,
      cancelAction = function()
        C_PetDuelArenaManager.ReqChangeMap(self.changeMapTarget, true)
        L_UI:close("pageKiboDuelInviteWaiting")
      end
    })
  end
end

function cls:onSyncPvpChangeMapReply(id, data)
  local result = data:GetInt(0)
  L_UI:close("pageKiboDuelInviteWaiting")
  if result == changeMapResult.Succ then
    local dungeonId = data:GetInt(1)
    local mapId = self.dungeonId2mapId[dungeonId]
    self.dungeonId = dungeonId
    self.modules.module_changeMap:refreshView(mapId)
    self.selectMapIds[self.gameMode] = mapId
    if self.isReqSender then
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_27"))
    end
  elseif result == changeMapResult.Fail then
    if self.isReqSender then
      self.changeMapTarget = 0
      L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_28"))
    end
  elseif result == changeMapResult.CheckFail then
  elseif result == changeMapResult.Cancel and not self.isReqSender then
    L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_26"))
  end
end

function cls:onSyncPvpChangeUIStatus(id, data)
  local status = data:GetInt(0)
  self.enemyUIStatus = status
  self.modules.module_enemyReady:setPlayerState(status)
  if status == L_PetConst.PetDuelPlayerState.unReady then
    if self.onStartGameCD then
      self:handleCancelStartGameCountdown()
      self:handleReady(false)
    end
  elseif status == L_PetConst.PetDuelPlayerState.Ready and self.ready then
    self:onStartGameCountdown()
  end
end

function cls:onSyncPvpChangeHero(id, data)
  if not self.binit then
    return
  end
  self:initModNPC(true)
end

function cls:onSyncPvpChangeFormation(id, data)
  if not self.binit then
    return
  end
  self.bindComponents.enemyCardsAnim:Play("anim_PetDuelMain_enemyContent_refresh")
  Timer.once(0.3, function()
    self:refreshEnemyEmptyFormationInfo()
  end, self, self.gameObject)
end

function cls:onKiboArenaRankActivityEnd(id, data)
  L_UI:close("pagePetDuelMain")
  L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_kiboDuel_74"))
end

function cls:initPage_prepare()
  self:initModNPC()
  L_ProfilerUtil.BeginSample("pagePetDuelMain.refreshEnemyFormationInfo")
  self:refreshEnemyFormationInfo()
  L_ProfilerUtil.EndSample()
  self.curHeroGuid = -1
  self:initPrepareFormation()
  L_ProfilerUtil.BeginSample("pagePetDuelMain.switchPage")
  self:switchPage(false)
  L_ProfilerUtil.EndSample()
  self:refreshHeroShow(false)
end

function cls:initPage_preparePvp()
  if self.mode == L_PetConst.PetDuelFormationType.pvpInvite then
    self:initModNPC()
  end
  self:refreshEnemyEmptyFormationInfo()
  self.curHeroGuid = -1
  self:initPrepareFormation()
  self:switchPage(false)
  self:refreshHeroShow(false)
end

function cls:recycleFakeLight()
  if L_CommonUtil.isValid(self.fakeLightGo) then
    C_GameObject.Destroy(self.fakeLightGo)
  end
  self.fakeLightGo = nil
end

function cls:loadFakeLightForCharacter()
  self:recycleFakeLight()
  local go_fakeLight = Unity.GameObject("fakeLightRoot")
  CS.UnityEngine.Object.DontDestroyOnLoad(go_fakeLight)
  self.fakeLightGo = go_fakeLight
  local modelControl = self.npcModel:GetComponent(typeof(C_ModelControl))
  local splineTrans = modelControl:GetTransByName("Spine")
  go_fakeLight.transform:SetParent(splineTrans)
  local _fakeLight = go_fakeLight:AddComponent(typeof(C_CharacterFakeLightDir))
  local eulerAngles = L_Vector3.new(90, 0, 0)
  go_fakeLight.transform.localPosition = L_Vector3.zero
  go_fakeLight.transform.localRotation = Unity.Quaternion.Euler(eulerAngles)
  go_fakeLight.transform.localScale = L_Vector3.zero
  _fakeLight.isGlobal = false
  _fakeLight:SetCharacterList(self.npcModel.gameObject)
end

function cls:openPetDuelScene()
  C_UISceneManager.SetSceneVisible()
  L_UIModelMgr:LoadHeroScenePrefabAsync(_scenePrefabPath, function(go)
    self.petDuelFormationSceneGo = go
    local sceneRoot = go.transform:Find("pre_petDuelScene_ui_01")
    self.root = sceneRoot.gameObject
    self.heroParent = sceneRoot:Find("PlayerAnimRoot/PlayerModelRoot")
    self.npcParent = sceneRoot:Find("NpcAnimRoot/NpcModelRoot")
    self.prepareModeCamera = sceneRoot:Find("petCameraPrepare").gameObject
    self.formationModeCamera = sceneRoot:Find("petCameraFormation").gameObject
    self.HeroChangeCamera = sceneRoot:Find("petCameraHeroChange").gameObject
    self.bg = sceneRoot:Find("BgRoot/AnimRoot_Pre/BgFullScreen_bg").gameObject
    local bgMain = sceneRoot:Find("BgRoot/AnimRoot_Main")
    self.bg_prepare_front = bgMain:Find("BgFullScreen_bg_prepare_front").gameObject
    self.bg_prepare_back = bgMain:Find("BgFullScreen_bg_prepare_back").gameObject
    self.bg_state_front = bgMain:Find("BgFullScreen_bg_state_front").gameObject
    self.bg_state_front1 = bgMain:Find("BgFullScreen_bg_state_front1").gameObject
    self.bg_state_emptyRole = bgMain:Find("BgFullScreen_bg_emptyRole_back").gameObject
    local _offset = self:mapValue(C_Screen.width / C_Screen.height, 1, 2, -0.3, 0)
    self.bg_state_emptyRole.transform:GetComponent(typeof(CS.Lens.Gameplay.UI.FullscreenFacingPlane)).offset = L_Vector3.new(_offset, 0, 0)
    self.bg_VX = bgMain:Find("VX_bg").gameObject
    self:changeModeBg(true)
    if self.mode == L_PetConst.PetDuelFormationType.pvpMatch or self.mode == L_PetConst.PetDuelFormationType.pvpInvite then
      self:initPage_preparePvp()
    elseif _kiBoDuelTpl:isKiboLock(self.levelId) then
      L_PetDuelStore:req_CSProtoKiboDuelGetGroup(self.levelId, function()
        self:initPage_prepare()
      end)
    else
      self:initPage_prepare()
    end
  end)
end

function cls:loadModelCallBack()
  C_UIMgr.CloseCutin()
  Timer.once(0.1, function()
    L_AudioUtil.playSound("Play_SFX_System_QiboBattle_02_Setup_VS")
    self.bindComponents.playerCardsAnim:Play("anim_PetDuelMain_playerContent_in")
    self.bindComponents.enemyCardsAnim:Play("anim_PetDuelMain_enemyContent_in")
    self.bindComponents.PrepareRootAnim:Play("anim_PetDuelMain_PrepareRoot_in")
    self.bindComponents.SceneRootAnim:Play("anim_petDuelScene_SceneRoot_in")
    Timer.once(0.7, function()
      self.bindComponents.playerCardsAnim:Play("anim_PetDuelMain_playerContent_reset")
    end, self, self.gameObject)
    Timer.once(1.233, function()
      self.bindComponents.PrepareRootAnim:Play("anim_PetDuelMain_PrepareRoot_hold")
    end, self, self.gameObject)
  end, self, self.gameObject)
end

function cls:changeModeBg(isPrepare)
  L_CommonUtil.setObjActive(self.bg, not isPrepare)
  L_CommonUtil.setObjActive(self.bg_prepare_front, isPrepare)
  L_CommonUtil.setObjActive(self.bg_prepare_back, isPrepare)
  L_CommonUtil.setObjActive(self.bg_state_front, isPrepare)
  L_CommonUtil.setObjActive(self.bg_state_front1, isPrepare)
  L_CommonUtil.setObjActive(self.bg_VX, isPrepare)
  L_CommonUtil.setObjActive(self.bg_state_emptyRole, isPrepare and self.mode == L_PetConst.PetDuelFormationType.pvpMatch)
end

function cls:initModNPC(bSwitch)
  if self.isSubFormation then
    return
  end
  local kiBoDuelCfg = _kiBoDuelTpl:getTplById(self.levelId)
  local path, unit, enemyHeroId, heroCfg, initPos, initRotate, initScale
  if self.mode == L_PetConst.PetDuelFormationType.Normal then
    local spawnerId = _kiBoDuelTpl:getNpcSpawnerID(kiBoDuelCfg)
    local spawnerTpl = L_GameTpl:getWorldSpawnerTpl()
    local spawnerCfg = spawnerTpl:getTplById(spawnerId)
    local unitID = spawnerTpl:getResourceId(spawnerCfg)
    if not unitID then
      return
    end
    initPos = _kiBoDuelTpl:getNpcTransOffset(kiBoDuelCfg)
    initRotate = _kiBoDuelTpl:getNpcTransEuler(kiBoDuelCfg)
    initScale = _kiBoDuelTpl:getNpcTransScale(kiBoDuelCfg)
    unit = _unitTpl:getTplById(unitID)
    path = _unitTpl:getModel(unit, 1)
  elseif self.mode == L_PetConst.PetDuelFormationType.pvpInvite then
    local enemyInfo = C_PetDuelArenaManager.GetPetDuelArenaPvpEnemyFormationInfo()
    enemyHeroId = enemyInfo.hero
    local heroClothingTpl = L_GameTpl:getHeroClothingTpl()
    enemyHeroId = heroClothingTpl:getHero(heroClothingTpl:getTplById(enemyHeroId))
    if enemyHeroId == self.enemyHeroId then
      return
    end
    self.enemyHeroId = enemyHeroId
    heroCfg = _heroTpl:getTplById(enemyHeroId)
    if self.enemyHeroId ~= L_GameUtil.getDefaultHeroId(L_Const.sexType.male) and self.enemyHeroId ~= L_GameUtil.getDefaultHeroId(L_Const.sexType.female) then
      local enemyClothingId = enemyInfo.hero_skin_id
      local unitID = heroClothingTpl:getUnitId(heroClothingTpl:getTplById(enemyClothingId))
      if not unitID then
        return
      end
      unit = _unitTpl:getTplById(unitID)
      path = _unitTpl:getModel(unit, 1)
    else
      unit = _unitTpl:getTplById(heroCfg.unitId)
    end
    initPos = _heroTpl:getKiBoDuelEnemyHeroTransXZOffset(heroCfg)
    initRotate = _heroTpl:getKiBoDuelEnemyHeroTransEuler(heroCfg)
    initScale = _heroTpl:getKiBoDuelEnemyHeroTransScale(heroCfg)
  end
  
  local function loadNpcCallback(go)
    local biologyData = L_CommonUtil.getModComponent(typeof(C_BiologyAvatar), go)
    if biologyData then
      biologyData.isSync = true
      local lodLevel = C_EntityManager.GetUIEntityLodLevelInt(C_EEntityEntranceType.PetDuel)
      biologyData:SetTheoryShadowLodLv(0)
      biologyData:UsePreviewLodLevelByInt(lodLevel)
    end
    local characterAnchorFit = self.npcParent:GetComponent(typeof(CS.Lens.Gameplay.UI.CharacterAnchorFit))
    characterAnchorFit.followTrans = self.bindComponents.npcModelHeadRoot
    self:findNpcModel()
    local animName = "KiboDuelUi"
    L_Vector3.setScale(self.npcModel.transform, initScale)
    if self.mode == L_PetConst.PetDuelFormationType.pvpInvite then
      animName = "KiboDuelUiR"
      local configHeight = _heroTpl:getKiBoDuelEnemyHeroTransYOffset(_heroTpl:getTplById(enemyHeroId)).y
      if L_DeviceTpl:getIsMobile() then
        configHeight = configHeight + 0.1
      end
      characterAnchorFit:SetModelHeight(configHeight)
      self.bNpcModLoaded = true
      if self.bHeroModLoaded and self.bNpcModLoaded and not self.binit then
        self.binit = true
        self:loadModelCallBack()
      end
    elseif self.mode == L_PetConst.PetDuelFormationType.Normal then
      animName = _kiBoDuelTpl:getAnimName(kiBoDuelCfg)
      Timer.once(0.05, function()
        self:SetNPCPosition(characterAnchorFit, biologyData, enemyHeroId)
        self.bNpcModLoaded = true
        if self.bHeroModLoaded and self.bNpcModLoaded and not self.binit then
          self.binit = true
          self:loadModelCallBack()
        end
      end, self, self.gameObject)
    end
    characterAnchorFit.deltaFollowY = 0
    self.animatorEnemyPlayer = L_CommonUtil.getModComponent(typeof(C_PlayableAnimator), go)
    self.animatorEnemyPlayer.cullingMode = C_AnimatorCullingMode.AlwaysAnimate
    self.animatorEnemyPlayer.updateMode = C_PlayableAnimator.UpdateMode.LateUpdate
    local needAnimaList = {animName}
    local loadNames = CS.System.Array.CreateInstance(typeof(CS.System.String), #needAnimaList)
    for i = 1, #needAnimaList do
      loadNames[i - 1] = needAnimaList[i]
    end
    self.controllerAssetHandle = C_LuaUtility.LoadPlayableController(_unitTpl:getAnimatorConfig(unit, L_Const.avatarAnimatorConfigIndex.uiPreview), loadNames)
    self.animatorEnemyPlayer.defaultAnimatorController = self.controllerAssetHandle.config
    self.animatorEnemyPlayer:Play(animName)
    self:loadFakeLightForCharacter()
    if bSwitch then
      self:loadNpcEffectModel(enemyHeroId, self.npcParent, initPos)
      L_AudioUtil.playSound("Play_SFX_System_QiboBattle_07_SetupCharacter_Select")
    end
  end
  
  if self.enemyHeroId == L_GameUtil.getDefaultHeroId(L_Const.sexType.male) or self.enemyHeroId == L_GameUtil.getDefaultHeroId(L_Const.sexType.female) then
    local types = {
      L_Const.PlayerBasicQueryType.PBQT_ALL
    }
    L_FriendManager:requestBaseInfo(types, {
      self.enemyPlayerId
    }, function()
      local token = CS.System.Threading.CancellationTokenSource().Token
      AzurWorld.avatarMgr:GetOtherData(self.enemyPlayerId, function(avatarData)
        if not avatarData then
          C_MJLog.LogError("pagePetDuelMain 敌方主角外观同步超时 avatarMgr:GetOtherData playerId:" .. tostring(self.enemyPlayerId))
          self.bNpcModLoaded = true
          if self.bHeroModLoaded and self.bNpcModLoaded and not self.binit then
            self.binit = true
            self:loadModelCallBack()
          end
          return
        end
        local clothId = avatarData:GetClothId()
        local entityId = L_EntityManager:generateUIHeroEntity(self.enemyHeroId, function(_entity)
          if _entity == nil then
            C_MJLog.LogError("pagePetDuelMain 敌方主角模型创建失败，跳过模型展示")
            self.bNpcModLoaded = true
            if self.bHeroModLoaded and self.bNpcModLoaded and not self.binit then
              self.binit = true
              self:loadModelCallBack()
            end
            return
          end
          L_UIModelMgr:RecycleViceHeroModel()
          self.enemyPlayerEntity = _entity
          _entity.gameObject.transform:SetParent(self.npcParent)
          L_Vector3.setLocalPos(_entity.gameObject.transform, initPos)
          L_Vector3.setRot(_entity.gameObject.transform, initRotate)
          loadNpcCallback(self.enemyPlayerEntity.gameObject)
        end, self.enemyPlayerId, nil, C_EEntityEntranceType.PetDuel, clothId, avatarData)
        self.enemyHeroId = enemyHeroId
        self.isEnemyDefaultHeroId = true
        if entityId then
          self.entityId = entityId
        end
      end, token)
    end)
  else
    L_UIModelMgr:LoadViceHeroModelAsync(path, initPos, initRotate, initScale, function(go)
      self:recycleEnemyPlayerModel()
      self.isEnemyDefaultHeroId = false
      loadNpcCallback(go)
    end, self.npcParent)
  end
end

function cls:SetNPCPosition(characterAnchorFit, biologyData)
  local modelControl = self.npcModel:GetComponent(typeof(C_ModelControl))
  local headTrans = modelControl:GetTransByName("Head")
  if headTrans then
    local height = headTrans.position.y - self.npcParent.position.y + 0.9
    characterAnchorFit:SetModelHeight(height)
  end
end

function cls:recycleEnemyPlayerModel()
  if not self.enemyPlayerEntity and self.entityId then
    C_EntityManager.ClearUIHeroEntityByConfigId(self.enemyHeroId, self.entityId)
  end
  if self.enemyPlayerEntity then
    C_EntityManager.ClearUIHeroEntityByConfigId(self.enemyHeroId, self.entityId)
    self.enemyPlayerEntity:onDestroy()
    C_EntityManager.RemoveEntityWithEntityId(self.entityId)
    C_EntityManager.ClearUIHeroEntity()
  end
  self.enemyPlayerEntity = nil
  self.animatorEnemyPlayer = nil
  self.entityId = nil
end

function cls:mapValue(x, inMin, inMax, outMin, outMax)
  if inMax < x then
    return outMax
  end
  if x < inMin then
    return outMin
  end
  return outMin + (x - inMin) * (outMax - outMin) / (inMax - inMin)
end

function cls:checkStartDuelCondition()
  local curPetGuids = self.curFormationPetData[self.selectFormationSlotId]
  self.Cond_notAllPetUseable = false
  for i = 1, #curPetGuids do
    local info = curPetGuids[i]
    local isForbidden = not L_PetDuelStore:checkPetValid(info, self.levelId)
    self.Cond_notAllPetUseable = self.Cond_notAllPetUseable or isForbidden
  end
  local kiBoDuelCfg = _kiBoDuelTpl:getTplById(self.levelId)
  self.minimumKibo = _kiBoDuelTpl:getMinimumKibo(kiBoDuelCfg)
  local validPetNum = self:getValidPetNum(curPetGuids)
  self.Cond_costNotAvailable = L_PetDuelStore:checkCostCondition(self.curFormationPetData[self.selectFormationSlotId])
  self.Cond_miniKiboNum = validPetNum >= self.minimumKibo
  self.Cond_skillUsable = self.gameMode == L_PetConst.PetDuelGameType.Battle and self:checkSkillUsable() or true
  if self.gameMode == L_PetConst.PetDuelGameType.Battle then
    if not self.Cond_skillUsable then
      self.bind.txt_duelTip = L_WordsTpl:getValue("notice_pagePetPrepareDuel_03")
    end
    self.bind.active_btnInvalid = self.Cond_notAllPetUseable or not self.Cond_miniKiboNum or not self.Cond_skillUsable
  elseif self.gameMode == L_PetConst.PetDuelGameType.Arena then
    if self.Cond_costNotAvailable then
      self.bind.txt_duelTip = L_WordsTpl:getValue("ui_kiboDuel_07")
    end
    self.bind.active_btnInvalid = self.Cond_notAllPetUseable or not self.Cond_miniKiboNum or self.Cond_costNotAvailable
  end
  if self.Cond_notAllPetUseable then
    self.bind.txt_duelTip = L_WordsTpl:getValue("notice_pagePetPrepareDuel_01")
  elseif not self.Cond_miniKiboNum then
    self.bind.txt_duelTip = L_WordsTpl:getValue("notice_pagePetPrepareDuel_02", {
      [0] = self.minimumKibo
    })
  end
  self.bind.active_btnBlack = not self.bind.active_btnInvalid
end

function cls:checkStartMatchCondition()
  local curPetGuids = self.curFormationPetData[self.selectFormationSlotId]
  local ret = L_PetDuelStore:checkRepeatKibo(curPetGuids)
  self.bind.active_btnInvalid = ret
  self.bind.active_btnBlack = not self.bind.active_btnInvalid
  if ret then
    self.bind.txt_duelTip = L_WordsTpl:getValue("ui_kiboDuel_11")
  end
end

function cls:refreshEnemyFormationInfo()
  local enemySlotItem = {}
  local kiBoDuelCfg = _kiBoDuelTpl:getTplById(self.levelId)
  for _, id in pairs(kiBoDuelCfg.enemy) do
    table.insert(enemySlotItem, {
      petCfgId = id,
      petLv = kiBoDuelCfg.recommendLevel,
      cellMode = L_PetConst.PetDuelEntranceCellMode.PrepareEnemy
    })
  end
  local reversed = {}
  for i = #enemySlotItem, 1, -1 do
    table.insert(reversed, enemySlotItem[i])
  end
  self:refreshFixedCellList(self.bind.list_enemyPet, reversed)
end

function cls:refreshEnemyEmptyFormationInfo()
  local enemySlotItem = {}
  if self.mode == L_PetConst.PetDuelFormationType.pvpMatch then
    for id = 1, 8 do
      table.insert(enemySlotItem, {
        petCfgId = 0,
        cellMode = L_PetConst.PetDuelEntranceCellMode.PreparePvp,
        catchItem = 0
      })
    end
  elseif self.mode == L_PetConst.PetDuelFormationType.pvpInvite then
    local enemyInfo = C_PetDuelArenaManager.GetPetDuelArenaPvpEnemyFormationInfo()
    local enemyHeroId = enemyInfo.hero
    local enemyPets = enemyInfo.pet_guids
    for i = 1, 8 do
      local catch_Item = 0
      local cellMode = L_PetConst.PetDuelEntranceCellMode.PrepareEnemy
      if i <= enemyPets.Count then
        local enemyPet = enemyPets[i - 1]
        if 0 < enemyPet.id then
          catch_Item = enemyPet.catchItem and enemyPet.catchItem or 0
          cellMode = L_PetConst.PetDuelEntranceCellMode.PreparePvp
        end
      end
      table.insert(enemySlotItem, {
        petCfgId = 0,
        cellMode = cellMode,
        catchItem = catch_Item
      })
    end
  end
  self:refreshFixedCellList(self.bind.list_enemyPet, enemySlotItem)
end

function cls:getRandomMap(t)
  local keys = {}
  for k in pairs(t) do
    table.insert(keys, k)
  end
  local randomKey = keys[math.random(1, #keys)]
  return randomKey
end

function cls:onBtnStartDuel()
  if self.gameMode == L_PetConst.PetDuelGameType.Arena then
    if self.dungeonId == 0 or self.mode == L_PetConst.PetDuelFormationType.pvpMatch then
      local dungeonData = _dungeonTpl:getKiboArenaPvpDungeonData()
      self.dungeonId = self:getRandomMap(dungeonData)
    end
    self:saveFormationInfoNew()
    self:applyFormationSlot()
    self.noSave = true
    C_PetDuelArenaManager.ReqEnterKiboArenaGame(self.dungeonId)
    return
  end
  if self.Cond_notAllPetUseable then
    L_FlyMsgManager:showNormalMsgByKey("notice_pagePetPrepareDuel_05")
    return
  end
  if not self.Cond_miniKiboNum then
    L_FlyMsgManager:showNormalMsgByKey("notice_pagePetPrepareDuel_02", {
      [0] = self.minimumKibo
    })
    return
  end
  if not self.Cond_skillUsable then
    L_FlyMsgManager:showNormalMsgByKey("notice_pagePetPrepareDuel_03")
    return
  end
  if not C_IntegrateMgr.SystemUnlockModule:CheckAndTip(L_SystemConst.enum.petDuelNpcType) then
    return
  end
  local kiboDuelGroupTpl = L_GameTpl:getKiBoDuelGroupTpl()
  local duelGroup = kiboDuelGroupTpl:getTplById(self.levelId)
  if duelGroup then
    local entrustTypeTpl = L_GameTpl:getDungeonEntrustTypeTpl()
    local tpl = entrustTypeTpl:getTplById(L_Const.EntrustTypeEnum.PetDuel)
    local systemId = entrustTypeTpl:getSystemUnLockId(tpl)
    if not C_IntegrateMgr.SystemUnlockModule:CheckAndTip(systemId) then
      return
    end
  end
  if self.isRestore ~= nil and self.isRestore == true and not string.isEmpty(self.restorePage) then
    c_UIRestore.TagUIRestoreData(self.restorePage)
  end
  C_KiBoDuelLuaWrapper.SetCurrentLevel(self.levelId)
  if C_EntrustStore.GetStore():isActivityEntrustLevel(self.levelId) then
    if self.levelId ~= 0 then
      local buffList = C_EntrustStore.GetStore():getEntrustBuffByLevelId(self.levelId)
      if buffList ~= nil then
        C_KiBoDuelLuaWrapper.SetCurrentLevelBuff(buffList)
      end
      L_GameEventStore:req_CSProtoKiboDuelGetGroup(self.levelId, function()
        if self.levelMode ~= L_PetConst.PetDuelChallengeMode.ChapterLevel then
          return
        end
        local keyWithoutMode = L_PetDuelStore:getLastLevelIdSaveKey()
        C_PlayerPrefsUtility.SetInt(keyWithoutMode, self.levelId)
        local kiBoDuelGroupCfg = _kiboDuelGroupTpl:getTplById(self.levelId)
        local chapterId = _kiboDuelGroupTpl:getChapterId(kiBoDuelGroupCfg)
        local kiBoDuelChapterCfg = _kiboDuelChapterTpl:getTplById(chapterId)
        local keyWithMode = L_PetDuelStore:getLastLevelIdSaveKey(_kiboDuelChapterTpl:getModeId(kiBoDuelChapterCfg))
        C_PlayerPrefsUtility.SetInt(keyWithMode, self.levelId)
      end)
    else
      errorf("活动" .. "not found activityId for levelId" .. tostring(self.levelId), 2)
    end
    return
  end
  L_PetDuelStore:req_CSProtoKiboDuelStart(self.levelId, function()
    if self.levelMode ~= L_PetConst.PetDuelChallengeMode.ChapterLevel then
      return
    end
    local keyWithoutMode = L_PetDuelStore:getLastLevelIdSaveKey()
    C_PlayerPrefsUtility.SetInt(keyWithoutMode, self.levelId)
    local kiBoDuelGroupCfg = _kiboDuelGroupTpl:getTplById(self.levelId)
    local chapterId = _kiboDuelGroupTpl:getChapterId(kiBoDuelGroupCfg)
    local kiBoDuelChapterCfg = _kiboDuelChapterTpl:getTplById(chapterId)
    local keyWithMode = L_PetDuelStore:getLastLevelIdSaveKey(_kiboDuelChapterTpl:getModeId(kiBoDuelChapterCfg))
    C_PlayerPrefsUtility.SetInt(keyWithMode, self.levelId)
  end)
end

function cls:onStartMatch()
  if not self.enemyPlayerId then
    if not self.match then
      if self.isRank then
        if C_PetDuelArenaManager.CheckAndTipIsInMatchTime() then
          self:handleStartMatch()
        end
      else
        self:handleStartMatch()
      end
    end
  elseif self.gameMode == L_PetConst.PetDuelGameType.Arena then
    C_PetDuelArenaManager.ReqEnterKiboArenaGame(self.dungeonId)
    return
  end
end

function cls:onCancelMatch()
  if not self.enemyPlayerId and self.match then
    self:handleCancelMatch()
    C_PetDuelArenaManager.ReqStartMatchKiboArenaGamePvp(false, self.dungeonId, nil)
  end
end

function cls:onReady()
  if self._readyCD then
    return
  end
  if not self.ready and self.enemyPlayerId then
    self:_startReadyCD()
    self:handleReady(true)
    if self.enemyUIStatus == L_PetConst.PetDuelPlayerState.Ready then
      self:onStartGameCountdown()
    end
  end
end

function cls:onCancelReady()
  if self._readyCD then
    return
  end
  if self.ready and self.enemyPlayerId then
    self:_startReadyCD()
    self:handleReady(false)
    if self.onStartGameCD then
      self:handleCancelStartGameCountdown()
    end
  end
end

function cls:_startReadyCD()
  self._readyCD = true
  L_TimerManager:newOrResetTimer(self, "readyCD", function()
    self._readyCD = false
  end, 0.5, 1)
end

function cls:onStartGameCountdown()
  if self.onStartGameCD then
    return
  end
  L_TimerManager:stopTimer(self, "cancelCountdownDelay")
  L_AudioUtil.playSound("Play_SFX_System_QiboBattle_20_Countdown")
  self.bind.active_multiBg = true
  self.bind.active_startGameRoot = true
  C_IntegrateMgr.TopBarModule:SetTopBarVisible(false)
  self.bindComponents.PrepareRoot_upLayerAnim:Play("anim_PrepareRoot_upLayer_in")
  self.onStartGameCD = true
  self.startGameTimer = _gameConstTpl:getData("KIBO_DUEL_PVP_INVITE_PALY_COUNTDOWN", L_Const.GameTplType.int)
  self.bind.txt_startGameCounter = tostring(self.startGameTimer)
  L_TimerManager:newOrResetTimer(self, "petDuelPvpCountdown", function()
    self.startGameTimer = self.startGameTimer - 1
    if self.startGameTimer <= 0 then
      L_TimerManager:stopTimer(self, "petDuelPvpCountdown")
    end
    self.bind.txt_startGameCounter = tostring(self.startGameTimer)
  end, 1, -1)
end

function cls:handleCancelStartGameCountdown()
  self.onStartGameCD = false
  self.bindComponents.PrepareRoot_upLayerAnim:Play("anim_PrepareRoot_upLayer_out")
  L_TimerManager:newOrResetTimer(self, "cancelCountdownDelay", function()
    self.bind.active_multiBg = false
    C_IntegrateMgr.TopBarModule:SetTopBarVisible(true)
    self.bind.active_startGameRoot = false
  end, 0.233, 1)
  L_TimerManager:stopTimer(self, "petDuelPvpCountdown")
end

function cls:handleStartMatch()
  self.match = true
  self.bind.active_rootMatchNode = true
  self.bind.active_multiBg = true
  C_IntegrateMgr.TopBarModule:SetTopBarVisible(false)
  self.bind.active_btnCancelMatch = true
  self.curAudio = L_AudioUtil.playSound("Play_SFX_System_QiboBattle_21_Matching")
  self.bindComponents.PrepareRoot_upLayerAnim:Play("anim_PrepareRoot_upLayer_in")
  self.matchTimer = 0
  self.bind.txt_matchTime = L_WordsTpl:getValue("notice_pageMultiDungeonMatching_06") .. " (" .. tostring(self.matchTimer) .. "s)"
  L_TimerManager:newOrResetTimer(self, "petDuelPvpMatch", function()
    self.matchTimer = self.matchTimer + 1
    if self.isRank and not C_PetDuelArenaManager.CheckAndTipIsInMatchTime() then
      self:handleCancelMatch()
      C_PetDuelArenaManager.ReqStartMatchKiboArenaGamePvp(false, self.dungeonId, nil)
    end
    self.bind.txt_matchTime = L_WordsTpl:getValue("notice_pageMultiDungeonMatching_06") .. " (" .. tostring(self.matchTimer) .. "s)"
  end, 1, -1)
  C_PetDuelArenaManager.ReqStartMatchKiboArenaGamePvp(true, self.dungeonId, nil)
end

function cls:handleCancelMatch()
  self.match = false
  C_PetDuelArenaManager.ReqStartMatchKiboArenaGamePvp(false, self.dungeonId, nil)
  self.bindComponents.PrepareRoot_upLayerAnim:Play("anim_PrepareRoot_upLayer_out")
  L_AudioUtil.stopSound(self.curAudio)
  self.curAudio = nil
  L_AudioUtil.playSound("Play_SFX_System_QiboBattle_22_Cancel")
  L_AudioUtil.playSound("Play_SFX_System_QiboBattle_21_Matching_Stop")
  L_TimerManager:newOrResetTimer(self, "cancelMatchDelay", function()
    self.bind.active_btnCancelMatch = false
    self.bind.active_btnBlack = true
    self.bind.active_rootMatchNode = false
    self.bind.active_multiBg = false
    C_IntegrateMgr.TopBarModule:SetTopBarVisible(true)
  end, 0.233, 1)
  L_TimerManager:stopTimer(self, "petDuelPvpMatch")
end

function cls:handleReady(isReady)
  self.ready = isReady
  C_IntegrateMgr.TopBarModule:SetTopBarVisible(not isReady)
  self.bind.active_btnCancelMatch = isReady
  if isReady then
    self.modules.module_playerReady:setPlayerState(L_PetConst.PetDuelPlayerState.Ready)
  else
    self.modules.module_playerReady:setPlayerState(L_PetConst.PetDuelPlayerState.unReady)
  end
end

function cls:closeCheck()
  if self.gameMode == L_PetConst.PetDuelGameType.Arena and L_PetDuelStore:checkCostCondition(self.curFormationPetData[self.selectFormationSlotId]) then
    self:showCostConfirmTips(function()
      self:revertArenaFormationSlotData(self.selectFormationSlotId)
      self.setSelectTabIdCallBack(L_FormationConst.FormationType.world)
    end)
    return false
  end
  return true
end

function cls:backToMainHandle()
  if self.ready or self.bind.active_multiBg or self.match or self.bind.active_matchSucRoot then
    return
  end
  L_UI:backToRoot()
end

function cls:escHandle()
  if self.isPlayingAnimation == true then
    return
  end
  if self.ready or self.bind.active_multiBg or self.match or self.bind.active_matchSucRoot then
    return
  end
  if self.bind.active_heroGrid then
    if self.isLoadingHero then
      return
    end
    self:onBtnChangeHero(false)
    return
  end
  if self.isSubFormation then
    if self.gameMode == L_PetConst.PetDuelGameType.Arena and L_PetDuelStore:checkCostCondition(self.curFormationPetData[self.selectFormationSlotId]) then
      self:showCostConfirmTips(function()
        self.noSave = true
        if self.dontBack2RootWhenClose then
          L_UI:close(self.pageName)
          return
        end
        L_UI:backToRoot()
      end)
      return
    end
    if self.dontBack2RootWhenClose then
      L_UI:close(self.pageName)
      return
    end
    L_UI:backToRoot()
    return
  end
  if self.bind.module_petDuelPetEditName == "modulePetDuelPetEdit" then
    local petEditModule = self.modules.module_petDuelPetEdit and self.modules.module_petDuelPetEdit.modulePetDuelPetEdit
    local showedConfirmDialog = false
    if petEditModule then
      if petEditModule.tryHandleGamepadEsc and petEditModule:tryHandleGamepadEsc() then
        return
      end
      showedConfirmDialog = petEditModule:cancelEdit()
    end
    local areaSm = C_UIPageAreaStateMachine.instance
    local defaultAreaName = C_UIInputActionBinding.DEFAULT_AREA_NAME
    local curArea = areaSm.CurrentState
    if curArea and curArea.pageName == self.pageName and curArea.areaName ~= defaultAreaName then
      if curArea.areaName == TIP_AREA then
        areaSm:Pop()
        curArea = areaSm.CurrentState
      end
      if curArea and curArea.pageName == self.pageName then
        local areaName = curArea.areaName
        if areaName == PET_LEFT_AREA or areaName == PET_RIGHT_AREA then
          areaSm:Pop()
        end
      end
    end
    return
  end
  L_UI:close(self.pageName)
end

function cls:show()
  if not self.isSubFormation then
    C_UISceneManager.SetSceneVisible()
    C_UISceneManager.SetUISceneEntryType(C_EUISceneType.PetDuel)
  end
  if L_CommonUtil.isValid(self.petDuelFormationSceneGo) then
    L_CommonUtil.setObjActive(self.petDuelFormationSceneGo, true)
    C_UIMgr.CloseCutin()
  end
  self:initCommonTopModule()
  if self.heroPosition and self.heroParent then
    self.heroParent.position = self.heroPosition
  end
  if self.hideCallback then
    self.hideCallback(true)
  end
end

function cls:_resolveGamepadNavigationBinding()
  if self.bind.module_petDuelPetEditName == "modulePetDuelPetEdit" then
    local petEditModule = self.modules.module_petDuelPetEdit and self.modules.module_petDuelPetEdit.modulePetDuelPetEdit
    if petEditModule and petEditModule.isShow and petEditModule.bindComponents and petEditModule.bindComponents.UINavigationBinding then
      return petEditModule.bindComponents.UINavigationBinding
    end
  end
  if self.bindComponents and self.bindComponents.UINavigationBinding then
    return self.bindComponents.UINavigationBinding
  end
  return nil
end

function cls:hide()
  if L_CommonUtil.isValid(self.petDuelFormationSceneGo) then
    L_CommonUtil.setObjActive(self.petDuelFormationSceneGo, false)
    self:recycleEffectModel()
    self:recycleNpcEffectModel()
  end
  if self.heroParent then
    self.heroPosition = self.heroParent.position
  end
  if self.hideCallback then
    self.hideCallback(false)
  end
end

function cls:close(options)
  if self.match then
    self:handleCancelMatch()
  elseif self.mode == L_PetConst.PetDuelFormationType.pvpMatch then
    C_PetDuelArenaManager.ReqStartMatchKiboArenaGamePvp(false, self.dungeonId, nil)
  end
  if self.entity then
    self.entity:onDestroy()
    self.entity = nil
  end
  if self.curAudio then
    L_AudioUtil.stopSound(self.curAudio)
    self.curAudio = nil
  end
  if self.curAudioBg then
    L_AudioUtil.stopSound(self.curAudioBg)
    self.curAudioBg = nil
  end
  if self.isSubFormation and self.closeCallback then
    self.closeCallback()
  end
  if L_UI:checkPageOpen("pageKiboDuelInviteWaiting") then
    L_UI:close("pageKiboDuelInviteWaiting")
  end
  if self.controllerAssetHandle then
    C_LuaUtility.ReleasePlayableController(self.controllerAssetHandle)
    self.controllerAssetHandle = nil
  end
  L_ShortCutManager:removeShortCut(self.pageName)
  if not self.isCallClose and self.enemyPlayerId and not self.bind.active_multiBg and (self.mode == L_PetConst.PetDuelFormationType.pvpMatch or self.mode == L_PetConst.PetDuelFormationType.pvpInvite) then
    C_PetDuelArenaManager.ReqLeaveRoom()
  end
  if not self.isSubFormation then
    self:recycleEffectModel()
    self:recycleNpcEffectModel()
    self:recycleFakeLight()
    L_UIModelMgr:RecycleHeroEnvironment()
    L_UIModelMgr:RecycleHeroModel()
    L_UIModelMgr:RecycleViceHeroModel()
    self:recycleEnemyPlayerModel()
    C_UISceneManager.SetSceneVisible()
  end
  if not self.noSave and self.bind.module_petDuelPetEditName ~= "modulePetDuelPetEdit" then
    self:saveFormationInfoNew()
    self:applyFormationSlot()
  end
  if self._unityEvent and self._eventCb then
    self._unityEvent:RemoveListener(self._eventCb)
    self._unityEvent = nil
    self._eventCb = nil
  end
  L_TimerManager:clearTimer(self)
  self:unRegisterEventListeners()
  self._onClick_prepareFormation = nil
  self._onClick_previewFormation = nil
  self._petEditContext = nil
  self.curFormationPetData = nil
  self.curFormationHeroData = nil
  self.curFormationSkillData = nil
  local list = C_VarList:Get()
  list:AddString("pagePetDuelMain")
  C_WorldEvent.instance:Dispatch(C_EWorldEvent.OnInteractPageClose, list)
  cls.super.close(self, options)
end

function cls:check(options, callback)
  if AzurWorld.FunctionModuleForbidMgr:CheckIsFunctionModuleForbid(C_EForbidModuleType.KiboDuel, true) then
    callback(false)
    return
  end
  if C_IntegrateMgr.SystemUnlockModule:CheckBanSystemAndTip(L_SystemConst.enum.petDuelTask) then
    callback(false)
    return
  end
  if C_IntegrateMgr.SystemUnlockModule:CheckBanSystemAndTip(L_SystemConst.enum.petDuelNpcType) then
    callback(false)
    return
  end
  callback(true)
end

function cls:destroy()
  cls.super.destroy(self)
  if self.controllerAssetHandle then
    C_LuaUtility.ReleasePlayableController(self.controllerAssetHandle)
    self.controllerAssetHandle = nil
  end
end

return cls
