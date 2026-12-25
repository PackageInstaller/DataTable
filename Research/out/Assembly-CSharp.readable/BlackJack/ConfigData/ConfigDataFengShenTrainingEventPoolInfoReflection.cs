using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenTrainingEventPoolInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenTrainingEventPoolInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ci1Db25maWdEYXRhRmVuZ1NoZW5UcmFpbmluZ0V2ZW50UG9vbEluZm8ucHJv\r\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\r\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIjUKJ0NvbmZpZ0RhdGFGZW5nU2hl\r\n            blRyYWluaW5nRXZlbnRQb29sSW5mbxIKCgJJRBgCIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenTrainingEventPoolInfo), ConfigDataFengShenTrainingEventPoolInfo.Parser, new string[1] { "ID" }, null, null, null)
		}));
	}
}
