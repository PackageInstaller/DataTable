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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChdDb25maWdEYXRhQXZnSW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0Rh\r\n            dGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJv\r\n            dG8ipggKEUNvbmZpZ0RhdGFBdmdJbmZvEgoKAklEGAIgASgFEgwKBE5hbWUY\r\n            AyABKAkSFQoNTmV4dERpYWxvZ19JRBgEIAEoBRIRCglGcmFtZVR5cGUYBSAB\r\n            KAUSFgoORnJhbWVFbnRlclR5cGUYBiABKAUSEQoJUGxhY2VOYW1lGAcgASgJ\r\n            EhAKCENoYXJOYW1lGAggASgJEhQKDENoYXJJbWFnZV9JRBgJIAEoBRIQCghQ\r\n            b3NpdGlvbhgKIAEoBRIRCglFbnRlclR5cGUYCyABKAUSCwoDQkdNGAwgASgJ\r\n            EhEKCUxlYXZlVHlwZRgNIAEoBRIUCgxQcmVBbmltYXRpb24YDiABKAkSGgoS\r\n            UHJlRmFjaWFsQW5pbWF0aW9uGA8gASgJEhUKDUlkbGVBbmltYXRpb24YECAB\r\n            KAkSGwoTSWRsZUZhY2lhbEFuaW1hdGlvbhgRIAEoCRISCgpCYWNrZ3JvdW5k\r\n            GBIgASgJEhcKD0JhY2tncm91bmRJbWFnZRgTIAEoCRITCgtCYWNrZ3JvdW5k\r\n            WBgUIAEoBRIfChdCYWNrZ3JvdW5kQW5pbWF0aW9uVHlwZRgVIAEoCRINCgVW\r\n            b2ljZRgWIAEoCRINCgVXb3JkcxgXIAEoCRIfChdCZWZvcmVFbnRlckVmZmVj\r\n            dEdyb3VwMRgYIAMoBRIfChdCZWZvcmVFbnRlckVmZmVjdEdyb3VwMhgZIAMo\r\n            BRIfChdCZWZvcmVFbnRlckVmZmVjdEdyb3VwMxgaIAMoBRIfChdCZWZvcmVF\r\n            bnRlckluc2VydEVmZmVjdBgbIAEoBRIeChZCZWZvcmVUYWxrRWZmZWN0R3Jv\r\n            dXAxGBwgAygFEh4KFkJlZm9yZVRhbGtFZmZlY3RHcm91cDIYHSADKAUSHgoW\r\n            QmVmb3JlVGFsa0VmZmVjdEdyb3VwMxgeIAMoBRIeChZCZWZvcmVUYWxrSW5z\r\n            ZXJ0RWZmZWN0GB8gASgFEh0KFUFmdGVyVGFsa0VmZmVjdEdyb3VwMRggIAMo\r\n            BRIdChVBZnRlclRhbGtFZmZlY3RHcm91cDIYISADKAUSHQoVQWZ0ZXJUYWxr\r\n            RWZmZWN0R3JvdXAzGCIgAygFEh0KFUFmdGVyVGFsa0luc2VydEVmZmVjdBgj\r\n            IAEoBRIRCglMZWF2ZVRpbWUYJCABKAUSFQoNVG9nZXRoZXJMZWF2ZRglIAEo\r\n            CBIVCg1TZWxlY3RBbnN3ZXIxGCYgASgJEhUKDVNlbGVjdEFuc3dlcjIYJyAB\r\n            KAkSFQoNU2VsZWN0QW5zd2VyMxgoIAEoCRIYChBTZWxlY3RPbmUyRGlhbG9n\r\n            GCkgASgFEhgKEFNlbGVjdFR3bzJEaWFsb2cYKiABKAUSGgoSU2VsZWN0VGhy\r\n            ZWUyRGlhbG9nGCsgASgFEg8KB2NhblNraXAYLCABKAhiBnByb3RvMw=="), new FileDescriptor[2]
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
