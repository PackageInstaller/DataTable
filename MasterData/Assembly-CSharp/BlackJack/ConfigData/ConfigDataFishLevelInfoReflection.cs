using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFishLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFishLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhRmlzaExldmVsSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8inwIKF0NvbmZpZ0RhdGFGaXNoTGV2ZWxJbmZvEgoKAklEGAIg\n            ASgFEg0KBU1hcElkGAMgASgFEgwKBElDT04YBCABKAkSEAoITG9ja1RpbWUY\n            BSABKAkSEgoKUHJlTGV2ZWxJZBgGIAEoBRJAChNVbmxvY2tDb25kaXRpb25M\n            aXN0GAcgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5m\n            bxIRCglMaW1pdFRpbWUYCCABKAUSEAoIQWltU2NvcmUYCSABKAUSEQoJRmlz\n            aFNjb3JlGAogASgFEhUKDUZpc2hTY29yZVRpbWUYCyABKAUSEAoIRmlzaExp\n            c3QYDCADKAUSEgoKTmFtZVN0cktleRgNIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFishLevelInfo), ConfigDataFishLevelInfo.Parser, new string[12]
			{
				"ID", "MapId", "ICON", "LockTime", "PreLevelId", "UnlockConditionList", "LimitTime", "AimScore", "FishScore", "FishScoreTime",
				"FishList", "NameStrKey"
			}, null, null, null)
		}));
	}
}
