using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCliqueMissionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCliqueMissionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhQ2xpcXVlTWlzc2lvbi5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8i/QIKF0NvbmZpZ0RhdGFDbGlxdWVNaXNzaW9uEgoKAklEGAIg\r\n            ASgFEg8KB0FjdG9ySWQYAyABKAUSEAoIQ2xpcXVlSWQYBCABKAUSDAoESWNv\r\n            bhgFIAEoCRIQCghTaG93VHlwZRgGIAEoBRI8Cg9VbkxvY2tDb25kaXRpb24Y\r\n            ByADKAsyIy5CbGFja0phY2suQ29uZmlnRGF0YS5Db25kaXRpb25JbmZvEkAK\r\n            C01pc3Npb25UeXBlGAggAygLMisuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2xp\r\n            cXVlTWlzc2lvblR5cGVJbmZvEg4KBlJld2FyZBgJIAEoBRIPCgdDbHVlRGxn\r\n            GAogASgFEg8KB0xvY2tEbGcYCyABKAUSEgoKTWlzc2lvbkRsZxgMIAEoBRIS\r\n            CgpOYW1lU3RyS2V5GA0gASgJEhEKCURlc1N0cktleRgOIAEoCRISCgpDbHVl\r\n            U3RyS2V5GA8gASgJEhIKClRpcHNTdHJLZXkYECABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCliqueMission), ConfigDataCliqueMission.Parser, new string[15]
			{
				"ID", "ActorId", "CliqueId", "Icon", "ShowType", "UnLockCondition", "MissionType", "Reward", "ClueDlg", "LockDlg",
				"MissionDlg", "NameStrKey", "DesStrKey", "ClueStrKey", "TipsStrKey"
			}, null, null, null)
		}));
	}
}
