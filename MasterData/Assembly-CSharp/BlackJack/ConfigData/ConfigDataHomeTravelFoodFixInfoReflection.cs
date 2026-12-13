using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelFoodFixInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelFoodFixInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhSG9tZVRyYXZlbEZvb2RGaXhJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKLAQofQ29uZmlnRGF0YUhvbWVUcmF2ZWxGb29k\r\n            Rml4SW5mbxIKCgJJRBgCIAEoBRIMCgRUaW1lGAMgASgFEhQKDENoYXJhY3Rl\r\n            ckV4cBgEIAEoBRITCgtDaXR5UHJvZHVjdBgFIAEoBRISCgpJc0F1dG9Gb29k\r\n            GAYgASgIEg8KB0Rlc2NMb2MYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelFoodFixInfo), ConfigDataHomeTravelFoodFixInfo.Parser, new string[6] { "ID", "Time", "CharacterExp", "CityProduct", "IsAutoFood", "DescLoc" }, null, null, null)
		}));
	}
}
