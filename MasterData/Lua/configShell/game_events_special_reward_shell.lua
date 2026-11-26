local this = class("game_events_special_reward_shell", G_BaseConfig)
local core = G_Tables.TDGameEventsSpecialRewardTable.GetInstance()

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
  groupId = 1,
  description = 2,
  reward = 3,
  rewardShow = 4,
  finishCondition = 5,
  para = 6,
  commonJump = 7,
  isKeyReward = 8
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getGroupid(offset)
  return core:GetInt(offset, this.indexMap.groupId)
end

function this:_getDescription(offset)
  local langStr = G_TableMgrIns:GetLangStr("game_events_special_reward", core:GetVString(offset, this.indexMap.description))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "description")
end

function this:_getReward(offset)
  local str = core:GetVString(offset, this.indexMap.reward).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getRewardshow(offset)
  local str = core:GetVString(offset, this.indexMap.rewardShow).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getFinishcondition(offset)
  local str = core:GetVString(offset, this.indexMap.finishCondition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPara(offset)
  return core:GetInt(offset, this.indexMap.para)
end

function this:_getCommonjump(offset)
  return core:GetInt(offset, this.indexMap.commonJump)
end

function this:_getIskeyreward(offset)
  return core:GetInt(offset, this.indexMap.isKeyReward)
end

this.keyToMethodsMap = {
  id = this._getId,
  groupId = this._getGroupid,
  description = this._getDescription,
  reward = this._getReward,
  rewardShow = this._getRewardshow,
  finishCondition = this._getFinishcondition,
  para = this._getPara,
  commonJump = this._getCommonjump,
  isKeyReward = this._getIskeyreward
}
return this
