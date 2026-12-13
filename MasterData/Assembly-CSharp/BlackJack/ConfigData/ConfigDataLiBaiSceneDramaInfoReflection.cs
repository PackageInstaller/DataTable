using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataLiBaiSceneDramaInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataLiBaiSceneDramaInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhTGlCYWlTY2VuZURyYW1hSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8ijgEKHUNvbmZpZ0RhdGFMaUJhaVNjZW5lRHJhbWFJ\n            bmZvEgoKAklEGAIgASgFEhUKDVVucmVhbFNjZW5lSUQYAyABKAUSDAoEVGlt\n            ZRgEIAEoBRIRCglIaWRlQUlOUEMYBSABKAUSFAoMSGlkZUxldmVsTlBDGAYg\n            ASgFEhMKC0hpZGVMZXZlbFVJGAcgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataLiBaiSceneDramaInfo), ConfigDataLiBaiSceneDramaInfo.Parser, new string[6] { "ID", "UnrealSceneID", "Time", "HideAINPC", "HideLevelNPC", "HideLevelUI" }, null, null, null)
		}));
	}
}
