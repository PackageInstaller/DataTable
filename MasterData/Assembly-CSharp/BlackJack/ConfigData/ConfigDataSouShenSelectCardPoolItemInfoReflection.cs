using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenSelectCardPoolItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenSelectCardPoolItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhU291U2hlblNlbGVjdENhcmRQb29sSXRlbUluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvImwKJ0NvbmZpZ0RhdGFTb3VTaGVu\r\n            U2VsZWN0Q2FyZFBvb2xJdGVtSW5mbxIKCgJJRBgCIAEoBRI1CglDYXJkSXRl\r\n            bXMYAyADKAsyIi5CbGFja0phY2suQ29uZmlnRGF0YS5DYXJkSXRlbUluZm9i\r\n            BnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenSelectCardPoolItemInfo), ConfigDataSouShenSelectCardPoolItemInfo.Parser, new string[2] { "ID", "CardItems" }, null, null, null)
		}));
	}
}
