using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCardContentDescriptionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCardContentDescriptionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQ2FyZENvbnRlbnREZXNjcmlwdGlvbi5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8irAEKIENvbmZpZ0RhdGFDYXJkQ29udGVudERl\r\n            c2NyaXB0aW9uEgoKAklEGAIgASgFEhMKC05hbWUxU3RyS2V5GAMgASgJEhMK\r\n            C0Rlc2MxU3RyS2V5GAQgASgJEhMKC05hbWUyU3RyS2V5GAUgASgJEhMKC0Rl\r\n            c2MyU3RyS2V5GAYgASgJEhMKC05hbWUzU3RyS2V5GAcgASgJEhMKC0Rlc2Mz\r\n            U3RyS2V5GAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCardContentDescription), ConfigDataCardContentDescription.Parser, new string[7] { "ID", "Name1StrKey", "Desc1StrKey", "Name2StrKey", "Desc2StrKey", "Name3StrKey", "Desc3StrKey" }, null, null, null)
		}));
	}
}
