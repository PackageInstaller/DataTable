local this = class("kibo_area_shell", G_BaseConfig)
local core = G_Tables.TDKiboAreaTable.GetInstance()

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
  enemyGroups = 1,
  radius = 2,
  initEnemyCount = 3,
  MiniEnemyCount = 4,
  RelienishEnemyCount = 5,
  kiboNumLimit = 6,
  spawnerID = 7
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getEnemygroups(offset)
  local str = core:GetVString(offset, this.indexMap.enemyGroups).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getRadius(offset)
  return core:GetFloat(offset, this.indexMap.radius)
end

function this:_getInitenemycount(offset)
  return core:GetInt(offset, this.indexMap.initEnemyCount)
end

function this:_getMinienemycount(offset)
  return core:GetInt(offset, this.indexMap.MiniEnemyCount)
end

function this:_getRelienishenemycount(offset)
  return core:GetInt(offset, this.indexMap.RelienishEnemyCount)
end

function this:_getKibonumlimit(offset)
  return core:GetInt(offset, this.indexMap.kiboNumLimit)
end

function this:_getSpawnerid(offset)
  return core:GetInt(offset, this.indexMap.spawnerID)
end

this.keyToMethodsMap = {
  id = this._getId,
  enemyGroups = this._getEnemygroups,
  radius = this._getRadius,
  initEnemyCount = this._getInitenemycount,
  MiniEnemyCount = this._getMinienemycount,
  RelienishEnemyCount = this._getRelienishenemycount,
  kiboNumLimit = this._getKibonumlimit,
  spawnerID = this._getSpawnerid
}
return this
