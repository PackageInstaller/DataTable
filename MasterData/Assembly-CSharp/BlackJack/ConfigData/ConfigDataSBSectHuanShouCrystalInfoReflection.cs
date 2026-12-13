using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i+AEKI0NvbmZpZ0RhdGFTQlNlY3RIdWFu\r\n            U2hvdUNyeXN0YWxJbmZvEgoKAklEGAIgASgFEj0KBFR5cGUYAyABKA4yLy5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5TQlNlY3RIdWFuU2hvdUNyeXN0YWxUeXBl\r\n            EhAKCE1heExldmVsGAQgAygFEhgKEEluaXRpYWxFbGVtVmFsdWUYBSABKAUS\r\n            FQoNSW5pdGlhbFN0YXR1cxgGIAMoBRIYChBTdGF0dXNHcm93dGhSYXRlGAcg\r\n            AygFEhUKDUV2b2x1dGlvbkRhdGEYCCADKAUSEgoKTmFtZVN0cktleRgJIAEo\r\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalInfo), ConfigDataSBSectHuanShouCrystalInfo.Parser, new string[8] { "ID", "Type", "MaxLevel", "InitialElemValue", "InitialStatus", "StatusGrowthRate", "EvolutionData", "NameStrKey" }, null, null, null)
		}));
	}
}
