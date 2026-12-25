using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRiftReviewAchievementDialogueReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRiftReviewAchievementDialogueReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhUmlmdFJldmlld0FjaGlldmVtZW50RGlhbG9ndWUucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIpMBCidDb25maWdEYXRhUmlmdFJl\r\n            dmlld0FjaGlldmVtZW50RGlhbG9ndWUSCgoCSUQYAiABKAUSDgoGSW5mb0lk\r\n            GAMgASgFEh4KFlVubG9ja0FjaGlldmVtZW50Q291bnQYBCABKAUSFQoNU3Rh\r\n            cnREaWFsb2dJZBgFIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAYgASgFYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftReviewAchievementDialogue), ConfigDataRiftReviewAchievementDialogue.Parser, new string[5] { "ID", "InfoId", "UnlockAchievementCount", "StartDialogId", "BattleSceneId" }, null, null, null)
		}));
	}
}
