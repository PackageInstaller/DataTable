using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeCharacterGiveGiftInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeCharacterGiveGiftInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhSG9tZUNoYXJhY3RlckdpdmVHaWZ0SW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i8AIKI0NvbmZpZ0RhdGFIb21lQ2hhcmFj\n            dGVyR2l2ZUdpZnRJbmZvEgoKAklEGAIgASgFEhAKCExvdmVMaXN0GAMgAygF\n            EhYKDkxvdmVQZXJjZW50YWdlGAQgASgFEhgKEERpc2FncmVlYWJsZUxpc3QY\n            BSADKAUSHgoWRGlzYWdyZWVhYmxlUGVyY2VudGFnZRgGIAEoBRJICgxMZXZl\n            bFJld2FyZHMYByADKAsyMi5CbGFja0phY2suQ29uZmlnRGF0YS5Ib21lQ2hh\n            cmFjdGVyTGV2ZWxSZXdhcmRJbmZvEh4KFkV4Y2VwdERhaWx5TWlzc2lvbkxp\n            c3QYCCADKAUSGAoQRW5qb3lQZXJmb3JtYW5jZRgJIAEoBRIZChFOb3JtYWxQ\n            ZXJmb3JtYW5jZRgKIAEoBRIaChJEaXNsaWtlUGVyZm9ybWFuY2UYCyABKAUS\n            HgoWTGV2ZWxSZXdhcmRzRGVzY1N0cktleRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeCharacterGiveGiftInfo), ConfigDataHomeCharacterGiveGiftInfo.Parser, new string[11]
			{
				"ID", "LoveList", "LovePercentage", "DisagreeableList", "DisagreeablePercentage", "LevelRewards", "ExceptDailyMissionList", "EnjoyPerformance", "NormalPerformance", "DislikePerformance",
				"LevelRewardsDescStrKey"
			}, null, null, null)
		}));
	}
}
