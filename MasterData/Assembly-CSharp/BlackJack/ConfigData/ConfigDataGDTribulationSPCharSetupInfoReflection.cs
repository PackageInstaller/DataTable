using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationSPCharSetupInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationSPCharSetupInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CixDb25maWdEYXRhR0RUcmlidWxhdGlvblNQQ2hhclNldHVwSW5mby5wcm90\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iowIKJkNvbmZpZ0RhdGFHRFRyaWJ1\n            bGF0aW9uU1BDaGFyU2V0dXBJbmZvEgoKAklEGAIgASgFEhEKCVNQQ2hhcklk\n            cxgDIAMoBRIUCgxTUE5ld0NoYXJJZHMYBCADKAUSPgoMU1BFbXB0eUNvdW50\n            GAUgAygLMiguQmxhY2tKYWNrLkNvbmZpZ0RhdGEuU1BFbXB0eVZlcnNpb25J\n            bmZvEhUKDVNraWxsUG9pbnRNYXgYBiABKAUSRAoUU2tpbGxQb2ludFVwQ29u\n            c3VtZXMYByADKAsyJi5CbGFja0phY2suQ29uZmlnRGF0YS5Ta2lsbFBvaW50\n            VXBJbmZvEhUKDVN0dWR5M0NOZWVkU3AYCCABKAUSEAoIU1BCdWZmSWQYCSAB\n            KAViBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationSPCharSetupInfo), ConfigDataGDTribulationSPCharSetupInfo.Parser, new string[8] { "ID", "SPCharIds", "SPNewCharIds", "SPEmptyCount", "SkillPointMax", "SkillPointUpConsumes", "Study3CNeedSp", "SPBuffId" }, null, null, null)
		}));
	}
}
