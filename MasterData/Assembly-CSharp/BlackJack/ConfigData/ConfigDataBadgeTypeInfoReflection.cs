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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhQmFkZ2VUeXBlSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8ihAMKF0NvbmZpZ0RhdGFCYWRnZVR5cGVJbmZvEgoKAklEGAIg\n            ASgFEhMKC01pc3Npb25TZXRzGAMgAygFEjEKCFN1YlR5cGVzGAQgAygOMh8u\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmFkZ2VUeXBlEhEKCUJhZGdlTGlzdBgF\n            IAMoBRISCgpUb3RhbEJhZGdlGAYgASgFEhUKDVRvdGFsUHJpemVTU1IYByAB\n            KAUSFAoMVG90YWxQcml6ZVNSGAggASgFEhMKC1RvdGFsUHJpemVSGAkgASgF\n            EhMKC1RvdGFsUHJpemVOGAogASgFEhAKCE1vbnRoR2FwGAsgASgFEhYKDkdy\n            b3dOYW1lU3RyS2V5GAwgASgJEhoKEkNhbXBhaWduTmFtZVN0cktleRgNIAEo\n            CRIXCg9BcmVuYU5hbWVTdHJLZXkYDiABKAkSHAoUQ29sbGVjdGlvbk5hbWVT\n            dHJLZXkYDyABKAkSGgoSQWN0aXZpdHlOYW1lU3RyS2V5GBAgASgJYgZwcm90\n            bzM="), new FileDescriptor[2]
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
