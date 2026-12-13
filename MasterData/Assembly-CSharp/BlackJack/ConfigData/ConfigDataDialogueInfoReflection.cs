using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataDialogueInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataDialogueInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChxDb25maWdEYXRhRGlhbG9ndWVJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\n            ZS5wcm90byLwBQoWQ29uZmlnRGF0YURpYWxvZ3VlSW5mbxIKCgJJRBgCIAEo\n            BRISCgpWZXJzaW9uVGFnGAMgASgFEg4KBk5leHRJRBgEIAEoBRIyCglGcmFt\n            ZVR5cGUYBSABKA4yHy5CbGFja0phY2suQ29uZmlnRGF0YS5GcmFtZVR5cGUS\n            FAoMU2NlbmVBY3RvcklkGAYgASgFEhMKC0JlZ2luRXZlbnRzGAcgAygFEhEK\n            CUVuZEV2ZW50cxgIIAMoBRISCgpCZWdpbkF1ZGlvGAkgASgJEhAKCEVuZEF1\n            ZGlvGAogASgJEhcKD0xlZnRDaGFySW1hZ2VJZBgLIAEoBRIZChFDZW50ZXJD\n            aGFySW1hZ2VJZBgMIAEoBRIYChBSaWdodENoYXJJbWFnZUlkGA0gASgFEjQK\n            CFBvc2l0aW9uGA4gASgOMiIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUG9zaXRp\n            b25UeXBlEhYKDkJhY2tncm91bmRCbHVyGA8gASgIEhIKCk1vdGlvbk5hbWUY\n            ECABKAkSEwoLRW1vdGlvbk5hbWUYESABKAkSEQoJU3BpbmVUeXBlGBIgASgF\n            EhYKDkNob29zZUl0ZW1MaXN0GBMgAygFEg0KBUJhb011GBQgASgFEhIKCkJh\n            Y2tncm91bmQYFSABKAUSDQoFVm9pY2UYFiABKAkSEgoKRXh0cmFWb2ljZRgX\n            IAEoCRIUCgxEaWFsb2dFZmZlY3QYGCABKAUSFgoOV29yZEZyYW1lU2hha2UY\n            GSABKAgSFwoPTmV4dFN0aWxsRGlhbG9nGBogASgIEhIKCkZvcmJpZFNraXAY\n            GyABKAgSFQoNU2tpcE1lc3NhZ2VJRBgcIAEoBRI2CghQbGF5TW9kZRgdIAEo\n            DjIkLkJsYWNrSmFjay5Db25maWdEYXRhLkRpYWxvZ1BsYXlNb2RlEhkKEUF1\n            dG9QbGF5RGVsYXlUaW1lGB4gASgFEhMKC1dvcmRzU3RyS2V5GB8gASgJYgZw\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataDialogueInfo), ConfigDataDialogueInfo.Parser, new string[30]
			{
				"ID", "VersionTag", "NextID", "FrameType", "SceneActorId", "BeginEvents", "EndEvents", "BeginAudio", "EndAudio", "LeftCharImageId",
				"CenterCharImageId", "RightCharImageId", "Position", "BackgroundBlur", "MotionName", "EmotionName", "SpineType", "ChooseItemList", "BaoMu", "Background",
				"Voice", "ExtraVoice", "DialogEffect", "WordFrameShake", "NextStillDialog", "ForbidSkip", "SkipMessageID", "PlayMode", "AutoPlayDelayTime", "WordsStrKey"
			}, null, null, null)
		}));
	}
}
