using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoGlobalActivityConditionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoGlobalActivityConditionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjBDb25maWdEYXRhRmFCYW9HbG9iYWxBY3Rpdml0eUNvbmRpdGlvbkluZm8u\r\n            cHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5l\r\n            LnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIosBCipDb25maWdEYXRhRmFC\r\n            YW9HbG9iYWxBY3Rpdml0eUNvbmRpdGlvbkluZm8SCgoCSUQYAiABKAUSQQoM\r\n            QWN0aXZpdHlNb2RlGAMgASgOMisuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuRmFC\r\n            YW9BY3Rpdml0eU1vZGVUeXBlEg4KBlBhcmFtcxgEIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoGlobalActivityConditionInfo), ConfigDataFaBaoGlobalActivityConditionInfo.Parser, new string[3] { "ID", "ActivityMode", "Params" }, null, null, null)
		}));
	}
}
