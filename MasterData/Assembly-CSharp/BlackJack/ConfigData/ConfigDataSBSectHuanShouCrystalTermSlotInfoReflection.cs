using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSBSectHuanShouCrystalTermSlotInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSBSectHuanShouCrystalTermSlotInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjFDb25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsVGVybVNsb3RJbmZv\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byK/AQorQ29uZmlnRGF0YVNC\n            U2VjdEh1YW5TaG91Q3J5c3RhbFRlcm1TbG90SW5mbxIKCgJJRBgCIAEoBRJP\n            Cg1UZXJtR3JvdXBMaXN0GAMgAygOMjguQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\n            U0JTZWN0SHVhblNob3VDcnlzdGFsVGVybUdyb3VwVHlwZRIzCgtSZWZvcmdl\n            Q29zdBgEIAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvYgZw\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalTermSlotInfo), ConfigDataSBSectHuanShouCrystalTermSlotInfo.Parser, new string[3] { "ID", "TermGroupList", "ReforgeCost" }, null, null, null)
		}));
	}
}
