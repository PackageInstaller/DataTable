using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSixXuanXuTalismanInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSixXuanXuTalismanInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhU2l4WHVhblh1VGFsaXNtYW5JbmZvLnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKYAwofQ29uZmlnRGF0YVNpeFh1YW5YdVRhbGlz\r\n            bWFuSW5mbxIKCgJJRBgCIAEoBRIPCgdHcm91cElkGAMgASgFEkIKEFVubG9j\r\n            a0NvbmRpdGlvbnMYBCADKAsyKC5CbGFja0phY2suQ29uZmlnRGF0YS5TaXhY\r\n            dWFuWHVDb25kaXRpb24SGgoSQmF0dGxlRWZmZWN0SWRMaXN0GAUgAygFEg4K\r\n            BlRhc2tJZBgGIAEoBRIYChBJc0Rlcml2ZVRhbGlzbWFuGAcgASgIEhYKDkRl\r\n            cml2ZVRhbGlzbWFuGAggASgFEhUKDURpc2FibGVPdGhlcnMYCSABKAgSDgoG\r\n            V2VpZ2h0GAogASgFEiwKBlJhcml0eRgLIAEoDjIcLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLlJhcml0eRIMCgRJY29uGAwgASgJEhEKCVNob3dDb3VudBgNIAEo\r\n            CBISCgpOYW1lU3RyS2V5GA4gASgJEhIKCkRlc2NTdHJLZXkYDyABKAkSGAoQ\r\n            VW5sb2NrRGVzY1N0cktleRgQIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSixXuanXuTalismanInfo), ConfigDataSixXuanXuTalismanInfo.Parser, new string[15]
			{
				"ID", "GroupId", "UnlockConditions", "BattleEffectIdList", "TaskId", "IsDeriveTalisman", "DeriveTalisman", "DisableOthers", "Weight", "Rarity",
				"Icon", "ShowCount", "NameStrKey", "DescStrKey", "UnlockDescStrKey"
			}, null, null, null)
		}));
	}
}
