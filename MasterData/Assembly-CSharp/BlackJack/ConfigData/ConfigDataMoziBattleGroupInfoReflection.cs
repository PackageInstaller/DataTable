using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoziBattleGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoziBattleGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhTW96aUJhdHRsZUdyb3VwSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8iRAodQ29uZmlnRGF0YU1vemlCYXR0bGVHcm91cElu\r\n            Zm8SCgoCSUQYAiABKAUSFwoPQmF0dGxlU2NlbmVMaXN0GAMgAygFYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoziBattleGroupInfo), ConfigDataMoziBattleGroupInfo.Parser, new string[2] { "ID", "BattleSceneList" }, null, null, null)
		}));
	}
}
