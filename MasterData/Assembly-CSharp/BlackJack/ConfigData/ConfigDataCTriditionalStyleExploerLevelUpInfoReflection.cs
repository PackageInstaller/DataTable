using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCTriditionalStyleExploerLevelUpInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCTriditionalStyleExploerLevelUpInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjNDb25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVFeHBsb2VyTGV2ZWxVcElu\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvImcKLUNvbmZpZ0RhdGFD\n            VHJpZGl0aW9uYWxTdHlsZUV4cGxvZXJMZXZlbFVwSW5mbxIKCgJJRBgCIAEo\n            BRILCgNFeHAYAyABKAUSHQoVRXh0cmFLaWxsU2NvcmVQZXJjZW50GAQgASgF\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleExploerLevelUpInfo), ConfigDataCTriditionalStyleExploerLevelUpInfo.Parser, new string[3] { "ID", "Exp", "ExtraKillScorePercent" }, null, null, null)
		}));
	}
}
