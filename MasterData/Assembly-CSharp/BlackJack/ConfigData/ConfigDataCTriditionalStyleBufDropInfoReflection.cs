using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCTriditionalStyleBufDropInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCTriditionalStyleBufDropInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhQ1RyaWRpdGlvbmFsU3R5bGVCdWZEcm9wSW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8ijgEKJkNvbmZpZ0RhdGFDVHJpZGl0\n            aW9uYWxTdHlsZUJ1ZkRyb3BJbmZvEgoKAklEGAIgASgFEhMKC0Jhc2ljV2Vp\n            Z2h0GAMgASgFEhMKC0V4dHJhV2VpZ2h0GAQgASgFEhcKD0hpZ2hMZXZlbFdl\n            aWdodBgFIAEoBRIVCg1SZWxhdGVkV2VpZ2h0GAYgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCTriditionalStyleBufDropInfo), ConfigDataCTriditionalStyleBufDropInfo.Parser, new string[5] { "ID", "BasicWeight", "ExtraWeight", "HighLevelWeight", "RelatedWeight" }, null, null, null)
		}));
	}
}
