using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRankingListRewardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRankingListRewardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhUmFua2luZ0xpc3RSZXdhcmRJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byJvCh9Db25maWdEYXRhUmFua2luZ0xpc3RSZXdh\r\n            cmRJbmZvEgoKAklEGAIgASgFEg8KB0dyb3VwSUQYAyABKAUSEQoJUmFua1Jh\r\n            bmdlGAQgAygFEhwKFFJld2FyZE1haWxUZW1wbGF0ZUlkGAUgASgFYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRankingListRewardInfo), ConfigDataRankingListRewardInfo.Parser, new string[4] { "ID", "GroupID", "RankRange", "RewardMailTemplateId" }, null, null, null)
		}));
	}
}
