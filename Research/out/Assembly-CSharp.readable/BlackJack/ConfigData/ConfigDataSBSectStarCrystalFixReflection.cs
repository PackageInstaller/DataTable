using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectStarCrystalFixReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectStarCrystalFixReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU0JTZWN0U3RhckNyeXN0YWxGaXgucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIkAKHkNvbmZpZ0RhdGFTQlNlY3RTdGFyQ3J5c3Rh\r\n            bEZpeBIKCgJJRBgCIAEoBRISCgpDcnlzdGFsSWRzGAMgAygFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectStarCrystalFix), ConfigDataSBSectStarCrystalFix.Parser, new string[2] { "ID", "CrystalIds" }, null, null, null)
		}));
	}
}
