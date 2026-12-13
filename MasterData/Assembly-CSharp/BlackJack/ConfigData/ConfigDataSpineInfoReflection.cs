using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSpineInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSpineInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChlDb25maWdEYXRhU3BpbmVJbmZvLnByb3RvEhRCbGFja0phY2suQ29uZmln\n            RGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmluZS5w\n            cm90byKlAwoTQ29uZmlnRGF0YVNwaW5lSW5mbxIKCgJJRBgCIAEoBRINCgVT\n            cGluZRgDIAEoCRIRCglEaXJlY3Rpb24YBCABKAUSFwoPSGVyb0RldGFpbFNj\n            YWxlGAUgASgFEhkKEUhlcm9EZXRhaWxZT2Zmc2V0GAYgASgFEhkKEUhlcm9G\n            ZXR0ZXJZT2Zmc2V0GAcgASgFEh0KFUhlcm9Db25mZXNzaW9uWU9mZnNldBgI\n            IAEoBRIjChtIZXJvQ29uZmVzc2lvbkVuZGluZ1lPZmZzZXQYCSABKAUSJwof\n            SGVyb0NvbmZlc3Npb25FbmRpbmdTY2FsZU9mZnNldBgKIAEoBRITCgtDb21i\n            YXRTY2FsZRgLIAEoBRIVCg1Db21iYXRZT2Zmc2V0GAwgASgFEhkKEUJhdHRs\n            ZURpYWxvZ1NjYWxlGA0gASgFEhsKE0JhdHRsZURpYWxvZ1lPZmZzZXQYDiAB\n            KAUSEwoLRGlhbG9nU2NhbGUYDyABKAUSFQoNRGlhbG9nWU9mZnNldBgQIAEo\n            BRIUCgxQZXJmb3JtYW5jZXMYESADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSpineInfo), ConfigDataSpineInfo.Parser, new string[16]
			{
				"ID", "Spine", "Direction", "HeroDetailScale", "HeroDetailYOffset", "HeroFetterYOffset", "HeroConfessionYOffset", "HeroConfessionEndingYOffset", "HeroConfessionEndingScaleOffset", "CombatScale",
				"CombatYOffset", "BattleDialogScale", "BattleDialogYOffset", "DialogScale", "DialogYOffset", "Performances"
			}, null, null, null)
		}));
	}
}
