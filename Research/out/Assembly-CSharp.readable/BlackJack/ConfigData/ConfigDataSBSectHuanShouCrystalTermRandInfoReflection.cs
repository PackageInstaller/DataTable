using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalTermRandInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalTermRandInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsVGVybVJhbmRJbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byJNCitDb25maWdEYXRhU0JT\r\n            ZWN0SHVhblNob3VDcnlzdGFsVGVybVJhbmRJbmZvEgoKAklEGAIgASgFEhIK\r\n            CldlaWdodExpc3QYAyADKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalTermRandInfo), ConfigDataSBSectHuanShouCrystalTermRandInfo.Parser, new string[2] { "ID", "WeightList" }, null, null, null)
		}));
	}
}
