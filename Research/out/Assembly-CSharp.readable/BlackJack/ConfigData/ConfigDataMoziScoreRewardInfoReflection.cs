using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoziScoreRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoziScoreRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhTW96aVNjb3JlUmV3YXJkSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iXQodQ29uZmlnRGF0YU1vemlTY29yZVJld2FyZElu\r\n            Zm8SCgoCSUQYAiABKAUSEQoJQ29udGVudElkGAMgASgFEg0KBVNjb3JlGAQg\r\n            ASgFEg4KBlJld2FyZBgFIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoziScoreRewardInfo), ConfigDataMoziScoreRewardInfo.Parser, new string[4] { "ID", "ContentId", "Score", "Reward" }, null, null, null)
		}));
	}
}
