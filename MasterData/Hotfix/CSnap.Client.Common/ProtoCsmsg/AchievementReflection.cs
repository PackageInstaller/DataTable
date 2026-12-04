using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class AchievementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AchievementReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChltZXNzYWdlL2FjaGlldmVtZW50LnByb3RvEgtwcm90b19jc21zZxoYb2Jq" + "ZWN0L2FjaGlldmVtZW50LnByb3RvIjUKGFNDX05vdGlmeUFjaGlldmVtZW50" + "TGlzdBIZChFhY2hpZXZlbWVudElkTGlzdBgBIAMoBSIqChZDU19Mb29rQWNo" + "aWV2ZW1lbnRMaXN0EhAKCHN5c3RlbUlkGAEgASgFIl8KFlNDX0xvb2tBY2hp" + "ZXZlbWVudExpc3QSEQoJZXJyb3JDb2RlGAEgASgFEjIKD2FjaGlldmVtZW50" + "TGlzdBgCIAMoCzIZLnByb3RvX29iamVjdC5BY2hpZXZlbWVudCJCChdDU19H" + "ZXRBY2hpZXZlbWVudFJld2FyZBIQCghzeXN0ZW1JZBgBIAEoBRIVCg1hY2hp" + "ZXZlbWVudElkGAIgASgFIrcBChdTQ19HZXRBY2hpZXZlbWVudFJld2FyZBIR" + "CgllcnJvckNvZGUYASABKAUSFQoNYWNoaWV2ZW1lbnRJZBgCIAEoBRJCCgdp" + "dGVtTWFwGAMgAygLMjEucHJvdG9fY3Ntc2cuU0NfR2V0QWNoaWV2ZW1lbnRS" + "ZXdhcmQuSXRlbU1hcEVudHJ5Gi4KDEl0ZW1NYXBFbnRyeRILCgNrZXkYASAB" + "KAUSDQoFdmFsdWUYAiABKAM6AjgBQhZaFHB4L3Byb3RvL3Byb3RvX2NzbXNn" + "YgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.AchievementReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifyAchievementList), SC_NotifyAchievementList.Parser, new string[1] { "AchievementIdList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LookAchievementList), CS_LookAchievementList.Parser, new string[1] { "SystemId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_LookAchievementList), SC_LookAchievementList.Parser, new string[2] { "ErrorCode", "AchievementList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GetAchievementReward), CS_GetAchievementReward.Parser, new string[2] { "SystemId", "AchievementId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GetAchievementReward), SC_GetAchievementReward.Parser, new string[3] { "ErrorCode", "AchievementId", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
