using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataActorSignCultivateInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataActorSignCultivateInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            CiZDb25maWdEYXRhQWN0b3JTaWduQ3VsdGl2YXRlSW5mby5wcm90bxIUQmxh\r\n            Y2tKYWNrLkNvbmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1\r\n            YkRhdGFEZWZpbmUucHJvdG8iSwogQ29uZmlnRGF0YUFjdG9yU2lnbkN1bHRp\r\n            dmF0ZUluZm8SCgoCSUQYAiABKAUSGwoTRXhjbHVzaXZlQ2hhcmFjdGVycxgD\r\n            IAMoBWIGcHJvdG8z"), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataActorSignCultivateInfo), ConfigDataActorSignCultivateInfo.Parser, new string[2] { "ID", "ExclusiveCharacters" }, null, null, null)
		}));
	}
}
