using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTaiWuXiShuaiIGradeInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTaiWuXiShuaiIGradeInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhVGFpV3VYaVNodWFpSUdyYWRlSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iXQogQ29uZmlnRGF0YVRhaVd1WGlTaHVhaUlH\r\n            cmFkZUluZm8SCgoCSUQYAiABKAUSFAoMRGlzcGxheUNvbG9yGAMgASgJEhcK\r\n            D0dyYWRlTmFtZVN0cktleRgEIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTaiWuXiShuaiIGradeInfo), ConfigDataTaiWuXiShuaiIGradeInfo.Parser, new string[3] { "ID", "DisplayColor", "GradeNameStrKey" }, null, null, null)
		}));
	}
}
