using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBuddhaAffixMutexGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBuddhaAffixMutexGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQnVkZGhhQWZmaXhNdXRleEdyb3VwSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iSAojQ29uZmlnRGF0YUJ1ZGRoYUFmZml4\r\n            TXV0ZXhHcm91cEluZm8SCgoCSUQYAiABKAUSFQoNTXV0ZXhBZmZpeElkcxgD\r\n            IAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBuddhaAffixMutexGroupInfo), ConfigDataBuddhaAffixMutexGroupInfo.Parser, new string[2] { "ID", "MutexAffixIds" }, null, null, null)
		}));
	}
}
