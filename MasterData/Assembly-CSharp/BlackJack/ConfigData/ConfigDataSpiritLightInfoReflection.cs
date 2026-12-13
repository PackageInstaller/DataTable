using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSpiritLightInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSpiritLightInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhU3Bpcml0TGlnaHRJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byKCAgoZQ29uZmlnRGF0YVNwaXJpdExpZ2h0SW5mbxIKCgJJ\r\n            RBgCIAEoBRIRCglMZXZlbExpc3QYAyADKAUSFQoNU3RhcnRUaW1lTGlzdBgE\r\n            IAMoBRItCgRTaWduGAUgASgOMh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0\r\n            b3JTaWduEgoKAkZ4GAYgASgJEhMKC1N3ZWVwRW5lcmd5GAcgASgFEhEKCVBs\r\n            YXllckV4cBgIIAEoBRITCgtTd2VlcERyb3BJZBgJIAEoBRIPCgdTd2VlcElk\r\n            GAogASgFEhIKCk5hbWVTdHJLZXkYCyABKAkSEgoKRGVzY1N0cktleRgMIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSpiritLightInfo), ConfigDataSpiritLightInfo.Parser, new string[11]
			{
				"ID", "LevelList", "StartTimeList", "Sign", "Fx", "SweepEnergy", "PlayerExp", "SweepDropId", "SweepId", "NameStrKey",
				"DescStrKey"
			}, null, null, null)
		}));
	}
}
