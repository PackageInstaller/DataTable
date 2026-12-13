using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataErrorCodeStringTableReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataErrorCodeStringTableReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhRXJyb3JDb2RlU3RyaW5nVGFibGUucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIkMKHkNvbmZpZ0RhdGFFcnJvckNvZGVTdHJpbmdU\r\n            YWJsZRIKCgJJRBgCIAEoBRIVCg1Db250ZW50U3RyS2V5GAMgASgJYgZwcm90\r\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataErrorCodeStringTable), ConfigDataErrorCodeStringTable.Parser, new string[2] { "ID", "ContentStrKey" }, null, null, null)
		}));
	}
}
