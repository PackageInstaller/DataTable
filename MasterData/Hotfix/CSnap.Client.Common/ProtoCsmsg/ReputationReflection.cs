using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class ReputationReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ReputationReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChhtZXNzYWdlL3JlcHV0YXRpb24ucHJvdG8SC3Byb3RvX2NzbXNnGhdvYmpl" + "Y3QvcmVwdXRhdGlvbi5wcm90byLwAQoXU0NfTm90aWZ5VXNlclJlcHV0YXRp" + "b24SGAoQcmVwdXRhdGlvbl9zY29yZRgBIAEoBRIdChVnYWluZWRfcmVwdXRh" + "dGlvbl9pZHMYAiADKAUSXgoVcHVuaXNoMkV4cGlyYXRpb25UaW1lGAMgAygL" + "Mj8ucHJvdG9fY3Ntc2cuU0NfTm90aWZ5VXNlclJlcHV0YXRpb24uUHVuaXNo" + "MkV4cGlyYXRpb25UaW1lRW50cnkaPAoaUHVuaXNoMkV4cGlyYXRpb25UaW1l" + "RW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4ASJEChpDU19R" + "dWVyeVJlcHV0YXRpb25CZWhhdmlvchITCgtzdGFydF9pbmRleBgBIAEoBRIR" + "CgllbmRfaW5kZXgYAiABKAUinQEKGlNDX1F1ZXJ5UmVwdXRhdGlvbkJlaGF2" + "aW9yEhMKC3N0YXJ0X2luZGV4GAEgASgFEhEKCWVuZF9pbmRleBgCIAEoBRIT" + "Cgt0b3RhbF9jb3VudBgDIAEoBRJCChRyZXB1dGF0aW9uX2JlaGF2aW9ycxgE" + "IAMoCzIkLnByb3RvX29iamVjdC5Vc2VyUmVwdXRhdGlvbkJlaGF2aW9yIlgK" + "G1NDX05vdGlmeVJlcHV0YXRpb25CZWhhdmlvchI5ChNyZXB1dGF0aW9uX2Jl" + "aGF2aW9yGAEgAygLMhwucHJvdG9fb2JqZWN0LlJlcHV0YXRpb25CYXNlIiUK" + "F0NTX0dhaW5SZXB1dGF0aW9uUmV3YXJkEgoKAmlkGAEgASgFIqoBChdTQ19H" + "YWluUmVwdXRhdGlvblJld2FyZBIKCgJpZBgBIAEoBRISCgplcnJvcl9jb2Rl" + "GAIgASgFEkAKBnJld2FyZBgDIAMoCzIwLnByb3RvX2NzbXNnLlNDX0dhaW5S" + "ZXB1dGF0aW9uUmV3YXJkLlJld2FyZEVudHJ5Gi0KC1Jld2FyZEVudHJ5EgsK" + "A2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoAzoCOAEiKwobQ1NfUmVwdXRhdGlv" + "bkJlaGF2aW9yQXBwZWFsEgwKBGd1aWQYASABKAQiPwobU0NfUmVwdXRhdGlv" + "bkJlaGF2aW9yQXBwZWFsEgwKBGd1aWQYASABKAQSEgoKZXJyb3JfY29kZRgC" + "IAEoBSIpChlDU19SZWFkUmVwdXRhdGlvbkJlaGF2aW9yEgwKBGd1aWQYASAB" + "KARCFloUcHgvcHJvdG8vcHJvdG9fY3Ntc2diBnByb3RvMw=="), new FileDescriptor[1] { ProtoObject.ReputationReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[9]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifyUserReputation), SC_NotifyUserReputation.Parser, new string[3] { "ReputationScore", "GainedReputationIds", "Punish2ExpirationTime" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_QueryReputationBehavior), CS_QueryReputationBehavior.Parser, new string[2] { "StartIndex", "EndIndex" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_QueryReputationBehavior), SC_QueryReputationBehavior.Parser, new string[4] { "StartIndex", "EndIndex", "TotalCount", "ReputationBehaviors" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyReputationBehavior), SC_NotifyReputationBehavior.Parser, new string[1] { "ReputationBehavior" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GainReputationReward), CS_GainReputationReward.Parser, new string[1] { "Id" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainReputationReward), SC_GainReputationReward.Parser, new string[3] { "Id", "ErrorCode", "Reward" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(CS_ReputationBehaviorAppeal), CS_ReputationBehaviorAppeal.Parser, new string[1] { "Guid" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_ReputationBehaviorAppeal), SC_ReputationBehaviorAppeal.Parser, new string[2] { "Guid", "ErrorCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_ReadReputationBehavior), CS_ReadReputationBehavior.Parser, new string[1] { "Guid" }, null, null, null)
		}));
	}
}
