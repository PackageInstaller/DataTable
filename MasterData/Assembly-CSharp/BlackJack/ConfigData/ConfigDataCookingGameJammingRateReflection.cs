using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCookingGameJammingRateReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCookingGameJammingRateReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQ29va2luZ0dhbWVKYW1taW5nUmF0ZS5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iQwogQ29uZmlnRGF0YUNvb2tpbmdHYW1lSmFt\r\n            bWluZ1JhdGUSCgoCSUQYAiABKAUSEwoLSmFtbWluZ1JhdGUYAyABKAViBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCookingGameJammingRate), ConfigDataCookingGameJammingRate.Parser, new string[2] { "ID", "JammingRate" }, null, null, null)
		}));
	}
}
