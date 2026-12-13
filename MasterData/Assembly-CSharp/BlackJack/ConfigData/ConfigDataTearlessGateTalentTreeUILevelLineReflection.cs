using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateTalentTreeUILevelLineReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateTalentTreeUILevelLineReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjFDb25maWdEYXRhVGVhcmxlc3NHYXRlVGFsZW50VHJlZVVJTGV2ZWxMaW5l\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byJ4CitDb25maWdEYXRhVGVh\n            cmxlc3NHYXRlVGFsZW50VHJlZVVJTGV2ZWxMaW5lEgoKAklEGAIgASgFEg4K\n            BlVJUGF0aBgDIAEoCRIVCg1HcmV5U3RhdGVOYW1lGAQgASgJEhYKDkxpZ2h0\n            U3RhdGVOYW1lGAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateTalentTreeUILevelLine), ConfigDataTearlessGateTalentTreeUILevelLine.Parser, new string[4] { "ID", "UIPath", "GreyStateName", "LightStateName" }, null, null, null)
		}));
	}
}
