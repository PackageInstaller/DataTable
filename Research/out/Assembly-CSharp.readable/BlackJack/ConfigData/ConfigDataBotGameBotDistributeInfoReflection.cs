using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBotGameBotDistributeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBotGameBotDistributeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQm90R2FtZUJvdERpc3RyaWJ1dGVJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byJyCiJDb25maWdEYXRhQm90R2FtZUJvdERp\r\n            c3RyaWJ1dGVJbmZvEgoKAklEGAIgASgFEg8KB0dyb3VwSWQYAyABKAUSEQoJ\r\n            UmFua1JhbmdlGAQgAygFEg4KBldlaWdodBgFIAEoBRIMCgRSYXRlGAYgASgF\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBotGameBotDistributeInfo), ConfigDataBotGameBotDistributeInfo.Parser, new string[5] { "ID", "GroupId", "RankRange", "Weight", "Rate" }, null, null, null)
		}));
	}
}
