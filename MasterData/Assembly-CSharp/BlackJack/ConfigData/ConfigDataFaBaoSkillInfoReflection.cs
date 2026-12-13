using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoSkillInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoSkillInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhRmFCYW9Ta2lsbEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIm0KGENvbmZpZ0RhdGFGYUJhb1NraWxsSW5mbxIKCgJJRBgC\r\n            IAEoBRIWCg5Jbml0aWFsU2tpbGxDRBgDIAEoBRIXCg9Ta2lsbEVuZXJneUNv\r\n            c3QYBCABKAUSFAoMVW5Mb2NrVGlwS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoSkillInfo), ConfigDataFaBaoSkillInfo.Parser, new string[4] { "ID", "InitialSkillCD", "SkillEnergyCost", "UnLockTipKey" }, null, null, null)
		}));
	}
}
