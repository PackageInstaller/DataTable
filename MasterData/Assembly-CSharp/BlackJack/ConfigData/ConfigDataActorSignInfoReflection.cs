using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActorSignInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActorSignInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhQWN0b3JTaWduSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8i0QEKF0NvbmZpZ0RhdGFBY3RvclNpZ25JbmZvEgoKAklEGAIg\n            ASgFEhYKDk5vcm1hbEljb25QYXRoGAMgASgJEhMKC0xMUkljb25QYXRoGAQg\n            ASgJEhQKDFJlY3RJY29uUGF0aBgFIAEoCRIaChJOb3JtYWxTaWduSWNvblBh\n            dGgYBiABKAkSGQoRU21hbGxSZWN0SWNvblBhdGgYByABKAkSHAoURXNjb3J0\n            QmdSZWN0SWNvblBhdGgYCCABKAkSEgoKTmFtZVN0cktleRgJIAEoCWIGcHJv\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActorSignInfo), ConfigDataActorSignInfo.Parser, new string[8] { "ID", "NormalIconPath", "LLRIconPath", "RectIconPath", "NormalSignIconPath", "SmallRectIconPath", "EscortBgRectIconPath", "NameStrKey" }, null, null, null)
		}));
	}
}
