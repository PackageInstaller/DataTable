local NetworkMgr = require("Network.NetworkMgr")
local RailWayRequest, Super = System.NewClass("RailWayRequest", ProtoBase)

function RailWayRequest:ReqOnOpenRailWay()
  Logger.Proto("RailWayRequest:ReqOnOpenRailWay")
  return NetworkMgr.Instance.RailWay:OnOpenRailWay()
end

return RailWayRequest
