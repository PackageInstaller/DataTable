using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataOldRegionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataOldRegionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhT2xkUmVnaW9uSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8ihgEKF0NvbmZpZ0RhdGFPbGRSZWdpb25JbmZvEgoKAklEGAIg\r\n            ASgFEgwKBE5hbWUYAyABKAkSDAoERGVzYxgEIAEoCRIRCglTdGFydFRpbWUY\r\n            BSABKAkSDwoHRW5kVGltZRgGIAEoCRIQCghDb3B5TGlzdBgHIAMoBRINCgVW\r\n            aWRlbxgIIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataOldRegionInfo), ConfigDataOldRegionInfo.Parser, new string[7] { "ID", "Name", "Desc", "StartTime", "EndTime", "CopyList", "Video" }, null, null, null)
		}));
	}
}
