using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCommonEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCommonEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhQ29tbW9uRWZmZWN0SW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8iqQEKGkNvbmZpZ0RhdGFDb21tb25FZmZlY3RJbmZvEgoK\r\n            AklEGAIgASgFEi0KBFR5cGUYAyABKA4yHy5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5BZmZpeFR5cGUSPQoMRWZmZWN0VGFyZ2V0GAQgASgOMicuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQWZmaXhFZmZlY3RUYXJnZXQSEQoJUGFyYW1MaXN0GAUg\r\n            AygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCommonEffectInfo), ConfigDataCommonEffectInfo.Parser, new string[4] { "ID", "Type", "EffectTarget", "ParamList" }, null, null, null)
		}));
	}
}
