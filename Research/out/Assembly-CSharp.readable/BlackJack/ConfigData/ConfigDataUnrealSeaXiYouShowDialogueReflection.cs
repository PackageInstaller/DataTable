using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaXiYouShowDialogueReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaXiYouShowDialogueReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CipDb25maWdEYXRhVW5yZWFsU2VhWGlZb3VTaG93RGlhbG9ndWUucHJvdG8S\r\n            FEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnByb3Rv\r\n            GhNTdWJEYXRhRGVmaW5lLnByb3RvInMKJENvbmZpZ0RhdGFVbnJlYWxTZWFY\r\n            aVlvdVNob3dEaWFsb2d1ZRIKCgJJRBgCIAEoBRITCgtTcGVlY2hBdWRpbxgD\r\n            IAEoCRITCgtUaXRsZVN0cktleRgEIAEoCRIVCg1Db250ZW50U3RyS2V5GAUg\r\n            ASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaXiYouShowDialogue), ConfigDataUnrealSeaXiYouShowDialogue.Parser, new string[4] { "ID", "SpeechAudio", "TitleStrKey", "ContentStrKey" }, null, null, null)
		}));
	}
}
