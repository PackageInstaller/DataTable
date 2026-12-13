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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjFDb25maWdEYXRhU0JTZWN0SHVhblNob3VDcnlzdGFsVGVybVNsb3RJbmZv\r\n            LnByb3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmlu\r\n            ZS5wcm90bxoTU3ViRGF0YURlZmluZS5wcm90byK/AQorQ29uZmlnRGF0YVNC\r\n            U2VjdEh1YW5TaG91Q3J5c3RhbFRlcm1TbG90SW5mbxIKCgJJRBgCIAEoBRJP\r\n            Cg1UZXJtR3JvdXBMaXN0GAMgAygOMjguQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            U0JTZWN0SHVhblNob3VDcnlzdGFsVGVybUdyb3VwVHlwZRIzCgtSZWZvcmdl\r\n            Q29zdBgEIAMoCzIeLkJsYWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvYgZw\r\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSBSectHuanShouCrystalTermSlotInfo), ConfigDataSBSectHuanShouCrystalTermSlotInfo.Parser, new string[3] { "ID", "TermGroupList", "ReforgeCost" }, null, null, null)
		}));
	}
}
