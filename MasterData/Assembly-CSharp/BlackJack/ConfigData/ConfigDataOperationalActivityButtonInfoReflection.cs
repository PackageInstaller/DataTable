using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataOperationalActivityButtonInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataOperationalActivityButtonInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhT3BlcmF0aW9uYWxBY3Rpdml0eUJ1dHRvbkluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIkkKJ0NvbmZpZ0RhdGFPcGVyYXRp\n            b25hbEFjdGl2aXR5QnV0dG9uSW5mbxIKCgJJRBgCIAEoBRISCgpBY3Rpdml0\n            eUlkGAMgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataOperationalActivityButtonInfo), ConfigDataOperationalActivityButtonInfo.Parser, new string[2] { "ID", "ActivityId" }, null, null, null)
		}));
	}
}
