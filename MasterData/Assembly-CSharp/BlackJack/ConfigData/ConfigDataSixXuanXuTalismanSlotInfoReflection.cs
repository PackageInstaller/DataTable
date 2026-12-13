using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSixXuanXuTalismanSlotInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSixXuanXuTalismanSlotInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhU2l4WHVhblh1VGFsaXNtYW5TbG90SW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8isQEKI0NvbmZpZ0RhdGFTaXhYdWFuWHVU\n            YWxpc21hblNsb3RJbmZvEgoKAklEGAIgASgFEg8KB0dyb3VwSWQYAyABKAUS\n            DwoHU2xvdE51bRgEIAEoBRJCChBVbmxvY2tDb25kaXRpb25zGAUgAygLMigu\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuU2l4WHVhblh1Q29uZGl0aW9uEhgKEFVu\n            bG9ja0Rlc2NTdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSixXuanXuTalismanSlotInfo), ConfigDataSixXuanXuTalismanSlotInfo.Parser, new string[5] { "ID", "GroupId", "SlotNum", "UnlockConditions", "UnlockDescStrKey" }, null, null, null)
		}));
	}
}
