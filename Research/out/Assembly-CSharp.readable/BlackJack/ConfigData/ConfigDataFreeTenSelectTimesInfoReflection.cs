using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataFreeTenSelectTimesInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataFreeTenSelectTimesInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhRnJlZVRlblNlbGVjdFRpbWVzSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8ikgEKIENvbmZpZ0RhdGFGcmVlVGVuU2VsZWN0\r\n            VGltZXNJbmZvEgoKAklEGAIgASgFEhIKCkNhcmRQb29sSWQYAyADKAUSFgoO\r\n            VGVuU2VsZWN0VGltZXMYBCABKAUSGwoTT3BlcmF0aW9uYWxBY3Rpdml0eRgF\r\n            IAEoBRIZChFTaW5nbGVTZWxlY3RUaW1lcxgGIAEoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataFreeTenSelectTimesInfo), ConfigDataFreeTenSelectTimesInfo.Parser, new string[5] { "ID", "CardPoolId", "TenSelectTimes", "OperationalActivity", "SingleSelectTimes" }, null, null, null)
		}));
	}
}
