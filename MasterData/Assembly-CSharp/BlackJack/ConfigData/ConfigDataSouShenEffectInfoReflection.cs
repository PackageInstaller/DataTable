using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhU291U2hlbkVmZmVjdEluZm8ucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvItQBChtDb25maWdEYXRhU291U2hlbkVmZmVjdEluZm8S\n            CgoCSUQYAiABKAUSOwoKRWZmZWN0VHlwZRgDIAEoDjInLkJsYWNrSmFjay5D\n            b25maWdEYXRhLlNvdVNoZW5FZmZlY3RUeXBlEhEKCVRhcmdldFRhZxgEIAEo\n            BRIKCgJQMRgFIAEoBRIKCgJQMhgGIAEoBRIKCgJQMxgHIAEoBRIKCgJQNBgI\n            IAEoBRIKCgJQNRgJIAEoBRIKCgJQNhgKIAEoBRIRCglJbnRQYXJhbXMYCyAD\n            KAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenEffectInfo), ConfigDataSouShenEffectInfo.Parser, new string[10] { "ID", "EffectType", "TargetTag", "P1", "P2", "P3", "P4", "P5", "P6", "IntParams" }, null, null, null)
		}));
	}
}
