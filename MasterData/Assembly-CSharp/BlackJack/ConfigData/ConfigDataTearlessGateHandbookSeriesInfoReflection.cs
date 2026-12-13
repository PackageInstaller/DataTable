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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci5Db25maWdEYXRhVGVhcmxlc3NHYXRlSGFuZGJvb2tTZXJpZXNJbmZvLnBy\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byKdAQooQ29uZmlnRGF0YVRlYXJs\n            ZXNzR2F0ZUhhbmRib29rU2VyaWVzSW5mbxIKCgJJRBgCIAEoBRIRCglDaGFw\n            dGVySWQYAyABKAUSDwoHSXRlbUlkcxgEIAMoBRIOCgZSZXdhcmQYBSABKAUS\n            EgoKTmFtZVN0cktleRgGIAEoCRIdChVCYWNrZ3JvdW5kU3RvcnlTdHJLZXkY\n            ByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateHandbookSeriesInfo), ConfigDataTearlessGateHandbookSeriesInfo.Parser, new string[6] { "ID", "ChapterId", "ItemIds", "Reward", "NameStrKey", "BackgroundStoryStrKey" }, null, null, null)
		}));
	}
}
