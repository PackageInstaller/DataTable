using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWayPointChapterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWayPointChapterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhV2F5UG9pbnRDaGFwdGVySW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8i2wQKHUNvbmZpZ0RhdGFXYXlQb2ludENoYXB0ZXJJ\r\n            bmZvEgoKAklEGAIgASgFEgwKBE5leHQYAyABKAUSFAoMU3RhcnRFdmVudElk\r\n            GAQgASgFEhMKC0VuZEV2ZW50aUlkGAUgASgFEhMKC0tleUV2ZW50SWRzGAYg\r\n            AygFEjoKDU9wZW5Db25kaXRpb24YByADKAsyIy5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5Db25kaXRpb25JbmZvEj4KEUNvbXBsZXRlQ29uZGl0aW9uGAggAygL\r\n            MiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxIOCgZSZXdh\r\n            cmQYCSABKAUSEgoKV29ybGRNYXBJRBgKIAEoBRIXCg9CYWNrZ3JvdW5kTXVz\r\n            aWMYCyABKAkSEQoJUmVnaW9uUmVzGAwgASgJEhQKDENoYXB0ZXJJY29uMRgN\r\n            IAEoCRIUCgxDaGFwdGVySWNvbjIYDiABKAkSFAoMQ2hhcHRlckljb24zGA8g\r\n            ASgJEhQKDENoYXB0ZXJJY29uNBgQIAEoCRIWCg5Mb29rQXRXYXlQb2ludBgR\r\n            IAEoBRIZChFJc0hpZGVJbkNhbXBEaWFyeRgSIAEoCBISCgpOYW1lU3RyS2V5\r\n            GBMgASgJEhoKEkNoYXB0ZXJJbmRleFN0cktleRgUIAEoCRISCgpEZXNjU3Ry\r\n            S2V5GBUgASgJEhgKEERldGFpbERlc2NTdHJLZXkYFiABKAkSFQoNRW5kRGVz\r\n            Y1N0cktleRgXIAEoCRIUCgxQZW90cnlTdHJLZXkYGCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWayPointChapterInfo), ConfigDataWayPointChapterInfo.Parser, new string[23]
			{
				"ID", "Next", "StartEventId", "EndEventiId", "KeyEventIds", "OpenCondition", "CompleteCondition", "Reward", "WorldMapID", "BackgroundMusic",
				"RegionRes", "ChapterIcon1", "ChapterIcon2", "ChapterIcon3", "ChapterIcon4", "LookAtWayPoint", "IsHideInCampDiary", "NameStrKey", "ChapterIndexStrKey", "DescStrKey",
				"DetailDescStrKey", "EndDescStrKey", "PeotryStrKey"
			}, null, null, null)
		}));
	}
}
