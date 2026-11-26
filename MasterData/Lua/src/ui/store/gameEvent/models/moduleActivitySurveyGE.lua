local this = class("moduleActivitySurveyGE", L_GameEventStore.baseGameEventCls)
local _GameEventRewardTpl = L_GameTpl:getGameEventsRewardTpl()

function this:initData()
  local GameEventTpl = L_GameTpl:getGameEventsTpl()
  local GameEventsKiboSurveyTpl = L_GameTpl:getGameEventsKiboSurveyTpl()
  local tpl = GameEventTpl:getTplById(self.id)
  self._rewardMap = {}
  self._systemId = GameEventTpl:getSystemId(tpl)
  self._dayCfgs = GameEventsKiboSurveyTpl:getGroupData(self._systemId) or {}
  self._surveyCidDataMap = {}
end

function this:populate(protoData)
  local kibo_survey = protoData.kibo_survey or {}
  for _, info in pairs(kibo_survey.data or {}) do
    self._surveyCidDataMap[info.survey_id] = info
  end
  self._unlockDayCfgs = self:_GetUnlockDayCfgs()
end

function this:SetActivityReward(rewards)
  self._rewardMap = {}
  local hasTip = false
  for _, info in pairs(rewards or {}) do
    info.state = L_Const.ActivityRewardState[info.state]
    local preInfo = self._rewardMap[info.id]
    local preState = preInfo and preInfo.state or L_Const.ActivityRewardState.ARS_NONE
    self._rewardMap[info.id] = info
    local reward_state11 = info.reward_state
    if info.state == L_Const.ActivityRewardState.ARS_FINISH and AzurWorld.PlayableUnitMgr:IsAnyPlayableRunning() and preState ~= info.state then
      hasTip = true
    end
  end
  if hasTip then
    L_FlyMsgManager:showNormalMsg(wordsTpl:getValue("ui_game_events_kibo_survey_tips"))
  end
end

function this:SetDataUpdateCall(call)
  self._dataUpdateCall = call
end

function this:GetCanGetRewards()
  local ids = {}
  for _, info in pairs(self._rewardMap or {}) do
    if info.state == L_Const.ActivityRewardState.ARS_FINISH then
      table.insert(ids, info.id)
    end
  end
  return ids
end

function this:getData()
  return self.data
end

function this:SetRedState(show)
end

function this:GetCurDay()
  self._gameEventData = L_GameEventStore:getGameEventData(self.id)
  self._refreshHour = tonumber(L_GameConstTpl:getData("DAILY_REFRESH_TIME", L_Const.GameTplType.int)) or 0
  local serverTime = L_TimeUtil.getServerTime()
  if serverTime < self._gameEventData.start_time then
    return 1
  end
  local daySecond = 86400
  local refreshOffset = self._refreshHour * 3600
  local startDayTime = L_TimeUtil.getServerTimeOfDate(self._gameEventData.start_time - refreshOffset)
  local currentDayTime = L_TimeUtil.getServerTimeOfDate(serverTime - refreshOffset)
  local day = math.floor((currentDayTime - startDayTime) / daySecond) + 1
  day = math.max(1, math.min(day, #self._dayCfgs))
  return day
end

function this:GetKiboCount(surveyCid, kiboCid)
  local data = self._surveyCidDataMap[surveyCid] or {}
  for _, info in pairs(data.data or {}) do
    if info.kibo_id == kiboCid then
      return info.num
    end
  end
  return 0
end

function this:getRedState()
  return self:HasAnyAward() or self:HasNewDay()
end

function this:isActivityCompleted()
  return false
end

function this:_GetUnlockDayCfgs()
  local datas = {}
  local curDay = self:GetCurDay()
  for i, v in ipairs(self._dayCfgs) do
    local curDay = curDay
    if curDay >= v.unlockTime then
      table.insert(datas, v)
    end
  end
  return datas
end

function this:HasAnyAward()
  for _, info in pairs(self._rewardMap or {}) do
    if info.state == L_Const.ActivityRewardState.ARS_FINISH then
      return true
    end
  end
  return false
end

function this:HasNewDay()
  local gameEventData = L_GameEventStore:getGameEventData(self.id)
  if not gameEventData or not gameEventData:isShow() then
    return false
  end
  local curDay = self:GetCurDay()
  for i, cfg in ipairs(self._dayCfgs or {}) do
    if i > curDay then
      break
    end
    if not self:getHasAward(cfg.id) and not L_ReddotManager:haveNew(L_ReddotManager.DotDef.GameAct_Events_Survey_New, cfg.id) then
      return true
    end
  end
  return false
end

function this:getHasAward(surveyCid)
  local GameEventsKiboSurveyTpl = L_GameTpl:getGameEventsKiboSurveyTpl()
  local cfg = GameEventsKiboSurveyTpl:getTplById(surveyCid)
  for _, dropCid in pairs(cfg.rewardid or {}) do
    if self:GetDropRewardState(dropCid) == L_Const.ActivityRewardState.ARS_FINISH then
      return true
    end
  end
  return false
end

function this:getHasAward1(id)
  local activityId = self.data:getActivityId()
  local GameEventsKiboSurveyTpl = L_GameTpl:getGameEventsKiboSurveyTpl()
  local kiboSurveyTpl = GameEventsKiboSurveyTpl:getTplById(id)
  local kiboList = self.data.kiboList
  local finishList = self.data.finishList
  local curDay = self.data.curDay
  local surveyTpl = GameEventsKiboSurveyTpl:getTplById(id)
  local unlockTime = GameEventsKiboSurveyTpl:getUnlockTime(surveyTpl)
  if curDay < unlockTime then
    return false
  end
  local totalFinish = finishList[id] or false
  if totalFinish then
    return false
  end
  local kiboMission = GameEventsKiboSurveyTpl:getKiboMission(surveyTpl)
  local scoreList = GameEventsKiboSurveyTpl:getKiboMissionSelect(surveyTpl)
  local dropList = GameEventsKiboSurveyTpl:getDropId(surveyTpl)
  local kiboList = self:getKiboList()
  local score = 0
  for i, v in ipairs(kiboMission) do
    local curNum = kiboList[v[2]] or 0
    local maxNum = v[3]
    local count = math.min(curNum, maxNum)
    score = score + count * scoreList[i]
  end
  for index, cod in ipairs(dropList or {}) do
    if score >= cod[1] then
      local state = self.data.rewardList[index] or 0
      if state == 1 then
        return true
      end
    end
  end
  return false
end

function this:GetDayRewardState(surveyCid)
  local GameEventsKiboSurveyTpl = L_GameTpl:getGameEventsKiboSurveyTpl()
  local cfg = GameEventsKiboSurveyTpl:getTplById(surveyCid)
  for _, dropCid in pairs(cfg.rewardid or {}) do
    local state = self:GetDropRewardState(dropCid)
    if state == L_Const.ActivityRewardState.ARS_FINISH then
      return state
    end
    if state == L_Const.ActivityRewardState.ARS_NONE then
      return state
    end
  end
  return L_Const.ActivityRewardState.ARS_REWARDED
end

function this:GetDropScore(dropCid)
  local dropCfg = _GameEventRewardTpl:getTplById(dropCid)
  return dropCfg.para
end

function this:GetDayTotalScore(surveyCid)
  local GameEventsKiboSurveyTpl = L_GameTpl:getGameEventsKiboSurveyTpl()
  local cfg = GameEventsKiboSurveyTpl:getTplById(surveyCid)
  local score = 0
  for _, dropCid in pairs(cfg.rewardid or {}) do
    local dropCfg = _GameEventRewardTpl:getTplById(dropCid)
    score = score + dropCfg.para
  end
  return score
end

function this:GetDayMaxScore(surveyCid)
  local GameEventsKiboSurveyTpl = L_GameTpl:getGameEventsKiboSurveyTpl()
  local cfg = GameEventsKiboSurveyTpl:getTplById(surveyCid)
  local score = 0
  for _, dropCid in pairs(cfg.rewardid or {}) do
    local dropCfg = _GameEventRewardTpl:getTplById(dropCid)
    score = math.max(score, dropCfg.para)
  end
  return score
end

function this:GetDayOwnerScore(surveyCid)
  local data = self._surveyCidDataMap[surveyCid] or {}
  local score = data.score or 0
  return score
end

function this:GetDropRewardState(dropCid)
  local info = self._rewardMap[dropCid]
  if info then
    return info.state
  end
  return L_Const.ActivityRewardState.ARS_NONE
end

return this
