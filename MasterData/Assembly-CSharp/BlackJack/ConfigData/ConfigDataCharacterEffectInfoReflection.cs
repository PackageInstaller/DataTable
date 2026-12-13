using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhQ2hhcmFjdGVyRWZmZWN0SW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8i9QEKHUNvbmZpZ0RhdGFDaGFyYWN0ZXJFZmZlY3RJ\n            bmZvEgoKAklEGAIgASgFEg8KB1Jlc1BhdGgYAyABKAkSRgoTQ2hhcmFjdGVy\n            U29ja2V0VHlwZRgEIAEoDjIpLkJsYWNrSmFjay5Db25maWdEYXRhLkNoYXJh\n            Y3RlclNvY2tldFR5cGUSEAoISXNGb2xsb3cYBSABKAgSDgoGSXNMb29wGAYg\n            ASgIEhYKDklzTG9ja1JvdGF0aW9uGAcgASgIEhAKCElzQlNjYWxlGAggASgI\n            EhEKCUlzUHJlbG9hZBgJIAEoCBIQCghIb2xkVGltZRgKIAEoAmIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterEffectInfo), ConfigDataCharacterEffectInfo.Parser, new string[9] { "ID", "ResPath", "CharacterSocketType", "IsFollow", "IsLoop", "IsLockRotation", "IsBScale", "IsPreload", "HoldTime" }, null, null, null)
		}));
	}
}
