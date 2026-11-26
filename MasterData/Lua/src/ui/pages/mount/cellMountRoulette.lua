local this = class("cellMountRoulette", G_UIModuleBase)

function this.bind()
  return {
    go_empty = false,
    txt_index = nil,
    go_normal = false,
    module_pixelIcon = {
      moduleName = "pages/pet/modulePetPixelIcon"
    },
    module_vehiclePixelIcon = {
      moduleName = "pages/mount/moduleVehiclePixelIcon"
    },
    module_mountMoveType = {
      moduleName = "pages/mount/moduleMountMoveType"
    },
    module_petGameplayStatus = {
      moduleName = "pages/pet/modulePetGameplayStatus"
    },
    module_checkInfo = {
      moduleName = "pages/pet/modulePetSSLCheckBar"
    },
    active_PetSSLBar = true,
    go_petPixelIcon = true,
    go_vehiclePixelIcon = false
  }
end

function this.methods()
  return {
    onClick_select = function(self)
      self:emit("onClick_select", self.bind)
    end,
    onPointEnter_content = function(self)
      self:emit("onPointEnter_content", self.bind)
    end,
    onPointExit_content = function(self)
      self:emit("onPointExit_content", self.bind)
    end
  }
end

function this:open()
  this.super.open(self)
  self._pixelIconModule = self.modules.module_pixelIcon
  self._vehiclePixelIconModule = self.modules.module_vehiclePixelIcon
  self:initCell(true, self.bind.mountType)
end

function this:initCell(isInit, mountType)
  if not self.isBind then
    return
  end
  self._mountType = mountType
  if self._mountType == nil then
    return
  end
  local mountMap = L_MountStore:getMountMap(mountType)
  self._guid = mountMap[self.bind.index]
  local isEmpty = math.isEmpty(self._guid)
  local isDataChange = self._lastGuid ~= self._guid
  if isDataChange or isInit then
    self.bind.go_empty = isEmpty
    self.bind.go_normal = not isEmpty
  end
  if not isEmpty then
    if self._mountType == L_MountConst.EMountType.Kibo then
      self.bind.go_petPixelIcon = true
      self.bind.go_vehiclePixelIcon = false
      self._pixelIconModule:setGuid(self._guid)
    elseif self._mountType == L_MountConst.EMountType.Vehicle then
      self.bind.go_petPixelIcon = false
      self.bind.go_vehiclePixelIcon = true
      self._vehiclePixelIconModule:setGuid(self._guid)
    end
    local moduleMoveType = self.modules.module_mountMoveType
    moduleMoveType:setData(self._guid, self._mountType)
    self.bind.active_PetSSLBar = true
    local moduleCheckInfo = self.modules.module_checkInfo
    moduleCheckInfo:setData(self._guid, self._mountType)
  else
    self.bind.txt_index = tostring(self.bind.index)
  end
  local moduleStatus = self.modules.module_petGameplayStatus
  moduleStatus:setContentShow(self._guid == L_MountStore:getEquipMountId())
  moduleStatus:setCurSelectForMount()
  self._lastGuid = self._guid
end

return this
