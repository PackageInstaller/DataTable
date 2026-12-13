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
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CihDb25maWdEYXRhUGVha0FyZW5hQmFucGlja1NlcXVlbmNlLnByb3RvEhRC\r\n            bGFja0phY2suQ29uZmlnRGF0YRoWQ29uZmlnVHlwZURlZmluZS5wcm90bxoT\r\n            U3ViRGF0YURlZmluZS5wcm90byLjAQoiQ29uZmlnRGF0YVBlYWtBcmVuYUJh\r\n            bnBpY2tTZXF1ZW5jZRIKCgJJRBgCIAEoBRINCgVHcm91cBgDIAEoBRIQCghT\r\n            ZXF1ZW5jZRgEIAEoBRJCCg9CYW5waWNrT3BlcmF0b3IYBSABKA4yKS5CbGFj\r\n            a0phY2suQ29uZmlnRGF0YS5CYW5waWNrT3BlcmF0b3JUeXBlEjYKC0JhbnBp\r\n            Y2tUeXBlGAYgASgOMiEuQmxhY2tKYWNrLkNvbmZpZ0RhdGEuQmFucGlja1R5\r\n            cGUSFAoMQmFucGlja0NvdW50GAcgASgFYgZwcm90bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataPeakArenaBanpickSequence), ConfigDataPeakArenaBanpickSequence.Parser, new string[6] { "ID", "Group", "Sequence", "BanpickOperator", "BanpickType", "BanpickCount" }, null, null, null)
		}));
	}
}
