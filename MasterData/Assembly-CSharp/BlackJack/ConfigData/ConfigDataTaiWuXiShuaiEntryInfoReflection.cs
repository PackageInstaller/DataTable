using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhVGFpV3VYaVNodWFpRW50cnlJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byLgCAofQ29uZmlnRGF0YVRhaVd1WGlTaHVhaUVu\n            dHJ5SW5mbxIKCgJJRBgCIAEoBRISCgpBY3Rpdml0eUlkGAMgASgFEjoKDU9w\n            ZW5Db25kaXRpb24YBCADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5Db25k\n            aXRpb25JbmZvEhEKCU1hcElkTGlzdBgFIAMoBRJCCg9IYW5kYm9va1Jld2Fy\n            ZHMYBiADKAsyKS5CbGFja0phY2suQ29uZmlnRGF0YS5UYWlXdVhTSGFuZEJv\n            b2tJbmZvEjwKCUluaXRJdGVtcxgHIAMoCzIpLkJsYWNrSmFjay5Db25maWdE\n            YXRhLlRhaVd1WFNJbml0SXRlbWluZm8SFgoOQ3JpY2tldEx1Y2tNaW4YCCAB\n            KAUSFgoOQ3JpY2tldEx1Y2tNYXgYCSABKAUSRwoUS2luZ0dyaWRMdWNrU3Rl\n            cExpc3QYCiADKAsyKS5CbGFja0phY2suQ29uZmlnRGF0YS5UYWlXdVhTS2lu\n            Z0dyaWRJbmZvEhMKC0tpbmdHcmlkTWF4GAsgASgFEh8KF0tpbmdQcm9tb3Rl\n            TWF4TnVtZXJhdG9yGAwgASgFEh0KFUtpbmdQcm9tb3RlTHVja0ZhY3RvchgN\n            IAEoBRIeChZQcm9iYWJpbGl0eURlbm9taW5hdG9yGA4gASgFEhUKDUtpbmdX\n            ZWlnaHRJbmMYDyABKAUSFwoPTm9ybWFsV2VpZ2h0SW5jGBAgASgFEhgKEENh\n            dGNoRHVyYXRpb25TZWMYESABKAUSGAoQQXV0b1NlbGxNYXhHcmFkZRgSIAEo\n            BRIaChJDcmlja2V0SmFyQ2FwYWNpdHkYEyABKAUSFgoOQ3VycmVuY3lJdGVt\n            SWQYFCABKAUSQgoMSW5pdENyaWNrZXRzGBUgAygLMiwuQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuVGFpV3VYU0luaXRDcmlja2V0SW5mbxIbChNDYXB0dXJlU2lu\n            Z0NvbmZpZ0lkGBYgASgFEh4KFkluZGVudGlmeVN1Y2NEaWFsb2dJZHMYFyAD\n            KAUSHgoWSW5kZW50aWZ5RmFpbERpYWxvZ0lkcxgYIAMoBRJOCiFIYW5kYm9v\n            a0J1dHRvblVubG9ja0NvbmRpdGlvbkxpc3QYGSADKAsyIy5CbGFja0phY2su\n            Q29uZmlnRGF0YS5Db25kaXRpb25JbmZvElAKI0NyaWNrZXRKYXJCdXR0b25V\n            bmxvY2tDb25kaXRpb25MaXN0GBogAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEuQ29uZGl0aW9uSW5mbxIfChdPcGVuQ29uZGl0aW9uRGVzY1N0cktleRgb\n            IAEoCRIvCidIYW5kYm9va0J1dHRvblVubG9ja0NvbmRpdGlvbkRlc2NTdHJL\n            ZXkYHCABKAkSMQopQ3JpY2tldEphckJ1dHRvblVubG9ja0NvbmRpdGlvbkRl\n            c2NTdHJLZXkYHSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiEntryInfo), ConfigDataTaiWuXiShuaiEntryInfo.Parser, new string[28]
			{
				"ID", "ActivityId", "OpenCondition", "MapIdList", "HandbookRewards", "InitItems", "CricketLuckMin", "CricketLuckMax", "KingGridLuckStepList", "KingGridMax",
				"KingPromoteMaxNumerator", "KingPromoteLuckFactor", "ProbabilityDenominator", "KingWeightInc", "NormalWeightInc", "CatchDurationSec", "AutoSellMaxGrade", "CricketJarCapacity", "CurrencyItemId", "InitCrickets",
				"CaptureSingConfigId", "IndentifySuccDialogIds", "IndentifyFailDialogIds", "HandbookButtonUnlockConditionList", "CricketJarButtonUnlockConditionList", "OpenConditionDescStrKey", "HandbookButtonUnlockConditionDescStrKey", "CricketJarButtonUnlockConditionDescStrKey"
			}, null, null, null)
		}));
	}
}
