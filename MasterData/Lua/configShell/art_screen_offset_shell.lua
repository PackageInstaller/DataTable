local this = class("art_screen_offset_shell", G_BaseConfig)
local core = G_Tables.TDArtScreenOffsetTable.GetInstance()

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
  path = 1,
  type = 2,
  uipages = 3,
  screentype = 4,
  offset_y = 5,
  offset_x = 6
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getPath(offset)
  return core:GetVString(offset, this.indexMap.path).value
end

function this:_getType(offset)
  return core:GetInt(offset, this.indexMap.type)
end

function this:_getUipages(offset)
  local str = core:GetVString(offset, this.indexMap.uipages).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "string")
end

function this:_getScreentype(offset)
  return core:GetInt(offset, this.indexMap.screentype)
end

function this:_getOffset_y(offset)
  return core:GetInt(offset, this.indexMap.offset_y)
end

function this:_getOffset_x(offset)
  return core:GetInt(offset, this.indexMap.offset_x)
end

this.keyToMethodsMap = {
  id = this._getId,
  path = this._getPath,
  type = this._getType,
  uipages = this._getUipages,
  screentype = this._getScreentype,
  offset_y = this._getOffset_y,
  offset_x = this._getOffset_x
}
return this
