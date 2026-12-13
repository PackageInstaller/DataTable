using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFengShenStoreUIComplementReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFengShenStoreUIComplementReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhRmVuZ1NoZW5TdG9yZVVJQ29tcGxlbWVudC5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8icgojQ29uZmlnRGF0YUZlbmdTaGVuU3Rv\n            cmVVSUNvbXBsZW1lbnQSCgoCSUQYAiABKAUSEAoIU2hvd1RpbWUYAyABKAIS\n            GQoRQ2hhcHRlckRlc2NTdHJLZXkYBCABKAkSEgoKVGlwc1N0cktleRgFIAEo\n            CWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFengShenStoreUIComplement), ConfigDataFengShenStoreUIComplement.Parser, new string[4] { "ID", "ShowTime", "ChapterDescStrKey", "TipsStrKey" }, null, null, null)
		}));
	}
}
