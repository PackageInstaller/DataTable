local this = class("playable_object_shell", G_BaseConfig)
local core = G_Tables.TDPlayableObjectTable.GetInstance()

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
  playableId = 1,
  objectId = 2,
  position = 3,
  rotation = 4,
  spawnerId = 5,
  expandId = 6,
  expandParams = 7,
  isDamageSource = 8
}

function this:_getId(offset)
  return core:GetLong(offset, this.indexMap.id)
end

function this:_getPlayableid(offset)
  return core:GetInt(offset, this.indexMap.playableId)
end

function this:_getObjectid(offset)
  return core:GetInt(offset, this.indexMap.objectId)
end

function this:_getPosition(offset)
  local str = core:GetVString(offset, this.indexMap.position).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getRotation(offset)
  local str = core:GetVString(offset, this.indexMap.rotation).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getSpawnerid(offset)
  return core:GetInt(offset, this.indexMap.spawnerId)
end

function this:_getExpandid(offset)
  return core:GetInt(offset, this.indexMap.expandId)
end

function this:_getExpandparams(offset)
  local str = core:GetVString(offset, this.indexMap.expandParams).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "string", "string")
end

function this:_getIsdamagesource(offset)
  return core:GetInt(offset, this.indexMap.isDamageSource)
end

this.keyToMethodsMap = {
  id = this._getId,
  playableId = this._getPlayableid,
  objectId = this._getObjectid,
  position = this._getPosition,
  rotation = this._getRotation,
  spawnerId = this._getSpawnerid,
  expandId = this._getExpandid,
  expandParams = this._getExpandparams,
  isDamageSource = this._getIsdamagesource
}
return this
