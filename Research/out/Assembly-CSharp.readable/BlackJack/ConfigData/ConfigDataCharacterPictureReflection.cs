using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCharacterPictureReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCharacterPictureReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiBDb25maWdEYXRhQ2hhcmFjdGVyUGljdHVyZS5wcm90bxIUQmxhY2tKYWNr\r\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\r\n            ZWZpbmUucHJvdG8ilgEKGkNvbmZpZ0RhdGFDaGFyYWN0ZXJQaWN0dXJlEgoK\r\n            AklEGAIgASgFEhIKClZhbGlkU3BpbmUYAyABKAgSFQoNU3BpbmVJbnZlcnRl\r\n            ZBgEIAEoBRINCgVTcGluZRgFIAEoCRIaChJXaXNoQ2FyZFNwaW5lU2NhbGUY\r\n            BiABKAUSFgoOQ2hhck5hbWVTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterPicture), ConfigDataCharacterPicture.Parser, new string[6] { "ID", "ValidSpine", "SpineInverted", "Spine", "WishCardSpineScale", "CharNameStrKey" }, null, null, null)
		}));
	}
}
