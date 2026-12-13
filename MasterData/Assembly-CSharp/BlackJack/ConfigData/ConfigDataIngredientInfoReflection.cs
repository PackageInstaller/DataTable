using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataIngredientInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataIngredientInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch5Db25maWdEYXRhSW5ncmVkaWVudEluZm8ucHJvdG8SFEJsYWNrSmFjay5D\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\n            aW5lLnByb3RvIlMKGENvbmZpZ0RhdGFJbmdyZWRpZW50SW5mbxIKCgJJRBgC\n            IAEoBRIRCglTcGluZVBhdGgYAyABKAkSGAoQU3BlZWRDb2VmZmljaWVudBgE\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataIngredientInfo), ConfigDataIngredientInfo.Parser, new string[3] { "ID", "SpinePath", "SpeedCoefficient" }, null, null, null)
		}));
	}
}
