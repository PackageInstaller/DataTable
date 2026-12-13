using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCutInVideoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCutInVideoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChpDb25maWdEYXRhQ3V0SW5WaWRlby5wcm90bxIUQmxhY2tKYWNrLkNvbmZp\r\n            Z0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZpbmUu\r\n            cHJvdG8iWwoUQ29uZmlnRGF0YUN1dEluVmlkZW8SCgoCSUQYAiABKAUSEgoK\r\n            VmlkZW9BZnRlchgDIAEoCRISCgpBdWRpb0FmdGVyGAQgASgJEg8KB1ByZXZp\r\n            ZXcYBSABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCutInVideo), ConfigDataCutInVideo.Parser, new string[4] { "ID", "VideoAfter", "AudioAfter", "Preview" }, null, null, null)
		}));
	}
}
