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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhQWNjdW11bGF0ZVNlbGVjdENhcmRQaGFzZUluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIrYBCidDb25maWdEYXRhQWNjdW11\n            bGF0ZVNlbGVjdENhcmRQaGFzZUluZm8SCgoCSUQYAiABKAUSEwoLTmV4dFBo\n            YXNlSWQYAyABKAUSFwoPTWlsZXN0b25lSWRMaXN0GAQgAygFEhMKC1BoYXNl\n            UmV3YXJkGAUgASgFEhAKCER1cmF0aW9uGAYgASgFEhYKDkJHSW1hZ2VSZXNQ\n            YXRoGAcgASgJEhIKCkRlc2NTdHJLZXkYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAccumulateSelectCardPhaseInfo), ConfigDataAccumulateSelectCardPhaseInfo.Parser, new string[7] { "ID", "NextPhaseId", "MilestoneIdList", "PhaseReward", "Duration", "BGImageResPath", "DescStrKey" }, null, null, null)
		}));
	}
}
