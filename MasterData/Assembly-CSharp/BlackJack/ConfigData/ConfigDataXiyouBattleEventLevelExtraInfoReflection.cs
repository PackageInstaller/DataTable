using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouBattleEventLevelExtraInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouBattleEventLevelExtraInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhWGl5b3VCYXR0bGVFdmVudExldmVsRXh0cmFJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byLdAQooQ29uZmlnRGF0YVhpeW91\r\n            QmF0dGxlRXZlbnRMZXZlbEV4dHJhSW5mbxIKCgJJRBgCIAEoBRIgChhBdHRh\r\n            Y2tCYXR0bGVBc3Npc3RJZExpc3QYAyADKAUSIAoYRGVmZW5kQmF0dGxlQXNz\r\n            aXN0SWRMaXN0GAQgAygFEhoKEkV2ZW50VHJpZ2dlcklkTGlzdBgFIAMoBRIV\r\n            Cg1CYXR0bGVTY2VuZUlkGAYgAygFEhoKElhpeW91V2F5UG9pbnRMZXZlbBgH\r\n            IAMoBRISCgpEZXNjU3RyS2V5GAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouBattleEventLevelExtraInfo), ConfigDataXiyouBattleEventLevelExtraInfo.Parser, new string[7] { "ID", "AttackBattleAssistIdList", "DefendBattleAssistIdList", "EventTriggerIdList", "BattleSceneId", "XiyouWayPointLevel", "DescStrKey" }, null, null, null)
		}));
	}
}
