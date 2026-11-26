local this = class("home_building_collectionplan_shell", G_BaseConfig)
local core = G_Tables.TDHomeBuildingCollectionplanTable.GetInstance()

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
  groupId = 2,
  name = 3,
  products = 4,
  buildingObject = 5,
  buildingbackground = 6
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getType(offset)
  return core:GetInt(offset, this.indexMap.type)
end

function this:_getGroupid(offset)
  return core:GetInt(offset, this.indexMap.groupId)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("home_building_collectionplan", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getProducts(offset)
  local str = core:GetVString(offset, this.indexMap.products).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getBuildingobject(offset)
  return core:GetInt(offset, this.indexMap.buildingObject)
end

function this:_getBuildingbackground(offset)
  local str = core:GetVString(offset, this.indexMap.buildingbackground).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

this.keyToMethodsMap = {
  id = this._getId,
  type = this._getType,
  groupId = this._getGroupid,
  name = this._getName,
  products = this._getProducts,
  buildingObject = this._getBuildingobject,
  buildingbackground = this._getBuildingbackground
}
return this
