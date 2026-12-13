using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationTreasureInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationTreasureInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhR0RUcmlidWxhdGlvblRyZWFzdXJlSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i3wIKI0NvbmZpZ0RhdGFHRFRyaWJ1bGF0\n            aW9uVHJlYXN1cmVJbmZvEgoKAklEGAIgASgFEjYKDExpbWl0Q2FyZWVycxgD\n            IAMoDjIgLkJsYWNrSmFjay5Db25maWdEYXRhLkNhcmVlclR5cGUSGwoTTGlt\n            aXRBY2hpZXZlbWVudElkcxgEIAMoBRIUCgxMaW1pdExldmVsSWQYBSABKAUS\n            EwoLRXF1aXBOZWVkU3AYBiABKAUSSQoKRWZmZWN0VHlwZRgHIAEoDjI1LkJs\n            YWNrSmFjay5Db25maWdEYXRhLkdEVHJpYnVsYXRpb25UcmVhc3VyZUVmZmVj\n            dFR5cGUSDgoGQnVmZklkGAggASgFEgsKA0RheRgJIAEoBRIMCgRJY29uGAog\n            ASgJEhoKElRyZWFzdXJlTmFtZVN0cktleRgLIAEoCRIaChJUcmVhc3VyZURl\n            c2NTdHJLZXkYDCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationTreasureInfo), ConfigDataGDTribulationTreasureInfo.Parser, new string[11]
			{
				"ID", "LimitCareers", "LimitAchievementIds", "LimitLevelId", "EquipNeedSp", "EffectType", "BuffId", "Day", "Icon", "TreasureNameStrKey",
				"TreasureDescStrKey"
			}, null, null, null)
		}));
	}
}
