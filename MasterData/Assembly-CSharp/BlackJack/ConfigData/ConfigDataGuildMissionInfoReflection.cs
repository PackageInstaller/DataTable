using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGuildMissionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGuildMissionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhR3VpbGRNaXNzaW9uSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8iswEKGkNvbmZpZ0RhdGFHdWlsZE1pc3Npb25JbmZvEgoK\r\n            AklEGAIgASgFEkwKEENvbXBsZXRlQ29uZExpc3QYAyADKAsyMi5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5HdWlsZE1pc3Npb25Db21wbGV0ZUNvbmRJbmZvEhIK\r\n            CkRyb3BSZXdhcmQYBCABKAUSEwoLVGl0bGVTdHJLZXkYBSABKAkSEgoKRGVz\r\n            Y1N0cktleRgGIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGuildMissionInfo), ConfigDataGuildMissionInfo.Parser, new string[5] { "ID", "CompleteCondList", "DropReward", "TitleStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
