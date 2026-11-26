local this = class("playerStore", G_BaseStore)
this.event = {
  refreshBaseInfo = "refrshBase",
  refreshAttr = "refreshAttr",
  syncAttrInfoComplete = "syncAttrInfoComplete",
  syncActAttrInfoComplete = "syncActAttrInfoComplete",
  refreshMapInfo = "refreshMapInfo",
  refreshModAvatar = "refreshModAvatar",
  modAvatarLoadFinish = "modAvatarLoadFinish",
  refreshPlayerStatus = "playerStore_refreshPlayerStatus",
  refreshMountStatus = "refreshMountStatus",
  playerLevelUp = "playerLevelUp",
  playerExpUp = "playerExpUp",
  refreshHeroListAndToggleModuleShowState = "refreshHeroListAndToggleModuleShowState"
}
this:importPartialClass(require(L_R.store .. "player.playerState"))
this:importPartialClass(require(L_R.store .. "player.playerAction"))

function this:clear()
  self:unregisterFlymsgCancelled()
  this.super.clear(self)
  if self.staminaTimer then
    Timer.remove(self.staminaTimer)
    self.staminaTimer = nil
  end
  self.expPopupBlocks = {}
  self.expPopupBlockCount = 0
  self.expMsgPending = false
  self.deferredExpParam = nil
  self.expMsgQueued = false
  self.expMsgOngoing = false
  self.expMsgQueuedIsReplay = false
  self.expMsgUuid = nil
end

function this:setPlayerName(name)
  self.data.baseInfo.playerName = name
end

function this:isPlayerLogin()
  return self.data.baseInfo.id ~= nil
end

function this:ResetExpUp(isBlock)
  self.expUpParam.isExpUpBlock = isBlock
  self.expUpParam.lastLv = self.data.baseInfo.lv
end

function this:beginExpPopupBlock()
  self.expPopupBlockSerial = (self.expPopupBlockSerial or 0) + 1
  local token = self.expPopupBlockSerial
  self.expPopupBlocks = self.expPopupBlocks or {}
  self.expPopupBlocks[token] = true
  self.expPopupBlockCount = (self.expPopupBlockCount or 0) + 1
  self:tracePlayerExp("block_begin", "token=" .. token)
  return token
end

function this:endExpPopupBlock(token)
  if not self.expPopupBlocks or not self.expPopupBlocks[token] then
    self:tracePlayerExp("block_end_ignored", "token=" .. tostring(token))
    return
  end
  self.expPopupBlocks[token] = nil
  self.expPopupBlockCount = self.expPopupBlockCount - 1
  self:tracePlayerExp("block_end", "token=" .. token)
  if self.expPopupBlockCount == 0 and self.deferredExpParam then
    local deferred = self.deferredExpParam
    self.deferredExpParam = nil
    self.expMsgPending = false
    self:mergeExpPopupChange(deferred.fromLv, deferred.fromExp, deferred.toLv, deferred.toExp)
  end
end

function this:tracePlayerExp(stage, detail)
  local base = self.data.baseInfo
  local popup, total = self.expUpParam or {}, self.totalExpParam or {}
  local deferred = self.deferredExpParam or {}
  C_MJLog.LogInfo(string.format("[PlayerExpTrace] %s %s actual=%s/%s popup=%s/%s->%s/%s next=%s/%s->%s/%s deferred=%s/%s->%s/%s queued=%s ongoing=%s replay=%s pending=%s blocks=%s uuid=%s", stage, detail or "", tostring(base.lv), tostring(base.exp), tostring(popup.lastLv), tostring(popup.lastExp), tostring(popup.curLv), tostring(popup.curExp), tostring(total.fromLv), tostring(total.fromExp), tostring(total.toLv), tostring(total.toExp), tostring(deferred.fromLv), tostring(deferred.fromExp), tostring(deferred.toLv), tostring(deferred.toExp), tostring(self.expMsgQueued), tostring(self.expMsgOngoing), tostring(self.expMsgQueuedIsReplay), tostring(self.expMsgPending), tostring(self.expPopupBlockCount), tostring(self.expMsgUuid)))
end

function this:refreshBaseInfo(baseInfo)
  local lastExp = self.data.baseInfo.exp
  table.merge(self.data.baseInfo, baseInfo)
  if baseInfo.lv or baseInfo.exp then
    self:tracePlayerExp("sync_basic", "lv=" .. tostring(baseInfo.lv) .. " exp=" .. tostring(baseInfo.exp))
    self:refreshExpUpParam(lastExp)
  end
  C_EntityManager.AVATAR_OBJ_MODEL_INDEX = L_GameUtil.getHeroModelConstId()
  self:call(self.event.refreshBaseInfo)
  if baseInfo.scene_showcase then
    L_SituationStore:sync_situationData(baseInfo.scene_showcase)
  end
end

function this:resetTotalExpParam()
  self.totalExpParam = {
    fromExp = 0,
    fromLv = 0,
    toExp = 0,
    toLv = 0,
    isLevelUp = false
  }
end

function this:unregisterFlymsgCancelled()
  if self._flymsgCancelManager and self._flymsgCancelHandler then
    self._flymsgCancelManager:UnregisterEvent(CS.Lens.Gameplay.Managers.EventFlymsg.ECancelledFlymsg, self._flymsgCancelHandler)
  end
  self._flymsgCancelManager = nil
  self._flymsgCancelHandler = nil
end

function this:ensureFlymsgCancelledListener()
  local manager = AzurWorld.FlymsgManager
  if self._flymsgCancelManager ~= manager then
    self:unregisterFlymsgCancelled()
    self._flymsgCancelHandler = handler(self, self.onFlymsgCancelled)
    manager:RegisterEvent(CS.Lens.Gameplay.Managers.EventFlymsg.ECancelledFlymsg, self._flymsgCancelHandler)
    self._flymsgCancelManager = manager
    self:tracePlayerExp("cancel_listener_bound")
  end
  return manager
end

function this:enqueueExpUpMsg()
  local manager = self:ensureFlymsgCancelledListener()
  self.expMsgQueued = true
  self.expMsgQueuedIsReplay = false
  self.expMsgUuid = nil
  self:tracePlayerExp("enqueue")
  manager:Enqueue("playerExpUp_flyMsg", {})
end

function this:onExpUpMsgStart(uuid)
  self.expMsgUuid = uuid
  self.expMsgOngoing = true
  self.expMsgQueued = false
  self.expMsgQueuedIsReplay = false
  self:tracePlayerExp("start")
end

function this:onExpUpMsgEnd(didRequeue, uuid)
  if not self.expMsgOngoing or uuid and self.expMsgUuid ~= uuid then
    self:tracePlayerExp("end_ignored", "uuid=" .. tostring(uuid))
    return
  end
  self:tracePlayerExp("end", "requeue=" .. tostring(didRequeue))
  self.expMsgOngoing = false
  if didRequeue then
    self.expMsgQueued = true
    self.expMsgQueuedIsReplay = true
    return
  end
  self.expMsgUuid = nil
  self.expMsgQueued = false
  self.expMsgQueuedIsReplay = false
  if not math.isEmpty(self.totalExpParam.fromLv) then
    self.expUpParam = {
      curLv = self.totalExpParam.toLv,
      curExp = self.totalExpParam.toExp,
      lastLv = self.totalExpParam.fromLv,
      lastExp = self.totalExpParam.fromExp,
      isLevelUp = self.totalExpParam.toLv > self.totalExpParam.fromLv
    }
    self:resetTotalExpParam()
    self:enqueueExpUpMsg()
  else
    self.expUpParam.lastLv = self.expUpParam.curLv
    self.expUpParam.lastExp = self.expUpParam.curExp
    self:resetTotalExpParam()
  end
end

function this:onFlymsgCancelled(_, args)
  local name, uuid = args:GetString(0), args:GetInt(1)
  if name ~= "playerExpUp_flyMsg" then
    return
  end
  if not self.expMsgQueued and not self.expMsgOngoing then
    return
  end
  if uuid ~= 0 and self.expMsgUuid and self.expMsgUuid ~= uuid then
    return
  end
  self.expMsgCancelSerial = (self.expMsgCancelSerial or 0) + 1
  self:tracePlayerExp("cancel", "name=" .. name .. " uuid=" .. uuid .. " reason=" .. args:GetString(2))
  self.expMsgQueued = false
  self.expMsgOngoing = false
  self.expMsgQueuedIsReplay = false
  self.expMsgUuid = nil
  self:resetTotalExpParam()
  local base = self.data.baseInfo
  self.expUpParam = {
    lastLv = base.lv,
    lastExp = base.exp,
    curLv = base.lv,
    curExp = base.exp,
    isLevelUp = false
  }
end

function this:refreshExpUpParam(lastExp, syncCancelSerial)
  local cancelSerial = syncCancelSerial or self.expMsgCancelSerial or 0
  local lastLv = self.lastLv
  local curLv, curExp = self.data.baseInfo.lv, self.data.baseInfo.exp
  local maxLv = L_GameTpl:getPlayerLevelTpl():getMaxLevel()
  local wasAlreadyMax = not math.isEmpty(lastLv) and lastLv >= maxLv
  self:tracePlayerExp("refresh", "from=" .. tostring(lastLv) .. "/" .. tostring(lastExp))
  if not math.isEmpty(lastLv) then
    if lastLv < curLv then
      self:call(self.event.playerLevelUp, lastLv)
      for i = lastLv + 1, curLv do
        L_ReddotManager:markNew(L_ReddotManager.DotDef.LevelUnlockHomeContent, i)
      end
      L_GameUtil.LogClientADEvent("user_levelup", {level = curLv})
    elseif curLv == lastLv and lastExp ~= curExp then
      self:call(self.event.playerExpUp, lastExp)
    end
  end
  self.lastLv = curLv
  if cancelSerial ~= (self.expMsgCancelSerial or 0) then
    if 0 < (self.expPopupBlockCount or 0) and (not wasAlreadyMax or not (curLv >= maxLv)) and (lastLv ~= curLv or lastExp ~= curExp) then
      self:deferExpPopupChange(lastLv, lastExp, curLv, curExp)
    end
    self:tracePlayerExp("skip_cancelled_during_refresh")
    return
  end
  if math.isEmpty(self.expUpParam.lastLv) then
    self.expUpParam = {
      lastLv = curLv,
      lastExp = curExp,
      curLv = curLv,
      curExp = curExp,
      isLevelUp = false
    }
    self:tracePlayerExp("initialize")
    return
  end
  if wasAlreadyMax and curLv >= maxLv then
    if not self.expMsgQueued and not self.expMsgOngoing and not self.expMsgPending then
      self.expUpParam = {
        lastLv = curLv,
        lastExp = curExp,
        curLv = curLv,
        curExp = curExp,
        isLevelUp = false
      }
    end
    self:tracePlayerExp("skip_max_level")
    return
  end
  if lastLv == curLv and lastExp == curExp then
    self:tracePlayerExp("skip_unchanged")
    return
  end
  if 0 < (self.expPopupBlockCount or 0) then
    self:deferExpPopupChange(lastLv, lastExp, curLv, curExp)
  else
    self:mergeExpPopupChange(lastLv, lastExp, curLv, curExp)
  end
end

function this:deferExpPopupChange(fromLv, fromExp, toLv, toExp)
  self.deferredExpParam = self.deferredExpParam or {fromLv = fromLv, fromExp = fromExp}
  self.deferredExpParam.toLv = toLv
  self.deferredExpParam.toExp = toExp
  self.expMsgPending = true
  self:tracePlayerExp("defer_change")
end

function this:mergeExpPopupChange(fromLv, fromExp, toLv, toExp)
  if self.expMsgOngoing or self.expMsgQueued and self.expMsgQueuedIsReplay then
    if math.isEmpty(self.totalExpParam.fromLv) then
      self.totalExpParam.fromLv = self.expUpParam.curLv
      self.totalExpParam.fromExp = self.expUpParam.curExp
    end
    self.totalExpParam.toLv = toLv
    self.totalExpParam.toExp = toExp
    self.totalExpParam.isLevelUp = toLv > self.totalExpParam.fromLv
    self:tracePlayerExp("merge_next")
  else
    if not self.expMsgQueued then
      self.expUpParam.lastLv = fromLv
      self.expUpParam.lastExp = fromExp
    end
    self.expUpParam.curLv = toLv
    self.expUpParam.curExp = toExp
    self.expUpParam.isLevelUp = toLv > self.expUpParam.lastLv
    self:tracePlayerExp("merge_pending")
    if not self.expMsgQueued then
      self:enqueueExpUpMsg()
    end
  end
end

function this:refreshModInfo(serverData)
  self.data.modAvatar = require(L_R.store .. "player.data.modAvatar").new()
  self.data.modAvatar.sex = L_PlayerStore:getSex()
  self.data.modAvatar.height = serverData.height
  self.data.modAvatar.skinId = serverData.complexion
  if serverData.avatars then
    for i = 0, serverData.avatars.Count - 1 do
      local avatarType = serverData.avatars[i].avatarType
      local avatarUrl = serverData.avatars[i].avatarUrl
      if avatarType == L_Const.screenShotType.hearHeadImg then
        self.data.modAvatar.headImgUrl = avatarUrl
      elseif avatarType == L_Const.screenShotType.halfBodyImg then
        self.data.modAvatar.halfBodyUrl = avatarUrl
      elseif avatarType == L_Const.screenShotType.battleHeadImg then
        self.data.modAvatar.battleHeadUrl = avatarUrl
      elseif avatarType == L_Const.screenShotType.halfsHeadImg then
        self.data.modAvatar.halfsHeadUrl = avatarUrl
      elseif avatarType == L_Const.screenShotType.circleHeadImg then
        self.data.modAvatar.circleHeadUrl = avatarUrl
      elseif avatarType == L_Const.screenShotType.paintImg then
        self.data.modAvatar.paintUrl = avatarUrl
      elseif avatarType == L_Const.screenShotType.bodyImg then
        self.data.modAvatar.bodyUrl = avatarUrl
      end
    end
  end
  local _AvatarTpl = L_GameTpl:getWardrobeAvatarTpl()
  if serverData.parts then
    for i = 0, serverData.parts.Count - 1 do
      local v = serverData.parts[i]
      local modWardrobe = require(L_R.store .. "player.data.modWardrobe").new()
      modWardrobe.type = v.type
      modWardrobe.colorIds = {}
      if v.colors then
        for ii = 0, v.colors.Count - 1 do
          table.insert(modWardrobe.colorIds, v.colors[ii].colorId)
        end
      end
      self.data.modAvatar.modPartData[v.type] = modWardrobe
    end
  end
  self:call(self.event.refreshModAvatar, serverData)
end

function this:initStaminaRecoverTimer()
  if self.staminaTimer then
    return
  end
  local scale, minus, limit = self:getMinuOrScale()
  if scale == nil or minus == nil then
    return
  end
  if 0 < minus then
    self.staminaTimer = Timer.once(minus, function()
      self:staminaRecoverTimerFunc()
      self.staminaTimer = Timer.repeated(scale, self.staminaRecoverTimerFunc, self)
    end)
  else
    self.staminaTimer = Timer.repeated(scale, self.staminaRecoverTimerFunc, self)
  end
end

function this:getMinuOrScale()
  local recover = self:getCurrency(L_Const.currencyType.staminaRecover)
  if recover == nil then
    return
  end
  local playerLevelTpl = L_GameTpl:getPlayerLevelTpl()
  local limit = tonumber(playerLevelTpl:getStamina(playerLevelTpl:getTplById(L_PlayerStore:getLv())))
  local scale = tonumber(L_GameConstTpl:getData("STAMINA_TIME", L_Const.GameTplType.int))
  local minus = scale + recover.attr_val - L_TimeUtil.getServerTime()
  return scale, minus, limit
end

function this:staminaRecoverTimerFunc()
  L_PlayerStore:req_SyncStamina()
end

function this:modifyDisplayHero(hero)
  self.data.baseInfo.info.hero = {}
  for i, v in ipairs(hero) do
    local heroData = L_HeroStore:getHero(v.hero_id)
    local configId = L_HeroStore:getHeroConfigId(heroData)
    table.insert(self.data.baseInfo.info.hero, {
      id = v.hero_id,
      lv = L_HeroStore:getHeroLevel(heroData),
      config = configId,
      pos = v.pos,
      skin = v.skin
    })
  end
end

function this:modifyDisplayPet(pet)
  self.data.baseInfo.info.pet = {}
  for i, v in ipairs(pet) do
    local petData = L_PetStore:getPetItem(v.pet_guid)
    table.insert(self.data.baseInfo.info.pet, {
      guid = v.pet_guid,
      id = petData.id,
      lv = petData.lv,
      pos = v.pos
    })
  end
end

function this:getIsNewPlayer()
  local playerName = self:getPlayerName()
  local isNew = string.find(playerName, "&") == 1
  return isNew
end

function this:getPlayerModData(sex)
  if self:getIsNewPlayer() then
    return self:getDefaultData(sex)
  end
  local modAvatar = AzurWorld.avatarMgr:GetSelfData()
  if modAvatar then
    return modAvatar
  end
  return self:getDefaultData(sex)
end

function this:getDefaultData(sex)
  if math.isEmpty(sex) or sex < 1 then
    sex = 2
  end
  return AzurWorld.avatarMgr:GetDefaultData(sex)
end

return this
