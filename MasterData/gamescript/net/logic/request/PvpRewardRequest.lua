local PvpRewardRequest, _ = System.NewClass("PvpRewardRequest", ProtoBase)

function PvpRewardRequest:OnGainAllLevelReward(careerLevelType)
  Logger.Proto("OnGainAllLevelReward careerLevelType ", careerLevelType)
  return NetworkMgr.Instance.PvpReward:OnGainAllLevelReward(careerLevelType)
end

return PvpRewardRequest
