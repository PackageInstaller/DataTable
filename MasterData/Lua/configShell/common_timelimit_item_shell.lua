local this = class("common_timelimit_item_shell", G_BaseConfig)
local core = G_Tables.TDCommonTimelimitItemTable.GetInstance()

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
  type = 1,
  itemId = 2,
  itemNum = 3,
  existType = 4,
  existParam = 5,
  existParam2 = 6,
  existParam3 = 7,
  exchangeItem = 8,
  mailId = 9,
  mailgroudId = 10
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getType(offset)
  return core:GetInt(offset, this.indexMap.type)
end

function this:_getItemid(offset)
  return core:GetInt(offset, this.indexMap.itemId)
end

function this:_getItemnum(offset)
  return core:GetInt(offset, this.indexMap.itemNum)
end

function this:_getExisttype(offset)
  return core:GetInt(offset, this.indexMap.existType)
end

function this:_getExistparam(offset)
  return core:GetInt(offset, this.indexMap.existParam)
end

function this:_getExistparam2(offset)
  return core:GetInt(offset, this.indexMap.existParam2)
end

function this:_getExistparam3(offset)
  return core:GetVString(offset, this.indexMap.existParam3).value
end

function this:_getExchangeitem(offset)
  local str = core:GetVString(offset, this.indexMap.exchangeItem).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getMailid(offset)
  return core:GetInt(offset, this.indexMap.mailId)
end

function this:_getMailgroudid(offset)
  return core:GetInt(offset, this.indexMap.mailgroudId)
end

this.keyToMethodsMap = {
  id = this._getId,
  type = this._getType,
  itemId = this._getItemid,
  itemNum = this._getItemnum,
  existType = this._getExisttype,
  existParam = this._getExistparam,
  existParam2 = this._getExistparam2,
  existParam3 = this._getExistparam3,
  exchangeItem = this._getExchangeitem,
  mailId = this._getMailid,
  mailgroudId = this._getMailgroudid
}
return this
