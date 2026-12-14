local NetworkMgr = require("Network.NetworkMgr")
local SettingRequest, Super = System.NewClass("SettingRequest", ProtoBase)

function SettingRequest:ReqShareReward()
  Logger.Proto("ReqShareReward")
  return NetworkMgr.Instance.Setting:GainShareReward()
end

function SettingRequest:ReqBindPhoneReward()
  Logger.Proto("ReqBindPhoneReward")
  return NetworkMgr.Instance.Setting:GainBindPhoneReward()
end

function SettingRequest:ReqGainAttentionCommunityReward(communityName)
  Logger.Proto("ReqGainAttentionCommunityReward: communityName=%s", communityName)
  return NetworkMgr.Instance.Setting:GainAttentionCommunityReward(communityName)
end

function SettingRequest:ReqGainTranslateGratitudeReward()
  Logger.Proto("ReqGainTranslateGratitudeReward")
  return NetworkMgr.Instance.Setting:GainTranslateGratitudeReward()
end

function SettingRequest:ReqChangeLanguage(code)
  Logger.Proto("ReqChangeLanguage: code=%s", code)
  return NetworkMgr.Instance.Setting:ChangeLanguage(code)
end

function SettingRequest:ReqGetOSLoginReward(loginRewardType)
  Logger.Proto("ReqGetOSLoginReward: loginRewardType=%s", loginRewardType)
  return NetworkMgr.Instance.Setting:GetOSLoginReward(loginRewardType)
end

function SettingRequest:ReqRefreshBindPhoneOrEmailState()
  Logger.Proto("ReqRefreshBindPhoneOrEmailState")
  return NetworkMgr.Instance.Setting:OnRefreshBindPhoneOrEmailState()
end

return SettingRequest
