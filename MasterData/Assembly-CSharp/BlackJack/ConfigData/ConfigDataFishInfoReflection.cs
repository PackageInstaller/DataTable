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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            ChhDb25maWdEYXRhRmlzaEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdE\n            YXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnBy\n            b3RvIrECChJDb25maWdEYXRhRmlzaEluZm8SCgoCSUQYAiABKAUSDAoESWNv\n            bhgDIAEoCRIRCglNb3ZlU3BlZWQYBCABKAUSEAoIQWRkU3BlZWQYBSABKAUS\n            FAoMUHJvZ2Vzc1NwZWVkGAYgASgFEhMKC09yaWdpbk1pbnVzGAcgASgFEiwK\n            BlJhcml0eRgIIAEoDjIcLkJsYWNrSmFjay5Db25maWdEYXRhLlJhcml0eRIO\n            CgZFbmVyZ3kYCSABKAUSDQoFU2NvcmUYCiABKAUSEgoKTWludXNTcGVlZBgL\n            IAEoBRI8ChBBY3Rpb25XZWlnaHRMaXN0GAwgAygLMiIuQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEuRmlzaEJlaGF2aW9yEhIKCk5hbWVTdHJLZXkYDSABKAliBnBy\n            b3RvMw=="), new FileDescriptor[2]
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
