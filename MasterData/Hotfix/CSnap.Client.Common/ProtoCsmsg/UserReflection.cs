using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class UserReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static UserReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJtZXNzYWdlL3VzZXIucHJvdG8SC3Byb3RvX2NzbXNnGhhtZXNzYWdlL2Vy" + "cm9yX2NvZGUucHJvdG8aEW9iamVjdC91c2VyLnByb3RvIg4KDENTX0hlYXJ0" + "QmVhdCIOCgxTQ19IZWFydEJlYXQiRAoJU0NfTG9nb3V0EicKBnJlYXNvbhgB" + "IAEoDjIXLnByb3RvX2NzbXNnLlVzZXJTdGF0dXMSDgoGcGFyYW1zGAIgASgJ" + "IoQBChFDU19DaGFuZ2VOaWNrbmFtZRIQCghuaWNrbmFtZRgBIAEoCRIUCgxu" + "YW1lX2NmZ19pZHMYAiADKAUSFQoNbmFtZV9sYW5ndWFnZRgDIAEoBRIwChBp" + "bnZhbGlkUGFyc2VDb2RlGAUgASgOMhYucHJvdG9fY3Ntc2cuRXJyb3JDb2Rl" + "ImMKEVNDX0NoYW5nZU5pY2tuYW1lEg8KB2VyckNvZGUYASABKAUSEAoIbmlj" + "a25hbWUYAiABKAkSFAoMbmFtZV9jZmdfaWRzGAMgAygFEhUKDW5hbWVfbGFu" + "Z3VhZ2UYBCABKAUiWQoSQ1NfQ2hhbmdlU2lnbmF0dXJlEhEKCXNpZ25hdHVy" + "ZRgBIAEoCRIwChBpbnZhbGlkUGFyc2VDb2RlGAUgASgOMhYucHJvdG9fY3Nt" + "c2cuRXJyb3JDb2RlIjgKElNDX0NoYW5nZVNpZ25hdHVyZRIPCgdlcnJDb2Rl" + "GAEgASgFEhEKCXNpZ25hdHVyZRgCIAEoCSIdCgtDU19Vc2VyQmFzZRIOCgZ1" + "c2VySWQYASABKA0iSAoLU0NfVXNlckJhc2USKAoIYmFzZUluZm8YASABKAsy" + "Fi5wcm90b19vYmplY3QuVXNlckJhc2USDwoHZXJyQ29kZRgCIAEoBSJDChdT" + "Q19VcGRhdGVVc2VyQmFzZU5vdGlmeRIoCghiYXNlSW5mbxgBIAEoCzIWLnBy" + "b3RvX29iamVjdC5Vc2VyQmFzZSKcAQoOU0NfVXNlckxldmVsVXASEAoIb3Jn" + "TGV2ZWwYASABKAUSEAoIbmV3TGV2ZWwYAiABKAUSNwoGcmV3YXJkGAMgAygL" + "MicucHJvdG9fY3Ntc2cuU0NfVXNlckxldmVsVXAuUmV3YXJkRW50cnkaLQoL" + "UmV3YXJkRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4ASKS" + "AQoNU0NfVXNlckFkZEV4cBINCgVsZXZlbBgBIAEoBRILCgNleHAYAiABKAMS" + "NgoGcmV3YXJkGAMgAygLMiYucHJvdG9fY3Ntc2cuU0NfVXNlckFkZEV4cC5S" + "ZXdhcmRFbnRyeRotCgtSZXdhcmRFbnRyeRILCgNrZXkYASABKAUSDQoFdmFs" + "dWUYAiABKAM6AjgBIjEKE1NDX05vdGlmeURhaWx5UmVzZXQSGgoSbGFzdERh" + "aWx5UmVzZXRUaW1lGAEgASgDIkcKFVNDX05vdGlmeVVzZXJCYXNlSW5mbxIN" + "CgVsZXZlbBgBIAEoBRIMCgRuYW1lGAIgASgJEhEKCXNpZ25hdHVyZRgDIAEo" + "CSIQCg5DU19SZXFMb2dpbk1zZyI2ChhTQ19Ob3RpZnlVcGRhdGVDbGllbnRM" + "b2cSDQoFdG9rZW4YASABKAkSCwoDdXJsGAIgASgJIjkKEkNTX0dhaW5MZXZl" + "bFJld2FyZBIRCglsZXZlbF9pZHMYASADKAUSEAoIZ2Fpbl9hbGwYAiABKAgi" + "uQEKElNDX0dhaW5MZXZlbFJld2FyZBIRCglsZXZlbF9pZHMYASADKAUSEAoI" + "Z2Fpbl9hbGwYAiABKAgSOwoGcmV3YXJkGAMgAygLMisucHJvdG9fY3Ntc2cu" + "U0NfR2FpbkxldmVsUmV3YXJkLlJld2FyZEVudHJ5EhIKCmVycm9yX2NvZGUY" + "BCABKAUaLQoLUmV3YXJkRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIg" + "ASgDOgI4ASIsChJTQ19MZXZlbFJld2FyZEluZm8SFgoOZ2Fpbl9sZXZlbF9p" + "ZHMYASADKAUiLAoWU0NfQ29tbW9uRXJyb3JDb2RlVGlwcxISCgplcnJvcl9j" + "b2RlGAEgASgFKqYFCgpVc2VyU3RhdHVzEhAKDFN0YXR1c05vcm1hbBAAEhgK" + "FFN0YXR1c1NlcnZlck1haW50YWluEAESGwoXU3RhdHVzU2VydmVyUmVhZFRp" + "bWVPdXQQAhIdChlTdGF0dXNNZXNzYWdlTWF4RnJlcXVlbmN5EAMSFgoSU3Rh" + "dHVzVXNlck5vdExvZ2luEAQSFgoSU3RhdHVzVXNlckxvZ2luaW5nEAUSGAoU" + "U3RhdHVzRm9yYmluRGV2TG9naW4QBhIVChFTdGF0dXNVc2VyTG9naW5lZBAH" + "EhEKDVN0YXR1c0NyaXRpY2EQCBIZChVTdGF0dXNMb2dpbkF1dGhGYWlsZWQQ" + "CRIUChBTdGF0dXNHYXRlUmVtYWluEBQSGgoWU3RhdHVzSGVhdGJlYXRPdmVy" + "dGltZRAXEhoKFlN0YXR1c090aGVyRGV2aWNlTG9naW4QGBIYChRTdGF0dXNS" + "ZWdpc3RlckZhaWxlZBAZEhsKF1N0YXR1c0NoYXJhY3Rlck5vdEV4aXN0EBoS" + "EAoMU3RhdHVzR01LaWNrEBsSFwoTU3RhdHVzTG9naW5PdmVydGltZRAcEhkK" + "FVN0YXR1c09wZXJhdGVBYm5vcm1hbBAdEhQKEFN0YXR1c1VzZXJCYW5uZWQQ" + "HhIaChZTdGF0dXNDbGllbnROZWVkVXBkYXRlEB8SFgoSU3RhdHVzU2VydmVy" + "SXNGdWxsECASFwoTU3RhdHVzU2VydmVyTm90T3BlbhAhEh4KGlN0YXR1c1Nl" + "cnZlckxvZ2luRm9yYmlkZGVuECISIQodU3RhdHVzU2VydmVyUmVnaXN0ZXJG" + "b3JiaWRkZW4QIxIRCg1TdGF0dXNCYW5UaW1lECQSHQoZU3RhdHVzU2VydmVy" + "SGFzQmVlbkNsb3NlZBAlQhZaFHB4L3Byb3RvL3Byb3RvX2NzbXNnYgZwcm90" + "bzM="), new FileDescriptor[2]
		{
			ErrorCodeReflection.Descriptor,
			ProtoObject.UserReflection.Descriptor
		}, new GeneratedClrTypeInfo(new Type[1] { typeof(UserStatus) }, new GeneratedClrTypeInfo[20]
		{
			new GeneratedClrTypeInfo(typeof(CS_HeartBeat), CS_HeartBeat.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_HeartBeat), SC_HeartBeat.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Logout), SC_Logout.Parser, new string[2] { "Reason", "Params" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ChangeNickname), CS_ChangeNickname.Parser, new string[4] { "Nickname", "NameCfgIds", "NameLanguage", "InvalidParseCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ChangeNickname), SC_ChangeNickname.Parser, new string[4] { "ErrCode", "Nickname", "NameCfgIds", "NameLanguage" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ChangeSignature), CS_ChangeSignature.Parser, new string[2] { "Signature", "InvalidParseCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ChangeSignature), SC_ChangeSignature.Parser, new string[2] { "ErrCode", "Signature" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_UserBase), CS_UserBase.Parser, new string[1] { "UserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UserBase), SC_UserBase.Parser, new string[2] { "BaseInfo", "ErrCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateUserBaseNotify), SC_UpdateUserBaseNotify.Parser, new string[1] { "BaseInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UserLevelUp), SC_UserLevelUp.Parser, new string[3] { "OrgLevel", "NewLevel", "Reward" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_UserAddExp), SC_UserAddExp.Parser, new string[3] { "Level", "Exp", "Reward" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyDailyReset), SC_NotifyDailyReset.Parser, new string[1] { "LastDailyResetTime" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyUserBaseInfo), SC_NotifyUserBaseInfo.Parser, new string[3] { "Level", "Name", "Signature" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ReqLoginMsg), CS_ReqLoginMsg.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyUpdateClientLog), SC_NotifyUpdateClientLog.Parser, new string[2] { "Token", "Url" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GainLevelReward), CS_GainLevelReward.Parser, new string[2] { "LevelIds", "GainAll" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainLevelReward), SC_GainLevelReward.Parser, new string[4] { "LevelIds", "GainAll", "Reward", "ErrorCode" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_LevelRewardInfo), SC_LevelRewardInfo.Parser, new string[1] { "GainLevelIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_CommonErrorCodeTips), SC_CommonErrorCodeTips.Parser, new string[1] { "ErrorCode" }, null, null, null)
		}));
	}
}
