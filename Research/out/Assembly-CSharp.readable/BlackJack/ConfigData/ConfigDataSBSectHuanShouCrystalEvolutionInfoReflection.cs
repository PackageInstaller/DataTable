using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalEvolutionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalEvolutionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjJDb25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsRXZvbHV0aW9uSW5m\r\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\r\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iqQEKLENvbmZpZ0RhdGFT\r\n            QlNlY3RIdWFuU2hvdUNyeXN0YWxFdm9sdXRpb25JbmZvEgoKAklEGAIgASgF\r\n            EjAKCE5lZWRJdGVtGAMgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRl\r\n            bUluZm8SOwoNUmVtb3ZlQWJpbGl0eRgEIAMoCzIkLkJsYWNrSmFjay5Db25m\r\n            aWdEYXRhLlJlbW92ZVRlcm1JbmZvYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalEvolutionInfo), ConfigDataSBSectHuanShouCrystalEvolutionInfo.Parser, new string[3] { "ID", "NeedItem", "RemoveAbility" }, null, null, null)
		}));
	}
}
