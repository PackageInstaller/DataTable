using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataArenaTicketPriceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataArenaTicketPriceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhQXJlbmFUaWNrZXRQcmljZUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIkoKHkNvbmZpZ0RhdGFBcmVuYVRpY2tldFByaWNl\r\n            SW5mbxIKCgJJRBgCIAEoBRINCgVQcmljZRgDIAEoBRINCgVDb3VudBgEIAEo\r\n            BWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataArenaTicketPriceInfo), ConfigDataArenaTicketPriceInfo.Parser, new string[3] { "ID", "Price", "Count" }, null, null, null)
		}));
	}
}
