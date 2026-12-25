using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenTrainingInstructionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenTrainingInstructionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci9Db25maWdEYXRhRmVuZ1NoZW5UcmFpbmluZ0luc3RydWN0aW9uSW5mby5w\r\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\r\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i2wMKKUNvbmZpZ0RhdGFGZW5n\r\n            U2hlblRyYWluaW5nSW5zdHJ1Y3Rpb25JbmZvEgoKAklEGAIgASgFEkMKBFR5\r\n            cGUYAyABKA4yNS5CbGFja0phY2suQ29uZmlnRGF0YS5GZW5nU2hlblRyYWlu\r\n            aW5nSW5zdHJ1Y3Rpb25UeXBlEkIKBFRhZ3MYBCADKA4yNC5CbGFja0phY2su\r\n            Q29uZmlnRGF0YS5GZW5nU2hlblRyYWluaW5nSW5zdHJ1Y3Rpb25UYWcSTQoR\r\n            UHJvcGVydHlWYWx1ZUxpc3QYBSADKAsyMi5CbGFja0phY2suQ29uZmlnRGF0\r\n            YS5GZW5nU2hlblRyYWluaW5nUHJvcGVydHlJbmZvEhEKCU5leHRMZXZlbBgG\r\n            IAEoBRIXCg9VcGdyYWRlQ29zdEdvbGQYByABKAUSGgoSVHJhaW5pbmdDb3N0\r\n            TW9yYWxlGAggASgFEg0KBUxldmVsGAkgASgFEgwKBEljb24YCiABKAkSEgoK\r\n            UmVjb3JkVGltZRgLIAEoBRISCgpSZWNvcmRJY29uGAwgASgJEhIKCk5hbWVT\r\n            dHJLZXkYDSABKAkSEgoKRGVzY1N0cktleRgOIAEoCRIVCg1SZWNvcmREZXNj\r\n            S2V5GA8gASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenTrainingInstructionInfo), ConfigDataFengShenTrainingInstructionInfo.Parser, new string[14]
			{
				"ID", "Type", "Tags", "PropertyValueList", "NextLevel", "UpgradeCostGold", "TrainingCostMorale", "Level", "Icon", "RecordTime",
				"RecordIcon", "NameStrKey", "DescStrKey", "RecordDescKey"
			}, null, null, null)
		}));
	}
}
