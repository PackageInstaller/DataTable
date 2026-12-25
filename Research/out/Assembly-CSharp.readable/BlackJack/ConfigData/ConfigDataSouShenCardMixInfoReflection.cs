using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenCardMixInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenCardMixInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiJDb25maWdEYXRhU291U2hlbkNhcmRNaXhJbmZvLnByb3RvEhRCbGFja0ph\r\n            Y2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0\r\n            YURlZmluZS5wcm90byJQChxDb25maWdEYXRhU291U2hlbkNhcmRNaXhJbmZv\r\n            EgoKAklEGAIgASgFEg8KB0NhcmRJZHMYAyADKAUSEwoLTWl4ZWRDYXJkSWQY\r\n            BCABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenCardMixInfo), ConfigDataSouShenCardMixInfo.Parser, new string[3] { "ID", "CardIds", "MixedCardId" }, null, null, null)
		}));
	}
}
