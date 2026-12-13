using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenOriginalCardPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenOriginalCardPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhU291U2hlbk9yaWdpbmFsQ2FyZFBvb2xJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJbCiVDb25maWdEYXRhU291U2hlbk9y\r\n            aWdpbmFsQ2FyZFBvb2xJbmZvEgoKAklEGAIgASgFEg4KBlBvb2xJZBgDIAEo\r\n            BRIWCg5PcmlnaW5hbENhcmRJZBgEIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenOriginalCardPoolInfo), ConfigDataSouShenOriginalCardPoolInfo.Parser, new string[3] { "ID", "PoolId", "OriginalCardId" }, null, null, null)
		}));
	}
}
