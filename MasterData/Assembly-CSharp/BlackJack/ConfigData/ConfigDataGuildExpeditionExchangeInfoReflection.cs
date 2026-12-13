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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhR3VpbGRFeHBlZGl0aW9uRXhjaGFuZ2VJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKUAQolQ29uZmlnRGF0YUd1aWxkRXhw\r\n            ZWRpdGlvbkV4Y2hhbmdlSW5mbxIKCgJJRBgCIAEoBRJJCg1Db25kaXRpb25U\r\n            eXBlGAMgASgOMjIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR3VpbGRFeHBlZGl0\r\n            aW9uQ29uZGl0aW9uVHlwZRIUCgxFeGNoYW5nRmlnaHQYBCABKAViBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildExpeditionExchangeInfo), ConfigDataGuildExpeditionExchangeInfo.Parser, new string[3] { "ID", "ConditionType", "ExchangFight" }, null, null, null)
		}));
	}
}
