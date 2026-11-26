local this = class("game_events_cul_starting_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsCulStartingTable.GetInstance()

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
  id = 0,
  startingId = 1,
  systemId = 2,
  unlockTime = 3,
  condition = 4,
  startingName = 5,
  unlockDesc = 6,
  startingPic = 7,
  initialCharacter = 8,
  exCharAmonut = 9,
  difficult = 10,
  exCharAdd = 11,
  effect = 12,
  startingDesc = 13,
  startingDesc2 = 14,
  lockCharacter = 15,
  storyId = 16,
  stroycondition = 17
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getStartingid(offset)
  return core:GetInt(offset, this.indexMap.startingId)
end

function this:_getSystemid(offset)
  return core:GetInt(offset, this.indexMap.systemId)
end

function this:_getUnlocktime(offset)
  return core:GetInt(offset, this.indexMap.unlockTime)
end

function this:_getCondition(offset)
  local str = core:GetVString(offset, this.indexMap.condition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.listCondition)
end

function this:_getStartingname(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_cul_starting", core:GetVString(offset, this.indexMap.startingName))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "startingName")
end

function this:_getUnlockdesc(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_cul_starting", core:GetVString(offset, this.indexMap.unlockDesc))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "unlockDesc")
end

function this:_getStartingpic(offset)
  local str = core:GetVString(offset, this.indexMap.startingPic).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 0)
end

function this:_getInitialcharacter(offset)
  local str = core:GetVString(offset, this.indexMap.initialCharacter).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getExcharamonut(offset)
  return core:GetInt(offset, this.indexMap.exCharAmonut)
end

function this:_getDifficult(offset)
  return core:GetInt(offset, this.indexMap.difficult)
end

function this:_getExcharadd(offset)
  return core:GetInt(offset, this.indexMap.exCharAdd)
end

function this:_getEffect(offset)
  local str = core:GetVString(offset, this.indexMap.effect).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getStartingdesc(offset)
  local langStrList = G_TableMgrIns:GetListLangStr("game_events_cul_starting", core:GetVString(offset, this.indexMap.startingDesc))
  return G_ConfigParser.ParseConfigStr(langStrList, G_ConfigConst.ParseType.listLangstring, "game_events_cul_starting")
end

function this:_getStartingdesc2(offset)
  local langStrList = G_TableMgrIns:GetListLangStr("game_events_cul_starting", core:GetVString(offset, this.indexMap.startingDesc2))
  return G_ConfigParser.ParseConfigStr(langStrList, G_ConfigConst.ParseType.listLangstring, "game_events_cul_starting")
end

function this:_getLockcharacter(offset)
  local str = core:GetVString(offset, this.indexMap.lockCharacter).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getStoryid(offset)
  local str = core:GetVString(offset, this.indexMap.storyId).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getStroycondition(offset)
  local str = core:GetVString(offset, this.indexMap.stroycondition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  startingId = this._getStartingid,
  systemId = this._getSystemid,
  unlockTime = this._getUnlocktime,
  condition = this._getCondition,
  startingName = this._getStartingname,
  unlockDesc = this._getUnlockdesc,
  startingPic = this._getStartingpic,
  initialCharacter = this._getInitialcharacter,
  exCharAmonut = this._getExcharamonut,
  difficult = this._getDifficult,
  exCharAdd = this._getExcharadd,
  effect = this._getEffect,
  startingDesc = this._getStartingdesc,
  startingDesc2 = this._getStartingdesc2,
  lockCharacter = this._getLockcharacter,
  storyId = this._getStoryid,
  stroycondition = this._getStroycondition
}
return this
