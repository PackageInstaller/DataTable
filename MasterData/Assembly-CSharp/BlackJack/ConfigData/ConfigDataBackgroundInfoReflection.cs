using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBackgroundInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBackgroundInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhQmFja2dyb3VuZEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvImQKGENvbmZpZ0RhdGFCYWNrZ3JvdW5kSW5mbxIKCgJJRBgC\n            IAEoBRIPCgdSZXNQYXRoGAMgASgJEhIKCk1hdFJlc1BhdGgYBCABKAkSFwoP\n            UGxhY2VOYW1lU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBackgroundInfo), ConfigDataBackgroundInfo.Parser, new string[4] { "ID", "ResPath", "MatResPath", "PlaceNameStrKey" }, null, null, null)
		}));
	}
}
