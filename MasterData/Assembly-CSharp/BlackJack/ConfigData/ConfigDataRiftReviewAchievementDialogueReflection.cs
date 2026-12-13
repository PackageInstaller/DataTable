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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhUmlmdFJldmlld0FjaGlldmVtZW50RGlhbG9ndWUucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIpMBCidDb25maWdEYXRhUmlmdFJl\n            dmlld0FjaGlldmVtZW50RGlhbG9ndWUSCgoCSUQYAiABKAUSDgoGSW5mb0lk\n            GAMgASgFEh4KFlVubG9ja0FjaGlldmVtZW50Q291bnQYBCABKAUSFQoNU3Rh\n            cnREaWFsb2dJZBgFIAEoBRIVCg1CYXR0bGVTY2VuZUlkGAYgASgFYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftReviewAchievementDialogue), ConfigDataRiftReviewAchievementDialogue.Parser, new string[5] { "ID", "InfoId", "UnlockAchievementCount", "StartDialogId", "BattleSceneId" }, null, null, null)
		}));
	}
}
