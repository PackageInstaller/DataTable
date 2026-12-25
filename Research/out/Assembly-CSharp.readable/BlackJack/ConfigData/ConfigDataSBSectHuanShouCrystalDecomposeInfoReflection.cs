using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalDecomposeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalDecomposeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjJDb25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsRGVjb21wb3NlSW5m\r\n            by5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZp\r\n            bmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ingEKLENvbmZpZ0RhdGFT\r\n            QlNlY3RIdWFuU2hvdUNyeXN0YWxEZWNvbXBvc2VJbmZvEgoKAklEGAIgASgF\r\n            EhUKDUxldmVsUmFuZ2VNaW4YAyABKAUSFQoNTGV2ZWxSYW5nZU1heBgEIAEo\r\n            BRI0CgxQcm9kdWNlSXRlbXMYBSADKAsyHi5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5JdGVtSW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalDecomposeInfo), ConfigDataSBSectHuanShouCrystalDecomposeInfo.Parser, new string[4] { "ID", "LevelRangeMin", "LevelRangeMax", "ProduceItems" }, null, null, null)
		}));
	}
}
