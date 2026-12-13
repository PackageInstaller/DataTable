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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhRmlzaFBvaW50SW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8ipAEKF0NvbmZpZ0RhdGFGaXNoUG9pbnRJbmZvEgoKAklEGAIg\n            ASgFEjoKDUZpc2hQb2ludFR5cGUYAyABKA4yIy5CbGFja0phY2suQ29uZmln\n            RGF0YS5GaXNoUG9pbnRUeXBlEi8KBEZpc2gYBCADKAsyIS5CbGFja0phY2su\n            Q29uZmlnRGF0YS5HZXRGaXNoSW5mbxIQCghGaXNoVGltZRgFIAEoBWIGcHJv\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFishPointInfo), ConfigDataFishPointInfo.Parser, new string[4] { "ID", "FishPointType", "Fish", "FishTime" }, null, null, null)
		}));
	}
}
