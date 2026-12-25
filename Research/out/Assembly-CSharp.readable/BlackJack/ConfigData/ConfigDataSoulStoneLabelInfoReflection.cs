using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulStoneLabelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulStoneLabelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhU291bFN0b25lTGFiZWxJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJOChxDb25maWdEYXRhU291bFN0b25lTGFiZWxJbmZv\r\n            EgoKAklEGAIgASgFEhEKCU5vcm1hbEltZxgDIAEoCRIPCgdHcmF5SW1nGAQg\r\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulStoneLabelInfo), ConfigDataSoulStoneLabelInfo.Parser, new string[3] { "ID", "NormalImg", "GrayImg" }, null, null, null)
		}));
	}
}
