using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMonsterRaceReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMonsterRaceReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChtDb25maWdEYXRhTW9uc3RlclJhY2UucHJvdG8SFEJsYWNrSmFjay5Db25m\r\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\r\n            LnByb3RvIkUKFUNvbmZpZ0RhdGFNb25zdGVyUmFjZRIKCgJJRBgCIAEoBRIM\r\n            CgRJY29uGAMgASgJEhIKCk5hbWVTdHJLZXkYBCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMonsterRace), ConfigDataMonsterRace.Parser, new string[3] { "ID", "Icon", "NameStrKey" }, null, null, null)
		}));
	}
}
