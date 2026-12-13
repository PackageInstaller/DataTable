using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaExtraScoreActivityInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaExtraScoreActivityInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci9Db25maWdEYXRhUGVha0FyZW5hRXh0cmFTY29yZUFjdGl2aXR5SW5mby5w\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8idgopQ29uZmlnRGF0YVBlYWtB\n            cmVuYUV4dHJhU2NvcmVBY3Rpdml0eUluZm8SCgoCSUQYAiABKAUSEAoITWlu\n            R3JhZGUYAyABKAUSEAoITWF4R3JhZGUYBCABKAUSGQoRRXh0cmFTY29yZVBl\n            cmNlbnQYBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaExtraScoreActivityInfo), ConfigDataPeakArenaExtraScoreActivityInfo.Parser, new string[4] { "ID", "MinGrade", "MaxGrade", "ExtraScorePercent" }, null, null, null)
		}));
	}
}
