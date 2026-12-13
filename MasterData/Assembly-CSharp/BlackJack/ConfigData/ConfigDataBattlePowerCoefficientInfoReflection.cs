using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataBattlePowerCoefficientInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataBattlePowerCoefficientInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhQmF0dGxlUG93ZXJDb2VmZmljaWVudEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIqYBCiRDb25maWdEYXRhQmF0dGxlUG93\n            ZXJDb2VmZmljaWVudEluZm8SCgoCSUQYAiABKAUSNAoIUHJvcGVydHkYAyAB\n            KA4yIi5CbGFja0phY2suQ29uZmlnRGF0YS5Qcm9wZXJ0aWVzSWQSDAoEUGx1\n            cxgEIAEoBRIQCghNdWx0aXBseRgFIAEoBRIOCgZEaXZpZGUYBiABKAUSDAoE\n            VHlwZRgHIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataBattlePowerCoefficientInfo), ConfigDataBattlePowerCoefficientInfo.Parser, new string[6] { "ID", "Property", "Plus", "Multiply", "Divide", "Type" }, null, null, null)
		}));
	}
}
