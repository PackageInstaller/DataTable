using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeSceneCustsomizeObjectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeSceneCustsomizeObjectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhSG9tZVNjZW5lQ3VzdHNvbWl6ZU9iamVjdEluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvItcBCidDb25maWdEYXRhSG9tZVNj\n            ZW5lQ3VzdHNvbWl6ZU9iamVjdEluZm8SCgoCSUQYAiABKAUSRwoKT2JqZWN0\n            VHlwZRgDIAEoDjIzLkJsYWNrSmFjay5Db25maWdEYXRhLkhvbWVTY2VuZUN1\n            c3Rzb21pemVPYmplY3RUeXBlEhMKC09iamVjdE1vZGVsGAQgASgJEhIKCkFj\n            dGlvbkxpc3QYBSADKAkSGgoSSW50ZXJhY3RBY3Rpb25MaXN0GAYgAygJEhIK\n            CkNsaWNrU291bmQYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeSceneCustsomizeObjectInfo), ConfigDataHomeSceneCustsomizeObjectInfo.Parser, new string[6] { "ID", "ObjectType", "ObjectModel", "ActionList", "InteractActionList", "ClickSound" }, null, null, null)
		}));
	}
}
