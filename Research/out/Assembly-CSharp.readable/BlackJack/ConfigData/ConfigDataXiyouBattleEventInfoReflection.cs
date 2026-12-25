using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouBattleEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouBattleEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhWGl5b3VCYXR0bGVFdmVudEluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvImoKHkNvbmZpZ0RhdGFYaXlvdUJhdHRsZUV2ZW50\r\n            SW5mbxIKCgJJRBgCIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAMgASgFEhEKCU5Q\r\n            Q0luZm9JZBgEIAEoBRISCgpEZXNjU3RyS2V5GAUgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouBattleEventInfo), ConfigDataXiyouBattleEventInfo.Parser, new string[4] { "ID", "BattleSceneId", "NPCInfoId", "DescStrKey" }, null, null, null)
		}));
	}
}
