using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoLinbaoInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoLinbaoInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhRmFCYW9MaW5iYW9JbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byLkAQoZQ29uZmlnRGF0YUZhQmFvTGluYmFvSW5mbxIKCgJJ\r\n            RBgCIAEoBRIYChBMaW5iYW9IYW5kYm9va0lkGAMgASgFEhQKDERlY29tcG9z\r\n            ZU51bRgEIAEoBRJACg5Qcm9wZXJ0aWVzTGlzdBgFIAMoCzIoLkJsYWNrSmFj\r\n            ay5Db25maWdEYXRhLkNvbW1vblByb3BlcnR5SW5mbxIOCgZCdWZJZHMYBiAD\r\n            KAUSOQoKTGluYmFvVHlwZRgHIAEoDjIlLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LkZhQmFvTGluYmFvVHlwZWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoLinbaoInfo), ConfigDataFaBaoLinbaoInfo.Parser, new string[6] { "ID", "LinbaoHandbookId", "DecomposeNum", "PropertiesList", "BufIds", "LinbaoType" }, null, null, null)
		}));
	}
}
