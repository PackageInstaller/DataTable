using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class AbyssReappearReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AbyssReappearReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChNBYnlzc1JlYXBwZWFyLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJv\r\n            dG9jb2waEkNvbW1vbkRlZmluZS5wcm90byIuChtBYnlzc1JlYXBwZWFyQmF0\r\n            dGxlU3RhcnRSZXESDwoHTGV2ZWxJZBgBIAEoBSKCAQobQWJ5c3NSZWFwcGVh\r\n            ckJhdHRsZVN0YXJ0QWNrEg4KBlJlc3VsdBgBIAEoBRIPCgdMZXZlbElkGAIg\r\n            ASgFEkIKCUJlZ2luSW5mbxgDIAEoCzIvLkJsYWNrSmFjay5Qcm9qZWN0VS5Q\r\n            cm90b2NvbC5Qcm9CYXR0bGVCZWdpbkluZm8iuwEKHEFieXNzUmVhcHBlYXJC\r\n            YXR0bGVGaW5pc2hSZXESDwoHTGV2ZWxJZBgBIAEoBRI8CgZSZWNvcmQYAiAB\r\n            KAsyLC5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmF0dGxlUmVj\r\n            b3JkEkwKDlN0YXRpc3RpY3NJbmZvGAMgASgLMjQuQmxhY2tKYWNrLlByb2pl\r\n            Y3RVLlByb3RvY29sLlByb0JhdHRsZVN0YXRpc3RpY3NJbmZvIj8KHEFieXNz\r\n            UmVhcHBlYXJCYXR0bGVGaW5pc2hBY2sSDgoGUmVzdWx0GAEgASgFEg8KB0xl\r\n            dmVsSWQYAiABKAUiUQojQWJ5c3NSZWFwcGVhclJlY2VpdmVEYW1hZ2VSZXdh\r\n            cmRSZXESDwoHTGV2ZWxJZBgBIAEoBRIZChFUYXJnZXRSZXdhcmRJbmRleBgC\r\n            IAEoBSKfAQojQWJ5c3NSZWFwcGVhclJlY2VpdmVEYW1hZ2VSZXdhcmRBY2sS\r\n            DgoGUmVzdWx0GAEgASgFEg8KB0xldmVsSWQYAiABKAUSGQoRVGFyZ2V0UmV3\r\n            YXJkSW5kZXgYAyABKAUSPAoHUmV3YXJkcxgEIAMoCzIrLkJsYWNrSmFjay5Q\r\n            cm9qZWN0VS5Qcm90b2NvbC5Qcm9CYWdJdGVtSW5mbyJOCitBYnlzc1JlYXBw\r\n            ZWFyUXVlcnlUb3BEYW1hZ2VDb21wbGV0ZWRJbmZvUmVxEg4KBlVzZXJJZBgB\r\n            IAEoCRIPCgdMZXZlbElkGAIgASgFIrsBCitBYnlzc1JlYXBwZWFyUXVlcnlU\r\n            b3BEYW1hZ2VDb21wbGV0ZWRJbmZvQWNrEg4KBlJlc3VsdBgBIAEoBRIOCgZV\r\n            c2VySWQYAiABKAkSDwoHTGV2ZWxJZBgDIAEoBRJbChJMZXZlbENvbXBsZXRl\r\n            ZEluZm8YBCABKAsyPy5CbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2wuUHJv\r\n            QWJ5c3NSZWFwcGVhckxldmVsQ29tcGxldGVkSW5mb2IGcHJvdG8z"), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(AbyssReappearBattleStartReq), AbyssReappearBattleStartReq.Parser, new string[1] { "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AbyssReappearBattleStartAck), AbyssReappearBattleStartAck.Parser, new string[3] { "Result", "LevelId", "BeginInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AbyssReappearBattleFinishReq), AbyssReappearBattleFinishReq.Parser, new string[3] { "LevelId", "Record", "StatisticsInfo" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AbyssReappearBattleFinishAck), AbyssReappearBattleFinishAck.Parser, new string[2] { "Result", "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AbyssReappearReceiveDamageRewardReq), AbyssReappearReceiveDamageRewardReq.Parser, new string[2] { "LevelId", "TargetRewardIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AbyssReappearReceiveDamageRewardAck), AbyssReappearReceiveDamageRewardAck.Parser, new string[4] { "Result", "LevelId", "TargetRewardIndex", "Rewards" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AbyssReappearQueryTopDamageCompletedInfoReq), AbyssReappearQueryTopDamageCompletedInfoReq.Parser, new string[2] { "UserId", "LevelId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(AbyssReappearQueryTopDamageCompletedInfoAck), AbyssReappearQueryTopDamageCompletedInfoAck.Parser, new string[4] { "Result", "UserId", "LevelId", "LevelCompletedInfo" }, null, null, null)
		}));
	}
}
