using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAvgInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAvgInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChdDb25maWdEYXRhQXZnSW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0Rh\n            dGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJv\n            dG8ipggKEUNvbmZpZ0RhdGFBdmdJbmZvEgoKAklEGAIgASgFEgwKBE5hbWUY\n            AyABKAkSFQoNTmV4dERpYWxvZ19JRBgEIAEoBRIRCglGcmFtZVR5cGUYBSAB\n            KAUSFgoORnJhbWVFbnRlclR5cGUYBiABKAUSEQoJUGxhY2VOYW1lGAcgASgJ\n            EhAKCENoYXJOYW1lGAggASgJEhQKDENoYXJJbWFnZV9JRBgJIAEoBRIQCghQ\n            b3NpdGlvbhgKIAEoBRIRCglFbnRlclR5cGUYCyABKAUSCwoDQkdNGAwgASgJ\n            EhEKCUxlYXZlVHlwZRgNIAEoBRIUCgxQcmVBbmltYXRpb24YDiABKAkSGgoS\n            UHJlRmFjaWFsQW5pbWF0aW9uGA8gASgJEhUKDUlkbGVBbmltYXRpb24YECAB\n            KAkSGwoTSWRsZUZhY2lhbEFuaW1hdGlvbhgRIAEoCRISCgpCYWNrZ3JvdW5k\n            GBIgASgJEhcKD0JhY2tncm91bmRJbWFnZRgTIAEoCRITCgtCYWNrZ3JvdW5k\n            WBgUIAEoBRIfChdCYWNrZ3JvdW5kQW5pbWF0aW9uVHlwZRgVIAEoCRINCgVW\n            b2ljZRgWIAEoCRINCgVXb3JkcxgXIAEoCRIfChdCZWZvcmVFbnRlckVmZmVj\n            dEdyb3VwMRgYIAMoBRIfChdCZWZvcmVFbnRlckVmZmVjdEdyb3VwMhgZIAMo\n            BRIfChdCZWZvcmVFbnRlckVmZmVjdEdyb3VwMxgaIAMoBRIfChdCZWZvcmVF\n            bnRlckluc2VydEVmZmVjdBgbIAEoBRIeChZCZWZvcmVUYWxrRWZmZWN0R3Jv\n            dXAxGBwgAygFEh4KFkJlZm9yZVRhbGtFZmZlY3RHcm91cDIYHSADKAUSHgoW\n            QmVmb3JlVGFsa0VmZmVjdEdyb3VwMxgeIAMoBRIeChZCZWZvcmVUYWxrSW5z\n            ZXJ0RWZmZWN0GB8gASgFEh0KFUFmdGVyVGFsa0VmZmVjdEdyb3VwMRggIAMo\n            BRIdChVBZnRlclRhbGtFZmZlY3RHcm91cDIYISADKAUSHQoVQWZ0ZXJUYWxr\n            RWZmZWN0R3JvdXAzGCIgAygFEh0KFUFmdGVyVGFsa0luc2VydEVmZmVjdBgj\n            IAEoBRIRCglMZWF2ZVRpbWUYJCABKAUSFQoNVG9nZXRoZXJMZWF2ZRglIAEo\n            CBIVCg1TZWxlY3RBbnN3ZXIxGCYgASgJEhUKDVNlbGVjdEFuc3dlcjIYJyAB\n            KAkSFQoNU2VsZWN0QW5zd2VyMxgoIAEoCRIYChBTZWxlY3RPbmUyRGlhbG9n\n            GCkgASgFEhgKEFNlbGVjdFR3bzJEaWFsb2cYKiABKAUSGgoSU2VsZWN0VGhy\n            ZWUyRGlhbG9nGCsgASgFEg8KB2NhblNraXAYLCABKAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAvgInfo), ConfigDataAvgInfo.Parser, new string[43]
			{
				"ID", "Name", "NextDialog_ID", "FrameType", "FrameEnterType", "PlaceName", "CharName", "CharImage_ID", "Position", "EnterType",
				"BGM", "LeaveType", "PreAnimation", "PreFacialAnimation", "IdleAnimation", "IdleFacialAnimation", "Background", "BackgroundImage", "BackgroundX", "BackgroundAnimationType",
				"Voice", "Words", "BeforeEnterEffectGroup1", "BeforeEnterEffectGroup2", "BeforeEnterEffectGroup3", "BeforeEnterInsertEffect", "BeforeTalkEffectGroup1", "BeforeTalkEffectGroup2", "BeforeTalkEffectGroup3", "BeforeTalkInsertEffect",
				"AfterTalkEffectGroup1", "AfterTalkEffectGroup2", "AfterTalkEffectGroup3", "AfterTalkInsertEffect", "LeaveTime", "TogetherLeave", "SelectAnswer1", "SelectAnswer2", "SelectAnswer3", "SelectOne2Dialog",
				"SelectTwo2Dialog", "SelectThree2Dialog", "canSkip"
			}, null, null, null)
		}));
	}
}
