local this = class("game_events_cul_trial_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsCulTrialTable.GetInstance()

function this:getLineOffset(key)
  return core:GetRowOffset(key)
end

function this:getLen()
  return core.count or 0
end

function this:getKeys()
  return core:GetKeysEnumerator()
end

this.indexMap = {
  trialId = 0,
  systemId = 1,
  staring = 2,
  difficult = 3,
  phase = 4,
  condition = 5,
  ending = 6,
  trialName = 7,
  trialPic = 8,
  rankLevel = 9,
  skipRank = 10,
  skipScore = 11,
  dungeonId = 12,
  goal = 13,
  goalDes = 14,
  effect1 = 15,
  finalscore = 16,
  battleEndStory = 17,
  battleStartStory = 18,
  waveEndStory = 19
}

function this:_getTrialid(offset)
  return core:GetInt(offset, this.indexMap.trialId)
end

function this:_getSystemid(offset)
  return core:GetInt(offset, this.indexMap.systemId)
end

function this:_getStaring(offset)
  local str = core:GetVString(offset, this.indexMap.staring).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getDifficult(offset)
  return core:GetInt(offset, this.indexMap.difficult)
end

function this:_getPhase(offset)
  return core:GetInt(offset, this.indexMap.phase)
end

function this:_getCondition(offset)
  local str = core:GetVString(offset, this.indexMap.condition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.listCondition)
end

function this:_getEnding(offset)
  return core:GetInt(offset, this.indexMap.ending)
end

function this:_getTrialname(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_cul_trial", core:GetVString(offset, this.indexMap.trialName))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "trialName")
end

function this:_getTrialpic(offset)
  local str = core:GetVString(offset, this.indexMap.trialPic).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 0)
end

function this:_getRanklevel(offset)
  return core:GetInt(offset, this.indexMap.rankLevel)
end

function this:_getSkiprank(offset)
  local str = core:GetVString(offset, this.indexMap.skipRank).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getSkipscore(offset)
  local str = core:GetVString(offset, this.indexMap.skipScore).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getDungeonid(offset)
  return core:GetInt(offset, this.indexMap.dungeonId)
end

function this:_getGoal(offset)
  local str = core:GetVString(offset, this.indexMap.goal).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getGoaldes(offset)
  local langStrList = G_TableMgrIns:GetListLangStr("game_events_cul_trial", core:GetVString(offset, this.indexMap.goalDes))
  return G_ConfigParser.ParseConfigStr(langStrList, G_ConfigConst.ParseType.listLangstring, "game_events_cul_trial")
end

function this:_getEffect1(offset)
  local str = core:GetVString(offset, this.indexMap.effect1).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getFinalscore(offset)
  local str = core:GetVString(offset, this.indexMap.finalscore).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getBattleendstory(offset)
  local str = core:GetVString(offset, this.indexMap.battleEndStory).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getBattlestartstory(offset)
  local str = core:GetVString(offset, this.indexMap.battleStartStory).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getWaveendstory(offset)
  local str = core:GetVString(offset, this.indexMap.waveEndStory).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

this.keyToMethodsMap = {
  trialId = this._getTrialid,
  systemId = this._getSystemid,
  staring = this._getStaring,
  difficult = this._getDifficult,
  phase = this._getPhase,
  condition = this._getCondition,
  ending = this._getEnding,
  trialName = this._getTrialname,
  trialPic = this._getTrialpic,
  rankLevel = this._getRanklevel,
  skipRank = this._getSkiprank,
  skipScore = this._getSkipscore,
  dungeonId = this._getDungeonid,
  goal = this._getGoal,
  goalDes = this._getGoaldes,
  effect1 = this._getEffect1,
  finalscore = this._getFinalscore,
  battleEndStory = this._getBattleendstory,
  battleStartStory = this._getBattlestartstory,
  waveEndStory = this._getWaveendstory
}
return this
