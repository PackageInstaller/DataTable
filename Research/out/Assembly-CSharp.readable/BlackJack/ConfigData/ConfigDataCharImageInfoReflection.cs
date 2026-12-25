using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharImageInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharImageInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhQ2hhckltYWdlSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8izwEKF0NvbmZpZ0RhdGFDaGFySW1hZ2VJbmZvEgoKAklEGAIg\r\n            ASgFEgwKBE5hbWUYAyABKAkSDQoFU3BpbmUYBCABKAkSFAoMSGVyb1BhaW50\r\n            aW5nGAUgASgJEg0KBUltYWdlGAYgASgJEhEKCURpcmVjdGlvbhgHIAEoBRIZ\r\n            ChFCYXR0bGVEaWFsb2dTY2FsZRgIIAEoBRIbChNCYXR0bGVEaWFsb2dYT2Zm\r\n            c2V0GAkgASgFEhsKE0JhdHRsZURpYWxvZ1lPZmZzZXQYCiABKAViBnByb3Rv\r\n            Mw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharImageInfo), ConfigDataCharImageInfo.Parser, new string[9] { "ID", "Name", "Spine", "HeroPainting", "Image", "Direction", "BattleDialogScale", "BattleDialogXOffset", "BattleDialogYOffset" }, null, null, null)
		}));
	}
}
