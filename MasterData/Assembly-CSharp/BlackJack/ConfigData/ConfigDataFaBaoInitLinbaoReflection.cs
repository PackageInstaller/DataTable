using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoInitLinbaoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoInitLinbaoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhRmFCYW9Jbml0TGluYmFvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byJcChlDb25maWdEYXRhRmFCYW9Jbml0TGluYmFvEgoKAklE\r\n            GAIgASgFEjMKC0luaXRMaW5iYW9zGAMgAygLMh4uQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuSXRlbUluZm9iBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoInitLinbao), ConfigDataFaBaoInitLinbao.Parser, new string[2] { "ID", "InitLinbaos" }, null, null, null)
		}));
	}
}
