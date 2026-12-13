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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhQWN0aXZpdHlTY2VuZUFjdGlvbi5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8iogEKHUNvbmZpZ0RhdGFBY3Rpdml0eVNjZW5lQWN0\n            aW9uEgoKAklEGAIgASgFEkEKCkFjdGlvblR5cGUYAyABKA4yLS5CbGFja0ph\n            Y2suQ29uZmlnRGF0YS5BY3Rpdml0eVNjZW5lQWN0aW9uVHlwZRIOCgZQYXJh\n            bTEYBCADKAUSDgoGUGFyYW0yGAUgAygJEhIKClRpbWVFbGFwc2UYBiABKAVi\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActivitySceneAction), ConfigDataActivitySceneAction.Parser, new string[5] { "ID", "ActionType", "Param1", "Param2", "TimeElapse" }, null, null, null)
		}));
	}
}
