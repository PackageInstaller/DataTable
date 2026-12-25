using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSpringFestivalMissonReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSpringFestivalMissonReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhU3ByaW5nRmVzdGl2YWxNaXNzb24ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIqABCh5Db25maWdEYXRhU3ByaW5nRmVzdGl2YWxN\r\n            aXNzb24SCgoCSUQYAiABKAUSEgoKU2hvd0NoYXJJZBgDIAEoBRIZChFNaXNz\r\n            aW9uTm90ZVN0cktleRgEIAEoCRISCgpEZXNjU3RyS2V5GAUgASgJEhcKD1Ry\r\n            aXBvZERlc1N0cktleRgGIAEoCRIWCg5CYXRjaERlc1N0cktleRgHIAEoCWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSpringFestivalMisson), ConfigDataSpringFestivalMisson.Parser, new string[6] { "ID", "ShowCharId", "MissionNoteStrKey", "DescStrKey", "TripodDesStrKey", "BatchDesStrKey" }, null, null, null)
		}));
	}
}
