using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataAppointRelatedFunctionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataAppointRelatedFunctionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhQXBwb2ludFJlbGF0ZWRGdW5jdGlvbkluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvItABCiRDb25maWdEYXRhQXBwb2ludFJl\r\n            bGF0ZWRGdW5jdGlvbkluZm8SCgoCSUQYAiABKAUSPAoMRnVuY3Rpb25UeXBl\r\n            GAMgASgOMiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR2FtZUZ1bmN0aW9uVHlw\r\n            ZRIeChZDYW5Vc2VEYWlseVJld2FyZFRpbWVzGAQgASgIEiMKG1VzZURhaWx5\r\n            UmV3YXJkVGltZXNQcmlvcml0eRgFIAEoBRIZChFEZXNjcmlwdGlvblN0cktl\r\n            eRgGIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAppointRelatedFunctionInfo), ConfigDataAppointRelatedFunctionInfo.Parser, new string[5] { "ID", "FunctionType", "CanUseDailyRewardTimes", "UseDailyRewardTimesPriority", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
