using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXianJianGameInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXianJianGameInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhWGlhbkppYW5HYW1lSW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8izQEKGkNvbmZpZ0RhdGFYaWFuSmlhbkdhbWVJbmZvEgoK\n            AklEGAIgASgFEhMKC01pc3Npb25MaXN0GAMgAygFEhIKCkxldmVsR3JvdXAY\n            BCABKAUSGgoSR2VuZXJhdGVFbmVteUdyb3VwGAUgASgFEhkKEUdlbmVyYXRl\n            QnVmZkdyb3VwGAYgASgFEhEKCUVuZW15TGlzdBgHIAMoBRIWCg5DcnlzdGFs\n            VG90YWxIUBgIIAEoBRIYChBUb3RhbEdhbWVTZWNvbmRzGAkgASgFYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXianJianGameInfo), ConfigDataXianJianGameInfo.Parser, new string[8] { "ID", "MissionList", "LevelGroup", "GenerateEnemyGroup", "GenerateBuffGroup", "EnemyList", "CrystalTotalHP", "TotalGameSeconds" }, null, null, null)
		}));
	}
}
