using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenCharacterCardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenCharacterCardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhU291U2hlbkNoYXJhY3RlckNhcmRJbmZvLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byKMAQoiQ29uZmlnRGF0YVNvdVNoZW5DaGFy\r\n            YWN0ZXJDYXJkSW5mbxIKCgJJRBgCIAEoBRITCgtDaGFyYWN0ZXJJZBgDIAEo\r\n            BRIqCiJPdmVycmlkZVByb3BlcnRpZXNUZW1wbGF0ZUdyb3VwSWRzGAQgAygF\r\n            EhkKEUNvc3RQcm9wdGVyaWVzRml4GAUgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenCharacterCardInfo), ConfigDataSouShenCharacterCardInfo.Parser, new string[4] { "ID", "CharacterId", "OverridePropertiesTemplateGroupIds", "CostPropteriesFix" }, null, null, null)
		}));
	}
}
