using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataYunShanQuestInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataYunShanQuestInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhWXVuU2hhblF1ZXN0SW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8iqAEKGkNvbmZpZ0RhdGFZdW5TaGFuUXVlc3RJbmZvEgoK\r\n            AklEGAIgASgFEgwKBEFyZWEYAyABKAUSFQoNU2hvd0V2ZW50TGlzdBgEIAMo\r\n            BRIZChFEaXNhcHBlckV2ZW50TGlzdBgFIAMoBRIXCg9EaXNhcHBlckd1YXJk\r\n            SWQYBiABKAUSEAoISXNNYXN0ZXIYByABKAgSEwoLV29yZHNTdHJLZXkYCCAB\r\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataYunShanQuestInfo), ConfigDataYunShanQuestInfo.Parser, new string[7] { "ID", "Area", "ShowEventList", "DisapperEventList", "DisapperGuardId", "IsMaster", "WordsStrKey" }, null, null, null)
		}));
	}
}
