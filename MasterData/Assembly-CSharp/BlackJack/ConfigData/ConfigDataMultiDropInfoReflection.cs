using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public static class ConfigDataMultiDropInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConfigDataMultiDropInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\n            Ch1Db25maWdEYXRhTXVsdGlEcm9wSW5mby5wcm90bxIUQmxhY2tKYWNrLkNv\n            bmZpZ0RhdGEaFkNvbmZpZ1R5cGVEZWZpbmUucHJvdG8aE1N1YkRhdGFEZWZp\n            bmUucHJvdG8iSgoXQ29uZmlnRGF0YU11bHRpRHJvcEluZm8SCgoCSUQYAiAB\n            KAUSEQoJRGF5T2ZXZWVrGAMgAygFEhAKCERyb3BSYXRlGAQgASgFYgZwcm90\n            bzM="), new FileDescriptor[2]
		{
			ConfigTypeDefineReflection.Descriptor,
			SubDataDefineReflection.Descriptor
		}, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConfigDataMultiDropInfo), ConfigDataMultiDropInfo.Parser, new string[3] { "ID", "DayOfWeek", "DropRate" }, null, null, null)
		}));
	}
}
