using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenStoreSweepInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenStoreSweepInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhU291U2hlblN0b3JlU3dlZXBJbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byLRAQofQ29uZmlnRGF0YVNvdVNoZW5TdG9yZVN3\r\n            ZWVwSW5mbxIKCgJJRBgCIAEoBRIaChJVbmxvY2tNYWluUHJvZ3Jlc3MYAyAB\r\n            KAUSEgoKQWN0aXZpdHlJRBgEIAEoBRIRCglVc2VFbmVyZ3kYBSABKAUSDgoG\r\n            RHJvcElkGAYgASgFEhEKCVBsYXllckV4cBgHIAEoBRIPCgdDaGFyRXhwGAgg\r\n            ASgFEhIKCk5hbWVTdHJLZXkYCSABKAkSFwoPVW5sb2NrVGlwU3RyS2V5GAog\r\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenStoreSweepInfo), ConfigDataSouShenStoreSweepInfo.Parser, new string[9] { "ID", "UnlockMainProgress", "ActivityID", "UseEnergy", "DropId", "PlayerExp", "CharExp", "NameStrKey", "UnlockTipStrKey" }, null, null, null)
		}));
	}
}
