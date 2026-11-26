local this = class("function_mutex_shell", G_BaseConfig)
local core = G_Tables.TDFunctionMutexTable.GetInstance()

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
  blockedTipKey = 2
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getGroupid(offset)
  return core:GetInt(offset, this.indexMap.groupId)
end

function this:_getBlockedtipkey(offset)
  return core:GetVString(offset, this.indexMap.blockedTipKey).value
end

this.keyToMethodsMap = {
  id = this._getId,
  groupId = this._getGroupid,
  blockedTipKey = this._getBlockedtipkey
}
return this
