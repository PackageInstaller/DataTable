local this = {}
local _worldDifficultyCityTpl = L_GameTpl:getWorldDifficultyCityTpl()

function this:init()
  this.super.init(self)
  self:unRegisterUnlockConditions()
  if self._listeningEnterGame then
    L_GameStore:unListenCallFunc(L_GameStore.event.enterGame, self.onEnterGame, self)
    self._listeningEnterGame = false
  end
  self.data = {
    itemDic = {}
  }
  self.unlockConditionNodeDic = {}
  self.autoSwitchingMapDic = {}
  self.pendingAutoSwitchLvDic = {}
  self.unlockConditionsRegistered = false
  L_GameStore:listenCallFunc(L_GameStore.event.enterGame, self.onEnterGame, self)
  self._listeningEnterGame = true
end

function this:onEnterGame()
  self:tryRegisterUnlockConditions()
end

function this:tryRegisterUnlockConditions()
  if self.unlockConditionsRegistered then
    return
  end
  if not L_GameStore:isEntered() then
    return
  end
  self.unlockConditionsRegistered = true
  self:registerUnlockConditions()
end

function this:unRegisterUnlockConditions()
  if self.unlockConditionNodeDic == nil then
    return
  end
  for key, node in pairs(self.unlockConditionNodeDic) do
    L_ConditionManager:unRegist(node, key)
  end
  self.unlockConditionNodeDic = {}
end

function this:registerUnlockConditions()
  for mapId, tpls in pairs(_worldDifficultyCityTpl.levelDic) do
    for difficultLv, tpl in pairs(tpls) do
      if not table.isEmpty(tpl.condition) and not L_ConditionManager:isComplete(tpl.condition) then
        local key = self:getUnlockConditionKey(mapId, difficultLv)
        self.unlockConditionNodeDic[key] = L_ConditionManager:registGroup(key, tpl.condition, self.onUnlockConditionComplete, self)
      end
    end
  end
end

function this:getUnlockConditionKey(mapId, difficultLv)
  return string.format("worldMapLvUnlock_%d_%d", mapId, difficultLv)
end

function this:onUnlockConditionComplete(isComplete)
  if not isComplete then
    return
  end
  self:refreshUnlockConditionNodes()
end

function this:refreshUnlockConditionNodes()
  local autoSwitchLvDic = {}
  for mapId, tpls in pairs(_worldDifficultyCityTpl.levelDic) do
    for difficultLv, tpl in pairs(tpls) do
      local key = self:getUnlockConditionKey(mapId, difficultLv)
      if self.unlockConditionNodeDic[key] ~= nil and L_ConditionManager:isComplete(tpl.condition) then
        L_ConditionManager:unRegist(self.unlockConditionNodeDic[key], key)
        self.unlockConditionNodeDic[key] = nil
        if difficultLv > self:getNowLevel(mapId) and (autoSwitchLvDic[mapId] == nil or difficultLv > autoSwitchLvDic[mapId]) then
          autoSwitchLvDic[mapId] = difficultLv
        end
      end
    end
  end
  for mapId, difficultLv in pairs(autoSwitchLvDic) do
    self:tryAutoSwitchUnlockDifficulty(mapId, difficultLv)
  end
end

function this:state()
  return {}
end

function this:getInfoByMapId(mapId)
  for k, v in pairs(self.data.itemDic) do
    if v.mapId == mapId then
      return v
    end
  end
  return nil
end

function this:getMapsMinDifficultLevel(mapId)
  return _worldDifficultyCityTpl:getMapsMinDifficultLevel(mapId)
end

function this:printAllInfoData()
  for k, v in pairs(self.data.itemDic) do
    printf("map lv", "map_id:" .. tostring(v.mapId))
    for k2, v2 in pairs(v.reddotFinished) do
      printf("map lv", "reddot map lv" .. tostring(v2))
    end
  end
  return nil
end

function this:getNowLevel(mapId)
  local mapInfo = self:getInfoByMapId(mapId)
  if mapInfo and mapInfo.difficulty then
    return mapInfo.difficulty
  else
    return _worldDifficultyCityTpl:getMapsMinDifficultLevel(mapId)
  end
end

function this:getLastLevel()
  return self.lastLevel
end

function this:setLastLevel(level)
  self.lastLevel = level
end

function this:getNeedShowLevel(mapId)
  local mapInfo = self:getInfoByMapId(mapId)
  return mapInfo and mapInfo.needShowLevel or false
end

return this
