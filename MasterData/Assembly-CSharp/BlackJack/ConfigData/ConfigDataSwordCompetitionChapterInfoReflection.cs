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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhU3dvcmRDb21wZXRpdGlvbkNoYXB0ZXJJbmZvLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byL2AQolQ29uZmlnRGF0YVN3b3JkQ29t\r\n            cGV0aXRpb25DaGFwdGVySW5mbxIKCgJJRBgCIAEoBRI9ChBVbmxvY2tDb25k\r\n            aXRpb25zGAMgAygLMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9u\r\n            SW5mbxIgChhTd29yZENvbXBldGl0aW9uUG9pbnRJZHMYBCADKAUSEAoISXNP\r\n            cGVuZWQYBSABKAgSEgoKTmV3Q2hhcHRlchgGIAEoCBISCgpBY3Rpdml0eUlE\r\n            GAcgASgFEhIKCkRlc2NTdHJLZXkYCCABKAkSEgoKTmFtZVN0cktleRgJIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSwordCompetitionChapterInfo), ConfigDataSwordCompetitionChapterInfo.Parser, new string[8] { "ID", "UnlockConditions", "SwordCompetitionPointIds", "IsOpened", "NewChapter", "ActivityID", "DescStrKey", "NameStrKey" }, null, null, null)
		}));
	}
}
