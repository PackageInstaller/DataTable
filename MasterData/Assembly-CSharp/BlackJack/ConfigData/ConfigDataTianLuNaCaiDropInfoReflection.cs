using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianLuNaCaiDropInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianLuNaCaiDropInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhVGlhbkx1TmFDYWlEcm9wSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8ixgEKHUNvbmZpZ0RhdGFUaWFuTHVOYUNhaURyb3BJ\n            bmZvEgoKAklEGAIgASgFEgoKAkhwGAMgASgFEg0KBVNwZWVkGAQgASgFEkIK\n            D0NvbGxlY3RlZEVmZmVjdBgFIAEoDjIpLkJsYWNrSmFjay5Db25maWdEYXRh\n            LkNvbGxlY3RlZEVmZmVjdFR5cGUSFgoOQ29sbGVjdGVkVmFsdWUYBiABKAUS\n            DQoFU2NvcmUYByABKAUSEwoLU291bmRFZmZlY3QYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianLuNaCaiDropInfo), ConfigDataTianLuNaCaiDropInfo.Parser, new string[7] { "ID", "Hp", "Speed", "CollectedEffect", "CollectedValue", "Score", "SoundEffect" }, null, null, null)
		}));
	}
}
