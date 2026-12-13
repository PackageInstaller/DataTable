using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataIntegrationActivityFuncRedReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataIntegrationActivityFuncRedReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhSW50ZWdyYXRpb25BY3Rpdml0eUZ1bmNSZWQucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIs4BCiRDb25maWdEYXRhSW50ZWdyYXRp\r\n            b25BY3Rpdml0eUZ1bmNSZWQSCgoCSUQYAiABKAUSQwoMQWN0aXZpdHlUeXBl\r\n            GAMgASgOMi0uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuT3BlcmF0aW9uYWxBY3Rp\r\n            dml0eVR5cGUSQAoQR2FtZUZ1bmN0aW9uVHlwZRgEIAEoDjImLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkdhbWVGdW5jdGlvblR5cGUSEwoLUmVkUG9pbnRTdHIY\r\n            BSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataIntegrationActivityFuncRed), ConfigDataIntegrationActivityFuncRed.Parser, new string[4] { "ID", "ActivityType", "GameFunctionType", "RedPointStr" }, null, null, null)
		}));
	}
}
