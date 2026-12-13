using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBackFlowRecommendItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBackFlowRecommendItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhQmFja0Zsb3dSZWNvbW1lbmRJdGVtSW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8ilAMKI0NvbmZpZ0RhdGFCYWNrRmxvd1Jl\n            Y29tbWVuZEl0ZW1JbmZvEgoKAklEGAIgASgFEjkKBFR5cGUYAyABKA4yKy5C\n            bGFja0phY2suQ29uZmlnRGF0YS5CYWNrRmxvd1JlY29tbWVuZFR5cGUSEAoI\n            UHJpb3JpdHkYBCABKAUSNwoKQ29uZGl0aW9ucxgFIAMoCzIjLkJsYWNrSmFj\n            ay5Db25maWdEYXRhLkNvbmRpdGlvbkluZm8SPwoOQ2hhckNvbmRpdGlvbnMY\n            BiADKAsyJy5CbGFja0phY2suQ29uZmlnRGF0YS5DaGFyQ29uZGl0aW9uSW5m\n            bxIRCglEcm9wSXRlbXMYByADKAUSPwoLUmVjb21tb25UYWcYCCADKA4yKi5C\n            bGFja0phY2suQ29uZmlnRGF0YS5CYWNrRmxvd1JlY29tbWVuZFRhZxITCgtU\n            aXRsZVN0cktleRgJIAEoCRIWCg5TdWJUaXRsZVN0cktleRgKIAEoCRIZChFE\n            ZXNjcmlwdGlvblN0cktleRgLIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBackFlowRecommendItemInfo), ConfigDataBackFlowRecommendItemInfo.Parser, new string[10] { "ID", "Type", "Priority", "Conditions", "CharConditions", "DropItems", "RecommonTag", "TitleStrKey", "SubTitleStrKey", "DescriptionStrKey" }, null, null, null)
		}));
	}
}
