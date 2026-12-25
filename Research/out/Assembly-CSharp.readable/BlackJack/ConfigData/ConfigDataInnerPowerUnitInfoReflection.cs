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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhSW5uZXJQb3dlclVuaXRJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byK3AwocQ29uZmlnRGF0YUlubmVyUG93ZXJVbml0SW5m\r\n            bxIKCgJJRBgCIAEoBRIVCg1OZWVkQ2hhckxldmVsGAMgASgFEhgKEERlcGVu\r\n            ZGVuY3lVbml0SWQYBCABKAUSFgoOQ29zdFBvaW50Q291bnQYBSABKAUSOgoI\r\n            VW5pdFR5cGUYBiABKA4yKC5CbGFja0phY2suQ29uZmlnRGF0YS5Jbm5lclBv\r\n            d2VyVW5pdFR5cGUSEwoLV2VhcG9uTGV2ZWwYByABKAUSDgoGQnVmZklkGAgg\r\n            ASgFEhYKDkJhdHRsZUFzc2lzdElkGAkgASgFEkUKE0V4dGVuc2lvblByb3Bl\r\n            cnRpZXMYCiADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5Db21tb25Qcm9w\r\n            ZXJ0eUluZm8SPAoKUHJvcGVydGllcxgLIAMoCzIoLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLkNvbW1vblByb3BlcnR5SW5mbxIOCgZFZmZlY3QYDCABKAkSDAoE\r\n            SWNvbhgNIAEoCRISCgpOYW1lU3RyS2V5GA4gASgJEhIKCkRlc2NTdHJLZXkY\r\n            DyABKAliBnByb3RvMw=="), new FileDescriptor[2]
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
