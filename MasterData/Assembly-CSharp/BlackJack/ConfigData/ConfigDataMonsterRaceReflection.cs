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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChtDb25maWdEYXRhTW9uc3RlclJhY2UucHJvdG8SFEJsYWNrSmFjay5Db25m\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\n            LnByb3RvIkUKFUNvbmZpZ0RhdGFNb25zdGVyUmFjZRIKCgJJRBgCIAEoBRIM\n            CgRJY29uGAMgASgJEhIKCk5hbWVTdHJLZXkYBCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMonsterRace), ConfigDataMonsterRace.Parser, new string[3] { "ID", "Icon", "NameStrKey" }, null, null, null)
		}));
	}
}
