using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBadgeTypeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBadgeTypeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhQmFkZ2VUeXBlSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8ihAMKF0NvbmZpZ0RhdGFCYWRnZVR5cGVJbmZvEgoKAklEGAIg\r\n            ASgFEhMKC01pc3Npb25TZXRzGAMgAygFEjEKCFN1YlR5cGVzGAQgAygOMh8u\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmFkZ2VUeXBlEhEKCUJhZGdlTGlzdBgF\r\n            IAMoBRISCgpUb3RhbEJhZGdlGAYgASgFEhUKDVRvdGFsUHJpemVTU1IYByAB\r\n            KAUSFAoMVG90YWxQcml6ZVNSGAggASgFEhMKC1RvdGFsUHJpemVSGAkgASgF\r\n            EhMKC1RvdGFsUHJpemVOGAogASgFEhAKCE1vbnRoR2FwGAsgASgFEhYKDkdy\r\n            b3dOYW1lU3RyS2V5GAwgASgJEhoKEkNhbXBhaWduTmFtZVN0cktleRgNIAEo\r\n            CRIXCg9BcmVuYU5hbWVTdHJLZXkYDiABKAkSHAoUQ29sbGVjdGlvbk5hbWVT\r\n            dHJLZXkYDyABKAkSGgoSQWN0aXZpdHlOYW1lU3RyS2V5GBAgASgJYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBadgeTypeInfo), ConfigDataBadgeTypeInfo.Parser, new string[15]
			{
				"ID", "MissionSets", "SubTypes", "BadgeList", "TotalBadge", "TotalPrizeSSR", "TotalPrizeSR", "TotalPrizeR", "TotalPrizeN", "MonthGap",
				"GrowNameStrKey", "CampaignNameStrKey", "ArenaNameStrKey", "CollectionNameStrKey", "ActivityNameStrKey"
			}, null, null, null)
		}));
	}
}
