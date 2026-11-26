local this = class("vehicleTpl")

function this:init(config)
  self.data = config
end

function this:getTplById(id)
  return self.data[id]
end

function this:getId(tpl)
  return tpl.id
end

function this:getName(tpl)
  return tpl.name
end

function this:getDesc(tpl)
  return tpl.desc
end

function this:getIcon(tpl)
  return tpl.icon
end

function this:getRarity(tpl)
  return tpl.rarity
end

function this:getMoveDesc(tpl)
  return tpl.moveDesc
end

function this:getShopDesc(tpl)
  return tpl.shopdesc
end

function this:getMoveType(tpl)
  return tpl.moveType
end

function this:getDefaultMoveType(tpl)
  return tpl.defaultMoveType
end

function this:getDefaultMoveTypeWater(tpl)
  return tpl.defaultMoveTypeWater
end

function this:getDefaultMoveTypeAir(tpl)
  return tpl.defaultMoveTypeAir
end

function this:getWayList(tpl)
  local res = {}
  if not tpl then
    return res
  end
  return res
end

function this:getPixelIcon(tpl)
  local vehicleIcon = L_Config:getPathByHash(tpl.vehiclePixelIcon)
  if string.isEmpty(vehicleIcon) then
    return "UI/Atlas/Item/tex_icon_pet_default.png"
  end
  return vehicleIcon
end

function this:getPixelPosition(tpl)
  return tpl.vehiclePixelPosition
end

return this
