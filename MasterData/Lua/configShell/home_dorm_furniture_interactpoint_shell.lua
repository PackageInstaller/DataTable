local this = class("home_dorm_furniture_interactpoint_shell", G_BaseConfig)
local core = G_Tables.TDHomeDormFurnitureInteractpointTable.GetInstance()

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
  collider = 2,
  interactAnimateName = 3,
  furnitureInteractMontageName = 4,
  blackin = 5,
  blackout = 6,
  clickText = 7,
  drawMaxText = 8,
  fragid = 9,
  stockingFragId = 10,
  startStockingFragId = 11,
  lastStockingFragId = 12,
  endStocking = 13
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getType(offset)
  return core:GetInt(offset, this.indexMap.type)
end

function this:_getCollider(offset)
  return core:GetVString(offset, this.indexMap.collider).value
end

function this:_getInteractanimatename(offset)
  return core:GetVString(offset, this.indexMap.interactAnimateName).value
end

function this:_getFurnitureinteractmontagename(offset)
  return core:GetVString(offset, this.indexMap.furnitureInteractMontageName).value
end

function this:_getBlackin(offset)
  return core:GetFloat(offset, this.indexMap.blackin)
end

function this:_getBlackout(offset)
  return core:GetFloat(offset, this.indexMap.blackout)
end

function this:_getClicktext(offset)
  return core:GetInt(offset, this.indexMap.clickText)
end

function this:_getDrawmaxtext(offset)
  return core:GetInt(offset, this.indexMap.drawMaxText)
end

function this:_getFragid(offset)
  return core:GetInt(offset, this.indexMap.fragid)
end

function this:_getStockingfragid(offset)
  return core:GetInt(offset, this.indexMap.stockingFragId)
end

function this:_getStartstockingfragid(offset)
  return core:GetInt(offset, this.indexMap.startStockingFragId)
end

function this:_getLaststockingfragid(offset)
  return core:GetInt(offset, this.indexMap.lastStockingFragId)
end

function this:_getEndstocking(offset)
  return core:GetInt(offset, this.indexMap.endStocking)
end

this.keyToMethodsMap = {
  id = this._getId,
  type = this._getType,
  collider = this._getCollider,
  interactAnimateName = this._getInteractanimatename,
  furnitureInteractMontageName = this._getFurnitureinteractmontagename,
  blackin = this._getBlackin,
  blackout = this._getBlackout,
  clickText = this._getClicktext,
  drawMaxText = this._getDrawmaxtext,
  fragid = this._getFragid,
  stockingFragId = this._getStockingfragid,
  startStockingFragId = this._getStartstockingfragid,
  lastStockingFragId = this._getLaststockingfragid,
  endStocking = this._getEndstocking
}
return this
