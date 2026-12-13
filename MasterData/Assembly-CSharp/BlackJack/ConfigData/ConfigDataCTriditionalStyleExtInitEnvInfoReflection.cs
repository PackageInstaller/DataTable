using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCTriditionalStyleExtInitEnvInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCTriditionalStyleExtInitEnvInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci9Db25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVFeHRJbml0RW52SW5mby5w\n            cm90bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUu\n            cHJvdG8aE1N1YkRhdGFEZWZpbmUucHJvdG8i1gEKKUNvbmZpZ0RhdGFDVHJp\n            ZGl0aW9uYWxTdHlsZUV4dEluaXRFbnZJbmZvEgoKAklEGAIgASgFEkIKDEFz\n            c2lzdFRhcmdldBgDIAEoDjIsLkJsYWNrSmFjay5Db25maWdEYXRhLkJhdHRs\n            ZUFzc2lzdFRhcmdldFR5cGUSEAoIQXNzaXN0SWQYBCABKAUSEQoJVHJpZ2dl\n            cklkGAUgASgFEgwKBEljb24YBiABKAkSEgoKTmFtZVN0cktleRgHIAEoCRIS\n            CgpEZXNjU3RyS2V5GAggASgJYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleExtInitEnvInfo), ConfigDataCTriditionalStyleExtInitEnvInfo.Parser, new string[7] { "ID", "AssistTarget", "AssistId", "TriggerId", "Icon", "NameStrKey", "DescStrKey" }, null, null, null)
		}));
	}
}
