using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRandomEventCategoryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRandomEventCategoryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CidDb25maWdEYXRhUmFuZG9tRXZlbnRDYXRlZ29yeUluZm8ucHJvdG8SFEJs\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\n            dWJEYXRhRGVmaW5lLnByb3RvIkEKIUNvbmZpZ0RhdGFSYW5kb21FdmVudENh\n            dGVnb3J5SW5mbxIKCgJJRBgCIAEoBRIQCghFdmVudElkcxgDIAMoBWIGcHJv\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRandomEventCategoryInfo), ConfigDataRandomEventCategoryInfo.Parser, new string[2] { "ID", "EventIds" }, null, null, null)
		}));
	}
}
