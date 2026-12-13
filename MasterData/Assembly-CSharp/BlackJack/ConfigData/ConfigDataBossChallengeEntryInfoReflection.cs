using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBossChallengeEntryInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBossChallengeEntryInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiZDb25maWdEYXRhQm9zc0NoYWxsZW5nZUVudHJ5SW5mby5wcm90bxIUQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\n            YkRhdGFEZWZpbmUucHJvdG8iwwIKIENvbmZpZ0RhdGFCb3NzQ2hhbGxlbmdl\n            RW50cnlJbmZvEgoKAklEGAIgASgFEgwKBERlc2MYAyABKAkSPQoITW9kZVR5\n            cGUYBCABKA4yKy5CbGFja0phY2suQ29uZmlnRGF0YS5Cb3NzQ2hhbGxlbmdl\n            TW9kZVR5cGUSFAoMU3RhcnRUaW1lU3RyGAUgASgJEhIKCkVuZFRpbWVTdHIY\n            BiABKAkSMQoCVUkYByABKA4yJS5CbGFja0phY2suQ29uZmlnRGF0YS5Cb3Nz\n            Q2hhbGxlbmdlVUkSRAoSRXF1aXBTZXBhcmF0b3JUeXBlGAggASgOMiguQmxh\n            Y2tKYWNrLkNvbmZpZ0RhdGEuRXF1aXBTZXBhcmF0b3JUeXBlEg8KB1N0b3Jl\n            SUQYCSABKAUSEgoKTmFtZVN0cktleRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBossChallengeEntryInfo), ConfigDataBossChallengeEntryInfo.Parser, new string[9] { "ID", "Desc", "ModeType", "StartTimeStr", "EndTimeStr", "UI", "EquipSeparatorType", "StoreID", "NameStrKey" }, null, null, null)
		}));
	}
}
