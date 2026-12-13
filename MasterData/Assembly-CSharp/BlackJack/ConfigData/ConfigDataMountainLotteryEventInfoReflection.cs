using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMountainLotteryEventInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMountainLotteryEventInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhTW91bnRhaW5Mb3R0ZXJ5RXZlbnRJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKeAQoiQ29uZmlnRGF0YU1vdW50YWluTG90\r\n            dGVyeUV2ZW50SW5mbxIKCgJJRBgCIAEoBRItCgVQcmljZRgDIAMoCzIeLkJs\r\n            YWNrSmFjay5Db25maWdEYXRhLkl0ZW1JbmZvEg0KBVByaXplGAQgASgFEg4K\r\n            BldlaWdodBgFIAEoBRINCgVHcm91cBgGIAEoBRIPCgdNb2RlbElkGAcgASgF\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMountainLotteryEventInfo), ConfigDataMountainLotteryEventInfo.Parser, new string[6] { "ID", "Price", "Prize", "Weight", "Group", "ModelId" }, null, null, null)
		}));
	}
}
