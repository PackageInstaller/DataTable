using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class SignReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SignReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChJtZXNzYWdlL3NpZ24ucHJvdG8SC3Byb3RvX2NzbXNnGhpvYmplY3QvYWN0" + "aXZpdHlfc2lnbi5wcm90byJMChdTQ19Ob3RpZnlTaWduUmV3YXJkTGlzdBIx" + "CglzaWduSW5mb3MYAiADKAsyHi5wcm90b19vYmplY3QuVXNlckFjdGl2aXR5" + "U2lnbiIiChBDU19HZXRTaWduUmV3YXJkEg4KBnNpZ25JZBgBIAEoBSKiAQoQ" + "U0NfR2V0U2lnblJld2FyZBIRCgllcnJvckNvZGUYASABKAUSDgoGc2lnbklk" + "GAIgAygFEjsKB2l0ZW1NYXAYAyADKAsyKi5wcm90b19jc21zZy5TQ19HZXRT" + "aWduUmV3YXJkLkl0ZW1NYXBFbnRyeRouCgxJdGVtTWFwRW50cnkSCwoDa2V5" + "GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4ASJTChVTQ19Ob3RpZnlSZWNoYXJn" + "ZVNpZ24SEgoKYWN0aXZpdHlJZBgBIAEoBRISCgpyZWNoYXJnZUlkGAIgASgF" + "EhIKCnNpZ25JZExpc3QYAyADKAVCFloUcHgvcHJvdG8vcHJvdG9fY3Ntc2di" + "BnByb3RvMw=="), new FileDescriptor[1] { ActivitySignReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifySignRewardList), SC_NotifySignRewardList.Parser, new string[1] { "SignInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GetSignReward), CS_GetSignReward.Parser, new string[1] { "SignId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetSignReward), SC_GetSignReward.Parser, new string[3] { "ErrorCode", "SignId", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SC_NotifyRechargeSign), SC_NotifyRechargeSign.Parser, new string[3] { "ActivityId", "RechargeId", "SignIdList" }, null, null, null)
		}));
	}
}
