using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaCTriditionalStyleMapFxInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaCTriditionalStyleMapFxInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjNDb25maWdEYXRhVW5yZWFsU2VhQ1RyaWRpdGlvbmFsU3R5bGVNYXBGeElu\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvItgBCi1Db25maWdEYXRh\n            VW5yZWFsU2VhQ1RyaWRpdGlvbmFsU3R5bGVNYXBGeEluZm8SCgoCSUQYAiAB\n            KAUSDAoETmFtZRgDIAEoCRIRCglTZXR0aW5nSWQYBCABKAUSDAoEVHlwZRgF\n            IAEoBRI1CghTaG93Q29uZBgGIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRh\n            LkNvbmRpdGlvbkluZm8SNQoISGlkZUNvbmQYByADKAsyIy5CbGFja0phY2su\n            Q29uZmlnRGF0YS5Db25kaXRpb25JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaCTriditionalStyleMapFxInfo), ConfigDataUnrealSeaCTriditionalStyleMapFxInfo.Parser, new string[6] { "ID", "Name", "SettingId", "Type", "ShowCond", "HideCond" }, null, null, null)
		}));
	}
}
