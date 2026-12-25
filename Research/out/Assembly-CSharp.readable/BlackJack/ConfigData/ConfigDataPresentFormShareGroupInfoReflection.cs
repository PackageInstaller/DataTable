using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPresentFormShareGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPresentFormShareGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhUHJlc2VudEZvcm1TaGFyZUdyb3VwSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iYgojQ29uZmlnRGF0YVByZXNlbnRGb3Jt\r\n            U2hhcmVHcm91cEluZm8SCgoCSUQYAiABKAUSEwoLQ2FyZFBvb2xJZHMYAyAD\r\n            KAUSGgoSQWRkaXRpb25EZXNjU3RyS2V5GAQgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPresentFormShareGroupInfo), ConfigDataPresentFormShareGroupInfo.Parser, new string[3] { "ID", "CardPoolIds", "AdditionDescStrKey" }, null, null, null)
		}));
	}
}
