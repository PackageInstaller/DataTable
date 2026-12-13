using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataConfigableConstReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataConfigableConstReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhQ29uZmlnYWJsZUNvbnN0LnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byJLChlDb25maWdEYXRhQ29uZmlnYWJsZUNvbnN0EgoKAklE\r\n            GAIgASgFEg0KBVZhbHVlGAMgASgFEhMKC1N0cmluZ1ZhbHVlGAQgASgJYgZw\r\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataConfigableConst), ConfigDataConfigableConst.Parser, new string[3] { "ID", "Value", "StringValue" }, null, null, null)
		}));
	}
}
