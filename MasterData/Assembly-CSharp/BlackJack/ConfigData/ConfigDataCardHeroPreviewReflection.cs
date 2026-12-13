using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCardHeroPreviewReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCardHeroPreviewReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            Ch9Db25maWdEYXRhQ2FyZEhlcm9QcmV2aWV3LnByb3RvEhRCbGFja0phY2su\r\n            Q29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoTU3ViRGF0YURl\r\n            ZmluZS5wcm90byLWAQoZQ29uZmlnRGF0YUNhcmRIZXJvUHJldmlldxIKCgJJ\r\n            RBgCIAEoBRIOCgZIZXJvSUQYAyABKAUSEAoIQWRzSW1hZ2UYBCABKAkSFQoN\r\n            SGVyb0NhcmRWaWRlbxgFIAEoBRIUCgxQcmV2aWV3U2NlbmUYBiABKAUSFgoO\r\n            TWlycm9yUmV2ZXJzYWwYByABKAgSFgoOQ2FyZFNwaW5lU2NhbGUYCCABKAUS\r\n            FgoOQ2FyZFNwaW5lQmlhc1gYCSABKAISFgoOQ2FyZFNwaW5lQmlhc1kYCiAB\r\n            KAJiBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCardHeroPreview), ConfigDataCardHeroPreview.Parser, new string[9] { "ID", "HeroID", "AdsImage", "HeroCardVideo", "PreviewScene", "MirrorReversal", "CardSpineScale", "CardSpineBiasX", "CardSpineBiasY" }, null, null, null)
		}));
	}
}
