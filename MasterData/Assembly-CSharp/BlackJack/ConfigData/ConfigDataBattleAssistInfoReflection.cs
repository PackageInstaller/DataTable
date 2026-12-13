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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhQmF0dGxlQXNzaXN0SW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8igQMKGkNvbmZpZ0RhdGFCYXR0bGVBc3Npc3RJbmZvEgoK\n            AklEGAIgASgFEhIKClZlcnNpb25UYWcYAyABKAUSDAoESWNvbhgEIAEoCRI6\n            CgpBc3Npc3RUeXBlGAUgASgOMiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmF0\n            dGxlQXNzaXN0VHlwZRIUCgxFeWVDaGFyYWN0ZXIYBiABKAUSHQoVQXNzaXN0\n            QWN0aXZlQ29uZEdyb3VwGAcgASgFEkIKDEFzc2lzdEVmZmVjdBgIIAMoCzIs\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkJhdHRsZUFzc2lzdEVmZmVjdEluZm8S\n            FQoNU2hvd0NoYXJhY3RlchgJIAEoCBI2CgxFZmZlY3RDYXJlZXIYCiABKA4y\n            IC5CbGFja0phY2suQ29uZmlnRGF0YS5DYXJlZXJUeXBlEhcKD1NjZW5lTmFt\n            ZVN0cktleRgLIAEoCRIYChBBc3Npc3REZXNjU3RyS2V5GAwgASgJYgZwcm90\n            bzM="), new FileDescriptor[2]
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
