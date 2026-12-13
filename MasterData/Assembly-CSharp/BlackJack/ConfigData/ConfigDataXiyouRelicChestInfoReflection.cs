using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouRelicChestInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouRelicChestInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiNDb25maWdEYXRhWGl5b3VSZWxpY0NoZXN0SW5mby5wcm90bxIUQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\n            dGFEZWZpbmUucHJvdG8ivQEKHUNvbmZpZ0RhdGFYaXlvdVJlbGljQ2hlc3RJ\n            bmZvEgoKAklEGAIgASgFEgwKBEljb24YAyABKAkSQgoTUmVsaWNXZWlnaHRJ\n            dGVtTGlzdBgEIAMoCzIlLkJsYWNrSmFjay5Db25maWdEYXRhLlhpeW91V2Vp\n            Z2h0SXRlbRIWCg5DYW5kaWRhdGVDb3VudBgFIAEoBRISCgpEZXNjU3RyS2V5\n            GAYgASgJEhIKCk5hbWVTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouRelicChestInfo), ConfigDataXiyouRelicChestInfo.Parser, new string[6] { "ID", "Icon", "RelicWeightItemList", "CandidateCount", "DescStrKey", "NameStrKey" }, null, null, null)
		}));
	}
}
