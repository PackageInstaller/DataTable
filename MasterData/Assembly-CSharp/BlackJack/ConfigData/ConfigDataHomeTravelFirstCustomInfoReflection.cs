using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHomeTravelFirstCustomInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHomeTravelFirstCustomInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhSG9tZVRyYXZlbEZpcnN0Q3VzdG9tSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i3gEKI0NvbmZpZ0RhdGFIb21lVHJhdmVs\r\n            Rmlyc3RDdXN0b21JbmZvEgoKAklEGAIgASgFEgwKBFRpbWUYAyABKAUSEAoI\r\n            RXZlbnRTZXEYBCADKAUSMwoLQ29uc3VtZUZvb2QYBSADKAsyHi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5JdGVtSW5mbxIvCgdQcm9kdWN0GAYgAygLMh4uQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SDwoHQ2l0eUV4cBgHIAEoBRIU\r\n            CgxDaGFyYWN0ZXJFeHAYCCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHomeTravelFirstCustomInfo), ConfigDataHomeTravelFirstCustomInfo.Parser, new string[7] { "ID", "Time", "EventSeq", "ConsumeFood", "Product", "CityExp", "CharacterExp" }, null, null, null)
		}));
	}
}
