using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueChallengeCollectLimitOpenInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueChallengeCollectLimitOpenInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjNDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlQ29sbGVjdExpbWl0T3Blbklu\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIsIBCi1Db25maWdEYXRh\n            Q2xpcXVlQ2hhbGxlbmdlQ29sbGVjdExpbWl0T3BlbkluZm8SCgoCSUQYAiAB\n            KAUSEwoLUGxheWVyTGV2ZWwYAyABKAUSRQoMQ2hhbGxlbmdlSWRzGAQgAygO\n            Mi8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2xpcXVlQ2hhbGxlbmdlQ2xpcXVl\n            VHlwZRIRCglPcGVuSG91cnMYBSABKAUSFgoOU2hvd0NvbGxlY3ROdW0YBiAB\n            KAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueChallengeCollectLimitOpenInfo), ConfigDataCliqueChallengeCollectLimitOpenInfo.Parser, new string[5] { "ID", "PlayerLevel", "ChallengeIds", "OpenHours", "ShowCollectNum" }, null, null, null)
		}));
	}
}
