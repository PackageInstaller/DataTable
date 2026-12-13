using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationMapFxInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationMapFxInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhR0RUcmlidWxhdGlvbk1hcEZ4SW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ivwEKIENvbmZpZ0RhdGFHRFRyaWJ1bGF0aW9u\r\n            TWFwRnhJbmZvEgoKAklEGAIgASgFEhAKCFJvb3ROYW1lGAMgASgJEg8KB0dy\r\n            b3VwSWQYBCABKAUSNQoIU2hvd0NvbmQYBSADKAsyIy5CbGFja0phY2suQ29u\r\n            ZmlnRGF0YS5Db25kaXRpb25JbmZvEjUKCEhpZGVDb25kGAYgAygLMiMuQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEuQ29uZGl0aW9uSW5mb2IGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationMapFxInfo), ConfigDataGDTribulationMapFxInfo.Parser, new string[5] { "ID", "RootName", "GroupId", "ShowCond", "HideCond" }, null, null, null)
		}));
	}
}
