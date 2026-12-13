using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataSoulRedefineInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataSoulRedefineInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhU291bFJlZGVmaW5lSW5mby5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8ijQEKGkNvbmZpZ0RhdGFTb3VsUmVkZWZpbmVJbmZvEgoK\r\n            AklEGAIgASgFEjQKDE1hdGVyaWFsTGlzdBgDIAMoCzIeLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLkl0ZW1JbmZvEhQKDE1heEx1Y2tWYWx1ZRgEIAEoBRIXCg9D\r\n            aGFuZ2VMdWNrVmFsdWUYBSABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataSoulRedefineInfo), ConfigDataSoulRedefineInfo.Parser, new string[4] { "ID", "MaterialList", "MaxLuckValue", "ChangeLuckValue" }, null, null, null)
		}));
	}
}
