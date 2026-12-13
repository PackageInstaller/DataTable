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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhU291U2hlbkNvbnN0SW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8inwoKGkNvbmZpZ0RhdGFTb3VTaGVuQ29uc3RJbmZvEgoK\n            AklEGAIgASgFEhcKD0NhcmRHcm91cE51bU1heBgDIAEoBRIaChJPcmlnaW5h\n            bENhcmROdW1NYXgYBCABKAUSGAoQQ2FyZEdyb3VwQ2FyZE51bRgFIAEoBRIh\n            ChlDYXJkR3JvdXBDaGFyYWN0ZXJDYXJkTnVtGAYgASgFEhgKEENhcmRHcm91\n            cE5hbWVNYXgYByABKAUSGAoQQ2FyZEdyb3VwQ29zdE1heBgIIAEoBRIeChZD\n            YXJkR3JvdXBFeHBvcnRUaW1lb3V0GAkgASgFEhUKDVlhb0NoZW5JdGVtSWQY\n            CiABKAUSFgoOQ2FyZERlY29tcG9zZVIYCyABKAUSFwoPQ2FyZERlY29tcG9z\n            ZVNSGAwgASgFEhgKEENhcmREZWNvbXBvc2VTU1IYDSABKAUSGwoTUm9sbE9u\n            Y2VOZWVkWWFvQ2hlbhgOIAEoBRIXCg9Sb2xsT25jZUNhcmRNYXgYDyABKAUS\n            GgoST3JpZ2luYWxDYXJkUG9vbElkGBAgASgFEiIKGkd1aWxkSGFsbE1vbnN0\n            ZXJSZWZpbmVyTWF4GBEgASgFEhwKFEd1aWxkSGFsbFJlZnJlc2hUaW1lGBIg\n            AygFEiAKGEd1aWxkSGFsbFJlZnJlc2hFdmVudElkcxgTIAMoBRJHChVEYWls\n            eUl0ZW1HcmFudFJlZnJlc2gYFCADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0\n            YS5EYWlseUl0ZW1HcmFudEluZm8SHgoWR3VpbGRIYWxsT25lQ2FyZFdlaWdo\n            dBgVIAEoBRIhChlNb25zdGVyUmVmaW5lckxlYXZlV2VpZ2h0GBYgASgFEiIK\n            Gk1vbnN0ZXJSZWZpbmVyTGVhdmVSZXN0b3JlGBcgASgFEhEKCVN0b3JlSXRl\n            bRgYIAEoBRIRCglTY2VuZVBhdGgYGSABKAkSDwoHU3RvcmVJZBgaIAEoBRIb\n            ChNCb3NzQ2hhbGxlbmdlQ2hhcklkGBsgASgFEhQKDEluaXRDYXJkSW5mbxgc\n            IAEoBRISCgpDb3N0Rml4TnVtGB0gASgFEhcKD09uZUNvc3RGaXhWYWx1ZRge\n            IAEoBRIXCg9Ta2lsbFBvaW50MkNvc3QYHyABKAUSGQoRSGF2ZUNvbnRlbnRV\n            cGRhdGUYICABKAkSGAoQQ2FyZFNlbGVjdEl0ZW1JZBghIAEoBRIcChRDYXJk\n            U2VsZWN0VGltZXNMaW1pdBgiIAMoBRIXCg9EZWNvbXBvc2VJdGVtSWQYIyAB\n            KAUSFgoOQWN0aXZlVGFza0xpc3QYJCADKAUSGAoQQWN0aXZlVGFza0l0ZW1J\n            ZBglIAEoBRIYChBBY3RpdmVUYXNrTWFpbElkGCYgASgFEhUKDUFjdGl2ZVRh\n            c2tNYXgYJyABKAUSHgoWTmV3Q2hhcHRlclN0YXJ0VGltZVN0chgoIAEoCRIc\n            ChROZXdDaGFwdGVyRW5kVGltZVN0chgpIAEoCRIZChFEZXNjcmlwdGlvblN0\n            cktleRgqIAEoCRISCgpOYW1lU3RyS2V5GCsgASgJEhYKDlRpbWVEZXNjU3Ry\n            S2V5GCwgASgJEhkKEVJlZnJlc2hEZXNjU3RyS2V5GC0gASgJEhkKEUZ1Wmh1\n            YW5EZXNjU3RyS2V5GC4gASgJEhYKDkJvc3NEZXNjU3RyS2V5GC8gASgJEhUK\n            DUFjaERlc2NTdHJLZXkYMCABKAliBnByb3RvMw=="), new FileDescriptor[2]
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
