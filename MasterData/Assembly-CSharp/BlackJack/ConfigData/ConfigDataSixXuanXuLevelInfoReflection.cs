using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSixXuanXuLevelInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSixXuanXuLevelInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhU2l4WHVhblh1TGV2ZWxJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byLJAgocQ29uZmlnRGF0YVNpeFh1YW5YdUxldmVsSW5m\r\n            bxIKCgJJRBgCIAEoBRIUCgxMZXZlbEdyb3VwSWQYAyABKAUSDQoFTGF5ZXIY\r\n            BCABKAUSOwoJTGV2ZWxUeXBlGAUgASgOMiguQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEuU2l4WHVhblh1TGV2ZWxUeXBlEhIKClByZUxldmVsSWQYBiABKAUSIQoZ\r\n            VW5sb2NrRGF5QWZ0ZXJBY3RpdmVTdGFydBgHIAEoBRIVCg1CYXR0bGVTY2Vu\r\n            ZUlkGAggASgFEhMKC0ZpcnN0UmV3YXJkGAkgASgFEhIKCk11dGF0aW9uSWQY\r\n            CiABKAUSEAoIQm9zc0ljb24YCyABKAkSGQoRTXV0YXRpb25EZXNTdHJLZXkY\r\n            DCABKAkSFwoPTGF5ZXJOYW1lU3RyS2V5GA0gASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSixXuanXuLevelInfo), ConfigDataSixXuanXuLevelInfo.Parser, new string[12]
			{
				"ID", "LevelGroupId", "Layer", "LevelType", "PreLevelId", "UnlockDayAfterActiveStart", "BattleSceneId", "FirstReward", "MutationId", "BossIcon",
				"MutationDesStrKey", "LayerNameStrKey"
			}, null, null, null)
		}));
	}
}
