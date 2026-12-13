using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMusicalNoteScoreInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMusicalNoteScoreInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiRDb25maWdEYXRhTXVzaWNhbE5vdGVTY29yZUluZm8ucHJvdG8SFEJsYWNr\r\n            SmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3RvGhNTdWJE\r\n            YXRhRGVmaW5lLnByb3RvIqYBCh5Db25maWdEYXRhTXVzaWNhbE5vdGVTY29y\r\n            ZUluZm8SCgoCSUQYAiABKAUSNwoITm90ZVR5cGUYAyABKA4yJS5CbGFja0ph\r\n            Y2suQ29uZmlnRGF0YS5NdXNpY2FsTm90ZVR5cGUSFgoORXhjZWxsZW50U2Nv\r\n            cmUYBCABKAUSFAoMUGVyZmVjdFNjb3JlGAUgASgFEhEKCUdvb2RTY29yZRgG\r\n            IAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMusicalNoteScoreInfo), ConfigDataMusicalNoteScoreInfo.Parser, new string[5] { "ID", "NoteType", "ExcellentScore", "PerfectScore", "GoodScore" }, null, null, null)
		}));
	}
}
