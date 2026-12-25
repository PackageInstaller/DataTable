using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenRelationInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenRelationInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhRmVuZ1NoZW5SZWxhdGlvbkluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIr4BCh5Db25maWdEYXRhRmVuZ1NoZW5SZWxhdGlv\r\n            bkluZm8SCgoCSUQYAiABKAUSDgoGQ2hhcklkGAMgASgFEg8KB1JvdW5kSWQY\r\n            BCABKAUSDAoETG9vcBgFIAEoBRIQCghTY2hlZHVsZRgGIAEoBRIYChBNYXBF\r\n            dmVudFJhbmRvbUlkGAcgASgFEjUKDkZpeGVkTWFwRXZlbnRzGAggAygLMh0u\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuSW50UGFpcmIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenRelationInfo), ConfigDataFengShenRelationInfo.Parser, new string[7] { "ID", "CharId", "RoundId", "Loop", "Schedule", "MapEventRandomId", "FixedMapEvents" }, null, null, null)
		}));
	}
}
