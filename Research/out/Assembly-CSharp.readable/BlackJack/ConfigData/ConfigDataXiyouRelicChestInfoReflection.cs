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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhWGl5b3VSZWxpY0NoZXN0SW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8ivQEKHUNvbmZpZ0RhdGFYaXlvdVJlbGljQ2hlc3RJ\r\n            bmZvEgoKAklEGAIgASgFEgwKBEljb24YAyABKAkSQgoTUmVsaWNXZWlnaHRJ\r\n            dGVtTGlzdBgEIAMoCzIlLkJsYWNrSmFjay5Db25maWdEYXRhLlhpeW91V2Vp\r\n            Z2h0SXRlbRIWCg5DYW5kaWRhdGVDb3VudBgFIAEoBRISCgpEZXNjU3RyS2V5\r\n            GAYgASgJEhIKCk5hbWVTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouRelicChestInfo), ConfigDataXiyouRelicChestInfo.Parser, new string[6] { "ID", "Icon", "RelicWeightItemList", "CandidateCount", "DescStrKey", "NameStrKey" }, null, null, null)
		}));
	}
}
