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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CipDb25maWdEYXRhSGVhZEZyYW1lTmFtZXBsYXRlU3VpdEluZm8ucHJvdG8S\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIoIBCiRDb25maWdEYXRhSGVhZEZyYW1l\n            TmFtZXBsYXRlU3VpdEluZm8SCgoCSUQYAiABKAUSDgoGQ2hhcklkGAMgASgF\n            EhQKDEN1c3RvbUNoYXJJZBgEIAEoBRITCgtIZWFkRnJhbWVJZBgFIAEoBRIT\n            CgtOYW1lcGxhdGVJZBgGIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataHeadFrameNameplateSuitInfo), ConfigDataHeadFrameNameplateSuitInfo.Parser, new string[5] { "ID", "CharId", "CustomCharId", "HeadFrameId", "NameplateId" }, null, null, null)
		}));
	}
}
