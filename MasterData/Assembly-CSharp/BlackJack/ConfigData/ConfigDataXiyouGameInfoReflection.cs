using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataXiyouGameInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataXiyouGameInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhWGl5b3VHYW1lSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8i2QIKF0NvbmZpZ0RhdGFYaXlvdUdhbWVJbmZvEgoKAklEGAIg\r\n            ASgFEiAKGEluaXRNb25zdGVyUmVmaW5lcklkTGlzdBgDIAMoBRIfChdBbGxN\r\n            b25zdGVyUmVmaW5lcklkTGlzdBgEIAMoBRIXCg9Jbml0UmVsaWNJZExpc3QY\r\n            BSADKAUSFgoOQWxsUmVsaWNJZExpc3QYBiADKAUSGgoSV2F5UG9pbnRMZXZl\r\n            bENvdW50GAcgASgFEhgKEENhbkJ1eVBhY2tJZExpc3QYCCADKAUSIAoYRGlm\r\n            ZmljdWx0eUVmZmVjdEluZm9MaXN0GAkgAygFEhMKC01pc3Npb25MaXN0GAog\r\n            AygFEhwKFENvbXBsZXRlRmFjdWx0eVBvaW50GAsgAygFEhQKDEN1dEluVmlk\r\n            ZW9JRBgMIAEoBRIdChVDYW5DdXN0b21pemVDYXJkQ291bnQYDSABKAViBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataXiyouGameInfo), ConfigDataXiyouGameInfo.Parser, new string[12]
			{
				"ID", "InitMonsterRefinerIdList", "AllMonsterRefinerIdList", "InitRelicIdList", "AllRelicIdList", "WayPointLevelCount", "CanBuyPackIdList", "DifficultyEffectInfoList", "MissionList", "CompleteFacultyPoint",
				"CutInVideoID", "CanCustomizeCardCount"
			}, null, null, null)
		}));
	}
}
