using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMusicalNoteInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMusicalNoteInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhTXVzaWNhbE5vdGVJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byKsAQoZQ29uZmlnRGF0YU11c2ljYWxOb3RlSW5mbxIKCgJJ\r\n            RBgCIAEoBRITCgtUcmFja0luZm9JZBgDIAEoBRI3CghOb3RlVHlwZRgEIAEo\r\n            DjIlLkJsYWNrSmFjay5Db25maWdEYXRhLk11c2ljYWxOb3RlVHlwZRIQCghB\r\n            cnJpdmVUcxgFIAEoCRIRCglTdGF5RW5kVHMYBiABKAkSEAoIRHVyYXRpb24Y\r\n            ByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMusicalNoteInfo), ConfigDataMusicalNoteInfo.Parser, new string[6] { "ID", "TrackInfoId", "NoteType", "ArriveTs", "StayEndTs", "Duration" }, null, null, null)
		}));
	}
}
