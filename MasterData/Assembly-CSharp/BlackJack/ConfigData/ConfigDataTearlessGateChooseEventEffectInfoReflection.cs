using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateChooseEventEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateChooseEventEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhVGVhcmxlc3NHYXRlQ2hvb3NlRXZlbnRFZmZlY3RJbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byKyAQorQ29uZmlnRGF0YVRl\r\n            YXJsZXNzR2F0ZUNob29zZUV2ZW50RWZmZWN0SW5mbxIKCgJJRBgCIAEoBRJL\r\n            CgpFZmZlY3RUeXBlGAMgASgOMjcuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuVGVh\r\n            cmxlc3NHYXRlQ2hvb3NlRXZlbnRFZmZlY3RUeXBlEgoKAlAxGAQgASgFEgoK\r\n            AlAyGAUgASgFEhIKCkRlc2NTdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateChooseEventEffectInfo), ConfigDataTearlessGateChooseEventEffectInfo.Parser, new string[5] { "ID", "EffectType", "P1", "P2", "DescStrKey" }, null, null, null)
		}));
	}
}
