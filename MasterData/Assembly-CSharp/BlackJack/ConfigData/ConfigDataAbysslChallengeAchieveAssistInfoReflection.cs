using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAbysslChallengeAchieveAssistInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAbysslChallengeAchieveAssistInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhQWJ5c3NsQ2hhbGxlbmdlQWNoaWV2ZUFzc2lzdEluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIo0BCipDb25maWdEYXRhQWJ5\r\n            c3NsQ2hhbGxlbmdlQWNoaWV2ZUFzc2lzdEluZm8SCgoCSUQYAiABKAUSEgoK\r\n            VmVyc2lvblRhZxgDIAEoBRIMCgRJY29uGAQgASgJEhcKD1NjZW5lTmFtZVN0\r\n            cktleRgFIAEoCRIYChBBc3Npc3REZXNjU3RyS2V5GAYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAbysslChallengeAchieveAssistInfo), ConfigDataAbysslChallengeAchieveAssistInfo.Parser, new string[5] { "ID", "VersionTag", "Icon", "SceneNameStrKey", "AssistDescStrKey" }, null, null, null)
		}));
	}
}
