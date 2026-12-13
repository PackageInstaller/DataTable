using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEnchantmentScrollSuitableCharactersReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEnchantmentScrollSuitableCharactersReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjNDb25maWdEYXRhRW5jaGFudG1lbnRTY3JvbGxTdWl0YWJsZUNoYXJhY3Rl\r\n            cnMucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\r\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIpgBCi1Db25maWdEYXRh\r\n            RW5jaGFudG1lbnRTY3JvbGxTdWl0YWJsZUNoYXJhY3RlcnMSCgoCSUQYAiAB\r\n            KAUSWwoVU3VpdGFibGVDaGFyYWN0ZXJMaXN0GAMgAygLMjwuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuRW5jaGFudG1lbnRTY3JvbGxTdWl0YWJsZUNoYXJhY3Rl\r\n            ckxpc3RiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEnchantmentScrollSuitableCharacters), ConfigDataEnchantmentScrollSuitableCharacters.Parser, new string[2] { "ID", "SuitableCharacterList" }, null, null, null)
		}));
	}
}
