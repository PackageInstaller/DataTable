using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMazeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMazeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChhDb25maWdEYXRhTWF6ZUluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdE\n            YXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnBy\n            b3RvInoKEkNvbmZpZ0RhdGFNYXplSW5mbxIKCgJJRBgCIAEoBRIUCgxXb3Js\n            ZEdyb3VwSUQYAyABKAUSEwoLTWlycm9ydGVtSWQYBCABKAUSFQoNUm9sbEV2\n            ZW50TGlzdBgFIAMoBRIWCg5TdG9uZUV2ZW50TGlzdBgGIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMazeInfo), ConfigDataMazeInfo.Parser, new string[5] { "ID", "WorldGroupID", "MirrortemId", "RollEventList", "StoneEventList" }, null, null, null)
		}));
	}
}
