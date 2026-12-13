using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRankingListInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRankingListInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhUmFua2luZ0xpc3RJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byKoAQoZQ29uZmlnRGF0YVJhbmtpbmdMaXN0SW5mbxIKCgJJ\n            RBgCIAEoBRIZChFHbG9iYWxSYW5raW5nTGlzdBgDIAEoCBISCgpOYW1lU3Ry\n            S2V5GAQgASgJEhsKE1JhbmtDaGFySW1hZ2VTdHJLZXkYBSABKAkSGgoSUmFu\n            a0NoYXJOYW1lU3RyS2V5GAYgASgJEhcKD0xlYWRib2FyZFN0cktleRgHIAEo\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRankingListInfo), ConfigDataRankingListInfo.Parser, new string[6] { "ID", "GlobalRankingList", "NameStrKey", "RankCharImageStrKey", "RankCharNameStrKey", "LeadboardStrKey" }, null, null, null)
		}));
	}
}
