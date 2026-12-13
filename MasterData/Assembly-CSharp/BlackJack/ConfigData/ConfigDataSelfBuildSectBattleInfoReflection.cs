using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSelfBuildSectBattleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSelfBuildSectBattleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhU2VsZkJ1aWxkU2VjdEJhdHRsZUluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIpkBCiFDb25maWdEYXRhU2VsZkJ1aWxkU2Vj\r\n            dEJhdHRsZUluZm8SCgoCSUQYAiABKAUSFQoNRGVmZW5kQ2FtZXJhWBgDIAEo\r\n            BRIVCg1EZWZlbmRDYW1lcmFZGAQgASgFEh0KFURlZmVuZENhbWVyYVpvb21W\r\n            YWx1ZRgFIAEoBRIbChNEZWZlbmRXaW5EZXNjU3RyS2V5GAYgASgJYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSelfBuildSectBattleInfo), ConfigDataSelfBuildSectBattleInfo.Parser, new string[5] { "ID", "DefendCameraX", "DefendCameraY", "DefendCameraZoomValue", "DefendWinDescStrKey" }, null, null, null)
		}));
	}
}
