using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaCTriditionalStyleMapPointInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaCTriditionalStyleMapPointInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CjZDb25maWdEYXRhVW5yZWFsU2VhQ1RyaWRpdGlvbmFsU3R5bGVNYXBQb2lu\r\n            dEluZm8ucHJvdG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBl\r\n            RGVmaW5lLnByb3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIs4BCjBDb25maWdE\r\n            YXRhVW5yZWFsU2VhQ1RyaWRpdGlvbmFsU3R5bGVNYXBQb2ludEluZm8SCgoC\r\n            SUQYAiABKAUSEQoJRHVtbXlOYW1lGAMgASgJEhcKD0NhbWVyYVBvaW50TmFt\r\n            ZRgEIAEoCRIUCgxTZWxlY3RGeE5hbWUYBSABKAkSFwoPQXR0ZW50aW9uRnhO\r\n            YW1lGAYgASgJEhoKEk1hcFBvaW50TmFtZVN0cktleRgHIAEoCRIXCg9Hcm91\r\n            cE5hbWVTdHJLZXkYCCABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaCTriditionalStyleMapPointInfo), ConfigDataUnrealSeaCTriditionalStyleMapPointInfo.Parser, new string[7] { "ID", "DummyName", "CameraPointName", "SelectFxName", "AttentionFxName", "MapPointNameStrKey", "GroupNameStrKey" }, null, null, null)
		}));
	}
}
