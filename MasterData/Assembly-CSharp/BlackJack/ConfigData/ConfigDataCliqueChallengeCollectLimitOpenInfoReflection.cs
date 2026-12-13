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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjNDb25maWdEYXRhQ2xpcXVlQ2hhbGxlbmdlQ29sbGVjdExpbWl0T3Blbklu\r\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\r\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIsIBCi1Db25maWdEYXRh\r\n            Q2xpcXVlQ2hhbGxlbmdlQ29sbGVjdExpbWl0T3BlbkluZm8SCgoCSUQYAiAB\r\n            KAUSEwoLUGxheWVyTGV2ZWwYAyABKAUSRQoMQ2hhbGxlbmdlSWRzGAQgAygO\r\n            Mi8uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2xpcXVlQ2hhbGxlbmdlQ2xpcXVl\r\n            VHlwZRIRCglPcGVuSG91cnMYBSABKAUSFgoOU2hvd0NvbGxlY3ROdW0YBiAB\r\n            KAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueChallengeCollectLimitOpenInfo), ConfigDataCliqueChallengeCollectLimitOpenInfo.Parser, new string[5] { "ID", "PlayerLevel", "ChallengeIds", "OpenHours", "ShowCollectNum" }, null, null, null)
		}));
	}
}
