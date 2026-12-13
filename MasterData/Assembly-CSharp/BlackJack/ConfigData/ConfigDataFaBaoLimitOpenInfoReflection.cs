using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoLimitOpenInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoLimitOpenInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhRmFCYW9MaW1pdE9wZW5JbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byJoChxDb25maWdEYXRhRmFCYW9MaW1pdE9wZW5JbmZv\n            EgoKAklEGAIgASgFEhMKC1BsYXllckxldmVsGAMgASgFEhQKDExpbWl0TW9k\n            ZUlkcxgEIAMoBRIRCglPcGVuSG91cnMYBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoLimitOpenInfo), ConfigDataFaBaoLimitOpenInfo.Parser, new string[4] { "ID", "PlayerLevel", "LimitModeIds", "OpenHours" }, null, null, null)
		}));
	}
}
