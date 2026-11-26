local this = class("vehicleData")
local vehicleTpl = L_GameTpl:getVehicleTpl()

function this:ctor()
  self.Guid = 0
  self.CfgId = 0
  self.RoulettePos = 0
  self.RealSpeed = 0
end

function this:InitData(guid, confId, roulettePos, speedRate)
  self.Guid = guid
  self.CfgId = confId
  self.RoulettePos = roulettePos
  self.SpeedRate = speedRate
end

function this:syncAttr(speed)
  self.RealSpeed = speed
end

return this
