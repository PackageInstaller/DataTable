local this = class("share_reward_shell", G_BaseConfig)
local core = G_Tables.TDShareRewardTable.GetInstance()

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
  rewardId = 0,
  rewardType = 1,
  shareDrop = 2
}

function this:_getRewardid(offset)
  return core:GetInt(offset, this.indexMap.rewardId)
end

function this:_getRewardtype(offset)
  return core:GetInt(offset, this.indexMap.rewardType)
end

function this:_getSharedrop(offset)
  return core:GetInt(offset, this.indexMap.shareDrop)
end

this.keyToMethodsMap = {
  rewardId = this._getRewardid,
  rewardType = this._getRewardtype,
  shareDrop = this._getSharedrop
}
return this
