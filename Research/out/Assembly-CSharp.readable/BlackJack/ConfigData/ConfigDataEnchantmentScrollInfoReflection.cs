using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEnchantmentScrollInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEnchantmentScrollInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhRW5jaGFudG1lbnRTY3JvbGxJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKUAwofQ29uZmlnRGF0YUVuY2hhbnRtZW50U2Ny\r\n            b2xsSW5mbxIKCgJJRBgCIAEoBRISCgpWZXJzaW9uVGFnGAMgASgFEjcKBUVx\r\n            dWlwGAQgASgOMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2hhcmFjdGVyRXF1\r\n            aXBUeXBlEiwKBlJhcml0eRgFIAEoDjIcLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LlJhcml0eRITCgtBY3RvckJ1ZmZJZBgGIAEoBRITCgtCYXR0bGVQb3dlchgH\r\n            IAEoBRIRCglNb25leUNvc3QYCCABKAUSNgoLVHJpbmtldFR5cGUYCSADKA4y\r\n            IS5CbGFja0phY2suQ29uZmlnRGF0YS5Ucmlua2V0VHlwZRIxCgdDYXJlZXJz\r\n            GAogAygOMiAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2FyZWVyVHlwZRIMCgRJ\r\n            Y29uGAsgASgJEgwKBEhpZGUYDCABKAUSEgoKTmFtZVN0cktleRgNIAEoCRIS\r\n            CgpEZXNjU3RyS2V5GA4gASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEnchantmentScrollInfo), ConfigDataEnchantmentScrollInfo.Parser, new string[13]
			{
				"ID", "VersionTag", "Equip", "Rarity", "ActorBuffId", "BattlePower", "MoneyCost", "TrinketType", "Careers", "Icon",
				"Hide", "NameStrKey", "DescStrKey"
			}, null, null, null)
		}));
	}
}
