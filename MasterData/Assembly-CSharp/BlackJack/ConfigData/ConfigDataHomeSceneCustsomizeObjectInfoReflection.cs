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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhSG9tZVNjZW5lQ3VzdHNvbWl6ZU9iamVjdEluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvItcBCidDb25maWdEYXRhSG9tZVNj\r\n            ZW5lQ3VzdHNvbWl6ZU9iamVjdEluZm8SCgoCSUQYAiABKAUSRwoKT2JqZWN0\r\n            VHlwZRgDIAEoDjIzLkJsYWNrSmFjay5Db25maWdEYXRhLkhvbWVTY2VuZUN1\r\n            c3Rzb21pemVPYmplY3RUeXBlEhMKC09iamVjdE1vZGVsGAQgASgJEhIKCkFj\r\n            dGlvbkxpc3QYBSADKAkSGgoSSW50ZXJhY3RBY3Rpb25MaXN0GAYgAygJEhIK\r\n            CkNsaWNrU291bmQYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeSceneCustsomizeObjectInfo), ConfigDataHomeSceneCustsomizeObjectInfo.Parser, new string[6] { "ID", "ObjectType", "ObjectModel", "ActionList", "InteractActionList", "ClickSound" }, null, null, null)
		}));
	}
}
