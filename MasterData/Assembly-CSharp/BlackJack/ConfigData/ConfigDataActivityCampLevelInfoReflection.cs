using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivityCampLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivityCampLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhQWN0aXZpdHlDYW1wTGV2ZWxJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byJeCh9Db25maWdEYXRhQWN0aXZpdHlDYW1wTGV2\n            ZWxJbmZvEgoKAklEGAIgASgFEgsKA0V4cBgDIAEoBRIOCgZSZXdhcmQYBCAB\n            KAUSEgoKTmFtZVN0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivityCampLevelInfo), ConfigDataActivityCampLevelInfo.Parser, new string[4] { "ID", "Exp", "Reward", "NameStrKey" }, null, null, null)
		}));
	}
}
