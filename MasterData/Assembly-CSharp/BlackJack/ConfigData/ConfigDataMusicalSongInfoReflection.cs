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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch9Db25maWdEYXRhTXVzaWNhbFNvbmdJbmZvLnByb3RvEhRCbGFja0phY2su\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\n            ZmluZS5wcm90byLGAgoZQ29uZmlnRGF0YU11c2ljYWxTb25nSW5mbxIKCgJJ\n            RBgCIAEoBRI3CghTb25nVHlwZRgDIAEoDjIlLkJsYWNrSmFjay5Db25maWdE\n            YXRhLk11c2ljYWxTb25nVHlwZRILCgNCUE0YBCABKAUSPwoKRGlmZmljdWx0\n            eRgFIAEoDjIrLkJsYWNrSmFjay5Db25maWdEYXRhLk11c2ljYWxEaWZmaWN1\n            bHR5VHlwZRINCgVTcGVlZBgGIAEoBRIQCghNdXNpY1JlcxgHIAEoCRIQCghO\n            b3Rlc1JlcxgIIAEoCRIUCgxIaWdoZXN0U2NvcmUYCSABKAUSEgoKRHJvcFJl\n            d2FyZBgKIAEoBRIOCgZJc0ZyZWUYCyABKAgSFQoNU291bmRFZmZlY3RJRBgM\n            IAEoBRISCgpOYW1lTG9jS2V5GA0gASgJYgZwcm90bzM="), new FileDescriptor[2]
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
