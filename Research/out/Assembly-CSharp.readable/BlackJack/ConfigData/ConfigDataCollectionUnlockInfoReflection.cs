using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCollectionUnlockInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCollectionUnlockInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQ29sbGVjdGlvblVubG9ja0luZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIlEKHkNvbmZpZ0RhdGFDb2xsZWN0aW9uVW5sb2Nr\r\n            SW5mbxIKCgJJRBgCIAEoBRISCgpBY3Rpdml0eUlkGAMgASgFEg8KB0xldmVs\r\n            SWQYBCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCollectionUnlockInfo), ConfigDataCollectionUnlockInfo.Parser, new string[3] { "ID", "ActivityId", "LevelId" }, null, null, null)
		}));
	}
}
