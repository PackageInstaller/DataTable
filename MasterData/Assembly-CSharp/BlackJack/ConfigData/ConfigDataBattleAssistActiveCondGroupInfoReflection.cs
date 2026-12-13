using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleAssistActiveCondGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleAssistActiveCondGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhQmF0dGxlQXNzaXN0QWN0aXZlQ29uZEdyb3VwSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iTwopQ29uZmlnRGF0YUJhdHRs\r\n            ZUFzc2lzdEFjdGl2ZUNvbmRHcm91cEluZm8SCgoCSUQYAiABKAUSFgoOQWN0\r\n            aXZlQ29uZExpc3QYAyADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleAssistActiveCondGroupInfo), ConfigDataBattleAssistActiveCondGroupInfo.Parser, new string[2] { "ID", "ActiveCondList" }, null, null, null)
		}));
	}
}
