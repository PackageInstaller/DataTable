using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInnerForceCharacterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInnerForceCharacterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhSW5uZXJGb3JjZUNoYXJhY3RlckluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIncKIUNvbmZpZ0RhdGFJbm5lckZvcmNlQ2hh\n            cmFjdGVySW5mbxIKCgJJRBgCIAEoBRIUCgxBcmNhbmVTa2lsbHMYAyADKAUS\n            GQoRUmVmaW5lZFRlbXBsYXRlSWQYBCABKAUSFQoNTmVlZENoYXJMZXZlbBgF\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerForceCharacterInfo), ConfigDataInnerForceCharacterInfo.Parser, new string[4] { "ID", "ArcaneSkills", "RefinedTemplateId", "NeedCharLevel" }, null, null, null)
		}));
	}
}
