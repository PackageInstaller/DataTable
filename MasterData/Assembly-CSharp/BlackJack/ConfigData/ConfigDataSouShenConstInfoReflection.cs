using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenConstInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenConstInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhU291U2hlbkNvbnN0SW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8inwoKGkNvbmZpZ0RhdGFTb3VTaGVuQ29uc3RJbmZvEgoK\r\n            AklEGAIgASgFEhcKD0NhcmRHcm91cE51bU1heBgDIAEoBRIaChJPcmlnaW5h\r\n            bENhcmROdW1NYXgYBCABKAUSGAoQQ2FyZEdyb3VwQ2FyZE51bRgFIAEoBRIh\r\n            ChlDYXJkR3JvdXBDaGFyYWN0ZXJDYXJkTnVtGAYgASgFEhgKEENhcmRHcm91\r\n            cE5hbWVNYXgYByABKAUSGAoQQ2FyZEdyb3VwQ29zdE1heBgIIAEoBRIeChZD\r\n            YXJkR3JvdXBFeHBvcnRUaW1lb3V0GAkgASgFEhUKDVlhb0NoZW5JdGVtSWQY\r\n            CiABKAUSFgoOQ2FyZERlY29tcG9zZVIYCyABKAUSFwoPQ2FyZERlY29tcG9z\r\n            ZVNSGAwgASgFEhgKEENhcmREZWNvbXBvc2VTU1IYDSABKAUSGwoTUm9sbE9u\r\n            Y2VOZWVkWWFvQ2hlbhgOIAEoBRIXCg9Sb2xsT25jZUNhcmRNYXgYDyABKAUS\r\n            GgoST3JpZ2luYWxDYXJkUG9vbElkGBAgASgFEiIKGkd1aWxkSGFsbE1vbnN0\r\n            ZXJSZWZpbmVyTWF4GBEgASgFEhwKFEd1aWxkSGFsbFJlZnJlc2hUaW1lGBIg\r\n            AygFEiAKGEd1aWxkSGFsbFJlZnJlc2hFdmVudElkcxgTIAMoBRJHChVEYWls\r\n            eUl0ZW1HcmFudFJlZnJlc2gYFCADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5EYWlseUl0ZW1HcmFudEluZm8SHgoWR3VpbGRIYWxsT25lQ2FyZFdlaWdo\r\n            dBgVIAEoBRIhChlNb25zdGVyUmVmaW5lckxlYXZlV2VpZ2h0GBYgASgFEiIK\r\n            Gk1vbnN0ZXJSZWZpbmVyTGVhdmVSZXN0b3JlGBcgASgFEhEKCVN0b3JlSXRl\r\n            bRgYIAEoBRIRCglTY2VuZVBhdGgYGSABKAkSDwoHU3RvcmVJZBgaIAEoBRIb\r\n            ChNCb3NzQ2hhbGxlbmdlQ2hhcklkGBsgASgFEhQKDEluaXRDYXJkSW5mbxgc\r\n            IAEoBRISCgpDb3N0Rml4TnVtGB0gASgFEhcKD09uZUNvc3RGaXhWYWx1ZRge\r\n            IAEoBRIXCg9Ta2lsbFBvaW50MkNvc3QYHyABKAUSGQoRSGF2ZUNvbnRlbnRV\r\n            cGRhdGUYICABKAkSGAoQQ2FyZFNlbGVjdEl0ZW1JZBghIAEoBRIcChRDYXJk\r\n            U2VsZWN0VGltZXNMaW1pdBgiIAMoBRIXCg9EZWNvbXBvc2VJdGVtSWQYIyAB\r\n            KAUSFgoOQWN0aXZlVGFza0xpc3QYJCADKAUSGAoQQWN0aXZlVGFza0l0ZW1J\r\n            ZBglIAEoBRIYChBBY3RpdmVUYXNrTWFpbElkGCYgASgFEhUKDUFjdGl2ZVRh\r\n            c2tNYXgYJyABKAUSHgoWTmV3Q2hhcHRlclN0YXJ0VGltZVN0chgoIAEoCRIc\r\n            ChROZXdDaGFwdGVyRW5kVGltZVN0chgpIAEoCRIZChFEZXNjcmlwdGlvblN0\r\n            cktleRgqIAEoCRISCgpOYW1lU3RyS2V5GCsgASgJEhYKDlRpbWVEZXNjU3Ry\r\n            S2V5GCwgASgJEhkKEVJlZnJlc2hEZXNjU3RyS2V5GC0gASgJEhkKEUZ1Wmh1\r\n            YW5EZXNjU3RyS2V5GC4gASgJEhYKDkJvc3NEZXNjU3RyS2V5GC8gASgJEhUK\r\n            DUFjaERlc2NTdHJLZXkYMCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenConstInfo), ConfigDataSouShenConstInfo.Parser, new string[47]
			{
				"ID", "CardGroupNumMax", "OriginalCardNumMax", "CardGroupCardNum", "CardGroupCharacterCardNum", "CardGroupNameMax", "CardGroupCostMax", "CardGroupExportTimeout", "YaoChenItemId", "CardDecomposeR",
				"CardDecomposeSR", "CardDecomposeSSR", "RollOnceNeedYaoChen", "RollOnceCardMax", "OriginalCardPoolId", "GuildHallMonsterRefinerMax", "GuildHallRefreshTime", "GuildHallRefreshEventIds", "DailyItemGrantRefresh", "GuildHallOneCardWeight",
				"MonsterRefinerLeaveWeight", "MonsterRefinerLeaveRestore", "StoreItem", "ScenePath", "StoreId", "BossChallengeCharId", "InitCardInfo", "CostFixNum", "OneCostFixValue", "SkillPoint2Cost",
				"HaveContentUpdate", "CardSelectItemId", "CardSelectTimesLimit", "DecomposeItemId", "ActiveTaskList", "ActiveTaskItemId", "ActiveTaskMailId", "ActiveTaskMax", "NewChapterStartTimeStr", "NewChapterEndTimeStr",
				"DescriptionStrKey", "NameStrKey", "TimeDescStrKey", "RefreshDescStrKey", "FuZhuanDescStrKey", "BossDescStrKey", "AchDescStrKey"
			}, null, null, null)
		}));
	}
}
