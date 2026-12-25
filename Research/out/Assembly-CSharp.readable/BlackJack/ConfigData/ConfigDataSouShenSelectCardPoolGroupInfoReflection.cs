using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenSelectCardPoolGroupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenSelectCardPoolGroupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci5Db25maWdEYXRhU291U2hlblNlbGVjdENhcmRQb29sR3JvdXBJbmZvLnBy\r\n            b3RvEhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5w\r\n            cm90bxoTU3ViRGF0YURlZmluZS5wcm90byJZCihDb25maWdEYXRhU291U2hl\r\n            blNlbGVjdENhcmRQb29sR3JvdXBJbmZvEgoKAklEGAIgASgFEhEKCUNhcmRJ\r\n            dGVtcxgDIAMoBRIOCgZJc1JhcmUYBCABKAhiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenSelectCardPoolGroupInfo), ConfigDataSouShenSelectCardPoolGroupInfo.Parser, new string[3] { "ID", "CardItems", "IsRare" }, null, null, null)
		}));
	}
}
