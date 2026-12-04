using System;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public static class LotteryTableReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LotteryTableReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChpvYmplY3QvbG90dGVyeV90YWJsZS5wcm90bxIMcHJvdG9fb2JqZWN0IpgD" + "ChBVc2VyTG90dGVyeVRhYmxlEhEKCWluZGV4TGlzdBgBIAMoBRIRCglmaXJz" + "dERyYXcYAiABKAgSEQoJZmlyc3RHaWZ0GAMgASgIEhIKCnRvdGFsQ291bnQY" + "BCABKAUSFAoMaXNNYWluUmV3YXJkGAUgASgIEhIKCnJlc2V0Q291bnQYBiAB" + "KAUSFgoOdG90YWxDb3N0Q291bnQYByABKAMSRgoMcmV3YXJkUmVjb3JkGAgg" + "AygLMjAucHJvdG9fb2JqZWN0LlVzZXJMb3R0ZXJ5VGFibGUuUmV3YXJkUmVj" + "b3JkRW50cnkSRAoLbWFpbEZsYWdNYXAYCSADKAsyLy5wcm90b19vYmplY3Qu" + "VXNlckxvdHRlcnlUYWJsZS5NYWlsRmxhZ01hcEVudHJ5GjMKEVJld2FyZFJl" + "Y29yZEVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoCDoCOAEaMgoQ" + "TWFpbEZsYWdNYXBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAg6" + "AjgBIkMKFVVzZXJMb3R0ZXJ5VGFibGVHcm91cBIXCg9pc0NvbGxlY3RSZXdh" + "cmQYASABKAgSEQoJZmlyc3RHaWZ0GAIgASgIKk0KEExvdHRlcnlUYWJsZVR5" + "cGUSDAoITFRUX05vbmUQABIOCgpMVFRfTm9ybWFsEAESDQoJTFRUX1Jlc2V0" + "EAISDAoITFRUX0JhY2sQA0IXWhVweC9wcm90by9wcm90b19vYmplY3RiBnBy" + "b3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[1] { typeof(LotteryTableType) }, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(UserLotteryTable), UserLotteryTable.Parser, new string[9] { "IndexList", "FirstDraw", "FirstGift", "TotalCount", "IsMainReward", "ResetCount", "TotalCostCount", "RewardRecord", "MailFlagMap" }, null, null, new GeneratedClrTypeInfo[2]),
			new GeneratedClrTypeInfo(typeof(UserLotteryTableGroup), UserLotteryTableGroup.Parser, new string[2] { "IsCollectReward", "FirstGift" }, null, null, null)
		}));
	}
}
