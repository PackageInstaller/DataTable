using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataExplainDescriptionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataExplainDescriptionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhRXhwbGFpbkRlc2NyaXB0aW9uLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKwAgocQ29uZmlnRGF0YUV4cGxhaW5EZXNjcmlwdGlv\r\n            bhIKCgJJRBgCIAEoBRJAChBHYW1lRnVuY3Rpb25UeXBlGAMgASgOMiYuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuR2FtZUZ1bmN0aW9uVHlwZRIaChJHdWlkZUdy\r\n            YXBoaWNJZExpc3QYBCADKAUSEwoLTmFtZTFTdHJLZXkYBSABKAkSEwoLRGVz\r\n            YzFTdHJLZXkYBiABKAkSEwoLTmFtZTJTdHJLZXkYByABKAkSEwoLRGVzYzJT\r\n            dHJLZXkYCCABKAkSEwoLTmFtZTNTdHJLZXkYCSABKAkSEwoLRGVzYzNTdHJL\r\n            ZXkYCiABKAkSEwoLTmFtZTRTdHJLZXkYCyABKAkSEwoLRGVzYzRTdHJLZXkY\r\n            DCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataExplainDescription), ConfigDataExplainDescription.Parser, new string[11]
			{
				"ID", "GameFunctionType", "GuideGraphicIdList", "Name1StrKey", "Desc1StrKey", "Name2StrKey", "Desc2StrKey", "Name3StrKey", "Desc3StrKey", "Name4StrKey",
				"Desc4StrKey"
			}, null, null, null)
		}));
	}
}
