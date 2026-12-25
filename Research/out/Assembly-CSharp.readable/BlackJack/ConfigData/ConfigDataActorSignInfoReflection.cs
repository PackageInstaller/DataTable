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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch1Db25maWdEYXRhQWN0b3JTaWduSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\r\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\r\n            bmUucHJvdG8i0QEKF0NvbmZpZ0RhdGFBY3RvclNpZ25JbmZvEgoKAklEGAIg\r\n            ASgFEhYKDk5vcm1hbEljb25QYXRoGAMgASgJEhMKC0xMUkljb25QYXRoGAQg\r\n            ASgJEhQKDFJlY3RJY29uUGF0aBgFIAEoCRIaChJOb3JtYWxTaWduSWNvblBh\r\n            dGgYBiABKAkSGQoRU21hbGxSZWN0SWNvblBhdGgYByABKAkSHAoURXNjb3J0\r\n            QmdSZWN0SWNvblBhdGgYCCABKAkSEgoKTmFtZVN0cktleRgJIAEoCWIGcHJv\r\n            dG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActorSignInfo), ConfigDataActorSignInfo.Parser, new string[8] { "ID", "NormalIconPath", "LLRIconPath", "RectIconPath", "NormalSignIconPath", "SmallRectIconPath", "EscortBgRectIconPath", "NameStrKey" }, null, null, null)
		}));
	}
}
