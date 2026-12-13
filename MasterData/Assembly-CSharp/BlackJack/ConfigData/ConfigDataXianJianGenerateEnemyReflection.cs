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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhWGlhbkppYW5HZW5lcmF0ZUVuZW15LnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byLYAQofQ29uZmlnRGF0YVhpYW5KaWFuR2VuZXJh\r\n            dGVFbmVteRIKCgJJRBgCIAEoBRIXCg9TdGFnZU9uZVRvdGFsSFAYAyABKAUS\r\n            FwoPU3RhZ2VUd29Ub3RhbEhQGAQgASgFEhkKEVN0YWdlVGhyZWVUb3RhbEhQ\r\n            GAUgASgFEg0KBUxldmVsGAYgASgFEg0KBUdyb3VwGAcgASgFEj4KCVNwYXdu\r\n            UnVsZRgIIAMoCzIrLkJsYWNrSmFjay5Db25maWdEYXRhLlhpYW5KaWFuR2Vu\r\n            ZXJhdGVFbmVteWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXianJianGenerateEnemy), ConfigDataXianJianGenerateEnemy.Parser, new string[7] { "ID", "StageOneTotalHP", "StageTwoTotalHP", "StageThreeTotalHP", "Level", "Group", "SpawnRule" }, null, null, null)
		}));
	}
}
