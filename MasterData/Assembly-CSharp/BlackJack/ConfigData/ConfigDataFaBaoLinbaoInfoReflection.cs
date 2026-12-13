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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhRmFCYW9MaW5iYW9JbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byLkAQoZQ29uZmlnRGF0YUZhQmFvTGluYmFvSW5mbxIKCgJJ\n            RBgCIAEoBRIYChBMaW5iYW9IYW5kYm9va0lkGAMgASgFEhQKDERlY29tcG9z\n            ZU51bRgEIAEoBRJACg5Qcm9wZXJ0aWVzTGlzdBgFIAMoCzIoLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLkNvbW1vblByb3BlcnR5SW5mbxIOCgZCdWZJZHMYBiAD\n            KAUSOQoKTGluYmFvVHlwZRgHIAEoDjIlLkJsYWNrSmFjay5Db25maWdEYXRh\n            LkZhQmFvTGluYmFvVHlwZWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoLinbaoInfo), ConfigDataFaBaoLinbaoInfo.Parser, new string[6] { "ID", "LinbaoHandbookId", "DecomposeNum", "PropertiesList", "BufIds", "LinbaoType" }, null, null, null)
		}));
	}
}
