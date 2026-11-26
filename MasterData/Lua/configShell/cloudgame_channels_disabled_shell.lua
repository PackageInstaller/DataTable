local this = class("cloudgame_channels_disabled_shell", G_BaseConfig)
local core = G_Tables.TDCloudgameChannelsDisabledTable.GetInstance()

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
  channelcode = 1,
  subchannelcode = 2,
  ostype = 3
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getChannelcode(offset)
  return core:GetVString(offset, this.indexMap.channelcode).value
end

function this:_getSubchannelcode(offset)
  return core:GetVString(offset, this.indexMap.subchannelcode).value
end

function this:_getOstype(offset)
  return core:GetInt(offset, this.indexMap.ostype)
end

this.keyToMethodsMap = {
  id = this._getId,
  channelcode = this._getChannelcode,
  subchannelcode = this._getSubchannelcode,
  ostype = this._getOstype
}
return this
