using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFastMatchingArenaReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFastMatchingArenaReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiFDb25maWdEYXRhRmFzdE1hdGNoaW5nQXJlbmEucHJvdG8SFEJsYWNrSmFj\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\n            RGVmaW5lLnByb3RvIsYBChtDb25maWdEYXRhRmFzdE1hdGNoaW5nQXJlbmES\n            CgoCSUQYAiABKAUSHQoVRmFzdE1hdGNoaW5nU3RhcnRUaW1lGAMgASgJEh4K\n            FkZhc3RNYXRjaGluZ0ZpbmlzaFRpbWUYBCABKAkSXAohRmFzdE1hdGNoaW5n\n            V2FpdGluZ1RpbWVBZGp1c3RtZW50GAUgAygLMjEuQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEuRmFzdE1hdGNoaW5nV2FpdGluZ1RpbWVJbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFastMatchingArena), ConfigDataFastMatchingArena.Parser, new string[4] { "ID", "FastMatchingStartTime", "FastMatchingFinishTime", "FastMatchingWaitingTimeAdjustment" }, null, null, null)
		}));
	}
}
