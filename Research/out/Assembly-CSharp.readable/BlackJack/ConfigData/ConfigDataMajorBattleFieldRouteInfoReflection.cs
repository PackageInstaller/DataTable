using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMajorBattleFieldRouteInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMajorBattleFieldRouteInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhTWFqb3JCYXR0bGVGaWVsZFJvdXRlSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8izwEKI0NvbmZpZ0RhdGFNYWpvckJhdHRs\r\n            ZUZpZWxkUm91dGVJbmZvEgoKAklEGAIgASgFEg0KBU1hcElkGAMgASgFEhIK\r\n            CkZyb21HcmlkSWQYBCABKAUSEAoIVG9HcmlkSWQYBSABKAUSUAoJRGlyZWN0\r\n            aW9uGAYgASgOMj0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuTWFqb3JCYXR0bGVG\r\n            aWVsZFJvdXRlQ29ubmVjdGl2aXR5Q29uZmlnEhUKDUluaXRpYWxFeGlzdHMY\r\n            ByABKAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMajorBattleFieldRouteInfo), ConfigDataMajorBattleFieldRouteInfo.Parser, new string[6] { "ID", "MapId", "FromGridId", "ToGridId", "Direction", "InitialExists" }, null, null, null)
		}));
	}
}
