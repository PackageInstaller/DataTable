local this = class("world_scene_layer_shell", G_BaseConfig)
local core = G_Tables.TDWorldSceneLayerTable.GetInstance()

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
  cityId = 1,
  sceneLayer = 2,
  appearCond = 3,
  disappearCond = 4
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getCityid(offset)
  return core:GetInt(offset, this.indexMap.cityId)
end

function this:_getScenelayer(offset)
  return core:GetVString(offset, this.indexMap.sceneLayer).value
end

function this:_getAppearcond(offset)
  local str = core:GetVString(offset, this.indexMap.appearCond).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.listCondition)
end

function this:_getDisappearcond(offset)
  local str = core:GetVString(offset, this.indexMap.disappearCond).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.listCondition)
end

this.keyToMethodsMap = {
  id = this._getId,
  cityId = this._getCityid,
  sceneLayer = this._getScenelayer,
  appearCond = this._getAppearcond,
  disappearCond = this._getDisappearcond
}
return this
