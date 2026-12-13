using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class CrosswordReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CrosswordReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Cg9Dcm9zc3dvcmQucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bBoSQ29tbW9uRGVmaW5lLnByb3RvIjwKHkNyb3Nzd29yZFNlbnRlbmNlR2Ft\r\n            ZUZpbmlzaFJlcRIaChJDcm9zc3dvcmRBbnN3ZXJJZHMYASADKAUiTAoeQ3Jv\r\n            c3N3b3JkU2VudGVuY2VHYW1lRmluaXNoQWNrEg4KBlJlc3VsdBgBIAEoBRIa\r\n            ChJDcm9zc3dvcmRBbnN3ZXJJZHMYAiADKAUiKgoXQ3Jvc3N3b3JkQmF0dGxl\r\n            U3RhcnRSZXESDwoHTGV2ZWxJZBgBIAEoBSKEAQoXQ3Jvc3N3b3JkQmF0dGxl\r\n            U3RhcnRBY2sSDgoGUmVzdWx0GAEgASgFEg8KB0xldmVsSWQYAiABKAUSSAoP\r\n            QmF0dGxlQmVnaW5JbmZvGAMgASgLMi8uQmxhY2tKYWNrLlByb2plY3RVLlBy\r\n            b3RvY29sLlByb0JhdHRsZUJlZ2luSW5mbyK3AQoYQ3Jvc3N3b3JkQmF0dGxl\r\n            RmluaXNoUmVxEg8KB0xldmVsSWQYASABKAUSPAoGUmVjb3JkGAIgASgLMiwu\r\n            QmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0JhdHRsZVJlY29yZBJM\r\n            Cg5TdGF0aXN0aWNzSW5mbxgDIAEoCzI0LkJsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbC5Qcm9CYXR0bGVTdGF0aXN0aWNzSW5mbyKgAQoYQ3Jvc3N3b3Jk\r\n            QmF0dGxlRmluaXNoQWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdMZXZlbElkGAIg\r\n            ASgFEg0KBUlzV2luGAMgASgIEhYKDkFjaGlldmVtZW50SWRzGAQgAygFEjwK\r\n            B1Jld2FyZHMYBSADKAsyKy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wu\r\n            UHJvQmFnSXRlbUluZm9iBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(CrosswordSentenceGameFinishReq), CrosswordSentenceGameFinishReq.Parser, new string[1] { "CrosswordAnswerIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CrosswordSentenceGameFinishAck), CrosswordSentenceGameFinishAck.Parser, new string[2] { "Result", "CrosswordAnswerIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CrosswordBattleStartReq), CrosswordBattleStartReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CrosswordBattleStartAck), CrosswordBattleStartAck.Parser, new string[3] { "Result", "LevelId", "BattleBeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CrosswordBattleFinishReq), CrosswordBattleFinishReq.Parser, new string[3] { "LevelId", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CrosswordBattleFinishAck), CrosswordBattleFinishAck.Parser, new string[5] { "Result", "LevelId", "IsWin", "AchievementIds", "Rewards" }, null, null, null)
		}));
	}
}
