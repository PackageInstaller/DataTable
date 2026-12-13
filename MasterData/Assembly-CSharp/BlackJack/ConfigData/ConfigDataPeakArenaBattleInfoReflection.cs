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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhUGVha0FyZW5hQmF0dGxlSW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8i/gEKHUNvbmZpZ0RhdGFQZWFrQXJlbmFCYXR0bGVJ\n            bmZvEgoKAklEGAIgASgFEhYKDkJhdHRsZVNjZW5lX0lEGAMgASgFEhAKCE1h\n            cEltYWdlGAQgASgJEhUKDURlZmVuZENhbWVyYVgYBSABKAUSFQoNRGVmZW5k\n            Q2FtZXJhWRgGIAEoBRILCgNCYW4YByABKAgSEgoKTmFtZVN0cktleRgIIAEo\n            CRISCgpEZXNjU3RyS2V5GAkgASgJEhUKDVdpbkRlc2NTdHJLZXkYCiABKAkS\n            FgoOTG9zZURlc2NTdHJLZXkYCyABKAkSFQoNTWFwTmFtZVN0cktleRgMIAEo\n            CWIGcHJvdG8z"), new FileDescriptor[2]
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
