using System;
using Google.Protobuf.Reflection;
using ProtoObject;

public static class LotteryTableReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LotteryTableReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChZkYi9sb3R0ZXJ5X3RhYmxlLnByb3RvGhpvYmplY3QvbG90dGVyeV90YWJs" + "ZS5wcm90byKXAwoUVXNlckxvdHRlcnlUYWJsZUluZm8SSwoTVXNlckxvdHRl" + "cnlUYWJsZU1hcBgBIAMoCzIuLlVzZXJMb3R0ZXJ5VGFibGVJbmZvLlVzZXJM" + "b3R0ZXJ5VGFibGVNYXBFbnRyeRIZChFjb2xsZWN0UmV3YXJkTGlzdBgCIAMo" + "BRJVChhVc2VyTG90dGVyeVRhYmxlR3JvdXBNYXAYAyADKAsyMy5Vc2VyTG90" + "dGVyeVRhYmxlSW5mby5Vc2VyTG90dGVyeVRhYmxlR3JvdXBNYXBFbnRyeRpa" + "ChhVc2VyTG90dGVyeVRhYmxlTWFwRW50cnkSCwoDa2V5GAEgASgFEi0KBXZh" + "bHVlGAIgASgLMh4ucHJvdG9fb2JqZWN0LlVzZXJMb3R0ZXJ5VGFibGU6AjgB" + "GmQKHVVzZXJMb3R0ZXJ5VGFibGVHcm91cE1hcEVudHJ5EgsKA2tleRgBIAEo" + "BRIyCgV2YWx1ZRgCIAEoCzIjLnByb3RvX29iamVjdC5Vc2VyTG90dGVyeVRh" + "YmxlR3JvdXA6AjgBQhNaEXB4L3Byb3RvL3Byb3RvX2RiYgZwcm90bzM="), new FileDescriptor[1] { ProtoObject.LotteryTableReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(UserLotteryTableInfo), UserLotteryTableInfo.Parser, new string[3] { "UserLotteryTableMap", "CollectRewardList", "UserLotteryTableGroupMap" }, null, null, new GeneratedClrTypeInfo[2])
		}));
	}
}
