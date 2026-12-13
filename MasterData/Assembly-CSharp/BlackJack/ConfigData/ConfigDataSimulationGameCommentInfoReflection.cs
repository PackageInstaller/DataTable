using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSimulationGameCommentInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSimulationGameCommentInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhU2ltdWxhdGlvbkdhbWVDb21tZW50SW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8iuAEKI0NvbmZpZ0RhdGFTaW11bGF0aW9u\n            R2FtZUNvbW1lbnRJbmZvEgoKAklEGAIgASgFEjcKC1VubG9ja0NvbmRzGAMg\n            AygLMiIuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU0dVbkxvY2tDb25kEhQKDFJl\n            d2FyZEluQ29tZRgEIAEoBRIOCgZDaGFySWQYBSABKAUSEgoKTmFtZVN0cktl\n            eRgGIAEoCRISCgpEZXNjU3RyS2V5GAcgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSimulationGameCommentInfo), ConfigDataSimulationGameCommentInfo.Parser, new string[6] { "ID", "UnlockConds", "RewardInCome", "CharId", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
