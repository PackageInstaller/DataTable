using System;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public static class SignReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SignReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cg1kYi9zaWduLnByb3RvEghwcm90b19kYiIkCg5TaWduUmV3YXJkTGlzdBIS" + "CgpyZXdhcmRMaXN0GAEgAygFQhNaEXB4L3Byb3RvL3Byb3RvX2RiYgZwcm90" + "bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(SignRewardList), SignRewardList.Parser, new string[1] { "RewardList" }, null, null, null)
		}));
	}
}
