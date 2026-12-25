using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSixXuanXuEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSixXuanXuEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhU2l4WHVhblh1RW50cnlJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKaAwocQ29uZmlnRGF0YVNpeFh1YW5YdUVudHJ5SW5m\r\n            bxIKCgJJRBgCIAEoBRISCgpBY3Rpdml0eUlkGAMgASgFEjYKDUFjdG9yU2ln\r\n            bkxpc3QYBCADKA4yHy5CbGFja0phY2suQ29uZmlnRGF0YS5BY3RvclNpZ24S\r\n            EgoKSXNSZXNpZGVudBgFIAEoCBIUCgxMZXZlbEdyb3VwSWQYBiABKAUSFwoP\r\n            VGFsaXNtYW5Hcm91cElkGAcgASgFEhMKC1Nsb3RHcm91cElkGAggASgFEhsK\r\n            E0RhbWFnZVJld2FyZEdyb3VwSWQYCSABKAUSHAoUUGVybWFuZW50TWlzc2lv\r\n            bkxpc3QYCiADKAUSOAoGRVNUeXBlGAsgASgOMiguQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuRXF1aXBTZXBhcmF0b3JUeXBlEgwKBEljb24YDCABKAkSGQoRQmFz\r\n            ZUFkZERhbWFnZVJhdGUYDSABKAUSEgoKTmFtZVN0cktleRgOIAEoCRIYChBF\r\n            ZmZlY3REZXNjU3RyS2V5GA8gASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSixXuanXuEntryInfo), ConfigDataSixXuanXuEntryInfo.Parser, new string[14]
			{
				"ID", "ActivityId", "ActorSignList", "IsResident", "LevelGroupId", "TalismanGroupId", "SlotGroupId", "DamageRewardGroupId", "PermanentMissionList", "ESType",
				"Icon", "BaseAddDamageRate", "NameStrKey", "EffectDescStrKey"
			}, null, null, null)
		}));
	}
}
