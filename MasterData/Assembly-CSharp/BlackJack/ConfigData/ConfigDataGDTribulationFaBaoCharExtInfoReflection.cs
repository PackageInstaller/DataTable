using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataGDTribulationFaBaoCharExtInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataGDTribulationFaBaoCharExtInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ci1Db25maWdEYXRhR0RUcmlidWxhdGlvbkZhQmFvQ2hhckV4dEluZm8ucHJv\n            dG8SFEJsYWNrSmFjay5Db25maWdEYXRhGhZDb25maWdUeXBlRGVmaW5lLnBy\n            b3RvGhNTdWJEYXRhRGVmaW5lLnByb3RvIoMBCidDb25maWdEYXRhR0RUcmli\n            dWxhdGlvbkZhQmFvQ2hhckV4dEluZm8SCgoCSUQYAiABKAUSFQoNU3R1ZHlG\n            YUJhb051bRgDIAEoBRIQCghBc3Npc3RJZBgEIAEoBRIPCgdDYXJyeUlkGAUg\n            ASgFEhIKCkRlc2NTdHJLZXkYBiABKAliBnByb3RvMw=="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataGDTribulationFaBaoCharExtInfo), ConfigDataGDTribulationFaBaoCharExtInfo.Parser, new string[5] { "ID", "StudyFaBaoNum", "AssistId", "CarryId", "DescStrKey" }, null, null, null)
		}));
	}
}
