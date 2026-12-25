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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChxDb25maWdEYXRhRGlhbG9ndWVJbmZvLnByb3RvEhRCbGFja0phY2suQ29u\r\n            ZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURlZmlu\r\n            ZS5wcm90byLwBQoWQ29uZmlnRGF0YURpYWxvZ3VlSW5mbxIKCgJJRBgCIAEo\r\n            BRISCgpWZXJzaW9uVGFnGAMgASgFEg4KBk5leHRJRBgEIAEoBRIyCglGcmFt\r\n            ZVR5cGUYBSABKA4yHy5CbGFja0phY2suQ29uZmlnRGF0YS5GcmFtZVR5cGUS\r\n            FAoMU2NlbmVBY3RvcklkGAYgASgFEhMKC0JlZ2luRXZlbnRzGAcgAygFEhEK\r\n            CUVuZEV2ZW50cxgIIAMoBRISCgpCZWdpbkF1ZGlvGAkgASgJEhAKCEVuZEF1\r\n            ZGlvGAogASgJEhcKD0xlZnRDaGFySW1hZ2VJZBgLIAEoBRIZChFDZW50ZXJD\r\n            aGFySW1hZ2VJZBgMIAEoBRIYChBSaWdodENoYXJJbWFnZUlkGA0gASgFEjQK\r\n            CFBvc2l0aW9uGA4gASgOMiIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuUG9zaXRp\r\n            b25UeXBlEhYKDkJhY2tncm91bmRCbHVyGA8gASgIEhIKCk1vdGlvbk5hbWUY\r\n            ECABKAkSEwoLRW1vdGlvbk5hbWUYESABKAkSEQoJU3BpbmVUeXBlGBIgASgF\r\n            EhYKDkNob29zZUl0ZW1MaXN0GBMgAygFEg0KBUJhb011GBQgASgFEhIKCkJh\r\n            Y2tncm91bmQYFSABKAUSDQoFVm9pY2UYFiABKAkSEgoKRXh0cmFWb2ljZRgX\r\n            IAEoCRIUCgxEaWFsb2dFZmZlY3QYGCABKAUSFgoOV29yZEZyYW1lU2hha2UY\r\n            GSABKAgSFwoPTmV4dFN0aWxsRGlhbG9nGBogASgIEhIKCkZvcmJpZFNraXAY\r\n            GyABKAgSFQoNU2tpcE1lc3NhZ2VJRBgcIAEoBRI2CghQbGF5TW9kZRgdIAEo\r\n            DjIkLkJsYWNrSmFjay5Db25maWdEYXRhLkRpYWxvZ1BsYXlNb2RlEhkKEUF1\r\n            dG9QbGF5RGVsYXlUaW1lGB4gASgFEhMKC1dvcmRzU3RyS2V5GB8gASgJYgZw\r\n            cm90bzM="), new FileDescriptor[2]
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
