using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class TianDiZhanJiReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TianDiZhanJiReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChJUaWFuRGlaaGFuSmkucHJvdG8SG0JsYWNrSmFjay5Qcm9qZWN0VS5Qcm90\r\n            b2NvbBoSQ29tbW9uRGVmaW5lLnByb3RvIl0KGlRpYW5EaVpoYW5KaUJhdHRs\r\n            ZVN0YXJ0UmVxEg8KB0xldmVsSWQYASABKAUSGAoQQmF0dGxlU2NlbmVMZXZl\r\n            bBgCIAEoBRIUCgxQaWNrQWZmaXhJZHMYAyADKAUisQEKGlRpYW5EaVpoYW5K\r\n            aUJhdHRsZVN0YXJ0QWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdMZXZlbElkGAIg\r\n            ASgFEhgKEEJhdHRsZVNjZW5lTGV2ZWwYAyABKAUSFAoMUGlja0FmZml4SWRz\r\n            GAQgAygFEkIKCUJlZ2luSW5mbxgFIAEoCzIvLkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9CYXR0bGVCZWdpbkluZm8iugEKG1RpYW5EaVpoYW5K\r\n            aUJhdHRsZUZpbmlzaFJlcRIPCgdMZXZlbElkGAEgASgFEjwKBlJlY29yZBgC\r\n            IAEoCzIsLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9CYXR0bGVS\r\n            ZWNvcmQSTAoOU3RhdGlzdGljc0luZm8YAyABKAsyNC5CbGFja0phY2suUHJv\r\n            amVjdFUuUHJvdG9jb2wuUHJvQmF0dGxlU3RhdGlzdGljc0luZm8iqwMKG1Rp\r\n            YW5EaVpoYW5KaUJhdHRsZUZpbmlzaEFjaxIOCgZSZXN1bHQYASABKAUSDwoH\r\n            TGV2ZWxJZBgCIAEoBRJRCglMZXZlbEluZm8YAyABKAsyPi5CbGFja0phY2su\r\n            UHJvamVjdFUuUHJvdG9jb2wuUHJvVGlhbkRpWmhhbkppQ2hhbGxlbmdlTGV2\r\n            ZWxJbmZvEkYKEUNsZWFyTGV2ZWxSZXdhcmRzGAQgAygLMisuQmxhY2tKYWNr\r\n            LlByb2plY3RVLlByb3RvY29sLlByb0JhZ0l0ZW1JbmZvEkcKEkFjaGlldmVt\r\n            ZW50UmV3YXJkcxgFIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2Nv\r\n            bC5Qcm9CYWdJdGVtSW5mbxJECg9UcmVhc3VyZVJld2FyZHMYBiADKAsyKy5C\r\n            bGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm8SQQoM\r\n            U2NvcmVSZXdhcmRzGAcgAygLMisuQmxhY2tKYWNrLlByb2plY3RVLlByb3Rv\r\n            Y29sLlByb0JhZ0l0ZW1JbmZvIi0KGlRpYW5EaVpoYW5KaUJhdHRsZVN3ZWVw\r\n            UmVxEg8KB0xldmVsSWQYASABKAUiewoaVGlhbkRpWmhhbkppQmF0dGxlU3dl\r\n            ZXBBY2sSDgoGUmVzdWx0GAEgASgFEg8KB0xldmVsSWQYAiABKAUSPAoHUmV3\r\n            YXJkcxgDIAMoCzIrLkJsYWNrSmFjay5Qcm9qZWN0VS5Qcm90b2NvbC5Qcm9C\r\n            YWdJdGVtSW5mb2IGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(TianDiZhanJiBattleStartReq), TianDiZhanJiBattleStartReq.Parser, new string[3] { "LevelId", "BattleSceneLevel", "PickAffixIds" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TianDiZhanJiBattleStartAck), TianDiZhanJiBattleStartAck.Parser, new string[5] { "Result", "LevelId", "BattleSceneLevel", "PickAffixIds", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TianDiZhanJiBattleFinishReq), TianDiZhanJiBattleFinishReq.Parser, new string[3] { "LevelId", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TianDiZhanJiBattleFinishAck), TianDiZhanJiBattleFinishAck.Parser, new string[7] { "Result", "LevelId", "LevelInfo", "ClearLevelRewards", "AchievementRewards", "TreasureRewards", "ScoreRewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TianDiZhanJiBattleSweepReq), TianDiZhanJiBattleSweepReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(TianDiZhanJiBattleSweepAck), TianDiZhanJiBattleSweepAck.Parser, new string[3] { "Result", "LevelId", "Rewards" }, null, null, null)
		}));
	}
}
