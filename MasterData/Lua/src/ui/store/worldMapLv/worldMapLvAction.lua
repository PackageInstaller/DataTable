local this = {}
local _worldDifficultyCityTpl = L_GameTpl:getWorldDifficultyCityTpl()

function this:req_worldMapLevel(mapid, level, callback)
  local data = {map_id = mapid, difficulty = level}
  L_Net:sendMessage(MsgGenCode.CSProtoWorldDifficultySwitch, data, function(rspData, errorCode)
    if callback ~= nil then
      callback(rspData, errorCode)
    end
  end)
end

function this:req_worldMapReddot(mapid, level, callback)
  local data = {
    u32s = {
      mapid,
      level,
      1
    }
  }
  L_Net:sendMessage(MsgGenCode.CSProtoWorldDifficultyRedPointSet, data, function(rspData, errorCode)
    if callback ~= nil then
      callback(rspData, errorCode)
    end
  end)
end

function this:tryAutoSwitchUnlockDifficulty(mapid, level)
  if self.autoSwitchingMapDic[mapid] then
    local pendingLv = self.pendingAutoSwitchLvDic[mapid]
    if pendingLv == nil or level > pendingLv then
      self.pendingAutoSwitchLvDic[mapid] = level
    end
    return
  end
  self.autoSwitchingMapDic[mapid] = true
  self:req_worldMapLevel(mapid, level, function(rspData, errorCode)
    self.autoSwitchingMapDic[mapid] = nil
    local pendingLv = self.pendingAutoSwitchLvDic[mapid]
    self.pendingAutoSwitchLvDic[mapid] = nil
    if errorCode ~= L_Const.errorCode.ErrCodeSucc then
      if pendingLv ~= nil then
        self:tryAutoSwitchUnlockDifficulty(mapid, pendingLv)
      end
      return
    end
    local mapInfo = self:getInfoByMapId(mapid)
    if mapInfo == nil then
      mapInfo = require(L_R.store .. "worldMapLv.worldMapLvItem").new()
      mapInfo.mapId = mapid
      table.insert(self.data.itemDic, mapInfo)
    end
    mapInfo.difficulty = level
    mapInfo.needShowLevel = false
    C_GlobalParamManager.SetMapIdWorldLvDic(mapid, level)
    L_CommonUtil.setLocalValue("mapWorldLv" .. tostring(mapid), level)
    C_PlayerPrefsUtility.SetInt("mapWorldLv" .. tostring(mapid), level)
    if pendingLv ~= nil and pendingLv > level then
      self:tryAutoSwitchUnlockDifficulty(mapid, pendingLv)
      return
    end
    L_UI:open("PageWorldLevelChange", {
      mapId = mapid,
      difficultLv = level,
      txtLevel = L_Const.Number2Roma[level]
    })
  end)
end

function this:rsp_syncWorldMapLevel(data)
  if data.send_type == 0 then
    self.data = {
      itemDic = {}
    }
  end
  local needRefreshReddot = false
  if data == nil or data.infos == nil then
    self:tryRegisterUnlockConditions()
    return
  end
  for k, v in pairs(data.infos) do
    local mapId = v.map_id
    local item = self:getInfoByMapId(v.map_id)
    local minLevel = _worldDifficultyCityTpl:getMapsMinDifficultLevel(mapId) or 1
    local lvBef = tonumber(L_CommonUtil.getLocalValue("mapWorldLv" .. tostring(mapId))) or minLevel
    if item == nil then
      item = require(L_R.store .. "worldMapLv.worldMapLvItem").new()
      item.mapId = v.map_id
      item.difficulty = v.difficulty
      item.needShowLevel = lvBef ~= v.difficulty
      item.reddotFinished = {}
      if v.redpoints_info ~= nil then
        for k, v2 in pairs(v.redpoints_info) do
          if not table.containsValue(item.reddotFinished, v2.difficulty) then
            table.insert(item.reddotFinished, v2.difficulty)
            needRefreshReddot = true
          end
        end
      end
      table.insert(self.data.itemDic, item)
    else
      item.mapId = v.map_id
      item.difficulty = v.difficulty
      item.needShowLevel = lvBef ~= v.difficulty
      if v.redpoints_info ~= nil then
        for k, v2 in pairs(v.redpoints_info) do
          if not table.containsValue(item.reddotFinished, v2.difficulty) then
            table.insert(item.reddotFinished, v2.difficulty)
            needRefreshReddot = true
          end
        end
      end
    end
    C_GlobalParamManager.SetMapIdWorldLvDic(v.map_id, v.difficulty)
  end
  if needRefreshReddot then
    self:call(self.event.refreshDeddot)
  end
  self:tryRegisterUnlockConditions()
end

return this
