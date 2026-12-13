using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRiftReviewSectionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRiftReviewSectionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiVDb25maWdEYXRhUmlmdFJldmlld1NlY3Rpb25JbmZvLnByb3RvEhRCbGFj\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\n            RGF0YURlZmluZS5wcm90byLKBAofQ29uZmlnRGF0YVJpZnRSZXZpZXdTZWN0\n            aW9uSW5mbxIKCgJJRBgCIAEoBRI+CgpEaWZmaWN1bHR5GAMgASgOMiouQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuUmlmdENoYXB0ZXJEaWZmaWN1bHQSEwoLUmlm\n            dExldmVsSWQYBCABKAUSFgoORGlhbG9nQmVmb3JlSWQYBSABKAUSFQoNRGlh\n            bG9nQWZ0ZXJJZBgGIAEoBRIoCiBBY2hpZXZlbWVudENvbXBsZXRlRGlhbG9n\n            QWZ0ZXJJZBgHIAEoBRIUCgxDdXRJblZpZGVvSWQYCCABKAUSFAoMUHJlU2Vj\n            dGlvbklkGAkgASgFEj0KEFVubG9ja0NvbmRpdGlvbnMYCiADKAsyIy5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEhcKD0dyb3VwU2VjdGlv\n            bklkcxgLIAMoBRJGChdBdXRvQ29tcGxldGVBY2hpZXZlbWVudBgMIAMoCzIl\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkFjaGlldmVtZW50SW5mbxINCgVJbWFn\n            ZRgNIAEoCRINCgVNYXBCZxgOIAEoCRIPCgdPcGVuRGF5GA8gASgFEjcKCU1h\n            eFJld2FyZBgQIAMoCzIkLkJsYWNrSmFjay5Db25maWdEYXRhLlJpZnRTaG93\n            UmV3YXJkEhIKCk5hbWVTdHJLZXkYESABKAkSEgoKRGVzY1N0cktleRgSIAEo\n            CRIRCglUaXBTdHJLZXkYEyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRiftReviewSectionInfo), ConfigDataRiftReviewSectionInfo.Parser, new string[18]
			{
				"ID", "Difficulty", "RiftLevelId", "DialogBeforeId", "DialogAfterId", "AchievementCompleteDialogAfterId", "CutInVideoId", "PreSectionId", "UnlockConditions", "GroupSectionIds",
				"AutoCompleteAchievement", "Image", "MapBg", "OpenDay", "MaxReward", "NameStrKey", "DescStrKey", "TipStrKey"
			}, null, null, null)
		}));
	}
}
