using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataStringTableReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataStringTableReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChtDb25maWdEYXRhU3RyaW5nVGFibGUucHJvdG8SFEJsYWNrSmFjay5Db25m\r\n            aWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5l\r\n            LnByb3RvInQKFUNvbmZpZ0RhdGFTdHJpbmdUYWJsZRIKCgJJRBgCIAEoBRI6\r\n            Cg1TdHJpbmdUYWJsZUlkGAMgASgOMiMuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            U3RyaW5nVGFibGVJZBITCgtWYWx1ZVN0cktleRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataStringTable), ConfigDataStringTable.Parser, new string[3] { "ID", "StringTableId", "ValueStrKey" }, null, null, null)
		}));
	}
}
