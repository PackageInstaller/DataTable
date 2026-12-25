using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalEvolutionCommonInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalEvolutionCommonInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjhDb25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsRXZvbHV0aW9uQ29t\r\n            bW9uSW5mby5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5\r\n            cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8imwEKMkNvbmZp\r\n            Z0RhdGFTQlNlY3RIdWFuU2hvdUNyeXN0YWxFdm9sdXRpb25Db21tb25JbmZv\r\n            EgoKAklEGAIgASgFEhEKCU5lZWRMZXZlbBgDIAEoBRIXCg9VbmxvY2tTZWN0\r\n            TGV2ZWwYBCABKAUSGgoSVW5Mb2NrQWJpbGl0eUluZGV4GAUgASgFEhEKCUFk\r\n            ZFN0YXR1cxgGIAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo), ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.Parser, new string[5] { "ID", "NeedLevel", "UnlockSectLevel", "UnLockAbilityIndex", "AddStatus" }, null, null, null)
		}));
	}
}
