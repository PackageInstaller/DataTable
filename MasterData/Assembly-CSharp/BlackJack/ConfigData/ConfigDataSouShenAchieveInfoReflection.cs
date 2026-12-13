using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenAchieveInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenAchieveInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhU291U2hlbkFjaGlldmVJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byLUAQocQ29uZmlnRGF0YVNvdVNoZW5BY2hpZXZlSW5m\r\n            bxIKCgJJRBgCIAEoBRI9CgtBY2hpZXZlVHlwZRgDIAEoDjIoLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLlNvdVNoZW5BY2hpZXZlVHlwZRI+CgZSYXJpdHkYBCAB\r\n            KA4yLi5CbGFja0phY2suQ29uZmlnRGF0YS5Tb3VTaGVuQWNoaWV2ZVJhcml0\r\n            eVR5cGUSFQoNUmVsYXRlTWlzc2lvbhgFIAEoBRISCgpOYW1lU3RyS2V5GAYg\r\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenAchieveInfo), ConfigDataSouShenAchieveInfo.Parser, new string[5] { "ID", "AchieveType", "Rarity", "RelateMission", "NameStrKey" }, null, null, null)
		}));
	}
}
