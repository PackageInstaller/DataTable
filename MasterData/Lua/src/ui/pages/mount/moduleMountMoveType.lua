local this = class("moduleMountMoveType", G_UIModuleBase)
local _mountTpl = L_GameTpl:getMountTpl()
local _petTpl = L_GameTpl:getPetTpl()
local _vehicleTpl = L_GameTpl:getVehicleTpl()

function this.bind()
  return {
    list_moveType = {
      moduleName = "pages/mount/cellMountMoveType"
    }
  }
end

function this.methods()
  return {}
end

function this:setData(guid, mountType)
  local mountCfgId = 0
  local moveType
  if mountType == L_MountConst.EMountType.Kibo then
    local pet = L_PetStore:getPetItem(guid)
    mountCfgId = pet.id
    local tpl_mount = _mountTpl:getTplById(mountCfgId)
    moveType = _mountTpl:getMoveType(tpl_mount)
  elseif mountType == L_MountConst.EMountType.Vehicle then
    local vehicle = L_MountStore:getVehicleData(guid)
    if vehicle == nil then
      return
    end
    mountCfgId = vehicle.CfgId
    local tpl_mount = _vehicleTpl:getTplById(mountCfgId)
    moveType = _vehicleTpl:getMoveType(tpl_mount)
  end
  local tmp = {}
  if moveType ~= nil and 0 < #moveType then
    for i, v in pairs(moveType) do
      table.insert(tmp, {
        moveType = v,
        img_icon = string.format("UI/Atlas/PetSaddle/tex_petsaddle_icon_%s.png", v)
      })
    end
  end
  self.bind.list_moveType:clear()
  self.bind.list_moveType:insert_array(tmp)
end

return this
