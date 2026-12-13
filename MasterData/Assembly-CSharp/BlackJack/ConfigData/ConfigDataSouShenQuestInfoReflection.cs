using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSouShenQuestInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSouShenQuestInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhU291U2hlblF1ZXN0SW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8ikAIKGkNvbmZpZ0RhdGFTb3VTaGVuUXVlc3RJbmZvEgoK\r\n            AklEGAIgASgFEgwKBEFyZWEYAyADKAUSUwoRU2hvd0NvbmRpdGlvbkxpc3QY\r\n            BCADKAsyOC5CbGFja0phY2suQ29uZmlnRGF0YS5Tb3VTaGVuRXhwbG9yZUV2\r\n            ZW50VW5sb2NrQ29uZGl0aW9uEg4KBlBhcmFtMRgFIAEoBRIZChFEaXNhcHBl\r\n            ckV2ZW50TGlzdBgGIAMoBRIQCghJc01hc3RlchgHIAEoCBITCgtJc0NvdW50\r\n            ZG93bhgIIAEoCBITCgtXb3Jkc1N0cktleRgJIAEoCRIcChRGaXhlZFRpbWVX\r\n            b3Jkc1N0cktleRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSouShenQuestInfo), ConfigDataSouShenQuestInfo.Parser, new string[9] { "ID", "Area", "ShowConditionList", "Param1", "DisapperEventList", "IsMaster", "IsCountdown", "WordsStrKey", "FixedTimeWordsStrKey" }, null, null, null)
		}));
	}
}
