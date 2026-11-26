local this = class("home_building_homecollection_shell", G_BaseConfig)
local core = G_Tables.TDHomeBuildingHomecollectionTable.GetInstance()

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
  petCapacity = 2,
  petSize = 3,
  isNeedPet = 4,
  frameTexture = 5,
  pixelIcon = 6,
  time = 7,
  revenuetime = 8,
  miniIcon = 9,
  icon = 10,
  name = 11,
  laborType = 12,
  planID = 13,
  productsTimeMutiple = 14,
  type = 15,
  petPosition = 16,
  petRotation = 17,
  cameraDistance = 18,
  cameraVerticalAngle = 19,
  cameraHorizontalAngle = 20,
  objectOffset = 21,
  storageMax = 22,
  decoration = 23,
  collectionlimit = 24,
  collectionlatticelimit = 25,
  collectiontype = 26
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getGroupid(offset)
  return core:GetInt(offset, this.indexMap.groupId)
end

function this:_getPetcapacity(offset)
  return core:GetInt(offset, this.indexMap.petCapacity)
end

function this:_getPetsize(offset)
  local str = core:GetVString(offset, this.indexMap.petSize).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getIsneedpet(offset)
  return core:GetBool(offset, this.indexMap.isNeedPet)
end

function this:_getFrametexture(offset)
  return core:GetInt(offset, this.indexMap.frameTexture)
end

function this:_getPixelicon(offset)
  local str = core:GetVString(offset, this.indexMap.pixelIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getTime(offset)
  local str = core:GetVString(offset, this.indexMap.time).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getRevenuetime(offset)
  return core:GetInt(offset, this.indexMap.revenuetime)
end

function this:_getMiniicon(offset)
  local str = core:GetVString(offset, this.indexMap.miniIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getIcon(offset)
  local str = core:GetVString(offset, this.indexMap.icon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("home_building_homecollection", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getLabortype(offset)
  return core:GetInt(offset, this.indexMap.laborType)
end

function this:_getPlanid(offset)
  local str = core:GetVString(offset, this.indexMap.planID).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getProductstimemutiple(offset)
  local str = core:GetVString(offset, this.indexMap.productsTimeMutiple).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getType(offset)
  return core:GetInt(offset, this.indexMap.type)
end

function this:_getPetposition(offset)
  local str = core:GetVString(offset, this.indexMap.petPosition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getPetrotation(offset)
  local str = core:GetVString(offset, this.indexMap.petRotation).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getCameradistance(offset)
  return core:GetFloat(offset, this.indexMap.cameraDistance)
end

function this:_getCameraverticalangle(offset)
  return core:GetFloat(offset, this.indexMap.cameraVerticalAngle)
end

function this:_getCamerahorizontalangle(offset)
  return core:GetFloat(offset, this.indexMap.cameraHorizontalAngle)
end

function this:_getObjectoffset(offset)
  local str = core:GetVString(offset, this.indexMap.objectOffset).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getStoragemax(offset)
  return core:GetInt(offset, this.indexMap.storageMax)
end

function this:_getDecoration(offset)
  local str = core:GetVString(offset, this.indexMap.decoration).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "string")
end

function this:_getCollectionlimit(offset)
  return core:GetInt(offset, this.indexMap.collectionlimit)
end

function this:_getCollectionlatticelimit(offset)
  return core:GetInt(offset, this.indexMap.collectionlatticelimit)
end

function this:_getCollectiontype(offset)
  local str = core:GetVString(offset, this.indexMap.collectiontype).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

this.keyToMethodsMap = {
  id = this._getId,
  groupId = this._getGroupid,
  petCapacity = this._getPetcapacity,
  petSize = this._getPetsize,
  isNeedPet = this._getIsneedpet,
  frameTexture = this._getFrametexture,
  pixelIcon = this._getPixelicon,
  time = this._getTime,
  revenuetime = this._getRevenuetime,
  miniIcon = this._getMiniicon,
  icon = this._getIcon,
  name = this._getName,
  laborType = this._getLabortype,
  planID = this._getPlanid,
  productsTimeMutiple = this._getProductstimemutiple,
  type = this._getType,
  petPosition = this._getPetposition,
  petRotation = this._getPetrotation,
  cameraDistance = this._getCameradistance,
  cameraVerticalAngle = this._getCameraverticalangle,
  cameraHorizontalAngle = this._getCamerahorizontalangle,
  objectOffset = this._getObjectoffset,
  storageMax = this._getStoragemax,
  decoration = this._getDecoration,
  collectionlimit = this._getCollectionlimit,
  collectionlatticelimit = this._getCollectionlatticelimit,
  collectiontype = this._getCollectiontype
}
return this
