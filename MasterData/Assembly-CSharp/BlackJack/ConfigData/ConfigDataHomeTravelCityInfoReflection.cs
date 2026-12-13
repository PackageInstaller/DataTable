using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelCityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelCityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhSG9tZVRyYXZlbENpdHlJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKeAQocQ29uZmlnRGF0YUhvbWVUcmF2ZWxDaXR5SW5m\r\n            bxIKCgJJRBgCIAEoBRI3CgpDb25kaXRpb25zGAMgAygLMiMuQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mbxIRCglCYW5uZXJJbWcYBCABKAkS\r\n            DwoHTmFtZUxvYxgFIAEoCRIVCg1VbmxvY2tEZXNjTG9jGAYgASgJYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelCityInfo), ConfigDataHomeTravelCityInfo.Parser, new string[5] { "ID", "Conditions", "BannerImg", "NameLoc", "UnlockDescLoc" }, null, null, null)
		}));
	}
}
