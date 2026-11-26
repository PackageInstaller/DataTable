local this = class("vehicle_shell", G_BaseConfig)
local core = G_Tables.TDVehicleTable.GetInstance()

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
  name = 1,
  desc = 2,
  rarity = 3,
  icon = 4,
  moveDesc = 5,
  vehiclePixelIcon = 6,
  vehicleshoptag = 7,
  vehiclePixelPosition = 8,
  shopunitPositionGet = 9,
  shopunitRotationGet = 10,
  shopunitScale = 11,
  vehicleShopIcon = 12,
  shopdesc = 13,
  vehicleGetBg = 14,
  baseAttributeId = 15,
  unitId = 16,
  moveType = 17,
  defaultMoveType = 18,
  defaultMoveTypeWater = 19,
  defaultMoveTypeAir = 20,
  controlConfig = 21,
  riderAnimatorModeType = 22,
  saddleOffsetbyRider = 23,
  riderStateNamePrefix = 24,
  bulletFiringActionType = 25,
  scalebyRider = 26,
  landing_distance = 27,
  sprint_cd = 28,
  collisionType = 29,
  min_water_depth = 30,
  collider_info = 31,
  changeFlyOffset = 32,
  rideonAirOffset = 33,
  ParagliderMaxStamina = 34,
  ParagliderStaminaCost = 35,
  ParagliderStaminaRecover = 36,
  ParagliderStaminaGiveOut = 37,
  isFixedspeed = 38
}

function this:_getId(offset)
  return core:GetInt(offset, this.indexMap.id)
end

function this:_getName(offset)
  local langStr = G_TableMgrIns:GetLangStr("vehicle", core:GetVString(offset, this.indexMap.name))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "name")
end

function this:_getDesc(offset)
  local langStr = G_TableMgrIns:GetLangStr("vehicle", core:GetVString(offset, this.indexMap.desc))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "desc")
end

function this:_getRarity(offset)
  return core:GetInt(offset, this.indexMap.rarity)
end

function this:_getIcon(offset)
  local str = core:GetVString(offset, this.indexMap.icon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getMovedesc(offset)
  local langStr = G_TableMgrIns:GetLangStr("vehicle", core:GetVString(offset, this.indexMap.moveDesc))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "moveDesc")
end

function this:_getVehiclepixelicon(offset)
  local str = core:GetVString(offset, this.indexMap.vehiclePixelIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getVehicleshoptag(offset)
  local langStr = G_TableMgrIns:GetLangStr("vehicle", core:GetVString(offset, this.indexMap.vehicleshoptag))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "vehicleshoptag")
end

function this:_getVehiclepixelposition(offset)
  local str = core:GetVString(offset, this.indexMap.vehiclePixelPosition).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getShopunitpositionget(offset)
  local str = core:GetVString(offset, this.indexMap.shopunitPositionGet).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getShopunitrotationget(offset)
  local str = core:GetVString(offset, this.indexMap.shopunitRotationGet).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getShopunitscale(offset)
  return core:GetInt(offset, this.indexMap.shopunitScale)
end

function this:_getVehicleshopicon(offset)
  local str = core:GetVString(offset, this.indexMap.vehicleShopIcon).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getShopdesc(offset)
  local langStr = G_TableMgrIns:GetLangStr("vehicle", core:GetVString(offset, this.indexMap.shopdesc))
  return G_ConfigParser.ParseConfigStr(langStr, G_ConfigConst.ParseType.langstring, "shopdesc")
end

function this:_getVehiclegetbg(offset)
  local str = core:GetVString(offset, this.indexMap.vehicleGetBg).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getBaseattributeid(offset)
  return core:GetInt(offset, this.indexMap.baseAttributeId)
end

function this:_getUnitid(offset)
  return core:GetInt(offset, this.indexMap.unitId)
end

function this:_getMovetype(offset)
  local str = core:GetVString(offset, this.indexMap.moveType).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getDefaultmovetype(offset)
  return core:GetInt(offset, this.indexMap.defaultMoveType)
end

function this:_getDefaultmovetypewater(offset)
  return core:GetInt(offset, this.indexMap.defaultMoveTypeWater)
end

function this:_getDefaultmovetypeair(offset)
  return core:GetInt(offset, this.indexMap.defaultMoveTypeAir)
end

function this:_getControlconfig(offset)
  local str = core:GetVString(offset, this.indexMap.controlConfig).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.resourceStr, 1)
end

function this:_getRideranimatormodetype(offset)
  local str = core:GetVString(offset, this.indexMap.riderAnimatorModeType).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.dictionary, "number", "number")
end

function this:_getSaddleoffsetbyrider(offset)
  local str = core:GetVString(offset, this.indexMap.saddleOffsetbyRider).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getRiderstatenameprefix(offset)
  return core:GetVString(offset, this.indexMap.riderStateNamePrefix).value
end

function this:_getBulletfiringactiontype(offset)
  return core:GetInt(offset, this.indexMap.bulletFiringActionType)
end

function this:_getScalebyrider(offset)
  local str = core:GetVString(offset, this.indexMap.scalebyRider).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.compositeList, "number")
end

function this:_getLanding_distance(offset)
  return core:GetFloat(offset, this.indexMap.landing_distance)
end

function this:_getSprint_cd(offset)
  local str = core:GetVString(offset, this.indexMap.sprint_cd).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getCollisiontype(offset)
  return core:GetInt(offset, this.indexMap.collisionType)
end

function this:_getMin_water_depth(offset)
  return core:GetFloat(offset, this.indexMap.min_water_depth)
end

function this:_getCollider_info(offset)
  local str = core:GetVString(offset, this.indexMap.collider_info).value
  return G_ConfigParser.ParseConfigStr(str, G_ConfigConst.ParseType.list, "number")
end

function this:_getChangeflyoffset(offset)
  return core:GetFloat(offset, this.indexMap.changeFlyOffset)
end

function this:_getRideonairoffset(offset)
  return core:GetFloat(offset, this.indexMap.rideonAirOffset)
end

function this:_getParaglidermaxstamina(offset)
  return core:GetFloat(offset, this.indexMap.ParagliderMaxStamina)
end

function this:_getParagliderstaminacost(offset)
  return core:GetFloat(offset, this.indexMap.ParagliderStaminaCost)
end

function this:_getParagliderstaminarecover(offset)
  return core:GetFloat(offset, this.indexMap.ParagliderStaminaRecover)
end

function this:_getParagliderstaminagiveout(offset)
  return core:GetFloat(offset, this.indexMap.ParagliderStaminaGiveOut)
end

function this:_getIsfixedspeed(offset)
  return core:GetInt(offset, this.indexMap.isFixedspeed)
end

this.keyToMethodsMap = {
  id = this._getId,
  name = this._getName,
  desc = this._getDesc,
  rarity = this._getRarity,
  icon = this._getIcon,
  moveDesc = this._getMovedesc,
  vehiclePixelIcon = this._getVehiclepixelicon,
  vehicleshoptag = this._getVehicleshoptag,
  vehiclePixelPosition = this._getVehiclepixelposition,
  shopunitPositionGet = this._getShopunitpositionget,
  shopunitRotationGet = this._getShopunitrotationget,
  shopunitScale = this._getShopunitscale,
  vehicleShopIcon = this._getVehicleshopicon,
  shopdesc = this._getShopdesc,
  vehicleGetBg = this._getVehiclegetbg,
  baseAttributeId = this._getBaseattributeid,
  unitId = this._getUnitid,
  moveType = this._getMovetype,
  defaultMoveType = this._getDefaultmovetype,
  defaultMoveTypeWater = this._getDefaultmovetypewater,
  defaultMoveTypeAir = this._getDefaultmovetypeair,
  controlConfig = this._getControlconfig,
  riderAnimatorModeType = this._getRideranimatormodetype,
  saddleOffsetbyRider = this._getSaddleoffsetbyrider,
  riderStateNamePrefix = this._getRiderstatenameprefix,
  bulletFiringActionType = this._getBulletfiringactiontype,
  scalebyRider = this._getScalebyrider,
  landing_distance = this._getLanding_distance,
  sprint_cd = this._getSprint_cd,
  collisionType = this._getCollisiontype,
  min_water_depth = this._getMin_water_depth,
  collider_info = this._getCollider_info,
  changeFlyOffset = this._getChangeflyoffset,
  rideonAirOffset = this._getRideonairoffset,
  ParagliderMaxStamina = this._getParaglidermaxstamina,
  ParagliderStaminaCost = this._getParagliderstaminacost,
  ParagliderStaminaRecover = this._getParagliderstaminarecover,
  ParagliderStaminaGiveOut = this._getParagliderstaminagiveout,
  isFixedspeed = this._getIsfixedspeed
}
return this
