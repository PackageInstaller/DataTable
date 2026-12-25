using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalStrengthenExpInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalStrengthenExpInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjZDb25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsU3RyZW5ndGhlbkV4\r\n            cEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBl\r\n            RGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIksKMENvbmZpZ0Rh\r\n            dGFTQlNlY3RIdWFuU2hvdUNyeXN0YWxTdHJlbmd0aGVuRXhwSW5mbxIKCgJJ\r\n            RBgCIAEoBRILCgNFeHAYAyABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalStrengthenExpInfo), ConfigDataSBSectHuanShouCrystalStrengthenExpInfo.Parser, new string[2] { "ID", "Exp" }, null, null, null)
		}));
	}
}
