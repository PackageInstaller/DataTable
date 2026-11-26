local this = class("moduleInfoTipVehicle", G_UIModuleBase)
local _vehicleTpl = L_GameTpl:getVehicleTpl()

function this.bind()
  return {img_vehicleIcon = "", txt_vehicleContent = ""}
end

function this.methods()
  return {}
end

function this:resetView()
  self.bind.img_vehicleIcon = ""
  self.bind.txt_vehicleContent = ""
end

function this:setData(itemId)
  self:resetView()
  local tpl = _vehicleTpl:getTplById(itemId)
  self.bind.txt_vehicleContent = _vehicleTpl:getShopDesc(tpl)
  self.bind.img_vehicleIcon = string.format("UI/Atlas/PetSaddle/tex_petsaddle_icon_%s.png", _vehicleTpl:getMoveType(tpl)[1])
end

function this:close()
end

return this
