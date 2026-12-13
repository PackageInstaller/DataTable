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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiJDb25maWdEYXRhU2l4WHVhblh1TGV2ZWxJbmZvLnByb3RvEhRCbGFja0ph\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\n            YURlZmluZS5wcm90byLJAgocQ29uZmlnRGF0YVNpeFh1YW5YdUxldmVsSW5m\n            bxIKCgJJRBgCIAEoBRIUCgxMZXZlbEdyb3VwSWQYAyABKAUSDQoFTGF5ZXIY\n            BCABKAUSOwoJTGV2ZWxUeXBlGAUgASgOMiguQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEuU2l4WHVhblh1TGV2ZWxUeXBlEhIKClByZUxldmVsSWQYBiABKAUSIQoZ\n            VW5sb2NrRGF5QWZ0ZXJBY3RpdmVTdGFydBgHIAEoBRIVCg1CYXR0bGVTY2Vu\n            ZUlkGAggASgFEhMKC0ZpcnN0UmV3YXJkGAkgASgFEhIKCk11dGF0aW9uSWQY\n            CiABKAUSEAoIQm9zc0ljb24YCyABKAkSGQoRTXV0YXRpb25EZXNTdHJLZXkY\n            DCABKAkSFwoPTGF5ZXJOYW1lU3RyS2V5GA0gASgJYgZwcm90bzM="), new FileDescriptor[2]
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
