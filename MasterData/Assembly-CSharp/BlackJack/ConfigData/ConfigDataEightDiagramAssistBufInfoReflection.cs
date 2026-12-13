using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataEightDiagramAssistBufInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataEightDiagramAssistBufInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhRWlnaHREaWFncmFtQXNzaXN0QnVmSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8isgEKI0NvbmZpZ0RhdGFFaWdodERpYWdy\r\n            YW1Bc3Npc3RCdWZJbmZvEgoKAklEGAIgASgFEi0KBFR5cGUYAyABKA4yHy5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5BZmZpeFR5cGUSPQoMRWZmZWN0VGFyZ2V0\r\n            GAQgASgOMicuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQWZmaXhFZmZlY3RUYXJn\r\n            ZXQSEQoJUGFyYW1MaXN0GAUgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataEightDiagramAssistBufInfo), ConfigDataEightDiagramAssistBufInfo.Parser, new string[4] { "ID", "Type", "EffectTarget", "ParamList" }, null, null, null)
		}));
	}
}
