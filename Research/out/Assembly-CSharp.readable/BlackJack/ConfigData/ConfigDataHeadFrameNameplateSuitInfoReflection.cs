using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataHeadFrameNameplateSuitInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataHeadFrameNameplateSuitInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhSGVhZEZyYW1lTmFtZXBsYXRlU3VpdEluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIoIBCiRDb25maWdEYXRhSGVhZEZyYW1l\r\n            TmFtZXBsYXRlU3VpdEluZm8SCgoCSUQYAiABKAUSDgoGQ2hhcklkGAMgASgF\r\n            EhQKDEN1c3RvbUNoYXJJZBgEIAEoBRITCgtIZWFkRnJhbWVJZBgFIAEoBRIT\r\n            CgtOYW1lcGxhdGVJZBgGIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHeadFrameNameplateSuitInfo), ConfigDataHeadFrameNameplateSuitInfo.Parser, new string[5] { "ID", "CharId", "CustomCharId", "HeadFrameId", "NameplateId" }, null, null, null)
		}));
	}
}
