using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class FaBaoChallengeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FaBaoChallengeReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChRGYUJhb0NoYWxsZW5nZS5wcm90bxIbQmxhY2tKYWNrLlByb2plY3RVLlBy\r\n            b3RvY29sGhJDb21tb25EZWZpbmUucHJvdG8iTAocRmFCYW9DaGFsbGVuZ2VC\r\n            YXR0bGVTdGFydFJlcRIXCg9MZXZlbERpZmZpY3VsdHkYASABKAUSEwoLTGV2\r\n            ZWxOdW1iZXIYAiABKAUipgEKHEZhQmFvQ2hhbGxlbmdlQmF0dGxlU3RhcnRB\r\n            Y2sSDgoGUmVzdWx0GAEgASgFEhcKD0xldmVsRGlmZmljdWx0eRgCIAEoBRIT\r\n            CgtMZXZlbE51bWJlchgDIAEoBRJICg9CYXR0bGVCZWdpbkluZm8YBCABKAsy\r\n            Ly5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmF0dGxlQmVnaW5J\r\n            bmZvIt8BCh1GYUJhb0NoYWxsZW5nZUJhdHRsZUZpbmlzaFJlcRIXCg9MZXZl\r\n            bERpZmZpY3VsdHkYASABKAUSEwoLTGV2ZWxOdW1iZXIYAiABKAUSQgoMQmF0\r\n            dGxlUmVwb3J0GAMgASgLMiwuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29s\r\n            LlByb0JhdHRsZVJlY29yZBJMCg5TdGF0aXN0aWNzSW5mbxgEIAEoCzI0LkJs\r\n            YWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVTdGF0aXN0aWNz\r\n            SW5mbyKEAQodRmFCYW9DaGFsbGVuZ2VCYXR0bGVGaW5pc2hBY2sSDgoGUmVz\r\n            dWx0GAEgASgFEhcKD0xldmVsRGlmZmljdWx0eRgCIAEoBRITCgtMZXZlbE51\r\n            bWJlchgDIAEoBRINCgVJc1dpbhgEIAEoCBIWCg5BY2hpZXZlbWVudElkcxgF\r\n            IAMoBWIGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[4]
		{
			new GeneratedClrTypeInfo(typeof(FaBaoChallengeBattleStartReq), FaBaoChallengeBattleStartReq.Parser, new string[2] { "LevelDifficulty", "LevelNumber" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoChallengeBattleStartAck), FaBaoChallengeBattleStartAck.Parser, new string[4] { "Result", "LevelDifficulty", "LevelNumber", "BattleBeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoChallengeBattleFinishReq), FaBaoChallengeBattleFinishReq.Parser, new string[4] { "LevelDifficulty", "LevelNumber", "BattleReport", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FaBaoChallengeBattleFinishAck), FaBaoChallengeBattleFinishAck.Parser, new string[5] { "Result", "LevelDifficulty", "LevelNumber", "IsWin", "AchievementIds" }, null, null, null)
		}));
	}
}
