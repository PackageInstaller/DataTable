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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhQXBwb2ludFJlbGF0ZWRGdW5jdGlvbkluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvItABCiRDb25maWdEYXRhQXBwb2ludFJl\n            bGF0ZWRGdW5jdGlvbkluZm8SCgoCSUQYAiABKAUSPAoMRnVuY3Rpb25UeXBl\n            GAMgASgOMiYuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR2FtZUZ1bmN0aW9uVHlw\n            ZRIeChZDYW5Vc2VEYWlseVJld2FyZFRpbWVzGAQgASgIEiMKG1VzZURhaWx5\n            UmV3YXJkVGltZXNQcmlvcml0eRgFIAEoBRIZChFEZXNjcmlwdGlvblN0cktl\n            eRgGIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataAppointRelatedFunctionInfo), ConfigDataAppointRelatedFunctionInfo.Parser, new string[5] { "ID", "FunctionType", "CanUseDailyRewardTimes", "UseDailyRewardTimesPriority", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
