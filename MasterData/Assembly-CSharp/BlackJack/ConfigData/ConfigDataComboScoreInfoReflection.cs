using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataComboScoreInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataComboScoreInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhQ29tYm9TY29yZUluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIlEKGENvbmZpZ0RhdGFDb21ib1Njb3JlSW5mbxIKCgJJRBgC\n            IAEoBRIRCglCYXNlVmFsdWUYAyABKAUSFgoORXhjZWxsZW50U2NvcmUYBCAB\n            KAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataComboScoreInfo), ConfigDataComboScoreInfo.Parser, new string[3] { "ID", "BaseValue", "ExcellentScore" }, null, null, null)
		}));
	}
}
