using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSwordCompetitionChapterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSwordCompetitionChapterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CitDb25maWdEYXRhU3dvcmRDb21wZXRpdGlvbkNoYXB0ZXJJbmZvLnByb3Rv\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\n            bxoTU3ViRGF0YURlZmluZS5wcm90byL2AQolQ29uZmlnRGF0YVN3b3JkQ29t\n            cGV0aXRpb25DaGFwdGVySW5mbxIKCgJJRBgCIAEoBRI9ChBVbmxvY2tDb25k\n            aXRpb25zGAMgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9u\n            SW5mbxIgChhTd29yZENvbXBldGl0aW9uUG9pbnRJZHMYBCADKAUSEAoISXNP\n            cGVuZWQYBSABKAgSEgoKTmV3Q2hhcHRlchgGIAEoCBISCgpBY3Rpdml0eUlE\n            GAcgASgFEhIKCkRlc2NTdHJLZXkYCCABKAkSEgoKTmFtZVN0cktleRgJIAEo\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSwordCompetitionChapterInfo), ConfigDataSwordCompetitionChapterInfo.Parser, new string[8] { "ID", "UnlockConditions", "SwordCompetitionPointIds", "IsOpened", "NewChapter", "ActivityID", "DescStrKey", "NameStrKey" }, null, null, null)
		}));
	}
}
