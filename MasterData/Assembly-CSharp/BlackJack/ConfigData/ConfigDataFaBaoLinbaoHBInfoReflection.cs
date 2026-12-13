using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFaBaoLinbaoHBInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFaBaoLinbaoHBInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiFDb25maWdEYXRhRmFCYW9MaW5iYW9IQkluZm8ucHJvdG8SFEJsYWNrSmFj\r\n            ay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRh\r\n            RGVmaW5lLnByb3RvIncKG0NvbmZpZ0RhdGFGYUJhb0xpbmJhb0hCSW5mbxIK\r\n            CgJJRBgCIAEoBRI5CgpMaW5iYW9UeXBlGAMgASgOMiUuQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEuRmFCYW9MaW5iYW9UeXBlEhEKCUxpbmJhb0lkcxgEIAMoBWIG\r\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFaBaoLinbaoHBInfo), ConfigDataFaBaoLinbaoHBInfo.Parser, new string[3] { "ID", "LinbaoType", "LinbaoIds" }, null, null, null)
		}));
	}
}
