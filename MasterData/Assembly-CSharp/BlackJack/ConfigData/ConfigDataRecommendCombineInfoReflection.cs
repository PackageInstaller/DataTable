using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataRecommendCombineInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataRecommendCombineInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhUmVjb21tZW5kQ29tYmluZUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIq4BCh5Db25maWdEYXRhUmVjb21tZW5kQ29tYmlu\r\n            ZUluZm8SCgoCSUQYAiABKAUSEwoLUmVjSGVyb0xpc3QYAyADKAUSGwoTQ29u\r\n            dGFpbkhlcm9NaW5Db3VudBgEIAEoBRIUCgxSZWNUeXBlU3RhdGUYBSABKAkS\r\n            FwoPUmVjUmVhc29uU3RyS2V5GAYgASgJEh8KF1N1aXRlZFBsYXlQYXR0ZXJu\r\n            U3RyS2V5GAcgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataRecommendCombineInfo), ConfigDataRecommendCombineInfo.Parser, new string[6] { "ID", "RecHeroList", "ContainHeroMinCount", "RecTypeState", "RecReasonStrKey", "SuitedPlayPatternStrKey" }, null, null, null)
		}));
	}
}
