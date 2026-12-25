using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouChestEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouChestEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiNDb25maWdEYXRhWGl5b3VDaGVzdEV2ZW50SW5mby5wcm90bxIUQmxhY2tK\r\n            YWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRh\r\n            dGFEZWZpbmUucHJvdG8imAEKHUNvbmZpZ0RhdGFYaXlvdUNoZXN0RXZlbnRJ\r\n            bmZvEgoKAklEGAIgASgFEhMKC09wdGlvbkNvdW50GAMgASgFEkIKE1JlbGlj\r\n            V2VpZ2h0SXRlbUxpc3QYBCADKAsyJS5CbGFja0phY2suQ29uZmlnRGF0YS5Y\r\n            aXlvdVdlaWdodEl0ZW0SEgoKRGVzY1N0cktleRgFIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouChestEventInfo), ConfigDataXiyouChestEventInfo.Parser, new string[4] { "ID", "OptionCount", "RelicWeightItemList", "DescStrKey" }, null, null, null)
		}));
	}
}
