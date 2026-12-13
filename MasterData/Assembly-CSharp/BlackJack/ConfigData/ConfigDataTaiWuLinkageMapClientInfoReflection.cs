using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuLinkageMapClientInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuLinkageMapClientInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CilDb25maWdEYXRhVGFpV3VMaW5rYWdlTWFwQ2xpZW50SW5mby5wcm90bxIU\n            QmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8a\n            E1N1YkRhdGFEZWZpbmUucHJvdG8inwEKI0NvbmZpZ0RhdGFUYWlXdUxpbmth\n            Z2VNYXBDbGllbnRJbmZvEgoKAklEGAIgASgFEhUKDU1hcFByZWZhYlBhdGgY\n            AyABKAkSEQoJRWZmZWN0SWRzGAQgAygFEhYKDkdyaWRDZW50ZXJPZmZYGAUg\n            ASgFEhYKDkdyaWRDZW50ZXJPZmZZGAYgASgFEhIKCk5hbWVTdHJLZXkYByAB\n            KAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuLinkageMapClientInfo), ConfigDataTaiWuLinkageMapClientInfo.Parser, new string[6] { "ID", "MapPrefabPath", "EffectIds", "GridCenterOffX", "GridCenterOffY", "NameStrKey" }, null, null, null)
		}));
	}
}
