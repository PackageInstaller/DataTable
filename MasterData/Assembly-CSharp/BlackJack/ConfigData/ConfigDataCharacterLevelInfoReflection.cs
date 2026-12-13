using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhQ2hhcmFjdGVyTGV2ZWxJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJQChxDb25maWdEYXRhQ2hhcmFjdGVyTGV2ZWxJbmZv\r\n            EgoKAklEGAIgASgFEgsKA0V4cBgDIAEoBRIXCg9Jbm5lclBvd2VyUG9pbnQY\r\n            BCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterLevelInfo), ConfigDataCharacterLevelInfo.Parser, new string[3] { "ID", "Exp", "InnerPowerPoint" }, null, null, null)
		}));
	}
}
