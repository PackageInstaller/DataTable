using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoChallengeFabaoLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoChallengeFabaoLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhRmFCYW9DaGFsbGVuZ2VGYWJhb0xldmVsSW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iggEKJkNvbmZpZ0RhdGFGYUJhb0No\r\n            YWxsZW5nZUZhYmFvTGV2ZWxJbmZvEgoKAklEGAIgASgFEhgKEEVmZmVjdERl\r\n            c2NTdHJLZXkYAyABKAkSGAoQUmVjb3ZlRGVzY1N0cktleRgEIAEoCRIYChBV\r\n            bmxvY2tEZXNjU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoChallengeFabaoLevelInfo), ConfigDataFaBaoChallengeFabaoLevelInfo.Parser, new string[4] { "ID", "EffectDescStrKey", "RecoveDescStrKey", "UnlockDescStrKey" }, null, null, null)
		}));
	}
}
