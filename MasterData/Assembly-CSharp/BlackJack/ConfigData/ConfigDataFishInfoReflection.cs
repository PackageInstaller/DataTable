using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFishInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFishInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChhDb25maWdEYXRhRmlzaEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdE\r\n            YXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnBy\r\n            b3RvIrECChJDb25maWdEYXRhRmlzaEluZm8SCgoCSUQYAiABKAUSDAoESWNv\r\n            bhgDIAEoCRIRCglNb3ZlU3BlZWQYBCABKAUSEAoIQWRkU3BlZWQYBSABKAUS\r\n            FAoMUHJvZ2Vzc1NwZWVkGAYgASgFEhMKC09yaWdpbk1pbnVzGAcgASgFEiwK\r\n            BlJhcml0eRgIIAEoDjIcLkJsYWNrSmFjay5Db25maWdEYXRhLlJhcml0eRIO\r\n            CgZFbmVyZ3kYCSABKAUSDQoFU2NvcmUYCiABKAUSEgoKTWludXNTcGVlZBgL\r\n            IAEoBRI8ChBBY3Rpb25XZWlnaHRMaXN0GAwgAygLMiIuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuRmlzaEJlaGF2aW9yEhIKCk5hbWVTdHJLZXkYDSABKAliBnBy\r\n            b3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFishInfo), ConfigDataFishInfo.Parser, new string[12]
			{
				"ID", "Icon", "MoveSpeed", "AddSpeed", "ProgessSpeed", "OriginMinus", "Rarity", "Energy", "Score", "MinusSpeed",
				"ActionWeightList", "NameStrKey"
			}, null, null, null)
		}));
	}
}
