using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFishPointInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFishPointInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhRmlzaFBvaW50SW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8ipAEKF0NvbmZpZ0RhdGFGaXNoUG9pbnRJbmZvEgoKAklEGAIg\r\n            ASgFEjoKDUZpc2hQb2ludFR5cGUYAyABKA4yIy5CbGFja0phY2suQ29uZmln\r\n            RGF0YS5GaXNoUG9pbnRUeXBlEi8KBEZpc2gYBCADKAsyIS5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5HZXRGaXNoSW5mbxIQCghGaXNoVGltZRgFIAEoBWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFishPointInfo), ConfigDataFishPointInfo.Parser, new string[4] { "ID", "FishPointType", "Fish", "FishTime" }, null, null, null)
		}));
	}
}
