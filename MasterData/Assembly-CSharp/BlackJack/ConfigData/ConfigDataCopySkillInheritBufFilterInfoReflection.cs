using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCopySkillInheritBufFilterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCopySkillInheritBufFilterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhQ29weVNraWxsSW5oZXJpdEJ1ZkZpbHRlckluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIm4KJ0NvbmZpZ0RhdGFDb3B5U2tp\r\n            bGxJbmhlcml0QnVmRmlsdGVySW5mbxIKCgJJRBgCIAEoBRI3CgxCdWZGdW5j\r\n            VHlwZXMYAyADKA4yIS5CbGFja0phY2suQ29uZmlnRGF0YS5CdWZGdW5jVHlw\r\n            ZWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCopySkillInheritBufFilterInfo), ConfigDataCopySkillInheritBufFilterInfo.Parser, new string[2] { "ID", "BufFuncTypes" }, null, null, null)
		}));
	}
}
