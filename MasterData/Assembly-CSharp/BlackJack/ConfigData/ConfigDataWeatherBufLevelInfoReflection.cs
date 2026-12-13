using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataWeatherBufLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataWeatherBufLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhV2VhdGhlckJ1ZkxldmVsSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ikQEKHUNvbmZpZ0RhdGFXZWF0aGVyQnVmTGV2ZWxJ\r\n            bmZvEgoKAklEGAIgASgFEhAKCEJ1ZmZMaXN0GAMgAygFEgwKBEljb24YBCAB\r\n            KAkSFAoMVUlFZmZlY3RQYXRoGAUgASgJEhYKDk5hbWVEZXNjU3RyS2V5GAYg\r\n            ASgJEhYKDkJ1ZmZEZXNjU3RyS2V5GAcgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataWeatherBufLevelInfo), ConfigDataWeatherBufLevelInfo.Parser, new string[6] { "ID", "BuffList", "Icon", "UIEffectPath", "NameDescStrKey", "BuffDescStrKey" }, null, null, null)
		}));
	}
}
