using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleMapInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleMapInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhQmF0dGxlTWFwSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8iuwEKF0NvbmZpZ0RhdGFCYXR0bGVNYXBJbmZvEgoKAklEGAIg\r\n            ASgFEg0KBVdpZHRoGAMgASgFEg4KBkhlaWdodBgEIAEoBRISCgpBdHRhY2tQ\r\n            b3NYGAUgASgCEhIKCkF0dGFja1Bvc1kYBiABKAISGAoQTG9ja0JhdHRsZUFu\r\n            Z2VscxgHIAMoBRIzCgVHcmlkcxgIIAMoCzIkLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLkJhdHRsZUdyaWRJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleMapInfo), ConfigDataBattleMapInfo.Parser, new string[7] { "ID", "Width", "Height", "AttackPosX", "AttackPosY", "LockBattleAngels", "Grids" }, null, null, null)
		}));
	}
}
