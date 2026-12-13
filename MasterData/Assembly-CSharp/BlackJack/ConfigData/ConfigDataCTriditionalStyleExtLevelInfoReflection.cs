using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCTriditionalStyleExtLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCTriditionalStyleExtLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVFeHRMZXZlbEluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIk4KJ0NvbmZpZ0RhdGFDVHJpZGl0\n            aW9uYWxTdHlsZUV4dExldmVsSW5mbxIKCgJJRBgCIAEoBRIXCg9Jbml0U2Vj\n            cmV0SXRlbXMYAyADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleExtLevelInfo), ConfigDataCTriditionalStyleExtLevelInfo.Parser, new string[2] { "ID", "InitSecretItems" }, null, null, null)
		}));
	}
}
