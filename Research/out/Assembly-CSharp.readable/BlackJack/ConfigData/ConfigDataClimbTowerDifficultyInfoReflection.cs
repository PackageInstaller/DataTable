using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataClimbTowerDifficultyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataClimbTowerDifficultyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhQ2xpbWJUb3dlckRpZmZpY3VsdHlJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byLkAwoiQ29uZmlnRGF0YUNsaW1iVG93ZXJE\r\n            aWZmaWN1bHR5SW5mbxIKCgJJRBgCIAEoBRIYChBVbmxvY2tEaWZmaWN1bHR5\r\n            GAMgASgFEl0KHFRyZWFzdXJlQ2FyZERyb3BQcm9kdWNlQ291bnQYBCADKAsy\r\n            Ny5CbGFja0phY2suQ29uZmlnRGF0YS5DbGltYlRvd2VyQWRqdXN0VHJlYXN1\r\n            cmVDYXJkQ291bnQSVwoWVHJlYXN1cmVDYXJkU3RvcmVDb3VudBgFIAMoCzI3\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkNsaW1iVG93ZXJBZGp1c3RUcmVhc3Vy\r\n            ZUNhcmRDb3VudBJcChZUcmVhc3VyZUNhcmRTdG9yZVByaWNlGAYgAygLMjwu\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEuQ2xpbWJUb3dlckFkanVzdFRyZWFzdXJl\r\n            Q2FyZFN0b3JlUHJpY2USGQoRVG93ZXJUcmlnZ2VySW5mb3MYByADKAUSGAoQ\r\n            Q3VycmVuY3lBZGRpdGlvbhgIIAEoBRIbChNUYWxlbnRQb2ludEFkZGl0aW9u\r\n            GAkgASgFEhUKDU9wZW5MaW1pdGF0b3IYCiABKAgSGQoRRGVzY3JpcHRpb25T\r\n            dHJLZXkYCyABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataClimbTowerDifficultyInfo), ConfigDataClimbTowerDifficultyInfo.Parser, new string[10] { "ID", "UnlockDifficulty", "TreasureCardDropProduceCount", "TreasureCardStoreCount", "TreasureCardStorePrice", "TowerTriggerInfos", "CurrencyAddition", "TalentPointAddition", "OpenLimitator", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
