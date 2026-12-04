using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class ActivityBpReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivityBpReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChltZXNzYWdlL2FjdGl2aXR5X2JwLnByb3RvEgtwcm90b19jc21zZxoYb2Jq" + "ZWN0L2FjdGl2aXR5X2JwLnByb3RvIkgKFlNDX0FjdGl2aXR5QnBMb2dpbklu" + "Zm8SLgoHYnBJbmZvcxgBIAMoCzIdLnByb3RvX29iamVjdC5BY3Rpdml0eUJw" + "SW5mb3MiYAoTU0NfVXBkYXRlQWN0aXZpdHlCcBINCgVsZXZlbBgBIAEoBRIL" + "CgNleHAYAiABKAUSGQoRYWNjdW11bGF0ZVdlZWtFeHAYAyABKAUSEgoKYWN0" + "aXZpdHlJZBgEIAEoBSIuCgtDU19CdXlCcEV4cBISCgphY3Rpdml0eUlkGAEg" + "ASgFEgsKA251bRgCIAEoBSJCCgtTQ19CdXlCcEV4cBISCgphY3Rpdml0eUlk" + "GAEgASgFEgsKA251bRgCIAEoBRISCgplcnJvcl9jb2RlGAMgASgFIkcKFENT" + "X0dhaW5CcExldmVsUmV3YXJkEhIKCmFjdGl2aXR5SWQYASABKAUSDAoEYnBJ" + "ZBgCIAEoBRINCgVsZXZlbBgDIAEoBSLMAQoUU0NfR2FpbkJwTGV2ZWxSZXdh" + "cmQSEgoKYWN0aXZpdHlJZBgBIAEoBRIMCgRicElkGAIgASgFEg0KBWxldmVs" + "GAMgASgFEj8KB2l0ZW1NYXAYBCADKAsyLi5wcm90b19jc21zZy5TQ19HYWlu" + "QnBMZXZlbFJld2FyZC5JdGVtTWFwRW50cnkSEgoKZXJyb3JfY29kZRgFIAEo" + "BRouCgxJdGVtTWFwRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgD" + "OgI4ASIoChJDU19HYWluQWxsQnBSZXdhcmQSEgoKYWN0aXZpdHlJZBgBIAEo" + "BSKrAQoSU0NfR2FpbkFsbEJwUmV3YXJkEhIKCmFjdGl2aXR5SWQYASABKAUS" + "PQoHaXRlbU1hcBgCIAMoCzIsLnByb3RvX2NzbXNnLlNDX0dhaW5BbGxCcFJl" + "d2FyZC5JdGVtTWFwRW50cnkSEgoKZXJyb3JfY29kZRgDIAEoBRouCgxJdGVt" + "TWFwRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4AUIWWhRw" + "eC9wcm90by9wcm90b19jc21zZ2IGcHJvdG8z"), new FileDescriptor[1] { ProtoObject.ActivityBpReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(SC_ActivityBpLoginInfo), SC_ActivityBpLoginInfo.Parser, new string[1] { "BpInfos" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_UpdateActivityBp), SC_UpdateActivityBp.Parser, new string[4] { "Level", "Exp", "AccumulateWeekExp", "ActivityId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_BuyBpExp), CS_BuyBpExp.Parser, new string[2] { "ActivityId", "Num" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_BuyBpExp), SC_BuyBpExp.Parser, new string[3] { "ActivityId", "Num", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GainBpLevelReward), CS_GainBpLevelReward.Parser, new string[3] { "ActivityId", "BpId", "Level" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainBpLevelReward), SC_GainBpLevelReward.Parser, new string[5] { "ActivityId", "BpId", "Level", "ItemMap", "ErrorCode" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_GainAllBpReward), CS_GainAllBpReward.Parser, new string[1] { "ActivityId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainAllBpReward), SC_GainAllBpReward.Parser, new string[3] { "ActivityId", "ItemMap", "ErrorCode" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
