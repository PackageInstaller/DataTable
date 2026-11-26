local this = {}

function this:init()
  this.super.init(self)
  self.data = {
    mountCdTime = 0,
    mountSatietyPercent = 1,
    vehicleDataList = {}
  }
end

function this:getMountMap(mountType)
  local _mountType = L_MountConst.EMountType.Kibo
  if mountType ~= nil then
    _mountType = mountType
  end
  local mountMap = AzurWorld.mountMgr:GetMountRouletteData(_mountType)
  local res = {}
  for i, v in pairs(mountMap) do
    if not math.isEmpty(v) then
      res[i] = v
    end
  end
  return res
end

function this:getEquipMountId()
  return AzurWorld.mountMgr:GetEquipMountId()
end

function this:getRecordMountSatietyPercent()
  return self.data.mountSatietyPercent
end

function this:syncVehicleDataList()
  local sourceData = AzurWorld.mountMgr:GetAllVehicleData()
  for guid, v in pairs(sourceData) do
    if self.data.vehicleDataList[guid] == nil then
      local newData = require(L_R.store .. "mount.data.vehicleData").new()
      newData:InitData(v.Guid, v.CfgId, v.RoulettePos, v.SpeedRate)
      self.data.vehicleDataList[guid] = newData
    else
      self.data.vehicleDataList[guid]:InitData(v.Guid, v.CfgId, v.RoulettePos, v.SpeedRate)
    end
  end
end

function this:getVehicleDataList()
  local res = {}
  for k, v in pairs(self.data.vehicleDataList) do
    res[k] = v
  end
  return res
end

function this:getVehicleData(guid)
  local vehicleData = self.data.vehicleDataList[guid]
  return vehicleData
end

function this:syncVehicleAttr(guid, speed)
  local vehicle = self:getVehicleData(guid)
  if vehicle == nil then
    return
  end
  vehicle:syncAttr(speed)
end

return this
