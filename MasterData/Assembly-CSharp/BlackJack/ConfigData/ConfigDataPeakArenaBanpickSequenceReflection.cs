using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataPeakArenaBanpickSequenceReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataPeakArenaBanpickSequenceReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            CihDb25maWdEYXRhUGVha0FyZW5hQmFucGlja1NlcXVlbmNlLnByb3RvEhRC\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\n            U3ViRGF0YURlZmluZS5wcm90byLjAQoiQ29uZmlnRGF0YVBlYWtBcmVuYUJh\n            bnBpY2tTZXF1ZW5jZRIKCgJJRBgCIAEoBRINCgVHcm91cBgDIAEoBRIQCghT\n            ZXF1ZW5jZRgEIAEoBRJCCg9CYW5waWNrT3BlcmF0b3IYBSABKA4yKS5CbGFj\n            a0phY2suQ29uZmlnRGF0YS5CYW5waWNrT3BlcmF0b3JUeXBlEjYKC0JhbnBp\n            Y2tUeXBlGAYgASgOMiEuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmFucGlja1R5\n            cGUSFAoMQmFucGlja0NvdW50GAcgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaBanpickSequence), ConfigDataPeakArenaBanpickSequence.Parser, new string[6] { "ID", "Group", "Sequence", "BanpickOperator", "BanpickType", "BanpickCount" }, null, null, null)
		}));
	}
}
