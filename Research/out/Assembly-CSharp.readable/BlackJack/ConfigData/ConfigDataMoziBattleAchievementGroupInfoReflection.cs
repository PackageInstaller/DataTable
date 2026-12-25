using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoziBattleAchievementGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoziBattleAchievementGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhTW96aUJhdHRsZUFjaGlldmVtZW50R3JvdXBJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJVCihDb25maWdEYXRhTW96aUJh\r\n            dHRsZUFjaGlldmVtZW50R3JvdXBJbmZvEgoKAklEGAIgASgFEh0KFUJhdHRs\r\n            ZUFjaGlldmVtZW50TGlzdBgDIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoziBattleAchievementGroupInfo), ConfigDataMoziBattleAchievementGroupInfo.Parser, new string[2] { "ID", "BattleAchievementList" }, null, null, null)
		}));
	}
}
