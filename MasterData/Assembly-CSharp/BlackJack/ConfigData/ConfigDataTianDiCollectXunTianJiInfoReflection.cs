using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTianDiCollectXunTianJiInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTianDiCollectXunTianJiInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhVGlhbkRpQ29sbGVjdFh1blRpYW5KaUluZm8ucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvIqwBCiRDb25maWdEYXRhVGlhbkRpQ29s\r\n            bGVjdFh1blRpYW5KaUluZm8SCgoCSUQYAiABKAUSEwoLU2VjdGlvbkljb24Y\r\n            AyABKAkSGQoRU2VjdGlvbkZyYW1lSW1hZ2UYBCABKAkSGAoQQ2hhcHRlck5h\r\n            bWVDb2xvchgFIAEoCRIWCg5TZWN0aW9uTmFtZUtleRgGIAEoCRIWCg5DaGFw\r\n            dGVyTmFtZUtleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTianDiCollectXunTianJiInfo), ConfigDataTianDiCollectXunTianJiInfo.Parser, new string[6] { "ID", "SectionIcon", "SectionFrameImage", "ChapterNameColor", "SectionNameKey", "ChapterNameKey" }, null, null, null)
		}));
	}
}
