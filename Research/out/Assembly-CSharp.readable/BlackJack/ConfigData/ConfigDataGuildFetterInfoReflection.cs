using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildFetterInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildFetterInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhR3VpbGRGZXR0ZXJJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byKTAQoZQ29uZmlnRGF0YUd1aWxkRmV0dGVySW5mbxIKCgJJ\r\n            RBgCIAEoBRISCgpGZXR0ZXJJY29uGAMgASgJEhoKEkZldHRlclByb3BlcnR5\r\n            SWNvbhgEIAEoCRIYChBGZXR0ZXJOYW1lU3RyS2V5GAUgASgJEiAKGEZldHRl\r\n            clByb3BlcnR5TmFtZVN0cktleRgGIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildFetterInfo), ConfigDataGuildFetterInfo.Parser, new string[5] { "ID", "FetterIcon", "FetterPropertyIcon", "FetterNameStrKey", "FetterPropertyNameStrKey" }, null, null, null)
		}));
	}
}
