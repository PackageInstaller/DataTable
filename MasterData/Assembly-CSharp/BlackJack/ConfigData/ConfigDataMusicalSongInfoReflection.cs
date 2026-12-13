using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMusicalSongInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMusicalSongInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhTXVzaWNhbFNvbmdJbmZvLnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byLGAgoZQ29uZmlnRGF0YU11c2ljYWxTb25nSW5mbxIKCgJJ\r\n            RBgCIAEoBRI3CghTb25nVHlwZRgDIAEoDjIlLkJsYWNrSmFjay5Db25maWdE\r\n            YXRhLk11c2ljYWxTb25nVHlwZRILCgNCUE0YBCABKAUSPwoKRGlmZmljdWx0\r\n            eRgFIAEoDjIrLkJsYWNrSmFjay5Db25maWdEYXRhLk11c2ljYWxEaWZmaWN1\r\n            bHR5VHlwZRINCgVTcGVlZBgGIAEoBRIQCghNdXNpY1JlcxgHIAEoCRIQCghO\r\n            b3Rlc1JlcxgIIAEoCRIUCgxIaWdoZXN0U2NvcmUYCSABKAUSEgoKRHJvcFJl\r\n            d2FyZBgKIAEoBRIOCgZJc0ZyZWUYCyABKAgSFQoNU291bmRFZmZlY3RJRBgM\r\n            IAEoBRISCgpOYW1lTG9jS2V5GA0gASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMusicalSongInfo), ConfigDataMusicalSongInfo.Parser, new string[12]
			{
				"ID", "SongType", "BPM", "Difficulty", "Speed", "MusicRes", "NotesRes", "HighestScore", "DropReward", "IsFree",
				"SoundEffectID", "NameLocKey"
			}, null, null, null)
		}));
	}
}
