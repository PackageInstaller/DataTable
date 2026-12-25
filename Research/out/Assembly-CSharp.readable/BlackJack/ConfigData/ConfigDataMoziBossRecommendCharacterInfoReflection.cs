using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoziBossRecommendCharacterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoziBossRecommendCharacterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhTW96aUJvc3NSZWNvbW1lbmRDaGFyYWN0ZXJJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byKhAQooQ29uZmlnRGF0YU1vemlC\r\n            b3NzUmVjb21tZW5kQ2hhcmFjdGVySW5mbxIKCgJJRBgCIAEoBRIRCglDb250\r\n            ZW50SWQYAyABKAUSDAoEU29ydBgEIAEoBRIOCgZDaGFySWQYBSABKAUSFQoN\r\n            U2NvcmVPZlJld2FyZBgGIAEoBRIOCgZCdWZJZHMYByADKAUSEQoJSXNTcGVj\r\n            aWFsGAggASgIYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoziBossRecommendCharacterInfo), ConfigDataMoziBossRecommendCharacterInfo.Parser, new string[7] { "ID", "ContentId", "Sort", "CharId", "ScoreOfReward", "BufIds", "IsSpecial" }, null, null, null)
		}));
	}
}
