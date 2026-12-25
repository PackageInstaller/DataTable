using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataCardProbabilityDistributionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataCardProbabilityDistributionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CitDb25maWdEYXRhQ2FyZFByb2JhYmlsaXR5RGlzdHJpYnV0aW9uLnByb3Rv\r\n            EhRCbGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90\r\n            bxoTU3ViRGF0YURlZmluZS5wcm90byKLAQolQ29uZmlnRGF0YUNhcmRQcm9i\r\n            YWJpbGl0eURpc3RyaWJ1dGlvbhIKCgJJRBgCIAEoBRINCgVUaW1lcxgDIAEo\r\n            BRIMCgRSYXRlGAQgASgFEg8KB1JhdGVBZGQYBSABKAUSEwoLUmF0ZUFkZEZh\r\n            a2UYBiABKAUSEwoLUmF0ZUdyb3VwSWQYByABKAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataCardProbabilityDistribution), ConfigDataCardProbabilityDistribution.Parser, new string[6] { "ID", "Times", "Rate", "RateAdd", "RateAddFake", "RateGroupId" }, null, null, null)
		}));
	}
}
