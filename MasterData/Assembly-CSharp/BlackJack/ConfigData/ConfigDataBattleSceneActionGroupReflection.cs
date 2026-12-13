using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleSceneActionGroupReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleSceneActionGroupReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQmF0dGxlU2NlbmVBY3Rpb25Hcm91cC5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iVwogQ29uZmlnRGF0YUJhdHRsZVNjZW5lQWN0\n            aW9uR3JvdXASCgoCSUQYAiABKAUSFAoMQWN0aW9uSWRMaXN0GAMgAygFEhEK\n            CUV4Y2x1ZGVJRBgEIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleSceneActionGroup), ConfigDataBattleSceneActionGroup.Parser, new string[3] { "ID", "ActionIdList", "ExcludeID" }, null, null, null)
		}));
	}
}
