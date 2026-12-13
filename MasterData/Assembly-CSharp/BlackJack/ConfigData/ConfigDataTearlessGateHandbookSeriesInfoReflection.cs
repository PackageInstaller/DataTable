using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateHandbookSeriesInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateHandbookSeriesInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhVGVhcmxlc3NHYXRlSGFuZGJvb2tTZXJpZXNJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byKdAQooQ29uZmlnRGF0YVRlYXJs\r\n            ZXNzR2F0ZUhhbmRib29rU2VyaWVzSW5mbxIKCgJJRBgCIAEoBRIRCglDaGFw\r\n            dGVySWQYAyABKAUSDwoHSXRlbUlkcxgEIAMoBRIOCgZSZXdhcmQYBSABKAUS\r\n            EgoKTmFtZVN0cktleRgGIAEoCRIdChVCYWNrZ3JvdW5kU3RvcnlTdHJLZXkY\r\n            ByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateHandbookSeriesInfo), ConfigDataTearlessGateHandbookSeriesInfo.Parser, new string[6] { "ID", "ChapterId", "ItemIds", "Reward", "NameStrKey", "BackgroundStoryStrKey" }, null, null, null)
		}));
	}
}
