using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMoraleEffectItemInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMoraleEffectItemInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiRDb25maWdEYXRhTW9yYWxlRWZmZWN0SXRlbUluZm8ucHJvdG8SFEJsYWNr\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\n            YXRhRGVmaW5lLnByb3RvIv4BCh5Db25maWdEYXRhTW9yYWxlRWZmZWN0SXRl\n            bUluZm8SCgoCSUQYAiABKAUSDQoFUG9pbnQYAyABKAUSOAoJQ29uZGl0aW9u\n            GAQgASgOMiUuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuTW9yYWxlQ29uZGl0aW9u\n            Eg4KBlBvaW50MhgFIAEoBRI5CgpDb25kaXRpb24yGAYgASgOMiUuQmxhY2tK\n            YWNrLkNvbmZpZ0RhdGEuTW9yYWxlQ29uZGl0aW9uEgwKBEljb24YByABKAkS\n            GQoRRGlzcGxheUluZm9TdHJLZXkYCCABKAkSEwoLVGl0bGVTdHJLZXkYCSAB\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMoraleEffectItemInfo), ConfigDataMoraleEffectItemInfo.Parser, new string[8] { "ID", "Point", "Condition", "Point2", "Condition2", "Icon", "DisplayInfoStrKey", "TitleStrKey" }, null, null, null)
		}));
	}
}
