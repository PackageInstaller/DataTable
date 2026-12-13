using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataUnrealSeaCTriditionalStyleLevelUIComplementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataUnrealSeaCTriditionalStyleLevelUIComplementReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CjtDb25maWdEYXRhVW5yZWFsU2VhQ1RyaWRpdGlvbmFsU3R5bGVMZXZlbFVJ\n            Q29tcGxlbWVudC5wcm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZp\n            Z1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iiQEKNUNv\n            bmZpZ0RhdGFVbnJlYWxTZWFDVHJpZGl0aW9uYWxTdHlsZUxldmVsVUlDb21w\n            bGVtZW50EgoKAklEGAIgASgFEhcKD0NoYXJhY3RlcklkTGlzdBgDIAMoBRIS\n            CgpNYXBQb2ludElkGAQgASgFEhcKD1N0cm95RGVzY1N0cktleRgFIAEoCWIG\n            cHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement), ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement.Parser, new string[4] { "ID", "CharacterIdList", "MapPointId", "StroyDescStrKey" }, null, null, null)
		}));
	}
}
