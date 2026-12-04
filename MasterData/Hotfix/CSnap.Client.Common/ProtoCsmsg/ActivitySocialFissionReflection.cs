using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class ActivitySocialFissionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ActivitySocialFissionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiVtZXNzYWdlL2FjdGl2aXR5X3NvY2lhbF9maXNzaW9uLnByb3RvEgtwcm90" + "b19jc21zZxoRb2JqZWN0L3VzZXIucHJvdG8iZgoKQmluZGVySW5mbxILCgN1" + "aWQYASABKA0SGQoRU2luZ2xlQmF0dGxlQ291bnQYAiABKAUSGwoTVG9nZXRo" + "ZXJCYXR0bGVDb3VudBgDIAEoBRITCgtoYXNSZXdhcmRlZBgFIAEoCCJtChNT" + "Q19JbnZpdGVDb2RlTm90aWZ5EhIKCmludml0ZUNvZGUYASABKAkSFwoPQm91" + "bmRJbnZpdGVDb2RlGAIgASgJEikKCGludml0ZWVzGAMgAygLMhcucHJvdG9f" + "Y3Ntc2cuQmluZGVySW5mbyIsChZDU19RdWVyeUludml0ZXJJbmZvUmVxEhIK" + "Cmludml0ZUNvZGUYASABKAkiewoWU0NfUXVlcnlJbnZpdGVySW5mb1JzcBIR" + "CgllcnJvckNvZGUYASABKAUSEgoKaW52aXRlQ29kZRgCIAEoCRI6ChBiYXNl" + "X3NpbXBsZV9zaG93GAMgASgLMiAucHJvdG9fb2JqZWN0LlVzZXJCYXNlU2lt" + "cGxlU2hvdyInChFDU19CaW5kSW52aXRlQ29kZRISCgppbnZpdGVDb2RlGAEg" + "ASgJIjoKEVNDX0JpbmRJbnZpdGVDb2RlEhEKCWVycm9yQ29kZRgBIAEoBRIS" + "CgppbnZpdGVDb2RlGAIgASgJIhgKFkNTX0dhaW5CaW5kZXJSZXdhcmRSZXEi" + "nAEKFlNDX0dhaW5CaW5kZXJSZXdhcmRSc3ASDwoHZXJyQ29kZRgBIAEoBRJB" + "CgdpdGVtTWFwGAMgAygLMjAucHJvdG9fY3Ntc2cuU0NfR2FpbkJpbmRlclJl" + "d2FyZFJzcC5JdGVtTWFwRW50cnkaLgoMSXRlbU1hcEVudHJ5EgsKA2tleRgB" + "IAEoBRINCgV2YWx1ZRgCIAEoAzoCOAFCFloUcHgvcHJvdG8vcHJvdG9fY3Nt" + "c2diBnByb3RvMw=="), new FileDescriptor[1] { ProtoObject.UserReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[8]
		{
			new GeneratedClrTypeInfo(typeof(BinderInfo), BinderInfo.Parser, new string[4] { "Uid", "SingleBattleCount", "TogetherBattleCount", "HasRewarded" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_InviteCodeNotify), SC_InviteCodeNotify.Parser, new string[3] { "InviteCode", "BoundInviteCode", "Invitees" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_QueryInviterInfoReq), CS_QueryInviterInfoReq.Parser, new string[1] { "InviteCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_QueryInviterInfoRsp), SC_QueryInviterInfoRsp.Parser, new string[3] { "ErrorCode", "InviteCode", "BaseSimpleShow" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_BindInviteCode), CS_BindInviteCode.Parser, new string[1] { "InviteCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_BindInviteCode), SC_BindInviteCode.Parser, new string[2] { "ErrorCode", "InviteCode" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_GainBinderRewardReq), CS_GainBinderRewardReq.Parser, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_GainBinderRewardRsp), SC_GainBinderRewardRsp.Parser, new string[2] { "ErrCode", "ItemMap" }, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
