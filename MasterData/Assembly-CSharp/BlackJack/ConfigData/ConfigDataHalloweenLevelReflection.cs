using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHalloweenLevelReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHalloweenLevelReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhSGFsbG93ZWVuTGV2ZWwucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIqsBChhDb25maWdEYXRhSGFsbG93ZWVuTGV2ZWwSCgoCSUQY\r\n            AiABKAUSFQoNQmF0dGxlU2NlbmVJZBgDIAEoBRIPCgdHcm91cElkGAQgASgF\r\n            Eg4KBlJld2FyZBgFIAEoBRISCgpOZWVkSXRlbUlkGAYgASgFEgwKBEljb24Y\r\n            ByABKAkSEQoJUmV3YXJkRGVzGAggASgJEhYKDkxldmVsVGFnU3RyS2V5GAkg\r\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHalloweenLevel), ConfigDataHalloweenLevel.Parser, new string[8] { "ID", "BattleSceneId", "GroupId", "Reward", "NeedItemId", "Icon", "RewardDes", "LevelTagStrKey" }, null, null, null)
		}));
	}
}
