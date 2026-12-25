using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAccumulateSelectCardPhaseInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAccumulateSelectCardPhaseInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhQWNjdW11bGF0ZVNlbGVjdENhcmRQaGFzZUluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIrYBCidDb25maWdEYXRhQWNjdW11\r\n            bGF0ZVNlbGVjdENhcmRQaGFzZUluZm8SCgoCSUQYAiABKAUSEwoLTmV4dFBo\r\n            YXNlSWQYAyABKAUSFwoPTWlsZXN0b25lSWRMaXN0GAQgAygFEhMKC1BoYXNl\r\n            UmV3YXJkGAUgASgFEhAKCER1cmF0aW9uGAYgASgFEhYKDkJHSW1hZ2VSZXNQ\r\n            YXRoGAcgASgJEhIKCkRlc2NTdHJLZXkYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAccumulateSelectCardPhaseInfo), ConfigDataAccumulateSelectCardPhaseInfo.Parser, new string[7] { "ID", "NextPhaseId", "MilestoneIdList", "PhaseReward", "Duration", "BGImageResPath", "DescStrKey" }, null, null, null)
		}));
	}
}
