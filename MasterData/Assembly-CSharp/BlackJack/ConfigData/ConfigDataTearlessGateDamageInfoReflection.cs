using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateDamageInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateDamageInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhVGVhcmxlc3NHYXRlRGFtYWdlSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ilAMKIENvbmZpZ0RhdGFUZWFybGVzc0dhdGVE\r\n            YW1hZ2VJbmZvEgoKAklEGAIgASgFEkoKClNlbGVjdFR5cGUYAyABKA4yNi5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5UZWFybGVzc0dhdGVUYXJnZXRTZWxlY3RN\r\n            b2RlVHlwZRISCgpEYW1hZ2VGbGFnGAQgASgFEi0KBFNpZ24YBSABKA4yHy5C\r\n            bGFja0phY2suQ29uZmlnRGF0YS5BY3RvclNpZ24SDQoFQ291bnQYBiABKAUS\r\n            DgoGRGFtYWdlGAcgASgFEhMKC1Byb2JhYmlsaXR5GAggASgFEhAKCENyaXRp\r\n            Y2FsGAkgASgFEiAKGENyaXRpY2FsRGFtYWdlTXVsdGlwbGllchgKIAEoBRI7\r\n            Cg5EYW1hZ2VGb3JtVHlwZRgLIAEoDjIjLkJsYWNrSmFjay5Db25maWdEYXRh\r\n            LlNraWxsRm9ybVR5cGUSFwoPUmFuZG9tRGFtYWdlTWluGAwgASgFEhcKD1Jh\r\n            bmRvbURhbWFnZU1heBgNIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateDamageInfo), ConfigDataTearlessGateDamageInfo.Parser, new string[12]
			{
				"ID", "SelectType", "DamageFlag", "Sign", "Count", "Damage", "Probability", "Critical", "CriticalDamageMultiplier", "DamageFormType",
				"RandomDamageMin", "RandomDamageMax"
			}, null, null, null)
		}));
	}
}
