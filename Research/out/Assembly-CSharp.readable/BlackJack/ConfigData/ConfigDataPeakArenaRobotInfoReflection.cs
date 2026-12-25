using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaRobotInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaRobotInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhUGVha0FyZW5hUm9ib3RJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKGAQocQ29uZmlnRGF0YVBlYWtBcmVuYVJvYm90SW5m\r\n            bxIKCgJJRBgCIAEoBRI2CgRSdWxlGAMgASgOMiguQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuUGVha0FyZW5hUm9ib3RSdWxlEg0KBVBhcmFtGAQgAygFEhMKC0Zv\r\n            cm1hdGlvbklEGAUgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaRobotInfo), ConfigDataPeakArenaRobotInfo.Parser, new string[4] { "ID", "Rule", "Param", "FormationID" }, null, null, null)
		}));
	}
}
