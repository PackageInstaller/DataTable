using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeRandomEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeRandomEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlUmFuZG9tRWZmZWN0SW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iigEKKUNvbmZpZ0RhdGFBYnlz\r\n            c2xDaGFsbGVuZ2VSYW5kb21FZmZlY3RJbmZvEgoKAklEGAIgASgFEg8KB0dy\r\n            b3VwSWQYAyABKAUSEQoJQXNzaXN0SWRzGAQgAygFEi0KBFNpZ24YBSABKA4y\r\n            Hy5CbGFja0phY2suQ29uZmlnRGF0YS5BY3RvclNpZ25iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeRandomEffectInfo), ConfigDataAbysslChallengeRandomEffectInfo.Parser, new string[4] { "ID", "GroupId", "AssistIds", "Sign" }, null, null, null)
		}));
	}
}
