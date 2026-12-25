using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCreateLifeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCreateLifeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhQ3JlYXRlTGlmZUluZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIuwBChhDb25maWdEYXRhQ3JlYXRlTGlmZUluZm8SCgoCSUQY\r\n            AiABKAUSEQoJTGV2ZWxMaXN0GAMgAygFEhUKDVN0YXJ0VGltZUxpc3QYBCAD\r\n            KAUSPgoVU3VwZXJpb3JpdHlTaWduQWN0b3JzGAUgAygOMh8uQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEuQWN0b3JTaWduEhMKC1NwaW5lQ2hhcklkGAYgASgFEgoK\r\n            AkZ4GAcgASgJEhEKCVNvdWxHcm91cBgIIAMoBRISCgpOYW1lU3RyS2V5GAkg\r\n            ASgJEhIKCkRlc2NTdHJLZXkYCiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCreateLifeInfo), ConfigDataCreateLifeInfo.Parser, new string[9] { "ID", "LevelList", "StartTimeList", "SuperioritySignActors", "SpineCharId", "Fx", "SoulGroup", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
