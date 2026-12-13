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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhU3Bpcml0TGlnaHRJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byKCAgoZQ29uZmlnRGF0YVNwaXJpdExpZ2h0SW5mbxIKCgJJ\n            RBgCIAEoBRIRCglMZXZlbExpc3QYAyADKAUSFQoNU3RhcnRUaW1lTGlzdBgE\n            IAMoBRItCgRTaWduGAUgASgOMh8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWN0\n            b3JTaWduEgoKAkZ4GAYgASgJEhMKC1N3ZWVwRW5lcmd5GAcgASgFEhEKCVBs\n            YXllckV4cBgIIAEoBRITCgtTd2VlcERyb3BJZBgJIAEoBRIPCgdTd2VlcElk\n            GAogASgFEhIKCk5hbWVTdHJLZXkYCyABKAkSEgoKRGVzY1N0cktleRgMIAEo\n            CWIGcHJvdG8z"), new FileDescriptor[2]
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
