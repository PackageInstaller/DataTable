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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhWGlhbkppYW5HYW1lSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8izQEKGkNvbmZpZ0RhdGFYaWFuSmlhbkdhbWVJbmZvEgoK\r\n            AklEGAIgASgFEhMKC01pc3Npb25MaXN0GAMgAygFEhIKCkxldmVsR3JvdXAY\r\n            BCABKAUSGgoSR2VuZXJhdGVFbmVteUdyb3VwGAUgASgFEhkKEUdlbmVyYXRl\r\n            QnVmZkdyb3VwGAYgASgFEhEKCUVuZW15TGlzdBgHIAMoBRIWCg5DcnlzdGFs\r\n            VG90YWxIUBgIIAEoBRIYChBUb3RhbEdhbWVTZWNvbmRzGAkgASgFYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXianJianGameInfo), ConfigDataXianJianGameInfo.Parser, new string[8] { "ID", "MissionList", "LevelGroup", "GenerateEnemyGroup", "GenerateBuffGroup", "EnemyList", "CrystalTotalHP", "TotalGameSeconds" }, null, null, null)
		}));
	}
}
