using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGameFunctionOpenInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGameFunctionOpenInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhR2FtZUZ1bmN0aW9uT3BlbkluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvItUBCh5Db25maWdEYXRhR2FtZUZ1bmN0aW9uT3Bl\r\n            bkluZm8SCgoCSUQYAiABKAUSQAoQR2FtZUZ1bmN0aW9uVHlwZRgDIAEoDjIm\r\n            LkJsYWNrSmFjay5Db25maWdEYXRhLkdhbWVGdW5jdGlvblR5cGUSOgoNT3Bl\r\n            bkNvbmRpdGlvbhgEIAMoCzIjLkJsYWNrSmFjay5Db25maWdEYXRhLkNvbmRp\r\n            dGlvbkluZm8SEgoKTmFtZVN0cktleRgFIAEoCRIVCg1NZXNzYWdlU3RyS2V5\r\n            GAYgASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGameFunctionOpenInfo), ConfigDataGameFunctionOpenInfo.Parser, new string[5] { "ID", "GameFunctionType", "OpenCondition", "NameStrKey", "MessageStrKey" }, null, null, null)
		}));
	}
}
