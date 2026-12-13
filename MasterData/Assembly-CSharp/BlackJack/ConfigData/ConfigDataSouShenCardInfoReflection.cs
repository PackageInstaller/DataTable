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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhU291U2hlbkNhcmRJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byLDBAoZQ29uZmlnRGF0YVNvdVNoZW5DYXJkSW5mbxIKCgJJ\n            RBgCIAEoBRI3CghDYXJkVHlwZRgDIAEoDjIlLkJsYWNrSmFjay5Db25maWdE\n            YXRhLlNvdVNoZW5DYXJkVHlwZRISCgpEZXRhaWxUeXBlGAQgASgFEiwKBlJh\n            cml0eRgFIAEoDjIcLkJsYWNrSmFjay5Db25maWdEYXRhLlJhcml0eRIQCghJ\n            bml0Q29zdBgGIAEoBRIuCgRUYWdzGAcgAygOMiAuQmxhY2tKYWNrLkNvbmZp\n            Z0RhdGEuU291U2hlblRhZxIMCgRJY29uGAggASgJEjYKC0dldFBhdGhMaXN0\n            GAkgAygLMiEuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuR2V0UGF0aERhdGESEQoJ\n            SXNOUENPbmx5GAogASgIEhIKCklzRGlzYWJsZWQYCyABKAgSGAoQSXNTdXBw\n            b3J0U291U2hlbhgMIAEoCBIWCg5Jc1N1cHBvcnRYaXlvdRgNIAEoCBITCgtD\n            YW5Db21wb3NlZBgOIAEoCBJBChJDb21wb3NlTmVlZEl0ZW1OdW0YDyADKAsy\n            JS5CbGFja0phY2suQ29uZmlnRGF0YS5Db21wb3NlSXRlbUluZm8SGwoTRGVj\n            b21wb3NlR2V0SXRlbU51bRgQIAEoBRISCgpOYW1lU3RyS2V5GBEgASgJEhkK\n            EURlc2NyaXB0aW9uU3RyS2V5GBIgASgJEhoKEkNhcmRQb29sTmFtZVN0cktl\n            eRgTIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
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
