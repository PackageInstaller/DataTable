using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class BattleReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg9kYi9iYXR0bGUucHJvdG8SCHByb3RvX2RiIp4BCglVc2VyTWF0Y2gSOgoY" + "dXNlcl9tYXRjaF9zY29yZV9yZWNvZGVzGAEgAygLMhgucHJvdG9fZGIuTWF0" + "Y2hTY29yZUluZm8SOwoPdXNlcl9tb2RlX2luZm9zGAMgAygLMiIucHJvdG9f" + "ZGIuVXNlck1vZGVTZXR0bGVtZW50UmVjb2RlEhgKEHVzZXJfcG93ZXJfbGV2" + "ZWwYBCABKAUiQAoOTWF0Y2hTY29yZUluZm8SGwoTbWF0Y2hfc2NvcmVfcnVs" + "ZV9pZBgBIAEoBRIRCgljdXJfc2NvcmUYAiABKAUiuQEKGFVzZXJNb2RlU2V0" + "dGxlbWVudFJlY29kZRIVCg1sb2JieV9tb2RlX2lkGAEgASgFEhYKDndpbm5p" + "bmdfc3RyZWFrGAIgASgFEhUKDWxvc2luZ19zdHJlYWsYAyABKAUSEgoKcGFz" + "c19ndWlkZRgEIAEoCBIXCg9leHBlcmllbmNlc19udW0YBSABKAUSFQoNd2lu" + "bmluZ19jb3VudBgGIAEoBRITCgt0b3RhbF9jb3VudBgJIAEoBUITWhFweC9w" + "cm90by9wcm90b19kYmIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(UserMatch), UserMatch.Parser, new string[3] { "UserMatchScoreRecodes", "UserModeInfos", "UserPowerLevel" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(MatchScoreInfo), MatchScoreInfo.Parser, new string[2] { "MatchScoreRuleId", "CurScore" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(UserModeSettlementRecode), UserModeSettlementRecode.Parser, new string[7] { "LobbyModeId", "WinningStreak", "LosingStreak", "PassGuide", "ExperiencesNum", "WinningCount", "TotalCount" }, null, null, null)
		}));
	}
}
