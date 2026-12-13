using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalTermEffectInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalTermEffectInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjNDb25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsVGVybUVmZmVjdElu\n            Zm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVm\n            aW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIngKLUNvbmZpZ0RhdGFT\n            QlNlY3RIdWFuU2hvdUNyeXN0YWxUZXJtRWZmZWN0SW5mbxIKCgJJRBgCIAEo\n            BRIVCg1Qcm9wZXJ0eVZhbHVlGAMgAygFEhAKCEJ1ZmZMaXN0GAQgAygFEhIK\n            CkRlc2NTdHJLZXkYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalTermEffectInfo), ConfigDataSBSectHuanShouCrystalTermEffectInfo.Parser, new string[4] { "ID", "PropertyValue", "BuffList", "DescStrKey" }, null, null, null)
		}));
	}
}
