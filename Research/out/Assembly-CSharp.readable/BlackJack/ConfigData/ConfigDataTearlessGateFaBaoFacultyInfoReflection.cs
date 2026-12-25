using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataTearlessGateFaBaoFacultyInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataTearlessGateFaBaoFacultyInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CixDb25maWdEYXRhVGVhcmxlc3NHYXRlRmFCYW9GYWN1bHR5SW5mby5wcm90\r\n            bxIUQmxhY2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJv\r\n            dG8aE1N1YkRhdGFEZWZpbmUucHJvdG8iswEKJkNvbmZpZ0RhdGFUZWFybGVz\r\n            c0dhdGVGYUJhb0ZhY3VsdHlJbmZvEgoKAklEGAIgASgFEhIKCk1pc3Npb25J\r\n            ZHMYAyADKAUSEgoKRW5lcmd5Q29zdBgEIAEoBRINCgVTcGluZRgFIAEoCRIy\r\n            CglBY3RvclNpZ24YBiABKA4yHy5CbGFja0phY2suQ29uZmlnRGF0YS5BY3Rv\r\n            clNpZ24SEgoKTmFtZVN0cktleRgHIAEoCWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataTearlessGateFaBaoFacultyInfo), ConfigDataTearlessGateFaBaoFacultyInfo.Parser, new string[6] { "ID", "MissionIds", "EnergyCost", "Spine", "ActorSign", "NameStrKey" }, null, null, null)
		}));
	}
}
