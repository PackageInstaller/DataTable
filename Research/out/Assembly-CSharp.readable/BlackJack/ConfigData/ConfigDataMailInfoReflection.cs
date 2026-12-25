using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMailInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMailInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChhDb25maWdEYXRhTWFpbEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdE\r\n            YXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnBy\r\n            b3RvIoEDChJDb25maWdEYXRhTWFpbEluZm8SCgoCSUQYAiABKAUSEgoKVmVy\r\n            c2lvblRhZxgDIAEoBRIwCghNYWlsVHlwZRgEIAEoDjIeLkJsYWNrSmFjay5D\r\n            b25maWdEYXRhLk1haWxUeXBlEjMKC0F0dGFjaG1lbnRzGAUgAygLMh4uQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuSXRlbUluZm8SEwoLRXhwaXJlZFRpbWUYBiAB\r\n            KA0SFwoPUmVhZEV4cGlyZWRUaW1lGAcgASgNEhIKCkdvdERlbGV0ZWQYCCAB\r\n            KAgSOAoIRnVuY1R5cGUYCSABKA4yJi5CbGFja0phY2suQ29uZmlnRGF0YS5H\r\n            YW1lRnVuY3Rpb25UeXBlEjwKDEp1bXBGdW5jVHlwZRgKIAEoDjImLkJsYWNr\r\n            SmFjay5Db25maWdEYXRhLkdhbWVGdW5jdGlvblR5cGUSEwoLVGl0bGVTdHJL\r\n            ZXkYCyABKAkSFQoNQ29udGVudFN0cktleRgMIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMailInfo), ConfigDataMailInfo.Parser, new string[11]
			{
				"ID", "VersionTag", "MailType", "Attachments", "ExpiredTime", "ReadExpiredTime", "GotDeleted", "FuncType", "JumpFuncType", "TitleStrKey",
				"ContentStrKey"
			}, null, null, null)
		}));
	}
}
