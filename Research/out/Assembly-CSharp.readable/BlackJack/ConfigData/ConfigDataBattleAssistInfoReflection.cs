using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattleAssistInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattleAssistInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhQmF0dGxlQXNzaXN0SW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8igQMKGkNvbmZpZ0RhdGFCYXR0bGVBc3Npc3RJbmZvEgoK\r\n            AklEGAIgASgFEhIKClZlcnNpb25UYWcYAyABKAUSDAoESWNvbhgEIAEoCRI6\r\n            CgpBc3Npc3RUeXBlGAUgASgOMiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmF0\r\n            dGxlQXNzaXN0VHlwZRIUCgxFeWVDaGFyYWN0ZXIYBiABKAUSHQoVQXNzaXN0\r\n            QWN0aXZlQ29uZEdyb3VwGAcgASgFEkIKDEFzc2lzdEVmZmVjdBgIIAMoCzIs\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkJhdHRsZUFzc2lzdEVmZmVjdEluZm8S\r\n            FQoNU2hvd0NoYXJhY3RlchgJIAEoCBI2CgxFZmZlY3RDYXJlZXIYCiABKA4y\r\n            IC5CbGFja0phY2suQ29uZmlnRGF0YS5DYXJlZXJUeXBlEhcKD1NjZW5lTmFt\r\n            ZVN0cktleRgLIAEoCRIYChBBc3Npc3REZXNjU3RyS2V5GAwgASgJYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattleAssistInfo), ConfigDataBattleAssistInfo.Parser, new string[11]
			{
				"ID", "VersionTag", "Icon", "AssistType", "EyeCharacter", "AssistActiveCondGroup", "AssistEffect", "ShowCharacter", "EffectCareer", "SceneNameStrKey",
				"AssistDescStrKey"
			}, null, null, null)
		}));
	}
}
