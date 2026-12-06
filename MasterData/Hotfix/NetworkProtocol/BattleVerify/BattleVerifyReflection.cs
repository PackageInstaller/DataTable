using System;
using GF2.BattleRecorder;
using Google.Protobuf.Reflection;
using ProtoCsmsg;
using ProtoObject;

namespace BattleVerify;

public static class BattleVerifyReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BattleVerifyReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch9iYXR0bGVfc3luYy9iYXR0bGVfdmVyaWZ5LnByb3RvEg1iYXR0bGVfdmVy" + "aWZ5GhZiYXR0bGVfc3luYy9iYXNlLnByb3RvGhNvYmplY3QvYmF0dGxlLnBy" + "b3RvGhNtZXNzYWdlL3N0YWdlLnByb3RvGhZvYmplY3QvZGFya196b25lLnBy" + "b3RvGhtvYmplY3QvYmF0dGxlX2NvbW1hbmQucHJvdG8i8wIKEkJhdHRsZVJl" + "cGxheVJlc3VsdBInCgRkYXRhGAEgASgLMhkucHJvdG9fb2JqZWN0Lk5CQ1Jl" + "Y29yZGVyEksKDmNsYXNzX25hbWVfbWFwGAIgAygLMjMuYmF0dGxlX3Zlcmlm" + "eS5CYXR0bGVSZXBsYXlSZXN1bHQuQ2xhc3NOYW1lTWFwRW50cnkSOwoLbmJj" + "b3BSZXN1bHQYAyADKAsyJi5iYXR0bGVfdmVyaWZ5LkJhdHRsZVJlcGxheU5i" + "Y29wUmVzdWx0EjAKC3JvbGVTb3dJbmZvGAQgAygLMhsuYmF0dGxlX3Zlcmlm" + "eS5Sb2xlU2hvd0luZm8SMAoJb3RoZXJJbmZvGAUgAygLMh0uYmF0dGxlX3Zl" + "cmlmeS5SZXBsYXlJbmZvUGFpchIRCglpbmZvRm9yQUkYBiABKAkaMwoRQ2xh" + "c3NOYW1lTWFwRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgJOgI4" + "ASIwCg5SZXBsYXlJbmZvUGFpchIOCgZzb3VyY2UYASABKAkSDgoGcmVzdWx0" + "GAIgASgJIoEBChdCYXR0bGVSZXBsYXlOYmNvcFJlc3VsdBISCgpidm9wX2Nv" + "dW50GAEgASgFEgwKBGxvZ3MYAiABKAkSEAoIc25hcHNob3QYAyABKAwSMgoJ" + "a2V5ZnJhbWVzGAQgAygLMh8uYmF0dGxlX3N5bmNfbXNnLkJhdHRsZUtleWZy" + "YW1lIrECChVCYXR0bGVWZXJpZnlEZWJ1Z0RhdGESCwoDdWlkGAEgASgEEgwK" + "BGRhdGEYAiABKAwSDwoHdmVyc2lvbhgDIAEoCRIvCgxzdGFnZV9iYXR0bGUY" + "BCABKAsyGS5wcm90b19vYmplY3QuU3RhZ2VCYXR0bGUSMgoNc3RhZ2VQcm9n" + "cmVzcxgFIAEoCzIbLnByb3RvX29iamVjdC5TdGFnZVByb2dyZXNzEiYKBW90" + "aGVyGAYgASgLMhcucHJvdG9fY3Ntc2cuU3RhZ2VPdGhlchIjCgRpbmZvGAcg" + "ASgLMhUucHJvdG9fb2JqZWN0LlNMR0luZm8SIgoFdmFsaWQYCCABKAsyEy5w" + "cm90b19vYmplY3QuVmFsaWQSFgoOY2xpZW50X3ZlcnNpb24YCSABKAkiSAoM" + "Um9sZVNob3dJbmZvEgsKA3VpZBgBIAEoAxIKCgJpZBgCIAEoBRIMCgRuYW1l" + "GAMgASgJEhEKCXN0YWdlU2lkZRgEIAEoBUIYWhZleGlsaXVtL3Byb3RvL3By" + "b3RvX2J2YgZwcm90bzM="), new FileDescriptor[5]
		{
			HKFLIBNNIOL.AJBGJDMNCDO,
			ProtoObject.BattleReflection.Descriptor,
			ProtoCsmsg.StageReflection.Descriptor,
			ProtoObject.DarkZoneReflection.Descriptor,
			BattleCommandReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(BattleReplayResult), BattleReplayResult.Parser, new string[6] { "Data", "ClassNameMap", "NbcopResult", "RoleSowInfo", "OtherInfo", "InfoForAI" }, null, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(ReplayInfoPair), ReplayInfoPair.Parser, new string[2] { "Source", "Result" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(BattleReplayNbcopResult), BattleReplayNbcopResult.Parser, new string[4] { "BvopCount", "Logs", "Snapshot", "Keyframes" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(BattleVerifyDebugData), BattleVerifyDebugData.Parser, new string[9] { "Uid", "Data", "Version", "StageBattle", "StageProgress", "Other", "Info", "Valid", "ClientVersion" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(RoleShowInfo), RoleShowInfo.Parser, new string[4] { "Uid", "Id", "Name", "StageSide" }, null, null, null, null)
		}));
	}
}
