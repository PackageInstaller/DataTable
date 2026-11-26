local this = class("clothing_stocking_shell", G_BaseConfig)
local core = G_Tables.TDClothingStockingTable.GetInstance()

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
  icon = 1,
  color = 2,
  baseMapCfg = 3,
  denierCfg = 4,
  range = 5,
  initialValue = 6,
  mainColor = 7,
  fresnelMax = 8,
  fresnelMin = 9,
  matParam = 10
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getIcon(offset)
  local str = core:GetVString(offset, this.indexMap.icon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getColor(offset)
  return core:GetVString(offset, this.indexMap.color).value
end

function this:_getBasemapcfg(offset)
  return core:GetVString(offset, this.indexMap.baseMapCfg).value
end

function this:_getDeniercfg(offset)
  return core:GetVString(offset, this.indexMap.denierCfg).value
end

function this:_getRange(offset)
  local str = core:GetVString(offset, this.indexMap.range).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getInitialvalue(offset)
  return core:GetFloat(offset, this.indexMap.initialValue)
end

function this:_getMaincolor(offset)
  return core:GetVString(offset, this.indexMap.mainColor).value
end

function this:_getFresnelmax(offset)
  return core:GetFloat(offset, this.indexMap.fresnelMax)
end

function this:_getFresnelmin(offset)
  return core:GetFloat(offset, this.indexMap.fresnelMin)
end

function this:_getMatparam(offset)
  return core:GetVString(offset, this.indexMap.matParam).value
end

this.keyToMethodsMap = {
  id = this._getId,
  icon = this._getIcon,
  color = this._getColor,
  baseMapCfg = this._getBasemapcfg,
  denierCfg = this._getDeniercfg,
  range = this._getRange,
  initialValue = this._getInitialvalue,
  mainColor = this._getMaincolor,
  fresnelMax = this._getFresnelmax,
  fresnelMin = this._getFresnelmin,
  matParam = this._getMatparam
}
return this
