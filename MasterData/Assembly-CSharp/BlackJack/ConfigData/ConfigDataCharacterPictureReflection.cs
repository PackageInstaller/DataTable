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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CiBDb25maWdEYXRhQ2hhcmFjdGVyUGljdHVyZS5wcm90bxIUQmxhY2tKYWNr\n            LkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFE\n            ZWZpbmUucHJvdG8ilgEKGkNvbmZpZ0RhdGFDaGFyYWN0ZXJQaWN0dXJlEgoK\n            AklEGAIgASgFEhIKClZhbGlkU3BpbmUYAyABKAgSFQoNU3BpbmVJbnZlcnRl\n            ZBgEIAEoBRINCgVTcGluZRgFIAEoCRIaChJXaXNoQ2FyZFNwaW5lU2NhbGUY\n            BiABKAUSFgoOQ2hhck5hbWVTdHJLZXkYByABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCharacterPicture), ConfigDataCharacterPicture.Parser, new string[6] { "ID", "ValidSpine", "SpineInverted", "Spine", "WishCardSpineScale", "CharNameStrKey" }, null, null, null)
		}));
	}
}
