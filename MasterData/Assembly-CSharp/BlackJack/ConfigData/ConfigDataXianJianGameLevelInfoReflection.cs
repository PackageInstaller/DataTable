using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXianJianGameLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXianJianGameLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhWGlhbkppYW5HYW1lTGV2ZWxJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byJuCh9Db25maWdEYXRhWGlhbkppYW5HYW1lTGV2\n            ZWxJbmZvEgoKAklEGAIgASgFEg0KBUdyb3VwGAMgASgFEg0KBUxldmVsGAQg\n            ASgFEgsKA0V4cBgFIAEoBRIUCgxBdHRhY2tEYW1hZ2UYBiABKAViBnByb3Rv\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXianJianGameLevelInfo), ConfigDataXianJianGameLevelInfo.Parser, new string[5] { "ID", "Group", "Level", "Exp", "AttackDamage" }, null, null, null)
		}));
	}
}
