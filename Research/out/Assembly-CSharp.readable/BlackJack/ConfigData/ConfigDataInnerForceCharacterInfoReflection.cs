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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhSW5uZXJGb3JjZUNoYXJhY3RlckluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIncKIUNvbmZpZ0RhdGFJbm5lckZvcmNlQ2hh\r\n            cmFjdGVySW5mbxIKCgJJRBgCIAEoBRIUCgxBcmNhbmVTa2lsbHMYAyADKAUS\r\n            GQoRUmVmaW5lZFRlbXBsYXRlSWQYBCABKAUSFQoNTmVlZENoYXJMZXZlbBgF\r\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerForceCharacterInfo), ConfigDataInnerForceCharacterInfo.Parser, new string[4] { "ID", "ArcaneSkills", "RefinedTemplateId", "NeedCharLevel" }, null, null, null)
		}));
	}
}
