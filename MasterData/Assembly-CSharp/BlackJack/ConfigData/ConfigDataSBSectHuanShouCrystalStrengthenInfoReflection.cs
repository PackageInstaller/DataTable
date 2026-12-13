using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalStrengthenInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalStrengthenInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjNDb25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsU3RyZW5ndGhlbklu\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIlsKLUNvbmZpZ0RhdGFT\n            QlNlY3RIdWFuU2hvdUNyeXN0YWxTdHJlbmd0aGVuSW5mbxIKCgJJRBgCIAEo\n            BRINCgVMZXZlbBgDIAEoBRIPCgdOZWVkRXhwGAQgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalStrengthenInfo), ConfigDataSBSectHuanShouCrystalStrengthenInfo.Parser, new string[3] { "ID", "Level", "NeedExp" }, null, null, null)
		}));
	}
}
