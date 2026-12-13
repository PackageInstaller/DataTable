using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXianJianGenerateEnemyReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXianJianGenerateEnemyReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhWGlhbkppYW5HZW5lcmF0ZUVuZW15LnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byLYAQofQ29uZmlnRGF0YVhpYW5KaWFuR2VuZXJh\n            dGVFbmVteRIKCgJJRBgCIAEoBRIXCg9TdGFnZU9uZVRvdGFsSFAYAyABKAUS\n            FwoPU3RhZ2VUd29Ub3RhbEhQGAQgASgFEhkKEVN0YWdlVGhyZWVUb3RhbEhQ\n            GAUgASgFEg0KBUxldmVsGAYgASgFEg0KBUdyb3VwGAcgASgFEj4KCVNwYXdu\n            UnVsZRgIIAMoCzIrLkJsYWNrSmFjay5Db25maWdEYXRhLlhpYW5KaWFuR2Vu\n            ZXJhdGVFbmVteWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXianJianGenerateEnemy), ConfigDataXianJianGenerateEnemy.Parser, new string[7] { "ID", "StageOneTotalHP", "StageTwoTotalHP", "StageThreeTotalHP", "Level", "Group", "SpawnRule" }, null, null, null)
		}));
	}
}
