using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFestiveValueInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFestiveValueInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhRmVzdGl2ZVZhbHVlSW5mby5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8i2gEKGkNvbmZpZ0RhdGFGZXN0aXZlVmFsdWVJbmZvEgoK\n            AklEGAIgASgFEg0KBUxldmVsGAMgASgFEhgKEE5lZWRGZXN0aXZlVmFsdWUY\n            BCABKAUSGwoTRmVzdGl2ZVZhbHVlUmV3YXJkcxgFIAEoBRIYChBTcHJpbmdG\n            ZXN0aXZhbElkGAYgASgFEhEKCVNjZW5lUGF0aBgHIAEoCRIVCg1TdGFydFRp\n            bWVsaW5lGAggASgJEhIKCk5hbWVTdHJLZXkYCSABKAkSEgoKVGl0bGV0cktl\n            eRgKIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFestiveValueInfo), ConfigDataFestiveValueInfo.Parser, new string[9] { "ID", "Level", "NeedFestiveValue", "FestiveValueRewards", "SpringFestivalId", "ScenePath", "StartTimeline", "NameStrKey", "TitletrKey" }, null, null, null)
		}));
	}
}
