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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhRmlzaExldmVsSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8inwIKF0NvbmZpZ0RhdGFGaXNoTGV2ZWxJbmZvEgoKAklEGAIg\r\n            ASgFEg0KBU1hcElkGAMgASgFEgwKBElDT04YBCABKAkSEAoITG9ja1RpbWUY\r\n            BSABKAkSEgoKUHJlTGV2ZWxJZBgGIAEoBRJAChNVbmxvY2tDb25kaXRpb25M\r\n            aXN0GAcgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5m\r\n            bxIRCglMaW1pdFRpbWUYCCABKAUSEAoIQWltU2NvcmUYCSABKAUSEQoJRmlz\r\n            aFNjb3JlGAogASgFEhUKDUZpc2hTY29yZVRpbWUYCyABKAUSEAoIRmlzaExp\r\n            c3QYDCADKAUSEgoKTmFtZVN0cktleRgNIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
