using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaBattleInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaBattleInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhUGVha0FyZW5hQmF0dGxlSW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8i/gEKHUNvbmZpZ0RhdGFQZWFrQXJlbmFCYXR0bGVJ\r\n            bmZvEgoKAklEGAIgASgFEhYKDkJhdHRsZVNjZW5lX0lEGAMgASgFEhAKCE1h\r\n            cEltYWdlGAQgASgJEhUKDURlZmVuZENhbWVyYVgYBSABKAUSFQoNRGVmZW5k\r\n            Q2FtZXJhWRgGIAEoBRILCgNCYW4YByABKAgSEgoKTmFtZVN0cktleRgIIAEo\r\n            CRISCgpEZXNjU3RyS2V5GAkgASgJEhUKDVdpbkRlc2NTdHJLZXkYCiABKAkS\r\n            FgoOTG9zZURlc2NTdHJLZXkYCyABKAkSFQoNTWFwTmFtZVN0cktleRgMIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaBattleInfo), ConfigDataPeakArenaBattleInfo.Parser, new string[11]
			{
				"ID", "BattleScene_ID", "MapImage", "DefendCameraX", "DefendCameraY", "Ban", "NameStrKey", "DescStrKey", "WinDescStrKey", "LoseDescStrKey",
				"MapNameStrKey"
			}, null, null, null)
		}));
	}
}
