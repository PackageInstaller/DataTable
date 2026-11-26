local this = class("game_events_rewards_guide_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsRewardsGuideTable.GetInstance()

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
  name = 1,
  sort = 2,
  type = 3,
  rewardShow = 4,
  bannerBg = 5,
  desc = 6,
  buttonGray = 7,
  moduleShow = 8,
  moduleGray = 9,
  modulelock = 10,
  timelimit = 11,
  jump = 12,
  actId = 13,
  redDotName = 14
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_rewards_guide", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getSort(offset)
  return core:GetInt(offset, this.indexMap.sort)
end

function this:_getType(offset)
  return core:GetInt(offset, this.indexMap.type)
end

function this:_getRewardshow(offset)
  local str = core:GetVString(offset, this.indexMap.rewardShow).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getBannerbg(offset)
  local str = core:GetVString(offset, this.indexMap.bannerBg).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getDesc(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_rewards_guide", core:GetVString(offset, this.indexMap.desc))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "desc")
end

function this:_getButtongray(offset)
  return core:GetBool(offset, this.indexMap.buttonGray)
end

function this:_getModuleshow(offset)
  local str = core:GetVString(offset, this.indexMap.moduleShow).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.listCondition)
end

function this:_getModulegray(offset)
  local str = core:GetVString(offset, this.indexMap.moduleGray).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.listCondition)
end

function this:_getModulelock(offset)
  local str = core:GetVString(offset, this.indexMap.modulelock).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.listCondition)
end

function this:_getTimelimit(offset)
  return core:GetInt(offset, this.indexMap.timelimit)
end

function this:_getJump(offset)
  return core:GetInt(offset, this.indexMap.jump)
end

function this:_getActid(offset)
  return core:GetInt(offset, this.indexMap.actId)
end

function this:_getReddotname(offset)
  return core:GetVString(offset, this.indexMap.redDotName).value
end

this.keyToMethodsMap = {
  id = this._getId,
  name = this._getName,
  sort = this._getSort,
  type = this._getType,
  rewardShow = this._getRewardshow,
  bannerBg = this._getBannerbg,
  desc = this._getDesc,
  buttonGray = this._getButtongray,
  moduleShow = this._getModuleshow,
  moduleGray = this._getModulegray,
  modulelock = this._getModulelock,
  timelimit = this._getTimelimit,
  jump = this._getJump,
  actId = this._getActid,
  redDotName = this._getReddotname
}
return this
