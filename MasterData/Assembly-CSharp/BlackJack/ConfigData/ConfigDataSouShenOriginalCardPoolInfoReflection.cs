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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhU291U2hlbk9yaWdpbmFsQ2FyZFBvb2xJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byJbCiVDb25maWdEYXRhU291U2hlbk9y\n            aWdpbmFsQ2FyZFBvb2xJbmZvEgoKAklEGAIgASgFEg4KBlBvb2xJZBgDIAEo\n            BRIWCg5PcmlnaW5hbENhcmRJZBgEIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenOriginalCardPoolInfo), ConfigDataSouShenOriginalCardPoolInfo.Parser, new string[3] { "ID", "PoolId", "OriginalCardId" }, null, null, null)
		}));
	}
}
