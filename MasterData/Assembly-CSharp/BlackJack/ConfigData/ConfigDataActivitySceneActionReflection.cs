using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActivitySceneActionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActivitySceneActionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhQWN0aXZpdHlTY2VuZUFjdGlvbi5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iogEKHUNvbmZpZ0RhdGFBY3Rpdml0eVNjZW5lQWN0\r\n            aW9uEgoKAklEGAIgASgFEkEKCkFjdGlvblR5cGUYAyABKA4yLS5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5BY3Rpdml0eVNjZW5lQWN0aW9uVHlwZRIOCgZQYXJh\r\n            bTEYBCADKAUSDgoGUGFyYW0yGAUgAygJEhIKClRpbWVFbGFwc2UYBiABKAVi\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivitySceneAction), ConfigDataActivitySceneAction.Parser, new string[5] { "ID", "ActionType", "Param1", "Param2", "TimeElapse" }, null, null, null)
		}));
	}
}
