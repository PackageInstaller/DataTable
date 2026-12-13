using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class FundReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FundReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CgpGdW5kLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUuUHJvdG9jb2waEkNv\r\n            bW1vbkRlZmluZS5wcm90byIkChBHZXRGdW5kUmV3YXJkUmVxEhAKCFJld2Fy\r\n            ZElkGAEgASgFInIKEEdldEZ1bmRSZXdhcmRBY2sSDgoGUmVzdWx0GAEgASgF\r\n            EhAKCFJld2FyZElkGAIgASgFEjwKB1Jld2FyZHMYAyADKAsyKy5CbGFja0ph\r\n            Y2suUHJvamVjdFUuUHJvdG9jb2wuUHJvQmFnSXRlbUluZm9iBnByb3RvMw=="), new FileDescriptor[1] { CommonDefineReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(GetFundRewardReq), GetFundRewardReq.Parser, new string[1] { "RewardId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(GetFundRewardAck), GetFundRewardAck.Parser, new string[3] { "Result", "RewardId", "Rewards" }, null, null, null)
		}));
	}
}
