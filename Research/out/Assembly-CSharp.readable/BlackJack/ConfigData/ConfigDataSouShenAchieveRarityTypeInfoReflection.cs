using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenAchieveRarityTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenAchieveRarityTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhU291U2hlbkFjaGlldmVSYXJpdHlUeXBlSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iWAomQ29uZmlnRGF0YVNvdVNoZW5B\r\n            Y2hpZXZlUmFyaXR5VHlwZUluZm8SCgoCSUQYAiABKAUSDAoETmFtZRgDIAEo\r\n            CRIUCgxBY2hpZXZlUG9pbnQYBCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenAchieveRarityTypeInfo), ConfigDataSouShenAchieveRarityTypeInfo.Parser, new string[3] { "ID", "Name", "AchievePoint" }, null, null, null)
		}));
	}
}
