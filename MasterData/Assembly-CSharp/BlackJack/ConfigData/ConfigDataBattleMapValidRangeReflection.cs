using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleMapValidRangeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleMapValidRangeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhQmF0dGxlTWFwVmFsaWRSYW5nZS5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8icwodQ29uZmlnRGF0YUJhdHRsZU1hcFZhbGlkUmFu\n            Z2USCgoCSUQYAiABKAUSEQoJQmVnaW5Qb3NYGAMgASgFEhEKCUJlZ2luUG9z\n            WRgEIAEoBRIPCgdFbmRQb3NYGAUgASgFEg8KB0VuZFBvc1kYBiABKAViBnBy\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleMapValidRange), ConfigDataBattleMapValidRange.Parser, new string[5] { "ID", "BeginPosX", "BeginPosY", "EndPosX", "EndPosY" }, null, null, null)
		}));
	}
}
