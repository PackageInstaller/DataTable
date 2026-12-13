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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhU2l4WHVhblh1RW50cnlJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byKWAwocQ29uZmlnRGF0YVNpeFh1YW5YdUVudHJ5SW5m\r\n            bxIKCgJJRBgCIAEoBRISCgpBY3Rpdml0eUlkGAMgASgFEjIKCUFjdG9yU2ln\r\n            bhgEIAEoDjIfLkJsYWNrSmFjay5Db25maWdEYXRhLkFjdG9yU2lnbhISCgpJ\r\n            c1Jlc2lkZW50GAUgASgIEhQKDExldmVsR3JvdXBJZBgGIAEoBRIXCg9UYWxp\r\n            c21hbkdyb3VwSWQYByABKAUSEwoLU2xvdEdyb3VwSWQYCCABKAUSGwoTRGFt\r\n            YWdlUmV3YXJkR3JvdXBJZBgJIAEoBRIcChRQZXJtYW5lbnRNaXNzaW9uTGlz\r\n            dBgKIAMoBRI4CgZFU1R5cGUYCyABKA4yKC5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5FcXVpcFNlcGFyYXRvclR5cGUSDAoESWNvbhgMIAEoCRIZChFCYXNlQWRk\r\n            RGFtYWdlUmF0ZRgNIAEoBRISCgpOYW1lU3RyS2V5GA4gASgJEhgKEEVmZmVj\r\n            dERlc2NTdHJLZXkYDyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSixXuanXuEntryInfo), ConfigDataSixXuanXuEntryInfo.Parser, new string[14]
			{
				"ID", "ActivityId", "ActorSign", "IsResident", "LevelGroupId", "TalismanGroupId", "SlotGroupId", "DamageRewardGroupId", "PermanentMissionList", "ESType",
				"Icon", "BaseAddDamageRate", "NameStrKey", "EffectDescStrKey"
			}, null, null, null)
		}));
	}
}
