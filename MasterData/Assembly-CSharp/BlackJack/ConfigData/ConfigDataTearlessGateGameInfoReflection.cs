using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateGameInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateGameInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhVGVhcmxlc3NHYXRlR2FtZUluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIp0DCh5Db25maWdEYXRhVGVhcmxlc3NHYXRlR2Ft\n            ZUluZm8SCgoCSUQYAiABKAUSFwoPSW5pdEdyb3VwSW5mb0lkGAMgASgFEhgK\n            EEZhdGlndWVSdWxlR3JvdXAYBCABKAUSHAoURmF0aWd1ZUNvc3RSdWxlR3Jv\n            dXAYBSABKAUSFwoPTWF4RmF0aWd1ZVZhbHVlGAYgASgFEh0KFUJhdHRsZUdy\n            aWRIcFJ1bGVHcm91cBgHIAEoBRIdChVXZWVrbHlSZXdhcmRSdWxlR3JvdXAY\n            CCABKAUSFQoNT3BlbkxldmVsU2hvcBgJIAEoCBIWCg5FbmVyZ3lDb3N0TGlz\n            dBgKIAMoBRITCgtNaXNzaW9uTGlzdBgLIAMoBRJGCgtWZXJzaW9uVHlwZRgM\n            IAEoDjIxLkJsYWNrSmFjay5Db25maWdEYXRhLlRlYXJsZXNzR2F0ZUdhbWVW\n            ZXJzaW9uVHlwZRI7Cg5VbmxvY2tDb25kTGlzdBgNIAMoCzIjLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateGameInfo), ConfigDataTearlessGateGameInfo.Parser, new string[12]
			{
				"ID", "InitGroupInfoId", "FatigueRuleGroup", "FatigueCostRuleGroup", "MaxFatigueValue", "BattleGridHpRuleGroup", "WeeklyRewardRuleGroup", "OpenLevelShop", "EnergyCostList", "MissionList",
				"VersionType", "UnlockCondList"
			}, null, null, null)
		}));
	}
}
