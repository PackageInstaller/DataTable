using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenCardInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenCardInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhU291U2hlbkNhcmRJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byLDBAoZQ29uZmlnRGF0YVNvdVNoZW5DYXJkSW5mbxIKCgJJ\r\n            RBgCIAEoBRI3CghDYXJkVHlwZRgDIAEoDjIlLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLlNvdVNoZW5DYXJkVHlwZRISCgpEZXRhaWxUeXBlGAQgASgFEiwKBlJh\r\n            cml0eRgFIAEoDjIcLkJsYWNrSmFjay5Db25maWdEYXRhLlJhcml0eRIQCghJ\r\n            bml0Q29zdBgGIAEoBRIuCgRUYWdzGAcgAygOMiAuQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEuU291U2hlblRhZxIMCgRJY29uGAggASgJEjYKC0dldFBhdGhMaXN0\r\n            GAkgAygLMiEuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR2V0UGF0aERhdGESEQoJ\r\n            SXNOUENPbmx5GAogASgIEhIKCklzRGlzYWJsZWQYCyABKAgSGAoQSXNTdXBw\r\n            b3J0U291U2hlbhgMIAEoCBIWCg5Jc1N1cHBvcnRYaXlvdRgNIAEoCBITCgtD\r\n            YW5Db21wb3NlZBgOIAEoCBJBChJDb21wb3NlTmVlZEl0ZW1OdW0YDyADKAsy\r\n            JS5CbGFja0phY2suQ29uZmlnRGF0YS5Db21wb3NlSXRlbUluZm8SGwoTRGVj\r\n            b21wb3NlR2V0SXRlbU51bRgQIAEoBRISCgpOYW1lU3RyS2V5GBEgASgJEhkK\r\n            EURlc2NyaXB0aW9uU3RyS2V5GBIgASgJEhoKEkNhcmRQb29sTmFtZVN0cktl\r\n            eRgTIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenCardInfo), ConfigDataSouShenCardInfo.Parser, new string[18]
			{
				"ID", "CardType", "DetailType", "Rarity", "InitCost", "Tags", "Icon", "GetPathList", "IsNPCOnly", "IsDisabled",
				"IsSupportSouShen", "IsSupportXiyou", "CanComposed", "ComposeNeedItemNum", "DecomposeGetItemNum", "NameStrKey", "DescriptionStrKey", "CardPoolNameStrKey"
			}, null, null, null)
		}));
	}
}
