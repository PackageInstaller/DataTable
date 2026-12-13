using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFoodInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFoodInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChhDb25maWdEYXRhRm9vZEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdE\n            YXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnBy\n            b3RvIroEChJDb25maWdEYXRhRm9vZEluZm8SCgoCSUQYAiABKAUSMQoJTWF0\n            ZXJpYWxzGAMgAygLMh4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8S\n            OgoLRm9vZFF1YWxpdHkYBCADKAsyJS5CbGFja0phY2suQ29uZmlnRGF0YS5D\n            b3VudDJFbmVyZ3lWYWwSEgoKS25hY2tDb3VudBgFIAEoBRIXCg9EZWxpY2lv\n            dXNGb29kSWQYBiABKAUSTQoVTmVlZFNlYXNvbmluZ1NlcXVxbmNlGAcgAygO\n            Mi4uQmxhY2tKYWNrLkNvbmZpZ0RhdGEuSG9tZUNvb2tpbmdTZWFzb25pbmdU\n            eXBlEhcKD05vcm1hbEVuZXJneVZhbBgIIAEoBRIaChJTaWduYWxHYW1lTWF4\n            S25hY2sYCSABKAUSEAoITWF4S25hY2sYCiABKAUSEwoLU29saWRGb29kSWQY\n            CyABKAUSFAoMRmF2b3JhYmlsaXR5GAwgASgFEhgKEFRhcmdldEtuYWNrQ291\n            bnQYDSABKAUSGgoSSmFtbWluZ0luZ3JlZGllbnRzGA4gAygFEkgKEEFwcGVh\n            clNlYXNvbmluZ3MYDyADKA4yLi5CbGFja0phY2suQ29uZmlnRGF0YS5Ib21l\n            Q29va2luZ1NlYXNvbmluZ1R5cGUSFgoORGlzaE5hbWVTdHJLZXkYECABKAkS\n            IwobU2VjcmV0RGlzaERlc2NyaXB0aW9uU3RyS2V5GBEgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFoodInfo), ConfigDataFoodInfo.Parser, new string[16]
			{
				"ID", "Materials", "FoodQuality", "KnackCount", "DeliciousFoodId", "NeedSeasoningSequqnce", "NormalEnergyVal", "SignalGameMaxKnack", "MaxKnack", "SolidFoodId",
				"Favorability", "TargetKnackCount", "JammingIngredients", "AppearSeasonings", "DishNameStrKey", "SecretDishDescriptionStrKey"
			}, null, null, null)
		}));
	}
}
