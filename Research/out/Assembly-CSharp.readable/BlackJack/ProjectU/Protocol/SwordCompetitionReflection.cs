using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class SwordCompetitionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SwordCompetitionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChZTd29yZENvbXBldGl0aW9uLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUu\r\n            UHJvdG9jb2waEkNvbW1vbkRlZmluZS5wcm90byI1CiBTd29yZENvbXBldGl0\r\n            aW9uU2VsZWN0Q2hhcHRlclJlcRIRCglDaGFwdGVySWQYASABKAUiRQogU3dv\r\n            cmRDb21wZXRpdGlvblNlbGVjdENoYXB0ZXJBY2sSDgoGUmVzdWx0GAEgASgF\r\n            EhEKCUNoYXB0ZXJJZBgCIAEoBSIwCh1Td29yZENvbXBldGl0aW9uUG9pbnRT\r\n            dGFydFJlcRIPCgdQb2ludElkGAEgASgFIsIBCh1Td29yZENvbXBldGl0aW9u\r\n            UG9pbnRTdGFydEFjaxIOCgZSZXN1bHQYASABKAUSDwoHUG9pbnRJZBgCIAEo\r\n            BRJCCglCZWdpbkluZm8YAyABKAsyLy5CbGFja0phY2suUHJvamVjdFUuUHJv\r\n            dG9jb2wuUHJvQmF0dGxlQmVnaW5JbmZvEjwKB1Jld2FyZHMYBCADKAsyKy5C\r\n            bGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8ivQEK\r\n            HlN3b3JkQ29tcGV0aXRpb25Qb2ludEZpbmlzaFJlcRIPCgdQb2ludElkGAEg\r\n            ASgFEjwKBlJlY29yZBgCIAEoCzIsLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbC5Qcm9CYXR0bGVSZWNvcmQSTAoOU3RhdGlzdGljc0luZm8YAyABKAsy\r\n            NC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmF0dGxlU3RhdGlz\r\n            dGljc0luZm8ipgEKHlN3b3JkQ29tcGV0aXRpb25Qb2ludEZpbmlzaEFjaxIO\r\n            CgZSZXN1bHQYASABKAUSDwoHUG9pbnRJZBgCIAEoBRINCgVJc1dpbhgDIAEo\r\n            CBI8CgdSZXdhcmRzGAQgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sLlByb0JhZ0l0ZW1JbmZvEhYKDkFjaGlldmVtZW50SWRzGAUgAygFYgZw\r\n            cm90bzM="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(SwordCompetitionSelectChapterReq), SwordCompetitionSelectChapterReq.Parser, new string[1] { "ChapterId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SwordCompetitionSelectChapterAck), SwordCompetitionSelectChapterAck.Parser, new string[2] { "Result", "ChapterId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SwordCompetitionPointStartReq), SwordCompetitionPointStartReq.Parser, new string[1] { "PointId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SwordCompetitionPointStartAck), SwordCompetitionPointStartAck.Parser, new string[4] { "Result", "PointId", "BeginInfo", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SwordCompetitionPointFinishReq), SwordCompetitionPointFinishReq.Parser, new string[3] { "PointId", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SwordCompetitionPointFinishAck), SwordCompetitionPointFinishAck.Parser, new string[5] { "Result", "PointId", "IsWin", "Rewards", "AchievementIds" }, null, null, null)
		}));
	}
}
