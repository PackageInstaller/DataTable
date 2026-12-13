using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildExpeditionExchangeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildExpeditionExchangeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhR3VpbGRFeHBlZGl0aW9uRXhjaGFuZ2VJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKUAQolQ29uZmlnRGF0YUd1aWxkRXhw\n            ZWRpdGlvbkV4Y2hhbmdlSW5mbxIKCgJJRBgCIAEoBRJJCg1Db25kaXRpb25U\n            eXBlGAMgASgOMjIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR3VpbGRFeHBlZGl0\n            aW9uQ29uZGl0aW9uVHlwZRIUCgxFeGNoYW5nRmlnaHQYBCABKAViBnByb3Rv\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildExpeditionExchangeInfo), ConfigDataGuildExpeditionExchangeInfo.Parser, new string[3] { "ID", "ConditionType", "ExchangFight" }, null, null, null)
		}));
	}
}
