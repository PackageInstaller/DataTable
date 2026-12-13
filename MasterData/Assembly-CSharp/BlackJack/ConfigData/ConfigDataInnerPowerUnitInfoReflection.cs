using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataInnerPowerUnitInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataInnerPowerUnitInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhSW5uZXJQb3dlclVuaXRJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byK3AwocQ29uZmlnRGF0YUlubmVyUG93ZXJVbml0SW5m\n            bxIKCgJJRBgCIAEoBRIVCg1OZWVkQ2hhckxldmVsGAMgASgFEhgKEERlcGVu\n            ZGVuY3lVbml0SWQYBCABKAUSFgoOQ29zdFBvaW50Q291bnQYBSABKAUSOgoI\n            VW5pdFR5cGUYBiABKA4yKC5CbGFja0phY2suQ29uZmlnRGF0YS5Jbm5lclBv\n            d2VyVW5pdFR5cGUSEwoLV2VhcG9uTGV2ZWwYByABKAUSDgoGQnVmZklkGAgg\n            ASgFEhYKDkJhdHRsZUFzc2lzdElkGAkgASgFEkUKE0V4dGVuc2lvblByb3Bl\n            cnRpZXMYCiADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5Db21tb25Qcm9w\n            ZXJ0eUluZm8SPAoKUHJvcGVydGllcxgLIAMoCzIoLkJsYWNrSmFjay5Db25m\n            aWdEYXRhLkNvbW1vblByb3BlcnR5SW5mbxIOCgZFZmZlY3QYDCABKAkSDAoE\n            SWNvbhgNIAEoCRISCgpOYW1lU3RyS2V5GA4gASgJEhIKCkRlc2NTdHJLZXkY\n            DyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataInnerPowerUnitInfo), ConfigDataInnerPowerUnitInfo.Parser, new string[14]
			{
				"ID", "NeedCharLevel", "DependencyUnitId", "CostPointCount", "UnitType", "WeaponLevel", "BuffId", "BattleAssistId", "ExtensionProperties", "Properties",
				"Effect", "Icon", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
