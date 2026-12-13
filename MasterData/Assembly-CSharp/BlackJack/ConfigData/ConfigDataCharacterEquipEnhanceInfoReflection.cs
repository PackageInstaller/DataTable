using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterEquipEnhanceInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterEquipEnhanceInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CilDb25maWdEYXRhQ2hhcmFjdGVyRXF1aXBFbmhhbmNlSW5mby5wcm90bxIU\r\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\r\n            E1N1YkRhdGFEZWZpbmUucHJvdG8i9AEKI0NvbmZpZ0RhdGFDaGFyYWN0ZXJF\r\n            cXVpcEVuaGFuY2VJbmZvEgoKAklEGAIgASgFEg8KB0VxdWlwSWQYAyABKAUS\r\n            DwoHU2VjdGlvbhgEIAEoBRIxCglOZWVkSXRlbXMYBSADKAsyHi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5JdGVtSW5mbxIRCglNb25leUNvc3QYBiABKAUSPAoK\r\n            UHJvcGVydGllcxgHIAMoCzIoLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbW1v\r\n            blByb3BlcnR5SW5mbxIbChNDaGFyYWN0ZXJMZXZlbExpbWl0GAggASgFYgZw\r\n            cm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterEquipEnhanceInfo), ConfigDataCharacterEquipEnhanceInfo.Parser, new string[7] { "ID", "EquipId", "Section", "NeedItems", "MoneyCost", "Properties", "CharacterLevelLimit" }, null, null, null)
		}));
	}
}
