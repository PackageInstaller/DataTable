using System;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public static class CombatReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CombatReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Chdwcm90by9iYXNlL0NvbWJhdC5wcm90bxIFbXNnX3YaF3Byb3RvL2Jhc2Uv" + "QlByb3RvLnByb3RvInUKDUNvbWJhdENtZE1vdmUSHAoEZGVzdBgBIAMoCzIO" + "Lm1zZ192LlZlY3RvcjMSDQoFc3BlZWQYAiABKAISFwoPd2l0aF9ydW5fYWN0" + "aW9uGAMgASgIEg4KBnNtb290aBgEIAEoBRIOCgZtYW51YWwYBSABKAgiZQoO" + "Q29tYmF0Q21kU2hpZnQSHAoEZGVzdBgBIAMoCzIOLm1zZ192LlZlY3RvcjMS" + "DQoFc3BlZWQYAiABKAISDgoGc21vb3RoGAMgASgFEhYKDmJpbmRfc3RhdGVf" + "bnVtGAQgASgFIlQKDUNvbWJhdENtZFR1cm4SGwoDZGlyGAEgASgLMg4ubXNn" + "X3YuVmVjdG9yMxIOCgZzbW9vdGgYAiABKAUSFgoOYmluZF9zdGF0ZV9udW0Y" + "AyABKAUicQoPQ29tYmF0Q21kQXR0YWNrEhcKD3NraWxsX2FjdGlvbl9pZBgB" + "IAEoBRIOCgZ0YXJnZXQYAiABKA0SFAoMaGl0X2JveF9wYXRoGAMgASgJEh8K" + "B3JlZl9kaXIYBCABKAsyDi5tc2dfdi5WZWN0b3IzIjYKD0NvbWJhdENtZFN3" + "aXRjaBIPCgd0ZWFtX2lkGAEgASgFEhIKCnRlYW1faW5kZXgYAiABKAUiIwoQ" + "Q29tYmF0Q21kUmVzcGF3bhIPCgd0ZWFtX2lkGAEgASgFIuICCgxDb21iYXRB" + "Y3Rpb24SFQoNcmVtb3RlX3NlcmlhbBgBIAEoDRIUCgxmcmFtZV9udW1iZXIY" + "AiABKA0SJgoIY21kX3R5cGUYAyABKA4yFC5tc2dfdi5Db21iYXRDbWRUeXBl" + "EiQKBG1vdmUYBCABKAsyFC5tc2dfdi5Db21iYXRDbWRNb3ZlSAASJgoFc2hp" + "ZnQYBSABKAsyFS5tc2dfdi5Db21iYXRDbWRTaGlmdEgAEiQKBHR1cm4YBiAB" + "KAsyFC5tc2dfdi5Db21iYXRDbWRUdXJuSAASKAoGYXR0YWNrGAcgASgLMhYu" + "bXNnX3YuQ29tYmF0Q21kQXR0YWNrSAASKAoGc3dpdGNoGAggASgLMhYubXNn" + "X3YuQ29tYmF0Q21kU3dpdGNoSAASKgoHcmVzcGF3bhgJIAEoCzIXLm1zZ192" + "LkNvbWJhdENtZFJlc3Bhd25IAEIJCgdjb250ZW50IjMKDENvbWJhdFBsYXll" + "chIPCgd1c2VyX2lkGAIgASgFEhIKCnBsYXllckRhdGEYBCABKAwiXgoJRnJh" + "bWVJbmZvEhAKCGZyYW1lX2lkGAEgASgNEhIKCmZyYW1lX3RpbWUYAiABKAMS" + "KwoOY29tYmF0X2FjdGlvbnMYAyADKAsyEy5tc2dfdi5Db21iYXRBY3Rpb24i" + "LgoKRnJhbWVDaHVuaxIgCgZjaHVua3MYASADKAsyEC5tc2dfdi5GcmFtZUlu" + "Zm8iYgoRQkFUVExFX0NTX0FjdGlvbnMSDwoHZ2FtZV9pZBgBIAEoAxIPCgdz" + "dGVwX2lkGAIgASgDEisKDmNvbWJhdF9hY3Rpb25zGAMgAygLMhMubXNnX3Yu" + "Q29tYmF0QWN0aW9uImEKD0NPTUJBVF9TQ19Mb2dpbhITCgtyYW5kb21fc2Vl" + "ZBgBIAEoBRITCgtzZXJpYWxfYmFzZRgCIAEoDRITCgtzZXJ2ZXJfdGltZRgD" + "IAEoAxIPCgdib3NzX2hwGAQgASgFIicKFkNPTUJBVF9DU19SZWFkeVRvU3Rh" + "cnQSDQoFc3RhcnQYASABKAgicQoTQ09NQkFUX1NDX1N5bmNTdGFydBINCgVz" + "dGFydBgBIAEoCBISCgpmcmFtZV90aW1lGAIgASgDEgwKBHNhbHQYAyABKAkS" + "EwoLY291bnRfc3RhcnQYBCABKAUSFAoMcmV2aXZlX2NvdW50GAUgASgFIj0K" + "FUNPTUJBVF9TQ19QYWNrZWRGcmFtZRIkCgpmcmFtZV9pbmZvGAEgASgLMhAu" + "bXNnX3YuRnJhbWVJbmZvKnEKDUNvbWJhdENtZFR5cGUSCAoEVk9JRBAAEggK" + "BE1PVkUQARIJCgVTSElGVBACEggKBFRVUk4QAxIICgRTVE9QEAQSCgoGQVRU" + "QUNLEAUSCAoERkFJTBAGEgoKBlNXSVRDSBAHEgsKB1JFU1BBV04QCEISqgIP" + "QlByb3RvLlYuQ29tYmF0YgZwcm90bzM="), new FileDescriptor[1] { BProtoReflection.Descriptor }, new GeneratedClrTypeInfo(new Type[1] { typeof(CombatCmdType) }, new GeneratedClrTypeInfo[15]
		{
			new GeneratedClrTypeInfo(typeof(CombatCmdMove), CombatCmdMove.Parser, new string[5] { "Dest", "Speed", "WithRunAction", "Smooth", "Manual" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CombatCmdShift), CombatCmdShift.Parser, new string[4] { "Dest", "Speed", "Smooth", "BindStateNum" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CombatCmdTurn), CombatCmdTurn.Parser, new string[3] { "Dir", "Smooth", "BindStateNum" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CombatCmdAttack), CombatCmdAttack.Parser, new string[4] { "SkillActionId", "Target", "HitBoxPath", "RefDir" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CombatCmdSwitch), CombatCmdSwitch.Parser, new string[2] { "TeamId", "TeamIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CombatCmdRespawn), CombatCmdRespawn.Parser, new string[1] { "TeamId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CombatAction), CombatAction.Parser, new string[9] { "RemoteSerial", "FrameNumber", "CmdType", "Move", "Shift", "Turn", "Attack", "Switch", "Respawn" }, new string[1] { "Content" }, null, null),
			new GeneratedClrTypeInfo(typeof(CombatPlayer), CombatPlayer.Parser, new string[2] { "UserId", "PlayerData" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FrameInfo), FrameInfo.Parser, new string[3] { "FrameId", "FrameTime", "CombatActions" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(FrameChunk), FrameChunk.Parser, new string[1] { "Chunks" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BATTLE_CS_Actions), BATTLE_CS_Actions.Parser, new string[3] { "GameId", "StepId", "CombatActions" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(COMBAT_SC_Login), COMBAT_SC_Login.Parser, new string[4] { "RandomSeed", "SerialBase", "ServerTime", "BossHp" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(COMBAT_CS_ReadyToStart), COMBAT_CS_ReadyToStart.Parser, new string[1] { "Start" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(COMBAT_SC_SyncStart), COMBAT_SC_SyncStart.Parser, new string[5] { "Start", "FrameTime", "Salt", "CountStart", "ReviveCount" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(COMBAT_SC_PackedFrame), COMBAT_SC_PackedFrame.Parser, new string[1] { "FrameInfo" }, null, null, null)
		}));
	}
}
