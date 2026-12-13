using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCareerShowInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCareerShowInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch5Db25maWdEYXRhQ2FyZWVyU2hvd0luZm8ucHJvdG8SFEJsYWNrSmFjay5D\r\n            b25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJEYXRhRGVm\r\n            aW5lLnByb3RvIqgBChhDb25maWdEYXRhQ2FyZWVyU2hvd0luZm8SCgoCSUQY\r\n            AiABKAUSMAoGQ2FyZWVyGAMgASgOMiAuQmxhY2tKYWNrLkNvbmZpZ0RhdGEu\r\n            Q2FyZWVyVHlwZRIRCglDYXJlZXJJbWcYBCABKAkSFgoOQ2FyZWVyU21hbGxJ\r\n            bWcYBSABKAkSDwoHSXNNZWxlZRgGIAEoCBISCgpOYW1lU3RyS2V5GAcgASgJ\r\n            YgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCareerShowInfo), ConfigDataCareerShowInfo.Parser, new string[6] { "ID", "Career", "CareerImg", "CareerSmallImg", "IsMelee", "NameStrKey" }, null, null, null)
		}));
	}
}
