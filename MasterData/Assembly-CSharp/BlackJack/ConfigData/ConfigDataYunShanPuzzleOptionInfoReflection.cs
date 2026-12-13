using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataYunShanPuzzleOptionInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataYunShanPuzzleOptionInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CidDb25maWdEYXRhWXVuU2hhblB1enpsZU9wdGlvbkluZm8ucHJvdG8SFEJs\r\n            YWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNT\r\n            dWJEYXRhRGVmaW5lLnByb3RvIkQKIUNvbmZpZ0RhdGFZdW5TaGFuUHV6emxl\r\n            T3B0aW9uSW5mbxIKCgJJRBgCIAEoBRITCgtXb3Jkc1N0cktleRgDIAEoCWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataYunShanPuzzleOptionInfo), ConfigDataYunShanPuzzleOptionInfo.Parser, new string[2] { "ID", "WordsStrKey" }, null, null, null)
		}));
	}
}
