using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRankingListScoreLimitReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRankingListScoreLimitReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiVDb25maWdEYXRhUmFua2luZ0xpc3RTY29yZUxpbWl0LnByb3RvEhRCbGFj\r\n            a0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3Vi\r\n            RGF0YURlZmluZS5wcm90byKCAQofQ29uZmlnRGF0YVJhbmtpbmdMaXN0U2Nv\r\n            cmVMaW1pdBIKCgJJRBgCIAEoBRI+Cg9SYW5raW5nTGlzdFR5cGUYAyABKA4y\r\n            JS5CbGFja0phY2suQ29uZmlnRGF0YS5SYW5raW5nTGlzdFR5cGUSEwoLTG93\r\n            ZXN0U2NvcmUYBCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRankingListScoreLimit), ConfigDataRankingListScoreLimit.Parser, new string[3] { "ID", "RankingListType", "LowestScore" }, null, null, null)
		}));
	}
}
