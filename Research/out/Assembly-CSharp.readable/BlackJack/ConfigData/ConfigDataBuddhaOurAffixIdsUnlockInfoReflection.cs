using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBuddhaOurAffixIdsUnlockInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBuddhaOurAffixIdsUnlockInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhQnVkZGhhT3VyQWZmaXhJZHNVbmxvY2tJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJbCiVDb25maWdEYXRhQnVkZGhhT3Vy\r\n            QWZmaXhJZHNVbmxvY2tJbmZvEgoKAklEGAIgASgFEhEKCVNlbGVjdE51bRgD\r\n            IAEoBRITCgtVbmxvY2tTY29yZRgEIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBuddhaOurAffixIdsUnlockInfo), ConfigDataBuddhaOurAffixIdsUnlockInfo.Parser, new string[3] { "ID", "SelectNum", "UnlockScore" }, null, null, null)
		}));
	}
}
