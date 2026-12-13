using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterStarGrowInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterStarGrowInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhQ2hhcmFjdGVyU3Rhckdyb3dJbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byKfAQofQ29uZmlnRGF0YUNoYXJhY3RlclN0YXJH\n            cm93SW5mbxIKCgJJRBgCIAEoBRIOCgZSYXJpdHkYAyABKAkSHgoWQ29tcG9z\n            ZUFuZFVwU3Rhckl0ZW1JZBgEIAEoBRIUCgxVcFN0YXJDb3VudHMYBSADKAUS\n            FAoMQ29tcG9zZUNvdW50GAYgASgFEhQKDENsaXBFeGNoYW5nZRgHIAEoBWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterStarGrowInfo), ConfigDataCharacterStarGrowInfo.Parser, new string[6] { "ID", "Rarity", "ComposeAndUpStarItemId", "UpStarCounts", "ComposeCount", "ClipExchange" }, null, null, null)
		}));
	}
}
