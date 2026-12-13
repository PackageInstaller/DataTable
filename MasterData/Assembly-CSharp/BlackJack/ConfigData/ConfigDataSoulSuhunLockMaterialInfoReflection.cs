using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulSuhunLockMaterialInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulSuhunLockMaterialInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhU291bFN1aHVuTG9ja01hdGVyaWFsSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8ikwEKI0NvbmZpZ0RhdGFTb3VsU3VodW5M\r\n            b2NrTWF0ZXJpYWxJbmZvEgoKAklEGAIgASgFEjAKCE1hdGVyaWFsGAMgAygL\r\n            Mh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SEgoKRHJvcEl0ZW1J\r\n            ZBgEIAEoBRIaChJEcm9wSXRlbUNvdW50UmF0aW8YBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulSuhunLockMaterialInfo), ConfigDataSoulSuhunLockMaterialInfo.Parser, new string[4] { "ID", "Material", "DropItemId", "DropItemCountRatio" }, null, null, null)
		}));
	}
}
