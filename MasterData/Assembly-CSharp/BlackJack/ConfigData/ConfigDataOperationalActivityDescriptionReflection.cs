using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataOperationalActivityDescriptionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataOperationalActivityDescriptionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhT3BlcmF0aW9uYWxBY3Rpdml0eURlc2NyaXB0aW9uLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byLQAQooQ29uZmlnRGF0YU9wZXJh\r\n            dGlvbmFsQWN0aXZpdHlEZXNjcmlwdGlvbhIKCgJJRBgCIAEoBRIaChJHdWlk\r\n            ZUdyYXBoaWNJZExpc3QYAyADKAUSEwoLTmFtZTFTdHJLZXkYBCABKAkSEwoL\r\n            RGVzYzFTdHJLZXkYBSABKAkSEwoLTmFtZTJTdHJLZXkYBiABKAkSEwoLRGVz\r\n            YzJTdHJLZXkYByABKAkSEwoLTmFtZTNTdHJLZXkYCCABKAkSEwoLRGVzYzNT\r\n            dHJLZXkYCSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataOperationalActivityDescription), ConfigDataOperationalActivityDescription.Parser, new string[8] { "ID", "GuideGraphicIdList", "Name1StrKey", "Desc1StrKey", "Name2StrKey", "Desc2StrKey", "Name3StrKey", "Desc3StrKey" }, null, null, null)
		}));
	}
}
